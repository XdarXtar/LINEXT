using Basler.Pylon;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using LINEXT.CameraAcquisition;
using LINEXT.Conclusion;
using LINEXT.ContourOperations;
using LINEXT.ImageProcess;
using LINEXT.Operations;
using System.Diagnostics;
using System.Drawing;
using System.Collections.Concurrent;
using Emgu.CV.Cuda;
using LINEXT.Notifications;
using LINEXT.Services;
using System.Reflection.PortableExecutable;

namespace LINEXT
{
    class LINEXT
    {
        // Thread-safe değişkenler için OPC değerleri
        private static readonly ConcurrentDictionary<string, object> opcValues = new ConcurrentDictionary<string, object>();

        // Tag isimleri için sabitler
        private const string weightDiff = "[LINEXT]N604[73]";
        private const string weightReal = "[LINEXT]N604[82]";
        private const string lengthRealMM = "[LINEXT]N800[101]";
        private const string measureStart = "[LINEXT]N800[0].6";

        // Manuel mod için sabitler
        private static bool AUTO_MODE = false; // Manuel modu aktif/pasif yapmak için bu değeri değiştirin
        private static string MANUAL_WORKORDER_ID = "1234567890"; // Manuel iş emri ID
        private static string MANUAL_PRODUCT_CODE = "PROD-001"; // Manuel ürün kodu
        private static double MANUAL_POROSITY = 0.0; // Manuel porosite değeri (%)

        // Global değişkenler düzgün kapatma için
        private static BaslerCamera baslerCamera;
        private static OpcDaClient _opcClient;
        private static IOpcGroup _dataGroup;
        private static bool isShuttingDown = false;

