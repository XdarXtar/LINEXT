using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using System;
using System.Drawing;

namespace LINEXT.Operations
{
    public static class ImageTransformation
    {
        public static void WarpImage(Image<Gray, byte> inputImage, Image<Gray, byte> outputImage, double angleX, double angleY, double angleZ)
        {
            // Image dimensions
            int width = inputImage.Width;
            int height = inputImage.Height;

            // Convert angles to radians and compute trigonometric values once
            double cosX = Math.Cos(angleX * Math.PI / 180.0);
            double sinX = Math.Sin(angleX * Math.PI / 180.0);
            double cosY = Math.Cos(angleY * Math.PI / 180.0);
            double sinY = Math.Sin(angleY * Math.PI / 180.0);
            double cosZ = Math.Cos(angleZ * Math.PI / 180.0);
            double sinZ = Math.Sin(angleZ * Math.PI / 180.0);

            // Pre-compute combined rotation matrix directly without creating intermediate matrices
            double[,] rotMatrix = new double[3, 3];

            // Combined rotation matrix calculation (Rz * Ry * Rx)
            rotMatrix[0, 0] = cosZ * cosY;
            rotMatrix[0, 1] = cosZ * sinY * sinX - sinZ * cosX;
            rotMatrix[0, 2] = cosZ * sinY * cosX + sinZ * sinX;

            rotMatrix[1, 0] = sinZ * cosY;
            rotMatrix[1, 1] = sinZ * sinY * sinX + cosZ * cosX;
            rotMatrix[1, 2] = sinZ * sinY * cosX - cosZ * sinX;

            rotMatrix[2, 0] = -sinY;
            rotMatrix[2, 1] = cosY * sinX;
            rotMatrix[2, 2] = cosY * cosX;

            // Define the corners of the image (reuse the array)
            double halfWidth = width / 2.0;
            PointF[] corners = new PointF[4];
            PointF[] projectedCorners = new PointF[4];

            // Define corner points relative to center
            double[] xCoords = { -halfWidth, halfWidth, halfWidth, -halfWidth };
            double[] yCoords = { -height, -height, 0, 0 };

            // Apply rotation and projection in a single loop
            for (int i = 0; i < 4; i++)
            {
                // Apply rotation matrix
                double x = xCoords[i] * rotMatrix[0, 0] + yCoords[i] * rotMatrix[0, 1];
                double y = xCoords[i] * rotMatrix[1, 0] + yCoords[i] * rotMatrix[1, 1];
                double z = xCoords[i] * rotMatrix[2, 0] + yCoords[i] * rotMatrix[2, 1];

                // Project to 2D with perspective division
                double zFactor = 1 + z / 500.0;
                projectedCorners[i] = new PointF(
                    (float)(x / zFactor + halfWidth),
                    (float)(y / zFactor + height)
                );
            }

            // Define destination points (directly in array initialization)
            PointF[] destinationCorners = {
        new PointF(0, 0),
        new PointF(width - 1, 0),
        new PointF(width - 1, height - 1),
        new PointF(0, height - 1)
    };

            // Calculate the perspective transformation and apply warp in one step
            using (Mat perspectiveTransform = CvInvoke.GetPerspectiveTransform(projectedCorners, destinationCorners))
            {
                CvInvoke.WarpPerspective(
                    inputImage,
                    outputImage,
                    perspectiveTransform,
                    new Size(width, height),
                    Inter.Linear,
                    Warp.Default,
                    BorderType.Constant,
                    new MCvScalar(0)
                );
            }
        }

        private static double[,] MatrixMultiply(double[,] a, double[,] b)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int colsB = b.GetLength(1);

            double[,] result = new double[rowsA, colsB];

            // Matrix multiplication algorithm with loop optimization
            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < colsA; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            return result;
        }

        public struct Point3D
        {
            public double X;
            public double Y;
            public double Z;

            public Point3D(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }
        }

        public static Image<Gray, byte> CropImage(Image<Gray, byte> image)
        {
            if (image == null || image.Width == 0 || image.Height == 0)
                throw new ArgumentException("Input image is invalid or empty.");

            int top = 0, bottom = image.Height - 1, left = 0, right = image.Width - 1;
            byte[,,] data = image.Data;

            // Parallel processing for top and bottom boundaries
            Parallel.Invoke(
                () =>
                {
                    for (int row = 0; row < image.Height; row++)
                    {
                        if (!IsRowBlackFast(data, row, image.Width))
                        {
                            top = row;
                            break;
                        }
                    }
                },
                () =>
                {
                    for (int row = image.Height - 1; row >= 0; row--)
                    {
                        if (!IsRowBlackFast(data, row, image.Width))
                        {
                            bottom = row;
                            break;
                        }
                    }
                }
            );

            // Parallel processing for left and right boundaries
            Parallel.Invoke(
                () =>
                {
                    for (int col = 0; col < image.Width; col++)
                    {
                        if (!IsColumnBlackFast(data, col, image.Height))
                        {
                            left = col;
                            break;
                        }
                    }
                },
                () =>
                {
                    for (int col = image.Width - 1; col >= 0; col--)
                    {
                        if (!IsColumnBlackFast(data, col, image.Height))
                        {
                            right = col;
                            break;
                        }
                    }
                }
            );

            // Define the cropping rectangle
            Rectangle cropArea = new Rectangle(left, top, right - left + 1, bottom - top + 1);

            // Crop the image
            Image<Gray, byte> croppedImage = image.GetSubRect(cropArea).Clone();
            return croppedImage;
        }

        // Optimized row check
        private static bool IsRowBlackFast(byte[,,] data, int row, int width)
        {
            for (int col = 0; col < width; col++)
            {
                if (data[row, col, 0] > 0) // Assuming black is 0
                    return false;
            }
            return true;
        }

        // Optimized column check
        private static bool IsColumnBlackFast(byte[,,] data, int col, int height)
        {
            for (int row = 0; row < height; row++)
            {
                if (data[row, col, 0] > 0) // Assuming black is 0
                    return false;
            }
            return true;
        }
    }
}
