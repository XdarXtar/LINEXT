using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Emgu.CV.Util;

namespace LINEXT.Conclusion
{
    public class MeasurementData
    {
        public int[] SegmentNumbers { get; set; }
        public double[] SpecValues { get; set; }
        public double[] ActualValues { get; set; }
        public double[] DifferenceValues { get; set; }
        public int[] Status { get; set; }
        public double Porosity { get; set; }
        public double Width { get; set; }
        public double Area { get; set; }
        public double WeightRatio { get; set; }
        public string WorkOrderId { get; set; }
        public string ProductCode { get; set; }
        public string ProfileCode { get; set; }
        public double Tolerance { get; set; }
        public bool AutoMode { get; set; }
        public int MeasurementCount { get; set; }
        public bool HasAveraged { get; set; }
        public double MeanError { get; set; }
        public List<string> ErrorMessages { get; set; } = new List<string>();

        // New properties for contour data
        public int TopContourLength { get; set; }
        public int BottomContourLength { get; set; }
        public int ContourDifference { get; set; }
        public double SpecDeviation { get; set; }
        public bool InsufficientContours { get; set; }

        // OPC Values
        public Dictionary<string, object> OpcValues { get; set; } = new Dictionary<string, object>();

        // Connection status
        public bool CameraConnected { get; set; }
        public bool OpcConnected { get; set; }
        public bool DatabaseConnected { get; set; }
    }

    public static class ShowResults
    {
        // Color definitions
        private static readonly Bgr ColorOK = new Bgr(0, 200, 0);           // Green
        private static readonly Bgr ColorNOK = new Bgr(0, 0, 200);          // Red
        private static readonly Bgr ColorWarning = new Bgr(0, 140, 255);    // Orange
        private static readonly Bgr ColorBackground = new Bgr(15, 15, 15);  // Very dark gray
        private static readonly Bgr ColorPanel = new Bgr(25, 25, 25);       // Dark panel
        private static readonly Bgr ColorText = new Bgr(200, 200, 200);     // Light gray text
        private static readonly Bgr ColorHeader = new Bgr(100, 100, 100);      // Header background
        private static readonly Bgr ColorGrid = new Bgr(50, 50, 50);        // Grid lines
        private static readonly Bgr ColorSpecLine = new Bgr(255, 0, 144);   // Yellow/Cyan for spec

        // Layout constants for 1024x768
        private const int SCREEN_WIDTH = 1024;
        private const int SCREEN_HEIGHT = 768;
        private const int HEADER_HEIGHT = 60;
        private const int FOOTER_HEIGHT = 25;
        private const int SYSTEM_INFO_HEIGHT = 25;
        private const int ERROR_BAR_HEIGHT = 20;
        private const int TREAD_HEIGHT = 280;
        private const int BOTTOM_SECTION_HEIGHT = SCREEN_HEIGHT - HEADER_HEIGHT - FOOTER_HEIGHT - SYSTEM_INFO_HEIGHT - ERROR_BAR_HEIGHT - TREAD_HEIGHT;
        private const int LEFT_PANEL_WIDTH = 620;
        private const int RIGHT_PANEL_WIDTH = SCREEN_WIDTH - LEFT_PANEL_WIDTH;

        // Last error messages for display - only 3 errors
        private static Queue<string> lastErrors = new Queue<string>(3);

        public static Image<Bgr, byte> DisplayResult(
            Image<Gray, byte> treadImage,
            ConcurrentDictionary<string, long> timings,
            Point[] specPoints,
            double scale,
            MeasurementData measurementData)
        {
            try
            {
                // Create main display image
                var displayImage = new Image<Bgr, byte>(SCREEN_WIDTH, SCREEN_HEIGHT, ColorBackground);

                // 1. Draw Header
                DrawHeader(displayImage, measurementData);

                // 2. Draw Content Area
                // 2.1 Draw Tread Profile (full width)
                DrawTreadProfile(displayImage, treadImage, specPoints, scale, measurementData);

                // 2.2 Draw Bottom Section (split into two)
                int bottomY = HEADER_HEIGHT + TREAD_HEIGHT;

                // Left: Segment Points (adjusted width)
                DrawSegmentPanel(displayImage, bottomY, measurementData);

                // Right: Performance, Measurement Info, OPC Values (expanded)
                DrawRightPanels(displayImage, bottomY, timings, measurementData);

                // 3. Draw System Info (horizontal bar above errors)
                DrawSystemInfo(displayImage, measurementData);

                // 4. Draw Error Messages
                DrawErrorMessages(displayImage, measurementData);

                // 5. Draw Footer
                DrawFooter(displayImage, measurementData);

                return displayImage;
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error displaying result: {ex.Message}");
                return new Image<Bgr, byte>(SCREEN_WIDTH, SCREEN_HEIGHT, ColorBackground);
            }
        }

