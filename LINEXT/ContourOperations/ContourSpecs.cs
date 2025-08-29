using LINEXT.Conclusion;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace LINEXT.ContourOperations
{
    public class Segment
    {
        public int segmentNo { get; set; }
        public double specPointXmm { get; set; }
        public double specPointYmm { get; set; }
    }

    public class ContourSpecs
    {
        private const string ConnectionString = "DB";

        // Cache frequently used queries
        private static readonly string ActiveProductQuery = @"SELECT WORKORDERID, PRODUCTCODE FROM WORKORDER WHERE MACHINE LIKE :machine AND STATUS IN ('3','4') AND ROWNUM < 2 ORDER BY STATUS";
        private static readonly string ProfileCodeQuery = @"SELECT PROFIL_KOD_1, GENISLIK_1, UZUNLUK, TOPLAM_AGIRLIK, KESIT_ALAN_1, KESIT_AGIRLIK_1 FROM SPEC.BIL_PROFIL_ETIKET WHERE MALZ_KOD = :productCode";
        private static readonly string SpecTypeQuery = @"SELECT KESIT_TUR FROM SPEC.BIL_PROFIL_BASLIK WHERE PROFIL_KOD = :profileCode";
        private static readonly string WidthQuery = @"SELECT GENISLIK_SIRA_NO, KESIT_GENISLIK 
                     FROM SPEC.BIL_PROFIL_GENISLIK 
                     WHERE PROFIL_KOD = :profileCode AND KESIT_GENISLIK > 0 
                     ORDER BY GENISLIK_SIRA_NO";
        private static readonly string ThicknessQuery = @"SELECT KALINLIK_SIRA_NO, SUM(KALINLIK) AS TOTAL_KALINLIK 
                     FROM (
                          SELECT K.KALINLIK_SIRA_NO, K.KALINLIK 
                          FROM SPEC.BIL_PROFIL_KARISIM_KALINLIK K, SPEC.BIL_EXTRUDER_PROFIL_KESIT_AD_2 A
                          WHERE K.PROFIL_KOD = :profileCode
                          AND K.KARISIM_SIRA_NO = A.SIRA_NO
                          AND K.GRUP_KOD = A.GRUP_KOD
                          AND K.LASTIK_GRUP_KOD = A.LASTIK_GRUP_KOD
                     )
                     GROUP BY KALINLIK_SIRA_NO 
                     ORDER BY KALINLIK_SIRA_NO";
        private static readonly string LastSampleQuery = "SELECT NVL(MAX(SAMPLENO), 0) FROM AO.LINEXT_CONTOUR_RESULTS WHERE WORKORDER = :WORKORDER";
        private static readonly string InsertResultQuery = "INSERT INTO AO.LINEXT_CONTOUR_RESULTS (COLLECTTIME, MACHINE, WORKORDER, PRODUCTCODE, PROFILECODE, TREADNO, LENGTH, WIDTH, TREADSTATUS, POROSITY, SAMPLENO, SEGMENTNO, SPECVALUE, VALUE, DIFFERENCEVALUE, TOLERANCE, STATUS) VALUES (:COLLECTTIME, :MACHINE, :WORKORDER, :PRODUCTCODE, :PROFILECODE, :TREADNO, :LENGTH, :WIDTH, :TREADSTATUS, :POROSITY, :SAMPLENO, :SEGMENTNO, :SPECVALUE, :VALUE, :DIFFERENCEVALUE, :TOLERANCE, :STATUS)";

        public static (string, string) ActiveProductCode(string machine)
        {
            string workorderId = string.Empty;
            string productCode = string.Empty;

            // Using pattern for proper resource disposal
            using var connection = new OracleConnection(ConnectionString);
            connection.Open();

            using var command = new OracleCommand(ActiveProductQuery, connection);
            command.Parameters.Add(new OracleParameter("machine", machine));

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                // Using null-conditional operator for safer access
                workorderId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                productCode = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
            }

            // No need for explicit Close() and Dispose() with using statement

            return (workorderId, productCode);
        }

        public static (string, int, double, double) GetProfileCode(string productCode)
        {
            string profileCode = string.Empty;
            int specType = 0;
            double treadWidth = 0;
            double treadArea = 0;

            using var connection = new OracleConnection(ConnectionString);
            connection.Open();

            // First query to get profile code and tread width
            using (var command = new OracleCommand(ProfileCodeQuery, connection))
            {
                command.Parameters.Add(new OracleParameter("productCode", productCode));

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    profileCode = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);

                    if (!reader.IsDBNull(1))
                    {
                        // Safe conversion using nullable types
                        var width = reader.GetValue(1);
                        treadWidth = Convert.ToDouble(width);
                    }

                    if (!reader.IsDBNull(4))
                    {
                        // Safe conversion using nullable types
                        var area = reader.GetValue(4);
                        treadArea = Convert.ToDouble(area);
                    }
                }
            }

            // Second query to get spec type
            // Fix: using correct query (SpecTypeQuery instead of queryT)
            using (var command = new OracleCommand(SpecTypeQuery, connection))
            {
                command.Parameters.Add(new OracleParameter("profileCode", profileCode));

                using var reader = command.ExecuteReader();
                if (reader.Read() && !reader.IsDBNull(0))
                {
                    var specTypeVar = reader.GetValue(0);
                    specType = Convert.ToInt32(specTypeVar);
                }
            }

            return (profileCode, specType, treadWidth, treadArea);
        }

        public static (List<Segment>, double baseHeight) LoadSegments(string profileCode, int specType, double porosity)
        {
            var segments = new List<Segment>();
            double baseHeight = 0;

            using var connection = new OracleConnection(ConnectionString);
            connection.Open();

            // Load X and Y values in parallel
            var xValues = new List<double> { 0.0 }; // Start with origin value
            var yValues = new List<double>();

            // Using Task to parallelize database operations
            Task xValueTask = Task.Run(() =>
            {
                double cumulativeXValue = 0.0;

                using var command = new OracleCommand(WidthQuery, connection);
                command.Parameters.Add(new OracleParameter("profileCode", profileCode));

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    double kesitGenislik = reader.GetDouble(1);
                    cumulativeXValue += kesitGenislik;

                    lock (xValues) // Thread safety for list operations
                    {
                        xValues.Add(cumulativeXValue); // Positive value
                        if (specType == 2)
                        {
                            xValues.Insert(0, -cumulativeXValue); // Negative (left) value only if mirroring
                        }
                    }
                }
            });

            Task yValueTask = Task.Run(() =>
            {
                using var command = new OracleCommand(ThicknessQuery, connection);
                command.Parameters.Add(new OracleParameter("profileCode", profileCode));

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    double totalKalinlik = reader.GetDouble(1);

                    lock (yValues) // Thread safety for list operations
                    {
                        yValues.Add(totalKalinlik);
                    }
                }
            });

            // Wait for both tasks to complete
            Task.WaitAll(xValueTask, yValueTask);

            // Origin and Mirroring
            var mirroredYValues = new List<double>();

            if (yValues.Count > 0)
            {
                mirroredYValues.Add(yValues[0]); // Origin thickness

                for (int i = 1; i < yValues.Count; i++)
                {
                    if (specType == 2)
                    {
                        mirroredYValues.Insert(0, yValues[i]); // Left side thickness only if mirroring
                    }
                    mirroredYValues.Add(yValues[i]); // Right side thickness
                }

                // Pre-allocate segments list to avoid resizing
                segments = new List<Segment>(xValues.Count);

                // Combine X and Y values into segments
                for (int i = 0; i < xValues.Count; i++)
                {
                    var segment = new Segment
                    {
                        segmentNo = i + 1, // Numbering starting from leftmost
                        specPointXmm = xValues[i],
                        specPointYmm = i < mirroredYValues.Count ? mirroredYValues[i] * (1 + porosity / 100) : 0.0,
                        //specPoints = PixelConversion.CalcPoint(xValues[i], i < mirroredYValues.Count ? mirroredYValues[i] : 0.0)
                    };
                    segments.Add(segment);
                }

                baseHeight = mirroredYValues[0];
            }

            return (segments, baseHeight);
        }

        public static double[] ApplySpecPointsOnArray(double[] inputArray, Point[] specPoints)
        {
            if (inputArray == null || specPoints == null || specPoints.Length == 0)
                return inputArray; // Return original array if inputs are invalid

            // Find the range of spec points (X) efficiently
            int minX = int.MaxValue;
            int maxX = int.MinValue;

            foreach (var p in specPoints)
            {
                if (p.X < minX) minX = p.X;
                if (p.X > maxX) maxX = p.X;
            }

            int range = maxX - minX;
            if (range <= 0) return inputArray; // Avoid division by zero

            // Calculate the scaling factor for X based on the input array length
            double scaleX = (double)inputArray.Length / range;

            // Scale the X values of spec points to match inputArray indices
            // Create a scaled array directly instead of using LINQ
            Point[] scaledSpecPoints = new Point[specPoints.Length];
            for (int i = 0; i < specPoints.Length; i++)
            {
                scaledSpecPoints[i] = new Point(
                    (int)((specPoints[i].X - minX) * scaleX), // Scale X
                    specPoints[i].Y                           // Keep Y as is
                );
            }

            // Clone the input array to apply modifications
            double[] resultArray = new double[inputArray.Length];
            Array.Copy(inputArray, resultArray, inputArray.Length);

            // Subtract spec point Y-values at the corresponding indices in the input array
            foreach (var point in scaledSpecPoints)
            {
                if (point.X >= 0 && point.X < resultArray.Length) // Ensure X is within bounds
                {
                    resultArray[point.X] -= point.Y; // Subtract the Y value from the corresponding index
                }
            }

            return resultArray;
        }

        public static double[] CalculateSlopeFactors(List<Segment> segments, int imageWidth)
        {
            double[] slopeFactors = new double[imageWidth];

            for (int col = 0; col < imageWidth; col++)
            {
                Segment closestSegment = segments.OrderBy(s => Math.Abs(s.specPointXmm - col)).FirstOrDefault();
                if (closestSegment != null)
                {
                    int index = segments.IndexOf(closestSegment);
                    if (index < segments.Count - 1)
                    {
                        Segment nextSegment = segments[index + 1];
                        double dx = nextSegment.specPointXmm - closestSegment.specPointXmm;
                        double dy = nextSegment.specPointYmm - closestSegment.specPointYmm;
                        double slope = dx != 0 ? Math.Abs(dy / dx) : 0;

                        slopeFactors[col] = 1.0 - Math.Min(slope / 10.0, 0.5); // max %50 düşüş
                    }
                    else
                    {
                        slopeFactors[col] = 1.0;
                    }
                }
                else
                {
                    slopeFactors[col] = 1.0;
                }
            }

            return slopeFactors;
        }


        public static Point[] ScaleSpecPointsToArray(Point[] specPoints, double[] smoothedArray)
        {
            if (specPoints == null || smoothedArray == null || specPoints.Length == 0)
                return new Point[0]; // Return empty array if inputs are invalid

            int inputWidth = smoothedArray.Length; // Width of input array
            Point[] scaledSpecPoints = new Point[specPoints.Length];

            // Calculate factors once outside the loop
            double factor = (double)(inputWidth - 1) / (specPoints.Length - 1);

            // Proportional placement between first and last points
            for (int i = 0; i < specPoints.Length; i++)
            {
                int scaledX = (int)Math.Round(i * factor);
                scaledSpecPoints[i] = new Point(scaledX, specPoints[i].Y);
            }

            return scaledSpecPoints;
        }

        public static void InsertWorkOrderDetails(string machine, string workorderId, string productCode, string profileCode, double width, double porosity, double tolerance, int[] segmentNumbers, double[] specValues, double[] values, double[] differenceValues, int[] status)
        {
            // Validate array lengths
            if (segmentNumbers.Length != values.Length ||
                segmentNumbers.Length != specValues.Length ||
                segmentNumbers.Length != differenceValues.Length ||
                segmentNumbers.Length != status.Length)
            {
                Logging.LogWithTimestamp("All arrays must have the same length.");
                return;
            }

            using var conn = new OracleConnection(ConnectionString);
            conn.Open();

            // Get the latest SAMPLE_NO for the work order
            int sampleNo = GetLastSampleNoForWorkOrder(conn, workorderId);

            // Use a transaction for better performance and consistency
            using var transaction = conn.BeginTransaction();

            try
            {
                // Prepare once, execute multiple times
                using var cmd = new OracleCommand(InsertResultQuery, conn);

                // Add parameters that remain the same for all inserts
                var timeParam = cmd.Parameters.Add(":COLLECTTIME", OracleDbType.TimeStamp);
                var machineParam = cmd.Parameters.Add(":MACHINE", OracleDbType.NVarchar2);
                var workorderParam = cmd.Parameters.Add(":WORKORDER", OracleDbType.NVarchar2);
                var productCodeParam = cmd.Parameters.Add(":PRODUCTCODE", OracleDbType.NVarchar2);
                var profileCodeParam = cmd.Parameters.Add(":PROFILECODE", OracleDbType.NVarchar2);
                var treadNoParam = cmd.Parameters.Add(":TREADNO", OracleDbType.Int32);
                var lengthParam = cmd.Parameters.Add(":LENGTH", OracleDbType.Decimal);
                var widthParam = cmd.Parameters.Add(":WIDTH", OracleDbType.Decimal);
                var treadStatusParam = cmd.Parameters.Add(":TREADSTATUS", OracleDbType.Int32);
                var porosityParam = cmd.Parameters.Add(":POROSITY", OracleDbType.Decimal);
                var sampleNoParam = cmd.Parameters.Add(":SAMPLENO", OracleDbType.Int32);
                var segmentNoParam = cmd.Parameters.Add(":SEGMENTNO", OracleDbType.Int32);
                var specValueParam = cmd.Parameters.Add(":SPECVALUE", OracleDbType.Decimal);
                var valueParam = cmd.Parameters.Add(":VALUE", OracleDbType.Decimal);
                var diffValueParam = cmd.Parameters.Add(":DIFFERENCEVALUE", OracleDbType.Decimal);
                var toleranceParam = cmd.Parameters.Add(":TOLERANCE", OracleDbType.Decimal);
                var statusParam = cmd.Parameters.Add(":STATUS", OracleDbType.Int32);

                // Set fixed parameters
                DateTime now = DateTime.Now; // Use same timestamp for all records
                timeParam.Value = now;
                machineParam.Value = machine;
                workorderParam.Value = workorderId;
                productCodeParam.Value = productCode;
                profileCodeParam.Value = profileCode;
                toleranceParam.Value = tolerance;
                sampleNoParam.Value = sampleNo;
                treadNoParam.Value = 0;
                lengthParam.Value = 0;
                widthParam.Value = width;
                treadStatusParam.Value = 0;
                porosityParam.Value = porosity;

                // Loop through the segment data
                for (int i = 0; i < segmentNumbers.Length; i++)
                {
                    // Update variable parameters
                    segmentNoParam.Value = segmentNumbers[i];
                    specValueParam.Value = specValues[i];
                    valueParam.Value = values[i];
                    diffValueParam.Value = differenceValues[i];
                    statusParam.Value = status[i];

                    // Execute the command
                    cmd.ExecuteNonQuery();
                }

                // Commit the transaction
                transaction.Commit();
                //Logging.LogWithTimestamp("All segments successfully added.");
            }
            catch (Exception ex)
            {
                // Rollback in case of an error
                transaction.Rollback();
                Logging.LogWithTimestamp($"Error inserting segments: {ex.Message}");
            }
        }

        // Get the latest SAMPLE_NO from database
        static int GetLastSampleNoForWorkOrder(OracleConnection conn, string workorderId)
        {
            using var cmd = new OracleCommand(LastSampleQuery, conn);
            cmd.Parameters.Add(":WORKORDER", OracleDbType.NVarchar2).Value = workorderId;

            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result) + 1; // Increment by 1 for the new sample
        }

        public static double[] GetSegmentsValues(List<Segment> segments, double[] meanTreadArray)
        {
            // Early validation
            if (segments == null || segments.Count == 0 || meanTreadArray == null)
                return new double[0];

            const int paddingSize = 250;

            // Add padding to the beginning and end of meanTreadArray
            int paddedLength = meanTreadArray.Length + paddingSize * 2;
            double[] paddedArray = new double[paddedLength];
            Array.Copy(meanTreadArray, 0, paddedArray, paddingSize, meanTreadArray.Length);

            // **Baş ve son segmentlerin ortalaması (Orta nokta)**
            double segmentMeanX = (segments[0].specPointXmm + segments[segments.Count - 1].specPointXmm) / 2.0;

            double meanArrayMeanIndex = paddedLength / 2.0;
            double offset = meanArrayMeanIndex - segmentMeanX * Constants.horizontalMmToPx;

            int windowSize = Constants.specWindowSize;
            double heightConversion = Constants.verticalPxToMm;

            // Pre-allocate result array
            double[] result = new double[segments.Count];

            // Process segments in parallel for better performance
            Parallel.For(0, segments.Count, i =>
            {
                // Convert segment's X value to pixel-based index with offset
                int pixelIndex = (int)Math.Round(segments[i].specPointXmm * Constants.horizontalMmToPx + offset);

                // Clamp to valid array bounds
                pixelIndex = Math.Clamp(pixelIndex, 0, paddedLength - 1);

                // Calculate window indices
                int startIndex = Math.Max(pixelIndex - windowSize, 0);
                int endIndex = Math.Min(pixelIndex + windowSize, paddedLength - 1);

                // Calculate average efficiently
                double sum = 0;
                int count = endIndex - startIndex + 1;
                for (int j = startIndex; j <= endIndex; j++)
                {
                    sum += paddedArray[j];
                }

                // Store result with proper unit conversion
                result[i] = sum / count * heightConversion;
            });

            return result;
        }
    }
}