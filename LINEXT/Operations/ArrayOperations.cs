using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Numerics;

namespace LINEXT.Operations
{
    public static class ArrayOperations
    {
        // Helper method for linear interpolation
        private static double Interpolate(double y1, double y2, double fraction)
        {
            return y1 + fraction * (y2 - y1);
        }

        // Modified to not use ref parameter inside lambdas
        public static void ScaleArray(ref double[] inputArray, int targetLength)
        {
            // Create a new array for scaled values
            double[] scaledArray = new double[targetLength];

            // Calculate scaling factor
            double scaleFactor = (double)(inputArray.Length - 1) / (targetLength - 1);

            // Copy first and last elements
            scaledArray[0] = inputArray[0];
            scaledArray[targetLength - 1] = inputArray[inputArray.Length - 1];

            // Use standard for loop to avoid ref parameter issues
            for (int i = 1; i < targetLength - 1; i++)
            {
                // Find appropriate indices for interpolation
                double x = i * scaleFactor;
                int indexBefore = (int)Math.Floor(x);
                int indexAfter = (int)Math.Ceiling(x);

                if (indexBefore != indexAfter)
                {
                    // Calculate value using linear interpolation
                    double fraction = x - indexBefore;
                    scaledArray[i] = Interpolate(inputArray[indexBefore], inputArray[indexAfter], fraction);
                }
                else
                {
                    // Use original value if indices are the same
                    scaledArray[i] = inputArray[indexBefore];
                }
            }

            // Update the input array
            inputArray = scaledArray;
        }

        public static int[] ScaleResultArray(double[] resultArray, double scale)
        {
            // Calculate the scaled array length
            int scaledLength = (int)(resultArray.Length * scale);

            // Create the scaled array
            int[] scaledResultArray = new int[scaledLength];

            // Calculate inverse scale for performance
            double inverseScale = 1.0 / scale;

            // Use standard for loop instead of Parallel.For
            for (int i = 0; i < scaledLength; i++)
            {
                // Calculate the corresponding index in the original array
                int originalIndex = (int)(i * inverseScale);

                // Scale the Y value and convert to integer
                scaledResultArray[i] = (int)Math.Round(resultArray[originalIndex] * scale);
            }

            return scaledResultArray;
        }

        public static double CalculateArrayDifference(double[] array1, double[] array2)
        {
            // Check if arrays have the same size
            if (array1.Length != array2.Length)
            {
                throw new ArgumentException("Arrays must have the same length.");
            }

            // Use sequential approach to avoid thread issues
            double totalDifference = 0;
            int length = array1.Length;

            for (int i = 0; i < length; i++)
            {
                totalDifference += Math.Abs(array1[i] - array2[i]);
            }

            // Calculate average difference
            return totalDifference / length;
        }

        public static int[] ApplyMedianFilter(int[] array, int windowSize)
        {
            // Create new filtered array
            int[] filteredArray = new int[array.Length];

            // Half of the window size
            int halfWindowSize = windowSize / 2;

            for (int i = 0; i < array.Length; i++)
            {
                // Collect valid values within window
                List<int> window = new List<int>();

                for (int j = -halfWindowSize; j <= halfWindowSize; j++)
                {
                    int index = i + j;

                    // Skip values outside array bounds
                    if (index >= 0 && index < array.Length)
                    {
                        window.Add(array[index]);
                    }
                }

                // Sort and find median
                window.Sort();
                filteredArray[i] = window[window.Count / 2];
            }

            return filteredArray;
        }

        public static int[] ApplyMeanFilter(int[] array, int windowSize)
        {
            // Create new filtered array
            int[] filteredArray = new int[array.Length];

            // Half of the window size
            int halfWindowSize = windowSize / 2;

            for (int i = 0; i < array.Length; i++)
            {
                // Sum elements within window
                int sum = 0;
                int count = 0;

                for (int j = -halfWindowSize; j <= halfWindowSize; j++)
                {
                    int index = i + j;

                    // Skip elements outside array bounds
                    if (index >= 0 && index < array.Length)
                    {
                        sum += array[index];
                        count++;
                    }
                }

                // Calculate average
                filteredArray[i] = sum / count;
            }

            return filteredArray;
        }

