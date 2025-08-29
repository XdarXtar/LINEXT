using Emgu.CV.CvEnum;
using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Drawing;
using static LINEXT.LaserVisionSystem.LaserCameraProjection;
using LINEXT.Models;

namespace LINEXT
{
    public static class Constants
    {
        // Camera parameters - Defines the camera's resolution and field of view
        public const double cameraHorizontalFov = 20.8;
        public const double cameraVerticalFov = 11.024;

        public const int cameraHorizontalPx = 4112;
        public const int cameraVerticalPx = 2176;

        // Screen parameters - Display configuration values
        public const int screenHorizontalPx = 1024;
        public const int screenVerticalPx = 768;
        public const double screenHorizontalMm = 310.0;
        public const double screenVerticalMm = 180.0;

        // Calibration factors - Unit conversion constants
        public const double horizontalPxToMm = 0.08333;
        public const double verticalPxToMm = 0.08333;
        public static readonly double horizontalMmToPx = 2.0 / horizontalPxToMm;
        public static readonly double verticalMmToPx = 1.0 / verticalPxToMm;

        // Processing thresholds - Values for measurement and detection
        public const int contourDetectPx = 500;
        public const int specWindowSize = 11;
        public const int filterWindowHorizontal = 101;

        // Contour search parameters - Settings for contour detection algorithm
        public const int contourCircularSearchRadius = 45;
        public const int contourCircularSearchAngle = 90;
        public const int contourSearchWindowRange = 25;
    }

    public static class ImageParameters
    {
        public static Mat kernelEllipse = CvInvoke.GetStructuringElement(ElementShape.Ellipse, new Size(5, 3), new Point(-1, -1));
        public const int thresholdImage = 32;
        public const int thresholdProjector = 32;
        public const int thresholdValueLow = 32;
    }

    public static class ProcessParameters
    {
        public static string machine = "T1N2";

        // Production line parameters - Physical process settings
        public const double lineSpeed = 0.3;      // Speed in meters per second
        public const double treadLength = 100.0;  // Length in millimeters
        public const double treadWeight = 100.0;  // Weight in grams
        //public const double porosite = 8.0;       // Porosity percentage
        public const double tolerance = 0.5;
    }

    public static class VisionParameters
    {
        private static double topSetupPaddingMm = 8.25;
        private static double bottomSetupPaddingMm = 0.0;

        private static double topSetupLaserRatioMm = -1.8;
        private static double bottomSetupLaserRatioMm = -5.3;

        // Top configuration - Positioning of the upper
        public static Point3d cameraPositionTopMm = new Point3d(0, 756 - topSetupPaddingMm, -404);
        public static Point3d cameraAnglesTop = new Point3d(0, 0, 61.13);

        public static Point3d laserPositionTopMm = new Point3d(10, 304.6 - topSetupPaddingMm - topSetupLaserRatioMm, 360.4 + topSetupLaserRatioMm);
        public static Point3d laserAnglesTop = new Point3d(0.7, 180, 42.35);

        // Bottom configuration - Positioning of the lower
        public static Point3d cameraPositionBottomMm = new Point3d(30.5, -747.9 + bottomSetupPaddingMm, 478.8);
        public static Point3d cameraAnglesBottom = new Point3d(0, 0, -126.86);

        public static Point3d laserPositionBottomMm = new Point3d(-10, -442.5 + bottomSetupPaddingMm + bottomSetupLaserRatioMm, -135.4 - bottomSetupLaserRatioMm);
        public static Point3d laserAnglesBottom = new Point3d(1.65, -0.1, -72.3);

        // Input parameters
        public static Rectangle inputTopROI = new Rectangle(0, 600, 4104, 1400);
        public static Rectangle inputBottomROI = new Rectangle(0, 0, 4104, 300);

        // Output parameters
        public const int outputRoiHorizontalMm = 300;
        public const int outputRoiVerticalMm = 100;
        public const int outputRoiHorizontalOffsetMm = -150;
        public const int outputRoiVerticalOffsetMm = -50;

        public const int outputResolutionHorizontalPx = 3600;
        public const int outputResolutionVerticalPx = 1200;
    }

    public static class VisualParameters
    {
        // UI color scheme - Colors for user interface elements
        public static readonly Bgr textLightColor = new Bgr(Color.LightSlateGray);
        public static readonly Bgr textOkColor = new Bgr(Color.Green);
        public static readonly Bgr textNokColor = new Bgr(Color.Red);
        public static readonly Bgr backgroundLightColor = new Bgr(Color.LightSlateGray);
        public static readonly Bgr backgroundOkColor = new Bgr(Color.LightSlateGray);
        public static readonly Bgr backgroundNokColor = new Bgr(Color.LightSlateGray);

        // Display settings - UI layout configuration
        public static readonly int imagePaddingPx = 50;
    }
}