        private static void DrawHeader(Image<Bgr, byte> img, MeasurementData data)
        {
            // Header background
            CvInvoke.Rectangle(img, new Rectangle(0, 0, SCREEN_WIDTH, HEADER_HEIGHT), ColorHeader.MCvScalar, -1);
            CvInvoke.Line(img, new Point(0, HEADER_HEIGHT), new Point(SCREEN_WIDTH, HEADER_HEIGHT), ColorGrid.MCvScalar, 2);

            try
            {
                string solutionRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.."));
                string logoPath = Path.Combine(solutionRoot, "linextlogo.png");

                if (File.Exists(logoPath))
                {
                    // PNG dosyasını alpha kanalıyla birlikte oku
                    Mat logoWithAlpha = CvInvoke.Imread(logoPath, ImreadModes.Unchanged); // 4 kanal: BGR + Alpha

                    // Boyutlandır
                    CvInvoke.Resize(logoWithAlpha, logoWithAlpha, new Size(50, 50));

                    // Kanalları ayır
                    VectorOfMat channels = new VectorOfMat();
                    CvInvoke.Split(logoWithAlpha, channels);

                    if (channels.Size == 4)
                    {
                        // BGR ve Alpha kanallarını ayır
                        Mat bgr = new Mat();
                        CvInvoke.Merge(new VectorOfMat(channels[0], channels[1], channels[2]), bgr);
                        Mat alpha = channels[3];

                        // Hedef ROI tanımla (örnek: sol üst köşe)
                        Rectangle roi = new Rectangle(10, 5, bgr.Width, bgr.Height);
                        img.ROI = roi;

                        // Alpha maskesi ile kopyala
                        bgr.CopyTo(img, alpha);

                        img.ROI = Rectangle.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Logo yüklenemedi: " + ex.Message);
            }

            // Project title
            string title = "LINEXT TREAD MEASUREMENT SYSTEM";
            CvInvoke.PutText(img, title, new Point(70, 25), // Logo'dan sonra biraz sağa kaydırıldı
                FontFace.HersheySimplex, 0.7, ColorText.MCvScalar, 2);

            // Mode indicator
            string mode = data.AutoMode ? "AUTO" : "MANUAL";
            var modeColor = data.AutoMode ? ColorOK : ColorWarning;
            CvInvoke.Rectangle(img, new Rectangle(700, 15, 80, 25), modeColor.MCvScalar, 2);
            CvInvoke.PutText(img, mode, new Point(715, 33),
                FontFace.HersheySimplex, 0.5, modeColor.MCvScalar, 2);

            // Work order info
            CvInvoke.PutText(img, $"WO: {data.WorkOrderId}", new Point(70, 45),
                FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);

            CvInvoke.PutText(img, $"Product: {data.ProductCode}", new Point(250, 45),
                FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);

            CvInvoke.PutText(img, $"Profile: {data.ProfileCode}", new Point(430, 45),
                FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);

            //// Measurement counter
            //CvInvoke.PutText(img, $"Measurement #{data.MeasurementCount}", new Point(550, 45),
            //    FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);

            // Date and time
            string datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            CvInvoke.PutText(img, datetime, new Point(SCREEN_WIDTH - 180, 35),
                FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);
        }

        private static void DrawTreadProfile(Image<Bgr, byte> img, Image<Gray, byte> treadImage,
            Point[] specPoints, double scale, MeasurementData data)
        {
            int yStart = HEADER_HEIGHT;

            // Background for tread area
            CvInvoke.Rectangle(img, new Rectangle(0, yStart, SCREEN_WIDTH, TREAD_HEIGHT),
                new Bgr(20, 20, 20).MCvScalar, -1);

            // Check for insufficient contours warning
            if (data.InsufficientContours)
            {
                // Display warning message in tread area
                string warningMsg = "WARNING: INSUFFICIENT CONTOURS DETECTED";
                CvInvoke.PutText(img, warningMsg, new Point(SCREEN_WIDTH / 2 - 250, yStart + TREAD_HEIGHT / 2),
                    FontFace.HersheySimplex, 0.7, ColorNOK.MCvScalar, 2);

                string detailMsg = "Unable to display profile - Check laser alignment and surface quality";
                CvInvoke.PutText(img, detailMsg, new Point(SCREEN_WIDTH / 2 - 250, yStart + TREAD_HEIGHT / 2 + 30),
                    FontFace.HersheySimplex, 0.4, ColorWarning.MCvScalar, 1);
                return;
            }

            // Title
            CvInvoke.PutText(img, "TREAD PROFILE", new Point(10, yStart + 20),
                FontFace.HersheySimplex, 0.5, ColorText.MCvScalar, 1);

            // Main measurements display
            string measurements = $"Width: {data.Width:F2}mm | Area: {data.Area:F2}mm2 | " +
                                $"Porosity: {data.Porosity:F2}% | Tolerance: *{data.Tolerance:F2}mm | " +
                                $"Weight Ratio: {data.WeightRatio:F4}";
            CvInvoke.PutText(img, measurements, new Point(200, yStart + 20),
                FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);

            // Measurement counter
            CvInvoke.PutText(img, $"Measurement #{data.MeasurementCount}", new Point((img.Width / 2) - 60, yStart + 60),
                FontFace.HersheySimplex, 0.45, ColorText.MCvScalar, 1);

            // Tread image area
            int treadAreaY = yStart + 30;
            int treadAreaHeight = TREAD_HEIGHT - 40;
            int treadAreaWidth = SCREEN_WIDTH - 20;
            int treadAreaX = 10;

            if (treadImage != null)
            {
                // Scale tread image to fit horizontally
                double scaleX = (double)treadAreaWidth / treadImage.Width;
                double scaleY = (double)treadAreaHeight / treadImage.Height;
                double useScale = Math.Min(scaleX, scaleY);

                int newWidth = (int)(treadImage.Width * useScale);
                int newHeight = (int)(treadImage.Height * useScale);

                var scaledTread = treadImage.Resize(newWidth, newHeight, Inter.Linear);
                var treadBgr = scaledTread.Convert<Bgr, byte>();

                // Center vertically in the area
                int offsetY = (treadAreaHeight - newHeight) / 2;

                // Add spec lines and segment indicators
                if (specPoints != null && specPoints.Length > 0)
                {
                    DrawSpecLinesWithSegments(treadBgr, specPoints, scale * useScale, data);
                }

                // Copy to main image
                treadBgr.CopyTo(img.GetSubRect(new Rectangle(treadAreaX, treadAreaY + offsetY, newWidth, newHeight)));

                // Draw grid lines for reference
                int gridSpacing = 50;
                for (int x = gridSpacing; x < newWidth; x += gridSpacing)
                {
                    CvInvoke.Line(img, new Point(treadAreaX + x, treadAreaY),
                        new Point(treadAreaX + x, treadAreaY + treadAreaHeight),
                        new Bgr(30, 30, 30).MCvScalar, 1);
                }
            }
        }

        private static void DrawSpecLinesWithSegments(Image<Bgr, byte> img, Point[] specPoints,
            double scale, MeasurementData data)
        {
            int imageWidth = img.Width;
            int imageHeight = img.Height;

            // Center calculation
            double specCenterXmm = (specPoints[0].X + specPoints[specPoints.Length - 1].X) / 2.0;
            int imageCenterX = imageWidth / 2;

            // Convert points
            Point[] convertedPoints = specPoints.Select(p =>
                new Point(
                    imageCenterX + (int)((p.X - specCenterXmm) * Constants.horizontalMmToPx * scale / 1000),
                    (int)(imageHeight - 50 - 1 - p.Y * Constants.verticalMmToPx * scale / 1000)
                )).ToArray();

            // Draw spec line
            if (convertedPoints.Length > 1)
            {
                CvInvoke.Polylines(img, convertedPoints, false, ColorSpecLine.MCvScalar, 1);
            }

            // Draw segment points with status colors
            if (data.Status != null && data.SegmentNumbers != null)
            {
                for (int i = 0; i < Math.Min(convertedPoints.Length, data.Status.Length); i++)
                {
                    Bgr pointColor = data.Status[i] == 0 ? ColorOK : ColorNOK;
                    CvInvoke.Circle(img, convertedPoints[i], 3, pointColor.MCvScalar, -1);
                }
            }

            // Draw center line
            CvInvoke.Line(img, new Point(imageCenterX, 0), new Point(imageCenterX, imageHeight),
                new Bgr(60, 60, 60).MCvScalar, 1, LineType.AntiAlias);
        }

        private static void DrawSegmentPanel(Image<Bgr, byte> img, int yStart, MeasurementData data)
        {
            // Panel background
            CvInvoke.Rectangle(img, new Rectangle(0, yStart, LEFT_PANEL_WIDTH, BOTTOM_SECTION_HEIGHT),
                ColorPanel.MCvScalar, -1);
            CvInvoke.Line(img, new Point(LEFT_PANEL_WIDTH, yStart),
                new Point(LEFT_PANEL_WIDTH, yStart + BOTTOM_SECTION_HEIGHT), ColorGrid.MCvScalar, 2);

            // Title
            CvInvoke.PutText(img, "SEGMENT POINTS ANALYSIS", new Point(10, yStart + 25),
                FontFace.HersheySimplex, 0.5, ColorText.MCvScalar, 1);

            // Summary stats
            if (data.Status != null)
            {
                int okCount = data.Status.Count(s => s == 0);
                int nokCount = data.Status.Length - okCount;
                double passRate = data.Status.Length > 0 ? (double)okCount / data.Status.Length * 100 : 0;

                string summary = $"Total: {data.Status.Length} | OK: {okCount} | NOK: {nokCount} | Pass Rate: {passRate:F1}%";
                var summaryColor = passRate >= 95 ? ColorOK : passRate >= 85 ? ColorWarning : ColorNOK;
                CvInvoke.PutText(img, summary, new Point(250, yStart + 25),
                    FontFace.HersheySimplex, 0.4, summaryColor.MCvScalar, 1);
            }

            // Display segments in columns (up to 60 segments)
            if (data.SegmentNumbers != null)
            {
                int itemsPerColumn = 12;
                int columnWidth = 120;  // Reduced from 135
                int startY = yStart + 50;

                // Draw column headers for each column
                for (int col = 0; col < 5; col++)
                {
                    int headerX = 10 + (col * columnWidth);
                    int headerY = startY - 5;

                    // Column headers
                    CvInvoke.PutText(img, "SEG", new Point(headerX, headerY),
                        FontFace.HersheySimplex, 0.3, ColorHeader.MCvScalar, 1);
                    CvInvoke.PutText(img, "SPEC", new Point(headerX + 18, headerY),
                        FontFace.HersheySimplex, 0.3, ColorHeader.MCvScalar, 1);
                    CvInvoke.PutText(img, "ACT", new Point(headerX + 45, headerY),
                        FontFace.HersheySimplex, 0.3, ColorHeader.MCvScalar, 1);
                    CvInvoke.PutText(img, "DIFF", new Point(headerX + 68, headerY),
                        FontFace.HersheySimplex, 0.3, ColorHeader.MCvScalar, 1);
                    CvInvoke.PutText(img, "ST", new Point(headerX + 100, headerY),
                        FontFace.HersheySimplex, 0.3, ColorHeader.MCvScalar, 1);

                    // Separator line under headers
                    CvInvoke.Line(img, new Point(headerX, headerY + 2),
                        new Point(headerX + 115, headerY + 2), ColorGrid.MCvScalar, 1);
                }

                // Display segment data
                for (int i = 0; i < Math.Min(data.SegmentNumbers.Length, 60); i++)
                {
                    int col = i / itemsPerColumn;
                    int row = i % itemsPerColumn;

                    int x = 10 + (col * columnWidth);
                    int itemY = startY + 10 + (row * 15);

                    // Determine color

                    Bgr statusColor = (data.Status != null && i < data.Status.Length && data.Status[i] == 0)
                            ? ColorOK : ColorNOK;

                    // Format text
                    string segText = $"{data.SegmentNumbers[i]:D2}";
                    string specText = $"{data.SpecValues[i]:F1}";
                    string actualText = (data.ActualValues != null && i < data.ActualValues.Length && data.ActualValues[i] != null)
                        ? $"{data.ActualValues[i]:F1}"
                        : "-";

                    string diffText = (data.DifferenceValues != null && i < data.DifferenceValues.Length)
                        ? (data.DifferenceValues[i] >= 0 ? $"+{data.DifferenceValues[i]:F2}" : $"{data.DifferenceValues[i]:F2}")
                        : "-";

                    // Draw compact row
                    CvInvoke.PutText(img, segText, new Point(x, itemY),
                        FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
                    CvInvoke.PutText(img, specText, new Point(x + 18, itemY),
                        FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
                    CvInvoke.PutText(img, actualText, new Point(x + 45, itemY),
                        FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
                    CvInvoke.PutText(img, diffText, new Point(x + 68, itemY),
                        FontFace.HersheySimplex, 0.3, statusColor.MCvScalar, 1);

                    // Status indicator
                    CvInvoke.Circle(img, new Point(x + 105, itemY - 2), 3, statusColor.MCvScalar, -1);
                }
            }

            CvInvoke.Line(img, new Point(10, 580), new Point(LEFT_PANEL_WIDTH - 10, 580),
                ColorGrid.MCvScalar, 1);

            // DrawSegmentPanel metodunun sonuna, CvInvoke.Line çizgisinden sonra eklenecek:

            // VISION SYSTEM PARAMETERS - Kamera ve Lazer konfigürasyonu
            int visionParamsY = yStart + 245; // Segment listesinin altìnda baƒlayacak

            // Section separator line (üstte)
            CvInvoke.Line(img, new Point(10, visionParamsY - 5), new Point(LEFT_PANEL_WIDTH - 10, visionParamsY - 5),
                ColorGrid.MCvScalar, 1);

            // Title
            CvInvoke.PutText(img, "VISION SYSTEM PARAMETERS", new Point(10, visionParamsY + 15),
                FontFace.HersheySimplex, 0.5, ColorText.MCvScalar, 1);

            // ÿki kolon halinde parametreler
            int leftColX = 15;
            int rightColX = 310;
            int paramY = visionParamsY + 35;
            int lineSpacing = 16;

            // Sol Kolon - TOP CAMERA/LASER
            CvInvoke.PutText(img, "TOP CONFIGURATION", new Point(leftColX, paramY),
                FontFace.HersheySimplex, 0.38, new Bgr(150, 150, 200).MCvScalar, 1);
            paramY += lineSpacing;

            // Top Camera Position
            CvInvoke.PutText(img, "Camera Pos:", new Point(leftColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.cameraPositionTopMm.X:F1}, {VisionParameters.cameraPositionTopMm.Y:F1}, {VisionParameters.cameraPositionTopMm.Z:F1})",
                new Point(leftColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Top Camera Angles
            CvInvoke.PutText(img, "Camera Angle:", new Point(leftColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.cameraAnglesTop.X:F1}°, {VisionParameters.cameraAnglesTop.Y:F1}°, {VisionParameters.cameraAnglesTop.Z:F1}°)",
                new Point(leftColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorOK.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Top Laser Position
            CvInvoke.PutText(img, "Laser Pos:", new Point(leftColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.laserPositionTopMm.X:F1}, {VisionParameters.laserPositionTopMm.Y:F1}, {VisionParameters.laserPositionTopMm.Z:F1})",
                new Point(leftColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Top Laser Angles
            CvInvoke.PutText(img, "Laser Angle:", new Point(leftColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.laserAnglesTop.X:F1}°, {VisionParameters.laserAnglesTop.Y:F1}°, {VisionParameters.laserAnglesTop.Z:F1}°)",
                new Point(leftColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorOK.MCvScalar, 1);

            // Saº Kolon - BOTTOM CAMERA/LASER
            paramY = visionParamsY + 35;

            CvInvoke.PutText(img, "BOTTOM CONFIGURATION", new Point(rightColX, paramY),
                FontFace.HersheySimplex, 0.38, new Bgr(150, 150, 200).MCvScalar, 1);
            paramY += lineSpacing;

            // Bottom Camera Position
            CvInvoke.PutText(img, "Camera Pos:", new Point(rightColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.cameraPositionBottomMm.X:F1}, {VisionParameters.cameraPositionBottomMm.Y:F1}, {VisionParameters.cameraPositionBottomMm.Z:F1})",
                new Point(rightColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Bottom Camera Angles
            CvInvoke.PutText(img, "Camera Angle:", new Point(rightColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.cameraAnglesBottom.X:F1}°, {VisionParameters.cameraAnglesBottom.Y:F1}°, {VisionParameters.cameraAnglesBottom.Z:F1}°)",
                new Point(rightColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorOK.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Bottom Laser Position
            CvInvoke.PutText(img, "Laser Pos:", new Point(rightColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.laserPositionBottomMm.X:F1}, {VisionParameters.laserPositionBottomMm.Y:F1}, {VisionParameters.laserPositionBottomMm.Z:F1})",
                new Point(rightColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            paramY += lineSpacing - 2;

            // Bottom Laser Angles
            CvInvoke.PutText(img, "Laser Angle:", new Point(rightColX + 5, paramY),
                FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            CvInvoke.PutText(img, $"({VisionParameters.laserAnglesBottom.X:F1}°, {VisionParameters.laserAnglesBottom.Y:F1}°, {VisionParameters.laserAnglesBottom.Z:F1}°)",
                new Point(rightColX + 75, paramY),
                FontFace.HersheySimplex, 0.32, ColorOK.MCvScalar, 1);
        }

        private static void DrawRightPanels(Image<Bgr, byte> img, int yStart,
            ConcurrentDictionary<string, long> timings, MeasurementData data)
        {
            int xStart = LEFT_PANEL_WIDTH;
            int panelHeight = BOTTOM_SECTION_HEIGHT;

            // Panel background
            CvInvoke.Rectangle(img, new Rectangle(xStart, yStart, RIGHT_PANEL_WIDTH, panelHeight),
                ColorPanel.MCvScalar, -1);

            // Divide into 3 sections: Performance (30%), Measurement Info (30%), OPC Values (40%)
            int performanceHeight = (int)(panelHeight * 0.30);
            int measurementHeight = (int)(panelHeight * 0.30);
            int opcHeight = panelHeight - performanceHeight - measurementHeight;

            // 1. PERFORMANCE SECTION
            int y = yStart + 15;
            CvInvoke.PutText(img, "PERFORMANCE", new Point(xStart + 10, y),
                FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);
            y += 18;

            if (timings.TryGetValue("Total Execution Time", out long totalTime) && totalTime > 0)
            {
                double fps = 1000.0 / totalTime;
                string fpsText = $"FPS: {fps:F1}";
                Bgr fpsColor = fps > 20 ? ColorOK : fps > 10 ? ColorWarning : ColorNOK;

                CvInvoke.PutText(img, $"Total: {totalTime}ms", new Point(xStart + 15, y),
                    FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
                CvInvoke.PutText(img, fpsText, new Point(xStart + 120, y),
                    FontFace.HersheySimplex, 0.35, fpsColor.MCvScalar, 1);
                y += 15;

                // Compact timing display
                var stages = new List<(string name, string key)>
                {
                    ("Img Process", "ProcessImagesParallel"),
                    ("Laser Vision", "LaserVisionImagesParallel"),
                    ("Contours", "ProcessContoursParallel"),
                    ("Analysis", "Tread Array Processing")
                };

                foreach (var stage in stages)
                {
                    if (timings.TryGetValue(stage.key, out long stageTime))
                    {
                        double percentage = (double)stageTime / totalTime * 100;
                        CvInvoke.PutText(img, $"{stage.name}: {stageTime}ms ({percentage:F0}%)",
                            new Point(xStart + 15, y),
                            FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
                        y += 12;
                    }
                }
            }

            // Separator
            y = yStart + performanceHeight;
            CvInvoke.Line(img, new Point(xStart + 10, y), new Point(xStart + RIGHT_PANEL_WIDTH - 10, y),
                ColorGrid.MCvScalar, 1);

            // 2. MEASUREMENT INFO SECTION
            y += 18;
            CvInvoke.PutText(img, "MEASUREMENT INFO", new Point(xStart + 10, y),
                FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);
            y += 18;

            //// Basic measurements
            //CvInvoke.PutText(img, $"Width: {data.Width:F2} mm", new Point(xStart + 15, y),
            //    FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            //y += 13;
            //CvInvoke.PutText(img, $"Area: {data.Area:F2} mm²", new Point(xStart + 15, y),
            //    FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            //y += 13;
            //CvInvoke.PutText(img, $"Porosity: {data.Porosity:F2} %", new Point(xStart + 15, y),
            //    FontFace.HersheySimplex, 0.32, ColorText.MCvScalar, 1);
            //y += 13;

            // Contour information
            CvInvoke.PutText(img, "CONTOUR DATA:", new Point(xStart + 15, y),
                FontFace.HersheySimplex, 0.32, new Bgr(150, 150, 200).MCvScalar, 1);
            y += 13;
            CvInvoke.PutText(img, $"Top Length: {data.TopContourLength} px", new Point(xStart + 20, y),
                FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
            y += 12;
            CvInvoke.PutText(img, $"Bottom Length: {data.BottomContourLength} px", new Point(xStart + 20, y),
                FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
            y += 12;

            // Contour difference with color coding
            Bgr diffColor = Math.Abs(data.ContourDifference) < 100 ? ColorOK :
                           Math.Abs(data.ContourDifference) < 200 ? ColorWarning : ColorNOK;
            CvInvoke.PutText(img, $"Difference: {data.ContourDifference} px", new Point(xStart + 20, y),
                FontFace.HersheySimplex, 0.3, diffColor.MCvScalar, 1);
            y += 13;

            // Spec deviation
            Bgr deviationColor = data.SpecDeviation < data.Tolerance ? ColorOK :
                                data.SpecDeviation < data.Tolerance * 2 ? ColorWarning : ColorNOK;
            CvInvoke.PutText(img, $"Spec Deviation: {data.SpecDeviation:F3} mm", new Point(xStart + 15, y),
                FontFace.HersheySimplex, 0.32, deviationColor.MCvScalar, 1);

            // Separator
            y = yStart + performanceHeight + measurementHeight + 26;
            CvInvoke.Line(img, new Point(xStart + 10, y), new Point(xStart + RIGHT_PANEL_WIDTH - 10, y),
                ColorGrid.MCvScalar, 1);

            // 3. OPC VALUES SECTION
            y += 18;
            CvInvoke.PutText(img, "OPC VALUES", new Point(xStart + 10, y),
                FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);
            y += 18;

            // Display OPC values (up to 10 values)
            if (data.OpcValues != null && data.OpcValues.Count > 0)
            {
                int opcCount = 0;
                foreach (var kvp in data.OpcValues.Take(10))
                {
                    string tagName = kvp.Key.Length > 20 ? kvp.Key.Substring(0, 17) + "..." : kvp.Key;
                    string value = kvp.Value?.ToString() ?? "N/A";

                    CvInvoke.PutText(img, $"{tagName}: {value}", new Point(xStart + 15, y),
                        FontFace.HersheySimplex, 0.28, ColorText.MCvScalar, 1);
                    y += 11;
                    opcCount++;

                    if (opcCount >= 10) break;
                }
            }
            else
            {
                CvInvoke.PutText(img, "No OPC data available", new Point(xStart + 15, y),
                    FontFace.HersheySimplex, 0.3, ColorText.MCvScalar, 1);
            }
        }

        private static void DrawSystemInfo(Image<Bgr, byte> img, MeasurementData data)
        {
            int y = SCREEN_HEIGHT - FOOTER_HEIGHT - ERROR_BAR_HEIGHT - SYSTEM_INFO_HEIGHT;

            // System info background
            CvInvoke.Rectangle(img, new Rectangle(0, y, SCREEN_WIDTH, SYSTEM_INFO_HEIGHT),
                new Bgr(30, 30, 35).MCvScalar, -1);
            CvInvoke.Line(img, new Point(0, y), new Point(SCREEN_WIDTH, y), ColorGrid.MCvScalar, 1);

            // Connection statuses
            int xPos = 10;

            // Camera status
            Bgr cameraColor = data.CameraConnected ? ColorOK : ColorNOK;
            CvInvoke.Circle(img, new Point(xPos + 5, y + 12), 4, cameraColor.MCvScalar, -1);
            CvInvoke.PutText(img, "Camera", new Point(xPos + 12, y + 17),
                FontFace.HersheySimplex, 0.35, cameraColor.MCvScalar, 1);
            xPos += 70;

            // OPC status
            Bgr opcColor = data.OpcConnected ? ColorOK : ColorNOK;
            CvInvoke.Circle(img, new Point(xPos + 5, y + 12), 4, opcColor.MCvScalar, -1);
            CvInvoke.PutText(img, "OPC", new Point(xPos + 12, y + 17),
                FontFace.HersheySimplex, 0.35, opcColor.MCvScalar, 1);
            xPos += 60;

            // Database status
            Bgr dbColor = data.DatabaseConnected ? ColorOK : ColorNOK;
            CvInvoke.Circle(img, new Point(xPos + 5, y + 12), 4, dbColor.MCvScalar, -1);
            CvInvoke.PutText(img, "Database", new Point(xPos + 12, y + 17),
                FontFace.HersheySimplex, 0.35, dbColor.MCvScalar, 1);
            xPos += 80;

            // Separator
            CvInvoke.Line(img, new Point(xPos, y + 3), new Point(xPos, y + SYSTEM_INFO_HEIGHT - 3),
                ColorGrid.MCvScalar, 1);
            xPos += 10;

            // Machine info
            CvInvoke.PutText(img, $"Machine: {ProcessParameters.machine}", new Point(xPos, y + 17),
                FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
            xPos += 130;

            // Line speed
            CvInvoke.PutText(img, $"Line Speed: {ProcessParameters.lineSpeed} m/s", new Point(xPos, y + 17),
                FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
            xPos += 120;

            // Tread length
            CvInvoke.PutText(img, $"Tread Length: {ProcessParameters.treadLength} m", new Point(xPos, y + 17),
                FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
            xPos += 140;

            //// Mode
            //string modeText = data.ManualMode ? "Mode: MANUAL" : "Mode: AUTO";
            //Bgr modeColor = data.ManualMode ? ColorWarning : ColorOK;
            //CvInvoke.PutText(img, modeText, new Point(xPos, y + 17),
            //    FontFace.HersheySimplex, 0.35, modeColor.MCvScalar, 1);
            xPos += 100;

            // Version
            CvInvoke.PutText(img, "v1.0", new Point(SCREEN_WIDTH - 40, y + 17),
                FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
        }

        private static void DrawErrorMessages(Image<Bgr, byte> img, MeasurementData data)
        {
            // Add new errors to queue
            if (data.ErrorMessages != null && data.ErrorMessages.Count > 0)
            {
                foreach (var error in data.ErrorMessages)
                {
                    if (lastErrors.Count >= 3)
                        lastErrors.Dequeue();
                    lastErrors.Enqueue($"[{DateTime.Now:HH:mm:ss}] {error}");
                }
            }

            // Display errors horizontally above footer
            if (lastErrors.Count > 0)
            {
                int errorY = SCREEN_HEIGHT - FOOTER_HEIGHT - ERROR_BAR_HEIGHT;
                int errorHeight = ERROR_BAR_HEIGHT;

                // Background for error bar
                CvInvoke.Rectangle(img, new Rectangle(0, errorY, SCREEN_WIDTH, errorHeight),
                    new Bgr(30, 15, 15).MCvScalar, -1);

                // Combine all errors into one line
                string allErrors = string.Join(" | ", lastErrors);

                // Truncate if too long
                int maxChars = 180;
                if (allErrors.Length > maxChars)
                {
                    allErrors = allErrors.Substring(0, maxChars - 3) + "...";
                }

                // Display error text
                CvInvoke.PutText(img, allErrors, new Point(10, errorY + 13),
                    FontFace.HersheySimplex, 0.35, ColorNOK.MCvScalar, 1);
            }
        }

        private static void DrawFooter(Image<Bgr, byte> img, MeasurementData data)
        {
            int y = SCREEN_HEIGHT - FOOTER_HEIGHT;

            // Footer background
            CvInvoke.Rectangle(img, new Rectangle(0, y, SCREEN_WIDTH, FOOTER_HEIGHT), ColorHeader.MCvScalar, -1);
            CvInvoke.Line(img, new Point(0, y), new Point(SCREEN_WIDTH, y), ColorGrid.MCvScalar, 1);

            // Averaging status
            string status = data.HasAveraged ? "OK - Averaging Active" : "FAIL - No Averaging";
            var statusColor = data.HasAveraged ? ColorOK : ColorNOK;

            CvInvoke.PutText(img, $"Status: {status}", new Point(10, y + 17),
                FontFace.HersheySimplex, 0.4, statusColor.MCvScalar, 1);

            // Mean Error
            if (data.DifferenceValues != null && data.DifferenceValues.Length > 0)
            {
                double meanError = Math.Abs(data.DifferenceValues.Average());
                data.MeanError = meanError;
                var errorColor = meanError < data.Tolerance ? ColorOK : ColorNOK;

                CvInvoke.PutText(img, $"Mean Error: {meanError:F3} mm", new Point(250, y + 17),
                    FontFace.HersheySimplex, 0.4, errorColor.MCvScalar, 1);
            }
            else
            {
                CvInvoke.PutText(img, "Mean Error: N/A", new Point(250, y + 17),
                    FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);
            }

            //// Measurement count
            //CvInvoke.PutText(img, $"Measurements: {data.MeasurementCount}", new Point(450, y + 17),
            //    FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);

            //// Timestamp
            //string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            //CvInvoke.PutText(img, timestamp, new Point(650, y + 17),
            //    FontFace.HersheySimplex, 0.4, ColorText.MCvScalar, 1);

            // Processing indicator
            CvInvoke.Circle(img, new Point(SCREEN_WIDTH - 150, y + 12), 5,
                data.HasAveraged ? ColorOK.MCvScalar : ColorWarning.MCvScalar, -1);
            CvInvoke.PutText(img, "PROCESSING", new Point(SCREEN_WIDTH - 140, y + 17),
                FontFace.HersheySimplex, 0.35, ColorText.MCvScalar, 1);
        }

        public static double CalculateScalingFactor(double[] resultArray, int targetWidth, int targetHeight)
        {
            double scaleX = (targetWidth - 2 * VisualParameters.imagePaddingPx) / (double)resultArray.Length;
            double maxValue = resultArray.Max();
            double scaleY = (targetHeight - 2 * VisualParameters.imagePaddingPx) / maxValue;
            return Math.Min(scaleX, scaleY);
        }

        public static void AddError(string error)
        {
            if (lastErrors.Count >= 3)
                lastErrors.Dequeue();
            lastErrors.Enqueue($"[{DateTime.Now:HH:mm:ss}] {error}");
        }
    }
}