        public static double[] ApplyGaussianFilter(double[] array, int windowSize)
        {
            if (array == null || array.Length == 0)
            {
                throw new ArgumentException("Input array cannot be null or empty.");
            }

            if (windowSize <= 0 || windowSize % 2 == 0)
            {
                throw new ArgumentException("Window size must be a positive odd number.");
            }

            // Create new filtered array
            double[] filteredArray = new double[array.Length];

            // Half of the window size
            int halfWindowSize = windowSize / 2;

            // Calculate Gaussian kernel once
            double[] kernel = CalculateGaussianKernel(windowSize);

            // Apply Gaussian filter
            for (int i = 0; i < array.Length; i++)
            {
                double weightedSum = 0;
                double weightSum = 0;

                for (int j = -halfWindowSize; j <= halfWindowSize; j++)
                {
                    int index = i + j;

                    // Check for out-of-bounds indices
                    if (index >= 0 && index < array.Length)
                    {
                        double weight = kernel[j + halfWindowSize];
                        weightedSum += array[index] * weight;
                        weightSum += weight;
                    }
                }

                // Assign filtered value
                filteredArray[i] = weightedSum / weightSum;
            }

            return filteredArray;
        }

        // Separate method to calculate Gaussian kernel for reusability
        private static double[] CalculateGaussianKernel(int size)
        {
            double[] kernel = new double[size];
            int halfSize = size / 2;
            double sigma = size / 6.0; // Adjusted for better distribution
            double sum = 0;

            for (int i = 0; i < size; i++)
            {
                int x = i - halfSize;
                kernel[i] = Math.Exp(-(x * x) / (2 * sigma * sigma));
                sum += kernel[i];
            }

            // Normalize kernel
            for (int i = 0; i < size; i++)
            {
                kernel[i] /= sum;
            }

            return kernel;
        }

        public static double[] RotateArrayToAlignEndpoints(double[] columnAverages)
        {
            int length = columnAverages.Length;
            if (length < 2)
            {
                throw new ArgumentException("Array must have at least two points to align endpoints.");
            }

            // Define start and end points
            double startY = columnAverages[0];
            double endY = columnAverages[length - 1];

            // Calculate angle
            double deltaX = length - 1;
            double deltaY = endY - startY;
            double angleInRadians = Math.Atan2(deltaY, deltaX);

            // Precalculate sin and cos for performance
            double sinAngle = Math.Sin(-angleInRadians);
            double cosAngle = Math.Cos(-angleInRadians);

            // Store rotated Y values
            double[] rotatedArray = new double[length];

            // Perform rotation transformation
            for (int i = 0; i < length; i++)
            {
                double originalX = i;
                double originalY = columnAverages[i];

                // Rotation matrix (only rotating Y value)
                rotatedArray[i] = originalX * sinAngle + originalY * cosAngle;
            }

            // Shift array to set starting point at zero
            double shiftValue = rotatedArray[0];

            for (int i = 0; i < length; i++)
            {
                rotatedArray[i] -= shiftValue;
            }

            return rotatedArray;
        }

