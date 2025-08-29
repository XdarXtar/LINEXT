using Basler.Pylon;
using Emgu.CV;
using Emgu.CV.Structure;
using LINEXT.Conclusion;

namespace LINEXT.CameraAcquisition
{
    public class BaslerCamera
    {
        private List<ICamera> cameras = new List<ICamera>();
        private Image<Gray, byte>[] imageFromBytes;

        // Default camera parameters - can be overridden
        public class CameraSettings
        {
            // Camera Top default settings
            public int CameraTopHeight { get; set; } = 600;
            public int CameraTopOffsetY { get; set; } = 800;
            public int CameraTopExposureTime { get; set; } = 7500;

            // Camera Bottom default settings
            public int CameraBottomHeight { get; set; } = 200;
            public int CameraBottomOffsetY { get; set; } = 0;
            public int CameraBottomExposureTime { get; set; } = 6000;

            // Common settings
            public double FrameRate { get; set; } = 30.0;
            public int BlackLevel { get; set; } = 1;
            public int Gamma { get; set; } = 1;
            public int DigitalShift { get; set; } = 2;
            public int Gain { get; set; } = 1;
            public int NoiseReduction { get; set; } = 2;
            public int SharpnessEnhancement { get; set; } = 1;
        }

        // Create a settings instance with default values
        public CameraSettings Settings { get; set; } = new CameraSettings();

        public BaslerCamera()
        {
            // Constructor - initializes with default settings
        }

        public BaslerCamera(CameraSettings customSettings)
        {
            // Constructor with custom settings
            Settings = customSettings;
        }

        public void DiscoverAndConfigureCameras()
        {
            try
            {
                // Discover all connected cameras
                foreach (var deviceInfo in CameraFinder.Enumerate())
                {
                    cameras.Add(new Camera(deviceInfo));
                }

                if (cameras.Count < 2)
                {
                    Logging.LogWithTimestamp("Two cameras are required for synchronization.");
                    return;
                }

                // Initialize the image array based on discovered cameras
                imageFromBytes = new Image<Gray, byte>[cameras.Count];

                int cameraIndex = 0;
                // Open cameras and configure
                foreach (var camera in cameras)
                {
                    camera.Open();
                    // Reset camera to its default state
                    camera.Parameters[PLCamera.UserSetSelector].SetValue(PLCamera.UserSetSelector.Default);
                    camera.Parameters[PLCamera.UserSetLoad].Execute();

                    // Configure the camera
                    camera.Parameters[PLCamera.TriggerMode].SetValue("On");
                    camera.Parameters[PLCamera.TriggerSource].SetValue(PLCamera.TriggerSource.Software);
                    camera.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.SingleFrame);

                    // Dynamically configure parameters based on cameraIndex
                    if (cameraIndex == 0)
                    {
                        camera.Parameters[PLCamera.Height].SetValue(camera.Parameters[PLCamera.Height].GetMaximum());
                        camera.Parameters[PLCamera.OffsetY].SetValue(0);
                        camera.Parameters[PLCamera.Width].SetValue(camera.Parameters[PLCamera.Width].GetMaximum());
                        camera.Parameters[PLCamera.OffsetX].SetValue(0);
                        camera.Parameters[PLCamera.ExposureTime].SetValue(Settings.CameraTopExposureTime);
                    }
                    else if (cameraIndex == 1)
                    {
                        camera.Parameters[PLCamera.Height].SetValue(camera.Parameters[PLCamera.Height].GetMaximum());
                        camera.Parameters[PLCamera.OffsetY].SetValue(0);
                        camera.Parameters[PLCamera.Width].SetValue(camera.Parameters[PLCamera.Width].GetMaximum());
                        camera.Parameters[PLCamera.OffsetX].SetValue(0);
                        camera.Parameters[PLCamera.ExposureTime].SetValue(Settings.CameraBottomExposureTime);
                    }

                    // General parameters
                    camera.Parameters[PLCamera.AcquisitionFrameRateEnable].SetValue(true);
                    camera.Parameters[PLCamera.AcquisitionFrameRate].SetValue(Settings.FrameRate);
                    camera.Parameters[PLCamera.ExposureAuto].SetValue(PLCamera.ExposureAuto.Off);
                    camera.Parameters[PLCamera.GainAuto].SetValue(PLCamera.GainAuto.Off);
                    camera.Parameters[PLCamera.BlackLevel].SetValue(Settings.BlackLevel);
                    camera.Parameters[PLCamera.Gamma].SetValue(Settings.Gamma);
                    camera.Parameters[PLCamera.DigitalShift].SetValue(Settings.DigitalShift);
                    camera.Parameters[PLCamera.Gain].SetValue(Settings.Gain);
                    camera.Parameters[PLCamera.PgiMode].SetValue(PLCamera.PgiMode.On);
                    camera.Parameters[PLCamera.NoiseReduction].SetValue(Settings.NoiseReduction);
                    camera.Parameters[PLCamera.SharpnessEnhancement].SetValue(Settings.SharpnessEnhancement);
                    camera.Parameters[PLCamera.VignettingCorrectionMode].SetValue(PLCamera.VignettingCorrectionMode.Off);

                    Logging.LogWithTimestamp($"Camera{cameraIndex} configured successfully.");
                    camera.StreamGrabber.Start();
                    cameraIndex++;
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error configuring cameras: {ex.Message}");
            }
        }