        static void Main(string[] args)
        {
            // Pencere adı sabiti
            const string windowName = "LINEXT Professional Measurement System";

            int treadIndex = 0;
            double[] meanTreadArray = default;
            // Yeni değişken: toplam ölçüm sayısını takip etmek için
            int measurementCount = 0;

            // Porosite ortalama hesaplama için değişkenler
            double meanPorosity = 0.0;
            int porosityMeasurementCount = 0;

            // Flag to track if insufficient contours error was already shown
            bool insufficientContoursErrorShown = false;

            string connectionString = "DB";

            // ParameterManager'ı auto-update ile başlat
            ParameterManager.Initialize(connectionString, enableAutoUpdate: true);
            ParameterHub.Init(ParameterManager.Instance);

            AUTO_MODE = ParameterHub.Current.GetValue<bool>("T1N2", "CONFIG", "AUTO_MODE");
            MANUAL_WORKORDER_ID = ParameterHub.Current.GetValue<string>("T1N2", "MANUAL", "WORKORDER_ID");
            MANUAL_PRODUCT_CODE = ParameterHub.Current.GetValue<string>("T1N2", "MANUAL", "PRODUCT_CODE");
            MANUAL_POROSITY = ParameterHub.Current.GetValue<double>("T1N2", "MANUAL", "POROSITY");

            baslerCamera = new BaslerCamera();
            _opcClient = new OpcDaClient();
            _dataGroup = null;

            try
            {
                // Console event handler for graceful shutdown (Ctrl+C)
                Console.CancelKeyPress += (sender, e) => {
                    e.Cancel = true;
                    isShuttingDown = true;
                    Logging.LogWithTimestamp("Shutdown requested via Console...");
                };

                // Connect to OPC server
                var result = Task.Run(() => _opcClient.ConnectAsync("RSLinx OPC Server", "T1N2_PC01")).Result;

                if (!result)
                {
                    string errorMsg = "Failed to connect to OPC server";
                    Logging.LogWithTimestamp(errorMsg);
                    ShowResults.AddError(errorMsg);
                    return;
                }

                // Create a group with subscription enabled
                _dataGroup = _opcClient.CreateGroup("ProcessData", updateRate: 500);

                // Ensure the group is active and subscribed for real-time updates
                _dataGroup.IsActive = true;
                _dataGroup.IsSubscribed = true;

                // Add both tags to monitor
                var tagsToMonitor = new string[]
                {
                    weightDiff,
                    weightReal
                };

                var items = Task.Run(() => _dataGroup.AddItemsAsync(tagsToMonitor)).Result;

                // Read initial values and store in dictionary
                var initialValues = Task.Run(() => _dataGroup.ReadItemsAsync(tagsToMonitor)).Result;
                foreach (var kvp in initialValues)
                {
                    opcValues[kvp.Key] = kvp.Value;
                    Logging.LogWithTimestamp($"Initial OPC value for {kvp.Key}: {kvp.Value}");
                }

                // Subscribe to data change events
                _dataGroup.DataChanged += OnOpcDataChanged;

                // Initialize Basler cameras
                try
                {
                    Logging.LogWithTimestamp("Initializing Basler cameras with default settings...");
                    baslerCamera.DiscoverAndConfigureCameras();
                }
                catch (Exception ex)
                {
                    string errorMsg = $"Camera initialization failed: {ex.Message}";
                    Logging.LogWithTimestamp(errorMsg);
                    ShowResults.AddError(errorMsg);
                    throw;
                }

                // Initialize work order tracking variables
                string currentWorkorderId = "";
                string currentProductCode = "";

                // Variables for profile specifications
                string profileCode = "";
                int specType = 0;
                double porosity = 0;
                double treadWidth = 0;
                double treadArea = 0;
                List<Segment> segments = new List<Segment>();
                double baseHeight = 0;
                Point[] segmentPoints = null;
                double[] slopeFactors = null;

                // Create empty/dummy data for startup display
                var startupMeasurementData = new MeasurementData
                {
                    SegmentNumbers = new int[0],
                    SpecValues = new double[0],
                    ActualValues = new double[0],
                    DifferenceValues = new double[0],
                    Status = new int[0],
                    Porosity = 0,
                    Width = 0,
                    Area = 0,
                    WeightRatio = 0,
                    WorkOrderId = currentWorkorderId ?? "Waiting...",
                    ProductCode = currentProductCode ?? "Waiting...",
                    ProfileCode = profileCode ?? "N/A",
                    Tolerance = ProcessParameters.tolerance,
                    AutoMode = AUTO_MODE,
                    MeasurementCount = 0,
                    ErrorMessages = new List<string> { "[INFO] System starting up..." },

                    // NEW: Initialize contour data
                    TopContourLength = 0,
                    BottomContourLength = 0,
                    ContourDifference = 0,
                    SpecDeviation = 0,
                    InsufficientContours = false,

                    // NEW: Initialize empty OPC values
                    OpcValues = new Dictionary<string, object>(),

                    // NEW: Initialize connection statuses
                    CameraConnected = false,
                    OpcConnected = false,
                    DatabaseConnected = false
                };

                // Create empty gray image for startup
                var emptyImage = new Image<Gray, byte>(Constants.screenHorizontalPx, 200, new Gray(50));

                // Empty timings
                var startupTimings = new ConcurrentDictionary<string, long>();
                startupTimings.AddOrUpdate("System Status", 0, (key, oldValue) => 0);
                startupTimings.AddOrUpdate("Waiting for images", 0, (key, oldValue) => 0);

                // Display startup screen
                Image<Bgr, byte> startupScreen = ShowResults.DisplayResult(
                    emptyImage,
                    startupTimings,
                    new Point[0],  // Empty spec points
                    1.0,           // Default scale
                    startupMeasurementData
                );

                // Create and show window - TAM EKRAN MOD
                CvInvoke.NamedWindow(windowName, 0);
                CvInvoke.SetWindowProperty(windowName, 0, 1);
                CvInvoke.Imshow(windowName, startupScreen);
                CvInvoke.WaitKey(1);  // Brief wait to ensure window appears

                Logging.LogWithTimestamp("Startup screen displayed in fullscreen. System ready.");
                ShowResults.AddError("[INFO] System initialized. Press ESC to exit.");

                // Manuel mod kontrolü ve başlangıç ayarları
                if (!AUTO_MODE)
                {
                    Logging.LogWithTimestamp("=== MANUEL MOD AKTIF ===");
                    Logging.LogWithTimestamp($"Manuel İş Emri ID: {MANUAL_WORKORDER_ID}");
                    Logging.LogWithTimestamp($"Manuel Ürün Kodu: {MANUAL_PRODUCT_CODE}");
                    Logging.LogWithTimestamp($"Manuel Porosite: {MANUAL_POROSITY}%");

                    // Manuel değerleri ayarla
                    currentWorkorderId = MANUAL_WORKORDER_ID;
                    currentProductCode = MANUAL_PRODUCT_CODE;
                    porosity = MANUAL_POROSITY;

                    // Manuel değerlerle profil spesifikasyonlarını yükle
                    (profileCode, specType, treadWidth, treadArea) = ContourSpecs.GetProfileCode(currentProductCode);
                    (segments, baseHeight) = ContourSpecs.LoadSegments(profileCode, specType, porosity);
                    segmentPoints = segments.Select(s => new Point((int)(s.specPointXmm * 1000), (int)(s.specPointYmm * 1000))).ToArray();
                    slopeFactors = ContourSpecs.CalculateSlopeFactors(segments, Constants.cameraHorizontalPx);

                    // Porosite ortalama başlangıç değerlerini ayarla
                    meanPorosity = MANUAL_POROSITY;
                    porosityMeasurementCount = 1;

                    Logging.LogWithTimestamp($"Manuel modda profil yüklendi: {profileCode}");
                }
                else
                {
                    Logging.LogWithTimestamp("=== OTOMATİK MOD AKTIF ===");
                    Logging.LogWithTimestamp("İş emri değişiklikleri otomatik olarak izlenecek");
                }

                // Timer for periodic work order checking (sadece otomatik modda kullanılacak)
                Stopwatch workOrderCheckTimer = new Stopwatch();
                workOrderCheckTimer.Start();
                int checkIntervalMs = 5000; // Check every 5 seconds

                // Main processing loop
                while (!isShuttingDown)
                {
                    // ESC tuşu kontrolü - her döngüde kontrol et
                    int key = CvInvoke.WaitKey(1);
                    if (key == 27) // ESC key
                    {
                        Logging.LogWithTimestamp("ESC key pressed. Initiating graceful shutdown...");
                        isShuttingDown = true;
                        break;
                    }

                    AUTO_MODE = ParameterHub.Current.GetValue<bool>("T1N2", "CONFIG", "AUTO_MODE");
                    MANUAL_WORKORDER_ID = ParameterHub.Current.GetValue<string>("T1N2", "MANUAL", "WORKORDER_ID");
                    MANUAL_PRODUCT_CODE = ParameterHub.Current.GetValue<string>("T1N2", "MANUAL", "PRODUCT_CODE");
                    MANUAL_POROSITY = ParameterHub.Current.GetValue<double>("T1N2", "MANUAL", "POROSITY");

                    int weightDiffValue = GetOpcValue<int>(weightDiff);
                    int weightRealValue = GetOpcValue<int>(weightReal);

                    double weightRatio = (double)weightDiffValue / (double)(weightRealValue - weightDiffValue);

                    // Periodic check for work order changes (SADECE OTOMATİK MODDA)
                    if (AUTO_MODE && workOrderCheckTimer.ElapsedMilliseconds >= checkIntervalMs)
                    {
                        workOrderCheckTimer.Restart();

                        // Get the current active work order from the system
                        (string newWorkorderId, string newProductCode) = ContourSpecs.ActiveProductCode(ProcessParameters.machine);

                        // Check if work order has changed
                        if (newWorkorderId != currentWorkorderId || newProductCode != currentProductCode)
                        {
                            string changeMsg = $"Work order changed: {currentWorkorderId} -> {newWorkorderId}";
                            Logging.LogWithTimestamp(changeMsg);
                            ShowResults.AddError($"[INFO] {changeMsg}");

                            // Update current work order tracking
                            currentWorkorderId = newWorkorderId;
                            currentProductCode = newProductCode;

                            // Load new profile specifications
                            (profileCode, specType, treadWidth, treadArea) = ContourSpecs.GetProfileCode(currentProductCode);
                            (segments, baseHeight) = ContourSpecs.LoadSegments(profileCode, specType, porosity);
                            segmentPoints = segments.Select(s => new Point((int)(s.specPointXmm * 1000), (int)(s.specPointYmm * 1000))).ToArray();
                            slopeFactors = ContourSpecs.CalculateSlopeFactors(segments, Constants.cameraHorizontalPx);

                            // Reset measurement tracking
                            treadIndex = 0;
                            meanTreadArray = default;
                            // Ölçüm sayacını sıfırla
                            measurementCount = 0;

                            // Porosite ortalama sayaçlarını sıfırla
                            meanPorosity = 0.0;
                            porosityMeasurementCount = 0;

                            // Reset error flag when work order changes
                            insufficientContoursErrorShown = false;

                            Logging.LogWithTimestamp($"Loaded new specifications for profile: {profileCode}");
                        }
                    }

                    // Skip the first iteration if work order info is not initialized
                    if (string.IsNullOrEmpty(currentWorkorderId) || segmentPoints == null)
                    {
                        if (AUTO_MODE)
                        {
                            continue;
                        }
                        else
                        {
                            string errorMsg = "Manuel modda profil bilgileri eksik!";
                            Logging.LogWithTimestamp(errorMsg);
                            ShowResults.AddError(errorMsg);
                            continue;
                        }
                    }

                    // Capture images
                    Image<Gray, byte>[] capturedImages = baslerCamera.GrabFramesFromAllCameras();

                    // Check for null images
                    if (capturedImages[0] == null || capturedImages[1] == null)
                    {
                        string errorMsg = "Error: One or both images are empty or invalid.";
                        Logging.LogWithTimestamp(errorMsg);
                        ShowResults.AddError(errorMsg);

                        // OPSİYONEL: Bekleme ekranı göster
                        var waitingData = new MeasurementData
                        {
                            SegmentNumbers = segments?.Select(s => s.segmentNo).ToArray() ?? new int[0],
                            SpecValues = segments?.Select(s => s.specPointYmm).ToArray() ?? new double[0],
                            ActualValues = new double[0],
                            DifferenceValues = new double[0],
                            Status = new int[0],
                            Porosity = porosity,
                            Width = 0,
                            Area = 0,
                            WeightRatio = weightRatio,
                            WorkOrderId = currentWorkorderId ?? "No Work Order",
                            ProductCode = currentProductCode ?? "No Product",
                            ProfileCode = profileCode ?? "N/A",
                            Tolerance = ProcessParameters.tolerance,
                            AutoMode = AUTO_MODE,
                            MeasurementCount = measurementCount,
                            HasAveraged = false,
                            MeanError = 0,
                            ErrorMessages = new List<string> { errorMsg }
                        };

                        var emptyGray = new Image<Gray, byte>(100, 100, new Gray(30));
                        var waitingTimings = new ConcurrentDictionary<string, long>();
                        waitingTimings.AddOrUpdate("Waiting for valid images", 0, (key, oldValue) => 0);

                        Image<Bgr, byte> waitingScreen = ShowResults.DisplayResult(
                            emptyGray,
                            waitingTimings,
                            segmentPoints ?? new Point[0],
                            1.0,
                            waitingData
                        );

                        CvInvoke.Imshow(windowName, waitingScreen);
                        continue;
                    }

                    // Changed from Dictionary to ConcurrentDictionary
                    var timings = new ConcurrentDictionary<string, long>();
                    Stopwatch swTotal = Stopwatch.StartNew();

                    try
                    {
                        // Parallel image processing
                        Stopwatch sw = Stopwatch.StartNew();
                        var processedImages = Task.Run(() => ImagePreProcess.ProcessImagesParallel(capturedImages[0], capturedImages[1], ImageParameters.kernelEllipse, slopeFactors, timings)).Result;
                        timings.AddOrUpdate("ProcessImagesParallel", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                        // Parallel laser vision processing
                        sw.Restart();
                        var laserVisionImages = Task.Run(() => ImagePreProcess.LaserVisionParallel(processedImages.Item1, processedImages.Item2, timings)).Result;
                        timings.AddOrUpdate("LaserVisionImagesParallel", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                        // Parallel contour processing
                        sw.Restart();
                        var contours = Task.Run(() => ImagePreProcess.ProcessContoursParallel(laserVisionImages.Item1, laserVisionImages.Item2, Constants.filterWindowHorizontal, timings)).Result;
                        timings.AddOrUpdate("ProcessContoursParallel", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                        if (contours.Item1.Length < Constants.contourDetectPx || contours.Item2.Length < Constants.contourDetectPx)
                        {
                            // Only show the error message once
                            if (!insufficientContoursErrorShown)
                            {
                                string errorMsg = "Error: Insufficient contours detected.";
                                //Logging.LogWithTimestamp(errorMsg);
                                ShowResults.AddError(errorMsg);
                                insufficientContoursErrorShown = true;
                            }

                            // Create error measurement data for display
                            var errorMeasurementData = new MeasurementData
                            {
                                SegmentNumbers = segments?.Select(s => s.segmentNo).ToArray() ?? new int[0],
                                SpecValues = segments?.Select(s => s.specPointYmm).ToArray() ?? new double[0],
                                ActualValues = new double[0],
                                DifferenceValues = new double[0],
                                Status = new int[0],
                                Porosity = porosity,
                                Width = 0,
                                Area = 0,
                                WeightRatio = weightRatio,
                                WorkOrderId = currentWorkorderId ?? "No Work Order",
                                ProductCode = currentProductCode ?? "No Product",
                                ProfileCode = profileCode ?? "N/A",
                                Tolerance = ProcessParameters.tolerance,
                                AutoMode = AUTO_MODE,
                                MeasurementCount = measurementCount,
                                HasAveraged = false,
                                MeanError = 0,
                                ErrorMessages = new List<string> { "Insufficient contours detected" },

                                // Contour information
                                TopContourLength = contours.Item1?.Length ?? 0,
                                BottomContourLength = contours.Item2?.Length ?? 0,
                                ContourDifference = 0,
                                InsufficientContours = true, // Mark as insufficient

                                // OPC values
                                OpcValues = opcValues.ToDictionary(kvp => kvp.Key, kvp => kvp.Value),

                                // Connection statuses
                                CameraConnected = true,
                                OpcConnected = _opcClient != null && _dataGroup != null,
                                DatabaseConnected = true
                            };

                            // Display error screen
                            var emptyGray = new Image<Gray, byte>(100, 100, new Gray(30));
                            Image<Bgr, byte> errorScreen = ShowResults.DisplayResult(
                                emptyGray,
                                timings,
                                segmentPoints ?? new Point[0],
                                1.0,
                                errorMeasurementData
                            );

                            CvInvoke.Imshow(windowName, errorScreen);
                            continue;
                        }

                        // Process tread array
                        sw.Restart();
                        double[] treadArray = ArrayOperations.SubtractArrays(contours.Item1, contours.Item2);
                        double[] filteredTreadArray = ArrayOperations.ApplyGaussianFilter(treadArray, Constants.filterWindowHorizontal);

                        // Track whether averaging occurred
                        bool hasAveraged = false;

                        // Threshold for differences
                        double differenceThreshold = 1.0;

                        if (treadIndex == 0)
                        {
                            // First array direct assignment
                            meanTreadArray = filteredTreadArray;
                            measurementCount = 1; // İlk ölçüm
                            hasAveraged = true;
                        }
                        else
                        {
                            // Resize meanTreadArray if dimensions differ
                            ArrayOperations.ScaleArray(ref meanTreadArray, filteredTreadArray.Length);

                            // Calculate difference between arrays
                            double distance = ArrayOperations.CalculateArrayDifference(meanTreadArray, filteredTreadArray);

                            if (distance > differenceThreshold)
                            {
                                // Difference too large, keep meanTreadArray unchanged
                                // Console debug line was already commented out
                            }
                            else
                            {
                                // Acceptable difference, calculate cumulative average of all measurements
                                // İki ölçümün ortalaması yerine toplam kümülatif ortalama hesaplanıyor
                                measurementCount++; // Ölçüm sayacını artır

                                for (int i = 0; i < filteredTreadArray.Length; i++)
                                {
                                    // Kümülatif ortalama hesaplama: 
                                    // yeni_ortalama = eski_ortalama + (yeni_değer - eski_ortalama) / ölçüm_sayısı
                                    meanTreadArray[i] = Math.Round(meanTreadArray[i] + (filteredTreadArray[i] - meanTreadArray[i]) / measurementCount, 3);
                                }
                                hasAveraged = true;
                            }
                        }
                        treadIndex++;

                        timings.AddOrUpdate("Tread Array Processing", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                        // Scale and convert results
                        sw.Restart();
                        double scale = ShowResults.CalculateScalingFactor(filteredTreadArray, Constants.screenHorizontalPx, Constants.screenVerticalPx);
                        int[] scaledResultArray = ArrayOperations.ScaleResultArray(filteredTreadArray, scale);
                        var arrayImage = ArrayOperations.ConvertArrayToGrayImage(scaledResultArray);

                        timings.AddOrUpdate("Scaling & Conversion", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                        // Create measurement data object for display
                        var measurementData = new MeasurementData
                        {
                            SegmentNumbers = segments?.Select(s => s.segmentNo).ToArray() ?? new int[0],
                            SpecValues = segments?.Select(s => s.specPointYmm).ToArray() ?? new double[0],
                            ActualValues = new double[0],
                            DifferenceValues = new double[0],
                            Status = new int[0],
                            Porosity = porosity,
                            Width = meanTreadArray != null ? meanTreadArray.Length * Constants.horizontalPxToMm / 2 : 0,
                            Area = meanTreadArray != null ? ArrayOperations.GetArea(meanTreadArray) : 0,
                            WeightRatio = weightRatio,
                            WorkOrderId = currentWorkorderId ?? "",
                            ProductCode = currentProductCode ?? "",
                            ProfileCode = profileCode ?? "",
                            Tolerance = ProcessParameters.tolerance,
                            AutoMode = AUTO_MODE,
                            MeasurementCount = measurementCount,
                            HasAveraged = hasAveraged,
                            MeanError = 0,
                            ErrorMessages = new List<string>(),

                            // NEW: Add contour information
                            TopContourLength = contours.Item1?.Length ?? 0,
                            BottomContourLength = contours.Item2?.Length ?? 0,
                            ContourDifference = (contours.Item1?.Length ?? 0) - (contours.Item2?.Length ?? 0),
                            InsufficientContours = false, // Set to false since we have valid contours

                            // NEW: Add OPC values (copy current values from dictionary)
                            OpcValues = opcValues.ToDictionary(kvp => kvp.Key, kvp => kvp.Value),

                            // NEW: Add connection statuses
                            CameraConnected = true, // We're getting images so cameras must be connected
                            OpcConnected = _opcClient != null && _dataGroup != null,
                            DatabaseConnected = true // Assume connected if we're running
                        };

                        // Calculate spec deviation if we have data
                        if (meanTreadArray != null && segments != null)
                        {
                            double[] values = ContourSpecs.GetSegmentsValues(segments, meanTreadArray);
                            double[] specValues = segments.Select(s => s.specPointYmm).ToArray();
                            double totalDeviation = 0;
                            int count = 0;

                            for (int i = 0; i < Math.Min(values.Length, specValues.Length); i++)
                            {
                                totalDeviation += Math.Abs(values[i] - specValues[i]);
                                count++;
                            }

                            if (count > 0)
                            {
                                measurementData.SpecDeviation = totalDeviation / count;
                            }
                        }

                        // If we have segment data, calculate actual values for real-time display
                        if (segments != null && meanTreadArray != null)
                        {
                            double[] values = ContourSpecs.GetSegmentsValues(segments, meanTreadArray);
                            double[] specValues = segments.Select(s => s.specPointYmm).ToArray();
                            double[] differenceValues = new double[specValues.Length];
                            int[] status = new int[differenceValues.Length];

                            // Calculate differences and status
                            for (int i = 0; i < differenceValues.Length; i++)
                            {
                                differenceValues[i] = values[i] - specValues[i];
                                double difference = Math.Abs(differenceValues[i]);

                                if (difference < ProcessParameters.tolerance)
                                {
                                    status[i] = 0; // OK - within tolerance
                                }
                                else
                                {
                                    status[i] = 2; // NOK - outside tolerance
                                }
                            }

                            // Update measurement data with calculated values
                            measurementData.ActualValues = values;
                            measurementData.DifferenceValues = differenceValues;
                            measurementData.Status = status;
                        }

                        if (treadIndex >= ProcessParameters.lineSpeed * ProcessParameters.treadLength)
                        {
                            // Only save if averaging occurred
                            if (hasAveraged)
                            {
                                // Extracting segment data
                                sw.Restart();
                                int[] segmentNumbers = segments.Select(s => s.segmentNo).ToArray();
                                double[] specValues = segments.Select(s => s.specPointYmm).ToArray();

                                double[] values = ContourSpecs.GetSegmentsValues(segments, meanTreadArray);
                                double width = meanTreadArray.Length * Constants.horizontalPxToMm / 2;
                                double area = ArrayOperations.GetArea(meanTreadArray);

                                // Calculate porosity
                                double calculatedPorosity = Math.Round(((((area - treadArea) / treadArea) / 2) * (1 - weightRatio)) * 100, 2);

                                // Manuel modda porosite güncellemesi farklı yapılacak
                                if (!AUTO_MODE)
                                {
                                    // Manuel modda sabit porosite değerini kullan
                                    porosity = MANUAL_POROSITY;
                                    Logging.LogWithTimestamp($"Manuel mod: Hesaplanan porosite: {calculatedPorosity}%, Manuel porosite: {porosity}% kullanılıyor");
                                }
                                else
                                {
                                    // Otomatik modda yumuşak geçişli porosite hesaplama
                                    if (calculatedPorosity != 0)
                                    {
                                        if (porosityMeasurementCount == 0)
                                        {
                                            // İlk porosite değeri
                                            meanPorosity = calculatedPorosity;
                                            porosityMeasurementCount = 1;
                                            porosity = meanPorosity;

                                            Logging.LogWithTimestamp($"İlk porosite değeri: {porosity}%");
                                        }
                                        else
                                        {
                                            // Kümülatif ortalama ile yumuşak porosite güncellemesi
                                            porosityMeasurementCount++;
                                            double oldMeanPorosity = meanPorosity;
                                            meanPorosity = Math.Round(meanPorosity + (calculatedPorosity - meanPorosity) / porosityMeasurementCount, 3);

                                            // Ortalama porosite değişimi kontrol et
                                            double porosityChangeThreshold = 0.5; // %0.5 ortalama değişim eşiği
                                            bool needReload = Math.Abs(meanPorosity - porosity) > porosityChangeThreshold;

                                            if (needReload)
                                            {
                                                string porosityMsg = $"Porosity adjusted: {porosity:F2}% -> {meanPorosity:F2}% (Count: {porosityMeasurementCount})";
                                                Logging.LogWithTimestamp(porosityMsg);

                                                // Önemli değişiklikleri göster
                                                if (Math.Abs(meanPorosity - porosity) > 1.0)
                                                {
                                                    ShowResults.AddError($"[INFO] {porosityMsg}");
                                                }

                                                // Ortalama porosite değerini kullan
                                                porosity = meanPorosity;

                                                // Segment'leri yeniden yükle
                                                (segments, baseHeight) = ContourSpecs.LoadSegments(profileCode, specType, porosity);

                                                // Segment ilgili değişkenleri güncelle
                                                segmentPoints = segments.Select(s => new Point((int)(s.specPointXmm * 1000), (int)(s.specPointYmm * 1000))).ToArray();
                                                slopeFactors = ContourSpecs.CalculateSlopeFactors(segments, Constants.cameraHorizontalPx);

                                                // Segment verilerini yeniden hesapla
                                                segmentNumbers = segments.Select(s => s.segmentNo).ToArray();
                                                specValues = segments.Select(s => s.specPointYmm).ToArray();
                                                values = ContourSpecs.GetSegmentsValues(segments, meanTreadArray);

                                                Logging.LogWithTimestamp($"Segment'ler ortalama porosite ile yeniden yüklendi: {porosity}%");
                                            }
                                            else
                                            {
                                                // Ortalama porosite değerini güncelle ama segment'leri yeniden yükleme
                                                porosity = meanPorosity;
                                                Logging.LogWithTimestamp($"Yumuşak porosite güncellemesi: {oldMeanPorosity}% -> {meanPorosity}% (Ölçüm: {porosityMeasurementCount})");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // Hesaplanan porosite 0, mevcut ortalama değeri kullan
                                        if (porosityMeasurementCount > 0)
                                        {
                                            porosity = meanPorosity;
                                            Logging.LogWithTimestamp($"Hesaplanan porosite 0, ortalama porosite kullanılıyor: {porosity}%");
                                        }
                                        else
                                        {
                                            porosity = 0;
                                            Logging.LogWithTimestamp("Porosite is 0%, using default segments");
                                        }
                                    }
                                }

                                // Calculate differences
                                double[] differenceValues = new double[specValues.Length];
                                int[] status = new int[differenceValues.Length];

                                // Calculate status based on tolerance
                                for (int i = 0; i < differenceValues.Length; i++)
                                {
                                    differenceValues[i] = values[i] - specValues[i];
                                    double difference = Math.Abs(differenceValues[i]);

                                    if (difference < ProcessParameters.tolerance)
                                    {
                                        status[i] = 0; // Less than tolerance
                                    }
                                    else if (difference > ProcessParameters.tolerance)
                                    {
                                        status[i] = 2; // Greater than tolerance
                                    }
                                    else
                                    {
                                        status[i] = 1; // Equal to tolerance
                                    }
                                }

                                // Save results to database
                                ContourSpecs.InsertWorkOrderDetails(
                                    ProcessParameters.machine,
                                    currentWorkorderId,
                                    currentProductCode,
                                    profileCode,
                                    width,
                                    porosity,
                                    ProcessParameters.tolerance,
                                    segmentNumbers,
                                    specValues,
                                    values,
                                    differenceValues,
                                    status
                                );

                                timings.AddOrUpdate("Inserting Results", sw.ElapsedMilliseconds, (key, oldValue) => sw.ElapsedMilliseconds);

                                // Log results
                                string modeText = AUTO_MODE ? "AUTO" : "MANUAL";
                                if (AUTO_MODE && porosityMeasurementCount > 0)
                                {
                                    Logging.LogWithTimestamp($"[{modeText}] Results saved - Ortalama Porosite: {meanPorosity:F2}% (Ölçüm: {porosityMeasurementCount}), Kullanılan: {porosity:F2}%, Width: {width:F2}mm, WeightRatio: {weightRatio:F4}");
                                }
                                else
                                {
                                    Logging.LogWithTimestamp($"[{modeText}] Results saved - Porosity: {porosity:F2}%, Width: {width:F2}mm, WeightRatio: {weightRatio:F4}");
                                }
                            }
                            else
                            {
                                // No averaging performed, skip data save
                            }

                            // Reset for next measurement cycle
                            treadIndex = 0;
                            measurementCount = 0;
                        }

                        // Save and display results
                        swTotal.Stop();
                        timings.AddOrUpdate("Total Execution Time", swTotal.ElapsedMilliseconds, (key, oldValue) => swTotal.ElapsedMilliseconds);

                        // Display the professional result screen
                        Image<Bgr, byte> showImage = ShowResults.DisplayResult(
                            arrayImage,
                            timings,
                            segmentPoints,
                            scale,
                            measurementData
                        );

                        // Show in fullscreen
                        CvInvoke.Imshow(windowName, showImage);
                    }
                    catch (Exception ex)
                    {
                        string errorMsg = $"Processing error: {ex.Message}";
                        SaveResults.SaveImage(capturedImages[0], capturedImages[1]);
                        Logging.LogWithTimestamp(errorMsg);

                        // Add error to static queue
                        ShowResults.AddError(errorMsg);
                    }
                }

                Logging.LogWithTimestamp("Main processing loop ended. Beginning shutdown sequence...");
            }
            catch (Exception ex)
            {
                string errorMsg = $"System error: {ex.Message}";
                Logging.LogWithTimestamp(errorMsg);
                ShowResults.AddError(errorMsg);
            }
            finally
            {
                // Graceful cleanup sequence
                Logging.LogWithTimestamp("Starting cleanup sequence...");

                // Cleanup
                ParameterManager.Shutdown();

                try
                {
                    // Close OpenCV window first
                    CvInvoke.DestroyWindow(windowName);
                    CvInvoke.DestroyAllWindows();
                    Logging.LogWithTimestamp("OpenCV windows closed successfully.");
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error closing OpenCV windows: {ex.Message}");
                }

                try
                {
                    // Cleanup OPC connections
                    if (_dataGroup != null)
                    {
                        Logging.LogWithTimestamp("Unsubscribing from OPC data changes...");
                        _dataGroup.DataChanged -= OnOpcDataChanged;

                        Logging.LogWithTimestamp("Disposing OPC group...");
                        _dataGroup.Dispose();
                        _dataGroup = null;
                    }
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error disposing OPC group: {ex.Message}");
                }

                try
                {
                    if (_opcClient != null)
                    {
                        Logging.LogWithTimestamp("Disconnecting OPC client...");
                        _opcClient.Dispose();
                        _opcClient = null;
                    }
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error disposing OPC client: {ex.Message}");
                }

                try
                {
                    // Close camera connections
                    if (baslerCamera != null)
                    {
                        Logging.LogWithTimestamp("Closing camera connections...");
                        baslerCamera.CloseAllCameras();
                    }
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Error closing cameras: {ex.Message}");
                }

                Logging.LogWithTimestamp("System shutdown completed successfully.");
            }
        }

        // Event handler for OPC data changes
        private static void OnOpcDataChanged(object sender, OpcDataChangedEventArgs e)
        {
            // Don't process changes during shutdown
            if (isShuttingDown)
                return;

            foreach (var change in e.Changes)
            {
                // Update the value in dictionary
                opcValues[change.ItemId] = change.Value;

                // Handle specific tag changes
                switch (change.ItemId)
                {
                    case weightDiff:
                        HandleWeightDiffChange(change.Value);
                        break;

                    case weightReal:
                        HandleWeightRealChange(change.Value);
                        break;
                }
            }
        }

        // Handler for N604[73] changes
        private static void HandleWeightDiffChange(object value)
        {
            if (isShuttingDown)
                return;

            try
            {
                int intValue = Convert.ToInt32(value);

                // Add your specific logic for N604[73] here
                if (intValue == 0)
                {
                    Logging.LogWithTimestamp("N604[73]: System stopped");
                }
                else if (intValue == 1)
                {
                    Logging.LogWithTimestamp("N604[73]: System running");
                }
                else if (intValue > 100)
                {
                    Logging.LogWithTimestamp($"N604[73]: High value detected: {intValue}");
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error handling N604[73] change: {ex.Message}");
            }
        }

        // Handler for N604[82] changes
        private static void HandleWeightRealChange(object value)
        {
            if (isShuttingDown)
                return;

            try
            {
                int intValue = Convert.ToInt32(value);

                // Add your specific logic for N604[82] here
                if (intValue == 0)
                {
                    Logging.LogWithTimestamp("N604[82]: Idle state");
                }
                else if (intValue == 1)
                {
                    Logging.LogWithTimestamp("N604[82]: Active state");
                }
                else if (intValue == 2)
                {
                    Logging.LogWithTimestamp("N604[82]: Error state");
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error handling N604[82] change: {ex.Message}");
            }
        }

        // Helper method to safely get OPC value
        private static T GetOpcValue<T>(string tagName, T defaultValue = default(T))
        {
            if (opcValues.TryGetValue(tagName, out object value))
            {
                try
                {
                    return (T)Convert.ChangeType(value, typeof(T));
                }
                catch
                {
                    return defaultValue;
                }
            }
            return defaultValue;
        }
    }
}