        public static double[] WarpArrayLaser(double[] array, double pitchDegrees, double yawDegrees, double rollDegrees)
        {
            // Convert angles to radians
            double pitchRadians = pitchDegrees * Math.PI / 180.0;
            double yawRadians = yawDegrees * Math.PI / 180.0;
            double rollRadians = rollDegrees * Math.PI / 180.0;

            // Precompute trigonometric functions
            double sinPitch = Math.Sin(pitchRadians);
            double cosPitch = Math.Cos(pitchRadians);
            double sinYaw = Math.Sin(yawRadians);
            double cosYaw = Math.Cos(yawRadians);
            double sinRoll = Math.Sin(rollRadians);
            double cosRoll = Math.Cos(rollRadians);

            // Create a new array for results
            double[] newArray = new double[array.Length];

            // Scale factor based on array length for x-coordinate calculation
            double xScale = 2.0 / array.Length;

            // Apply rotation transformations for each point
            for (int i = 0; i < array.Length; i++)
            {
                // Get z value from input array
                double z = array[i];

                // Apply original pitch calculation first (preserving the original algorithm)
                double pitchTerm = sinPitch * z / cosPitch;
                double pitchResult = Math.Sqrt(z * z + pitchTerm * pitchTerm);

                // If we only have pitch, return the original calculation's result
                if (Math.Abs(yawDegrees) < 0.001 && Math.Abs(rollDegrees) < 0.001)
                {
                    newArray[i] = pitchResult;
                    continue;
                }

                // Calculate normalized x coordinate (from -1 to 1)
                double x = i * xScale - 1.0;

                // Apply yaw rotation (around y-axis)
                double xYaw = x * cosYaw + pitchResult * sinYaw;
                double zYaw = -x * sinYaw + pitchResult * cosYaw;

                // Apply roll rotation (around z-axis)
                // Assuming y = 0 before roll
                double xRoll = xYaw * cosRoll;
                double yRoll = xYaw * sinRoll;

                // Calculate the final value after all rotations
                newArray[i] = Math.Sqrt(xRoll * xRoll + yRoll * yRoll + zYaw * zYaw);
            }

            return newArray;
        }

        public static double[] ScaleInterpolateAndAdd(double[] array1, double[] array2)
        {
            int length1 = array1.Length;
            int length2 = array2.Length;

            // Calculate scaling ratio (for X-axis)
            double scaleRatio = (double)length1 / length2;

            // Create results array
            double[] resultArray = new double[length1];

            // Process each element sequentially
            for (int i = 0; i < length1; i++)
            {
                // Calculate interpolation position on second array
                double position = i / scaleRatio;
                int leftIndex = (int)Math.Floor(position);
                int rightIndex = Math.Min(leftIndex + 1, length2 - 1);
                double weight = position - leftIndex;

                // Interpolate Y values
                double interpolatedValue = (1 - weight) * array2[leftIndex] + weight * array2[rightIndex];

                // Add the values
                resultArray[i] = array1[i] + interpolatedValue;
            }

            return resultArray;
        }

        // Note: Kept original spelling to match existing code
        public static double[] ScaleInterpolateAndSubstract(double[] array1, double[] array2)
        {
            int length1 = array1.Length;
            int length2 = array2.Length;

            // Calculate scaling ratio (for X-axis)
            double scaleRatio = (double)length1 / length2;

            // Find min value for mirroring
            double minValue = array2.Min();

            // Create results array
            double[] resultArray = new double[length1];

            // Process each element sequentially
            for (int i = 0; i < length1; i++)
            {
                // Calculate interpolation position on second array
                double position = i / scaleRatio;
                int leftIndex = (int)Math.Floor(position);
                int rightIndex = Math.Min(leftIndex + 1, length2 - 1);
                double weight = position - leftIndex;

                // Get values from array2 and mirror them
                double leftValue = 2 * minValue - array2[leftIndex];
                double rightValue = 2 * minValue - array2[rightIndex];

                // Interpolate mirrored values
                double interpolatedValue = (1 - weight) * leftValue + weight * rightValue;

                // Subtract the values
                resultArray[i] = interpolatedValue - array1[i];
            }

            return resultArray;
        }

