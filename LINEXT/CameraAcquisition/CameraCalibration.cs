using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;
using LINEXT.Conclusion;

namespace LINEXT.CameraAcquisition
{
    public class HomographyData
    {
        public double[] Matrix { get; set; }  // ✅ Store as a 1D array (9 values)
    }

    public class CameraCalibration
    {
        private string _calibrationFile;

        public CameraCalibration()
        {
        }

        public CameraCalibration(string calibrationFile)
        {
            _calibrationFile = calibrationFile;
        }

        public bool HasCalibrationFile => !string.IsNullOrEmpty(_calibrationFile) && File.Exists(_calibrationFile);

        public void SetCalibrationFile(string calibrationFile)
        {
            _calibrationFile = calibrationFile;
        }

        public void ProcessImage(string inputImagePath, string outputImagePath, string calibrationFile = null)
        {
            if (calibrationFile != null)
            {
                _calibrationFile = calibrationFile;
            }

            if (HasCalibrationFile)
            {
                ApplyWarp(inputImagePath, outputImagePath);
            }
            else if (!string.IsNullOrEmpty(_calibrationFile))
            {
                ComputeAndSaveWarp(inputImagePath, outputImagePath);
            }
            else
            {
                throw new ArgumentException("Calibration file not specified");
            }
        }

        public bool ComputeAndSaveWarp(string inputImagePath, string outputImagePath,
            int boardWidth = 14, int boardHeight = 9, double squareSize = 20.0)
        {
            if (string.IsNullOrEmpty(_calibrationFile))
            {
                throw new ArgumentException("Calibration file path not set");
            }

            Size patternSize = new Size(boardWidth, boardHeight);

            Image<Gray, byte> grayImage = new Image<Gray, byte>(inputImagePath);
            VectorOfPointF imagePoints = new VectorOfPointF();

            bool found = CvInvoke.FindChessboardCorners(grayImage, patternSize, imagePoints,
                                                        CalibCbType.AdaptiveThresh | CalibCbType.FastCheck);

            if (found)
            {
                Logging.LogWithTimestamp("✅ Chessboard corners found!");

                CvInvoke.CornerSubPix(grayImage, imagePoints, new Size(5, 5), new Size(-1, -1),
                                      new MCvTermCriteria(30, 0.01));

                float sumX = 0, sumY = 0;
                foreach (var point in imagePoints.ToArray())
                {
                    sumX += point.X;
                    sumY += point.Y;
                }
                PointF chessboardCenter = new PointF(sumX / imagePoints.Size, sumY / imagePoints.Size);
                PointF imageCenter = new PointF(grayImage.Width / 2f, grayImage.Height / 2f);
                float offsetX = imageCenter.X - chessboardCenter.X;
                float offsetY = imageCenter.Y - chessboardCenter.Y;

                List<PointF> dstPoints = new List<PointF>();
                for (int y = 0; y < boardHeight; y++)
                {
                    for (int x = 0; x < boardWidth; x++)
                    {
                        dstPoints.Add(new PointF(x * (float)squareSize + offsetX, y * (float)squareSize + offsetY));
                    }
                }

                Mat homography = CvInvoke.FindHomography(imagePoints, new VectorOfPointF(dstPoints.ToArray()), RobustEstimationAlgorithm.Ransac);

                SaveHomographyMatrix(_calibrationFile, homography);

                ApplyWarp(inputImagePath, outputImagePath);

                return true;
            }
            else
            {
                Logging.LogWithTimestamp("❌ Chessboard corners not found!");
                return false;
            }
        }

        public void ApplyWarp(string inputImagePath, string outputImagePath)
        {
            if (string.IsNullOrEmpty(_calibrationFile) || !File.Exists(_calibrationFile))
            {
                throw new ArgumentException("Calibration file not found or not set");
            }

            HomographyData homographyData = LoadHomographyMatrix(_calibrationFile);
            Mat homography = ConvertArrayToMat(homographyData);

            if (homography.Rows != 3 || homography.Cols != 3)
            {
                throw new Exception("❌ Loaded homography matrix is not 3x3!");
            }

            Image<Gray, byte> grayImage = new Image<Gray, byte>(inputImagePath);

            // Compute the bounding box after transformation
            PointF[] corners = new PointF[]
            {
                new PointF(0, 0),
                new PointF(grayImage.Width, 0),
                new PointF(grayImage.Width, grayImage.Height),
                new PointF(0, grayImage.Height)
            };

            PointF[] transformedCorners = new PointF[4];
            using (VectorOfPointF src = new VectorOfPointF(corners))
            using (VectorOfPointF dst = new VectorOfPointF(transformedCorners))
            {
                CvInvoke.PerspectiveTransform(src, dst, homography);
                transformedCorners = dst.ToArray();
            }

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var p in transformedCorners)
            {
                minX = Math.Min(minX, p.X);
                minY = Math.Min(minY, p.Y);
                maxX = Math.Max(maxX, p.X);
                maxY = Math.Max(maxY, p.Y);
            }

            int newWidth = (int)(maxX - minX);
            int newHeight = (int)(maxY - minY);

            // Adjust homography to center the image
            Mat translation = new Mat(3, 3, DepthType.Cv64F, 1);
            translation.SetTo(new double[]
            {
                1, 0, -minX,
                0, 1, -minY,
                0, 0, 1
            });

            Mat adjustedHomography = new Mat();
            CvInvoke.Gemm(translation, homography, 1.0, null, 0.0, adjustedHomography, GemmType.Default);

            // Warp the image
            Mat warpedImage = new Mat();
            CvInvoke.WarpPerspective(grayImage, warpedImage, adjustedHomography, new Size(newWidth, newHeight));

            Image<Gray, byte> warpedGrayImage = warpedImage.ToImage<Gray, byte>();
            warpedGrayImage.Save(outputImagePath);

            Logging.LogWithTimestamp($"✅ Warped image saved and centered: {outputImagePath}");
        }

        private void SaveHomographyMatrix(string filePath, Mat homography)
        {
            HomographyData data = ConvertMatToArray(homography);

            XmlSerializer serializer = new XmlSerializer(typeof(HomographyData));
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, data);
            }
        }

        private HomographyData LoadHomographyMatrix(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(HomographyData));
            using (StreamReader reader = new StreamReader(filePath))
            {
                return (HomographyData)serializer.Deserialize(reader);
            }
        }

        private HomographyData ConvertMatToArray(Mat mat)
        {
            HomographyData data = new HomographyData { Matrix = new double[9] };
            Marshal.Copy(mat.DataPointer, data.Matrix, 0, 9);
            return data;
        }

        private Mat ConvertArrayToMat(HomographyData data)
        {
            if (data.Matrix.Length != 9)
            {
                throw new Exception("❌ Homography matrix data is not valid!");
            }

            Mat mat = new Mat(3, 3, DepthType.Cv64F, 1);
            Marshal.Copy(data.Matrix, 0, mat.DataPointer, 9);
            return mat;
        }
    }
}