        // Method to trigger all cameras
        public void TriggerAllCameras()
        {
            foreach (var camera in cameras)
            {
                // Start acquisition
                camera.Parameters[PLCamera.AcquisitionStart].Execute();
                // Trigger the camera
                camera.Parameters[PLCamera.TriggerSoftware].Execute();
            }
        }

        public Image<Gray, byte>[] GrabFramesFromAllCameras()
        {
            // First trigger all cameras
            TriggerAllCameras();

            // Then grab the frames
            for (int i = 0; i < cameras.Count; i++)
            {
                try
                {
                    using (IGrabResult grabResult = cameras[i].StreamGrabber.RetrieveResult(5000, TimeoutHandling.ThrowException))
                    {
                        if (grabResult.GrabSucceeded)
                        {
                            byte[] buffer = grabResult.PixelData as byte[];
                            Image<Gray, byte> imageFromByte = new Image<Gray, byte>(grabResult.Width, grabResult.Height);
                            imageFromByte.Bytes = buffer;
                            imageFromBytes[i] = imageFromByte;
                        }
                        else
                        {
                            Logging.LogWithTimestamp($"Error capturing image from Camera {i + 1}: {grabResult.ErrorDescription}");
                        }
                    }
                    // Stop acquisition
                    cameras[i].Parameters[PLCamera.AcquisitionStop].Execute();
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error during grabbing from Camera {i + 1}: {ex.Message}");
                }
            }

            return imageFromBytes;
        }

        // Alternative approach with separate trigger and grab methods
        public void CaptureImagesAsync()
        {
            // Just trigger the cameras
            TriggerAllCameras();
        }

        public Image<Gray, byte>[] RetrieveImages()
        {
            // Just grab the frames (assuming cameras have been triggered)
            for (int i = 0; i < cameras.Count; i++)
            {
                try
                {
                    using (IGrabResult grabResult = cameras[i].StreamGrabber.RetrieveResult(5000, TimeoutHandling.ThrowException))
                    {
                        if (grabResult.GrabSucceeded)
                        {
                            byte[] buffer = grabResult.PixelData as byte[];
                            Image<Gray, byte> imageFromByte = new Image<Gray, byte>(grabResult.Width, grabResult.Height);
                            imageFromByte.Bytes = buffer;
                            imageFromBytes[i] = imageFromByte;
                        }
                        else
                        {
                            Logging.LogWithTimestamp($"Error capturing image from Camera {i + 1}: {grabResult.ErrorDescription}");
                        }
                    }
                    // Stop acquisition
                    cameras[i].Parameters[PLCamera.AcquisitionStop].Execute();
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error during grabbing from Camera {i + 1}: {ex.Message}");
                }
            }

            return imageFromBytes;
        }

        public Image<Gray, byte> GetImage(int cameraIndex)
        {
            if (cameraIndex >= 0 && cameraIndex < imageFromBytes.Length)
            {
                return imageFromBytes[cameraIndex];
            }
            return null;
        }

        public List<ICamera> GetCameras()
        {
            return cameras;
        }

        public void CloseAllCameras()
        {
            foreach (var camera in cameras)
            {
                if (camera.StreamGrabber.IsGrabbing)
                {
                    camera.StreamGrabber.Stop();
                }

                if (camera.IsOpen)
                {
                    camera.Close();
                }
            }
            cameras.Clear();
        }
    }
}