        public static double[] SubtractArrays(double[] array1, double[] array2)
        {
            // Dizilerin uzunluklarını al
            int length1 = array1.Length;
            int length2 = array2.Length;

            // Kısa dizinin uzunluğu kadar sonuç dizisi oluştur
            int resultLength = Math.Min(length1, length2);
            double[] result = new double[resultLength];

            // Uzun olan diziyi belirle ve kısa olana göre ortala
            if (length1 <= length2)
            {
                // array1 kısa veya eşit uzunlukta - array2'den array1 çıkarılacak
                int startIndex = (length2 - length1) / 2;
                for (int i = 0; i < length1; i++)
                {
                    result[i] = array2[i + startIndex] - array1[i];
                }
            }
            else
            {
                // array2 kısa - array2'den array1'in ortalanmış kısmı çıkarılacak
                int startIndex = (length1 - length2) / 2;
                for (int i = 0; i < length2; i++)
                {
                    result[i] = array2[i] - array1[i + startIndex];
                }
            }

            return result;
        }

        // Fixed to avoid using ref inside lambda
        public static void MirrorArray(ref double[] array)
        {
            // Find maximum value for mirroring
            double maxValue = array.Max();

            // Create temporary array for mirrored values
            double[] tempArray = new double[array.Length];

            // Mirror values (subtract from max)
            for (int i = 0; i < array.Length; i++)
            {
                tempArray[i] = maxValue - array[i];
            }

            // Replace original array with mirrored values
            array = tempArray;
        }

        // Fixed to avoid using ref inside lambda
        public static void AddBaseHeight(ref double[] array, double treadBaseHeight)
        {
            // Calculate conversion factor once
            double heightFactor = treadBaseHeight / Constants.verticalMmToPx;

            // Create new array for results
            double[] tempArray = new double[array.Length];

            // Add base height to all elements
            for (int i = 0; i < array.Length; i++)
            {
                tempArray[i] = array[i] + heightFactor;
            }

            // Update original array
            array = tempArray;
        }

        public static Image<Gray, byte> ConvertArrayToGrayImage(int[] resultArray)
        {
            // Calculate dimensions
            int width = resultArray.Length;
            int maxHeight = 0;

            // Find max height in a single pass
            for (int i = 0; i < width; i++)
            {
                if (resultArray[i] > maxHeight)
                    maxHeight = resultArray[i];
            }

            int height = maxHeight + 1;

            // Add padding to dimensions
            int newWidth = width + 2 * VisualParameters.imagePaddingPx;
            int newHeight = height + 2 * VisualParameters.imagePaddingPx;

            // Create black background grayscale image
            Image<Gray, byte> grayImage = new Image<Gray, byte>(newWidth, newHeight, new Gray(0));

            // Get direct access to image data for better performance
            var imageData = grayImage.Data;

            // Fill pixels
            for (int x = 0; x < width; x++)
            {
                int originalY = resultArray[x];
                int y = height - 1 - originalY; // Invert Y

                int paddedX = x + VisualParameters.imagePaddingPx;
                int paddedY = y + VisualParameters.imagePaddingPx;

                // Check if within valid range
                if (paddedY >= 0 && paddedY < newHeight && paddedX >= 0 && paddedX < newWidth)
                {
                    imageData[paddedY, paddedX, 0] = 255; // White pixel
                }
            }

            return grayImage;
        }

        public static double[] RotateArrayLaser(double[] array, double angleDegrees)
        {
            // Convert angle to radians
            double angleRadians = angleDegrees * Math.PI / 180.0;

            // Precompute trigonometric functions
            double sinAngle = Math.Sin(angleRadians);
            double cosAngle = Math.Cos(angleRadians);

            // Create a new array to store the results
            double[] newArray = new double[array.Length];

            // Calculate the new values
            for (int i = 0; i < array.Length; i++)
            {
                double z = array[i];
                double term = sinAngle * z / cosAngle; // (sin(angle) * z) / cos(angle)
                newArray[i] = Math.Sqrt(z * z + term * term);
            }

            return newArray;
        }

        public static double GetArea(double[] array)
        {
            if (array == null)
                return 0;  

            double sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i] * Constants.verticalPxToMm * Constants.verticalPxToMm / 2;
            }
            return sum;
        }
    }
}