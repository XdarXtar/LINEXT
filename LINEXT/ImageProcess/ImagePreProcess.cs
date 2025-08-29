using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV;
using System.Diagnostics;
using System.Drawing;
using System.Collections.Concurrent;
using LINEXT.ContourOperations;
using LINEXT.Operations;
using LINEXT.LaserVisionSystem;
using LINEXT.Models;

namespace LINEXT.ImageProcess
{
    public static class ImagePreProcess
    {
        public static Tuple<Image<Gray, byte>, Image<Gray, byte>> ProcessImagesParallel(Image<Gray, byte> imgTop, Image<Gray, byte> imgBottom, Mat kernel, double[] slopeFactors, ConcurrentDictionary<string, long> timings)
        {
            Image<Gray, byte> processedTop = null, processedBottom = null;

            Parallel.Invoke(
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    processedTop = PreprocessImage(imgTop, kernel, timings, "Top Image", true, slopeFactors);
                    sw.Stop();
                    timings.AddOrUpdate("Preprocessing (Top Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                },
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    processedBottom = PreprocessImage(imgBottom, kernel, timings, "Bottom Image", false, null);
                    sw.Stop();
                    timings.AddOrUpdate("Preprocessing (Bottom Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                }
            );

            return Tuple.Create(processedTop, processedBottom);
        }

        private static Image<Gray, byte> PreprocessImage(Image<Gray, byte> image, Mat kernel, ConcurrentDictionary<string, long> timings, string imageName, bool isHaveSlope, double[] slopeFactors)
        {
            var localTimings = new Dictionary<string, long>();
            Stopwatch sw = new Stopwatch();

            sw.Start();
            CvInvoke.MedianBlur(image, image, 3);
            localTimings["Median Blur"] = sw.ElapsedMilliseconds;

            sw.Restart();
            AdaptiveColumnThresholdFlexible(image, image, isHaveSlope, slopeFactors, ImageParameters.thresholdImage, 255);
            //CvInvoke.Threshold(image, image, ImageParameters.thresholdImage, 255, ThresholdType.Binary);
            localTimings["Threshold"] = sw.ElapsedMilliseconds;

            sw.Restart();
            CvInvoke.MorphologyEx(image, image, MorphOp.Close, kernel, new Point(-1, -1), 1, BorderType.Default, new MCvScalar());
            localTimings["Morphological Close"] = sw.ElapsedMilliseconds;

            sw.Restart();
            CvInvoke.MorphologyEx(image, image, MorphOp.Open, kernel, new Point(-1, -1), 1, BorderType.Default, new MCvScalar());
            localTimings["Morphological Open"] = sw.ElapsedMilliseconds;

            sw.Restart();
            CvInvoke.Dilate(image, image, kernel, new Point(-1, -1), 1, BorderType.Default, new MCvScalar());
            localTimings["Dilate"] = sw.ElapsedMilliseconds;

            // Thread-safe update of timings
            foreach (var timing in localTimings)
            {
                timings.AddOrUpdate($"{timing.Key} ({imageName})", timing.Value, (key, oldValue) => timing.Value);
            }

            return image;
        }

        public static Tuple<Image<Gray, byte>, Image<Gray, byte>> LaserVisionParallel(Image<Gray, byte> imgTop, Image<Gray, byte> imgBottom, ConcurrentDictionary<string, long> timings)
        {
            Image<Gray, byte> processedTop = null, processedBottom = null;

            Parallel.Invoke(
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    processedTop = LaserVisionProcess(imgTop, VisionParameters.cameraPositionTopMm, VisionParameters.cameraAnglesTop, VisionParameters.laserPositionTopMm, VisionParameters.laserAnglesTop, VisionParameters.inputTopROI, timings, "Top Image");
                    sw.Stop();
                    timings.AddOrUpdate("Laser Vision Process (Top Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                },
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    processedBottom = LaserVisionProcess(imgBottom, VisionParameters.cameraPositionBottomMm, VisionParameters.cameraAnglesBottom, VisionParameters.laserPositionBottomMm, VisionParameters.laserAnglesBottom, VisionParameters.inputBottomROI, timings, "Bottom Image");
                    sw.Stop();
                    timings.AddOrUpdate("Laser Vision Process (Bottom Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                }
            );

            return Tuple.Create(processedTop, processedBottom);
        }

        private static Image<Gray, byte> LaserVisionProcess(Image<Gray, byte> image, Point3d cameraPosition, Point3d cameraAngles, Point3d laserPosition, Point3d laserAngles, Rectangle? inputROI, ConcurrentDictionary<string, long> timings, string imageName)
        {
            var localTimings = new Dictionary<string, long>();
            Stopwatch sw = new Stopwatch();

            sw.Start();
            LaserCameraProjection projector = new LaserCameraProjection(
                cameraPosition,
                cameraAngles,
                Constants.cameraHorizontalFov,
                Constants.cameraVerticalFov,
                image.Size,
                laserPosition,
                laserAngles,
                inputROI);

            // XY izdüşüm bölgesini ve çözünürlüğünü ayarla (opsiyonel)
            projector.OutputROI = new Rectangle(VisionParameters.outputRoiHorizontalOffsetMm, VisionParameters.outputRoiVerticalOffsetMm, VisionParameters.outputRoiHorizontalMm, VisionParameters.outputRoiVerticalMm);
            projector.OutputResolution = new Size(VisionParameters.outputResolutionHorizontalPx, VisionParameters.outputResolutionVerticalPx);

            // Set processing parameters
            projector.ThreadCount = Environment.ProcessorCount;
            projector.ThresholdValue = ImageParameters.thresholdProjector;

            Image<Gray, byte> projectedImage = projector.ProcessImage(image);
            localTimings["Laser Vision"] = sw.ElapsedMilliseconds;

            // Thread-safe update of timings
            foreach (var timing in localTimings)
            {
                timings.AddOrUpdate($"{timing.Key} ({imageName})", timing.Value, (key, oldValue) => timing.Value);
            }

            return projectedImage;
        }

        public static Tuple<double[], double[]> ProcessContoursParallel(Image<Gray, byte> imgTop, Image<Gray, byte> imgBottom, int filterWindowSize, ConcurrentDictionary<string, long> timings)
        {
            double[] resultTop = null, resultBottom = null;

            Parallel.Invoke(
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    resultTop = ProcessImage(imgTop, Constants.filterWindowHorizontal);
                    sw.Stop();
                    timings.AddOrUpdate("Contour Processing (Top Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                },
                () =>
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    resultBottom = ProcessImage(imgBottom, Constants.filterWindowHorizontal);
                    //ArrayOperations.MirrorArray(ref resultBottom);
                    sw.Stop();
                    timings.AddOrUpdate("Contour Processing (Bottom Image)", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);
                }
            );

            return Tuple.Create(resultTop, resultBottom);
        }

        private static double[] ProcessImage(Image<Gray, byte> image, int filterWindowSize)
        {
            var resultArray = ContourSearch.ProcessImageAndGenerateArray(image);
            //var filteredArray = ArrayOperations.ApplyGaussianFilter(resultArray, filterWindowSize);
            return resultArray;
        }

        public static void AdaptiveColumnThresholdFlexible(
    Image<Gray, byte> sourceImage,
    Image<Gray, byte> resultImage,
    bool useSlopeFactors = false,
    double[]? slopeFactors = null,
    double minThreshold = 128,
    double maxThreshold = 255)
        {
            int width = sourceImage.Width;
            int height = sourceImage.Height;

            double[] columnWhiteDensity = new double[width];

            // Beyaz yoğunluk hesaplama
            Parallel.For(0, width, col =>
            {
                int whitePixelCount = 0;
                for (int row = 0; row < height; row++)
                {
                    if (sourceImage.Data[row, col, 0] > minThreshold)
                        whitePixelCount++;
                }
                columnWhiteDensity[col] = (double)whitePixelCount / height;
            });

            byte[] adaptiveThresholds = new byte[width];
            double thresholdRange = maxThreshold - minThreshold;

            for (int col = 0; col < width; col++)
            {
                double baseThreshold = minThreshold + (columnWhiteDensity[col] * thresholdRange);

                if (useSlopeFactors && slopeFactors != null && slopeFactors.Length == width)
                {
                    adaptiveThresholds[col] = (byte)(baseThreshold * slopeFactors[col]);
                }
                else
                {
                    adaptiveThresholds[col] = (byte)baseThreshold;
                }
            }

            // Piksel eşikleme
            Parallel.For(0, height, row =>
            {
                for (int col = 0; col < width; col++)
                {
                    resultImage.Data[row, col, 0] = (byte)(sourceImage.Data[row, col, 0] > adaptiveThresholds[col] ? 255 : 0);
                }
            });
        }
    }
}