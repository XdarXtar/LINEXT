using LINEXT.Conclusion;
using LINEXT.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using static LINEXT.LaserVisionSystem.LaserCameraProjection;

namespace LINEXT
{
    public class LinextParameters
    {
        private static readonly string connectionString = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=your_oracle_host)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=your_service)));User Id=your_user;Password=your_password;";
        private static Timer updateTimer;
        private static readonly object lockObject = new object();

        // Update interval in milliseconds (e.g., 30 seconds)
        private const int UPDATE_INTERVAL_MS = 30000;

        // Parameter cache to detect changes
        private static VisionParameterSet cachedParameters = null;

        public class VisionParameterSet
        {
            // Top Setup Parameters
            public double TopSetupPaddingMm { get; set; }
            public double TopSetupLaserRatioMm { get; set; }

            // Bottom Setup Parameters
            public double BottomSetupPaddingMm { get; set; }
            public double BottomSetupLaserRatioMm { get; set; }

            // Camera Top Position & Angles
            public Point3d CameraPositionTopMm { get; set; }
            public Point3d CameraAnglesTop { get; set; }

            // Laser Top Position & Angles
            public Point3d LaserPositionTopMm { get; set; }
            public Point3d LaserAnglesTop { get; set; }

            // Camera Bottom Position & Angles
            public Point3d CameraPositionBottomMm { get; set; }
            public Point3d CameraAnglesBottom { get; set; }

            // Laser Bottom Position & Angles
            public Point3d LaserPositionBottomMm { get; set; }
            public Point3d LaserAnglesBottom { get; set; }

            // ROI Parameters
            public Rectangle InputTopROI { get; set; }
            public Rectangle InputBottomROI { get; set; }

            // Check if parameters have changed
            public bool HasChanged(VisionParameterSet other)
            {
                if (other == null) return true;

                return TopSetupPaddingMm != other.TopSetupPaddingMm ||
                       TopSetupLaserRatioMm != other.TopSetupLaserRatioMm ||
                       BottomSetupPaddingMm != other.BottomSetupPaddingMm ||
                       BottomSetupLaserRatioMm != other.BottomSetupLaserRatioMm ||
                       !CameraPositionTopMm.Equals(other.CameraPositionTopMm) ||
                       !CameraAnglesTop.Equals(other.CameraAnglesTop) ||
                       !LaserPositionTopMm.Equals(other.LaserPositionTopMm) ||
                       !LaserAnglesTop.Equals(other.LaserAnglesTop) ||
                       !CameraPositionBottomMm.Equals(other.CameraPositionBottomMm) ||
                       !CameraAnglesBottom.Equals(other.CameraAnglesBottom) ||
                       !LaserPositionBottomMm.Equals(other.LaserPositionBottomMm) ||
                       !LaserAnglesBottom.Equals(other.LaserAnglesBottom) ||
                       !InputTopROI.Equals(other.InputTopROI) ||
                       !InputBottomROI.Equals(other.InputBottomROI);
            }
        }

        /// <summary>
        /// Initialize the database connection and start periodic updates
        /// </summary>
        public static async Task<bool> InitializeAsync(string machine)
        {
            try
            {
                // Load initial parameters
                var initialParams = await LoadParametersFromDatabase(machine);
                if (initialParams != null)
                {
                    UpdateVisionParameters(initialParams);
                    cachedParameters = initialParams;

                    // Start periodic update timer
                    updateTimer = new Timer(
                        async (state) => await UpdateParametersCallback(state),
                        machine,
                        UPDATE_INTERVAL_MS,
                        UPDATE_INTERVAL_MS
                    );

                    Logging.LogWithTimestamp($"Vision parameters initialized from database for machine: {machine}");
                    return true;
                }
                else
                {
                    Logging.LogWithTimestamp("Failed to load initial parameters from database, using defaults");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error initializing vision parameters from database: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Timer callback for periodic parameter updates
        /// </summary>
        private static async Task UpdateParametersCallback(object state)
        {
            string machine = state as string;
            if (string.IsNullOrEmpty(machine)) return;

            try
            {
                var newParams = await LoadParametersFromDatabase(machine);
                if (newParams != null)
                {
                    lock (lockObject)
                    {
                        if (newParams.HasChanged(cachedParameters))
                        {
                            Logging.LogWithTimestamp("Vision parameters changed in database, updating...");
                            UpdateVisionParameters(newParams);
                            cachedParameters = newParams;

                            // Log specific changes
                            LogParameterChanges(cachedParameters, newParams);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error updating parameters from database: {ex.Message}");
            }
        }

        /// <summary>
        /// Load parameters from Oracle database
        /// </summary>
        private static async Task<VisionParameterSet> LoadParametersFromDatabase(string machine)
        {
            VisionParameterSet parameters = new VisionParameterSet();

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT 
                            PARAMETER_NAME,
                            PARAMETER_VALUE,
                            PARAMETER_TYPE,
                            PARAMETER_GROUP
                        FROM LINEXT_PARAMETERS
                        WHERE MACHINE_ID = :machine
                        AND IS_ACTIVE = 1
                        ORDER BY PARAMETER_GROUP, PARAMETER_NAME";

                    using (OracleCommand command = new OracleCommand(query, connection))
                    {
                        command.Parameters.Add(new OracleParameter("machine", machine));

                        using (OracleDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string paramName = reader["PARAMETER_NAME"].ToString();
                                string paramValue = reader["PARAMETER_VALUE"].ToString();
                                string paramType = reader["PARAMETER_TYPE"].ToString();
                                string paramGroup = reader["PARAMETER_GROUP"].ToString();

                                // Parse parameters based on name and group
                                ParseParameter(parameters, paramGroup, paramName, paramValue);
                            }
                        }
                    }

                    return parameters;
                }
                catch (Exception ex)
                {
                    Logging.LogWithTimestamp($"Database query error: {ex.Message}");
                    return null;
                }
            }
        }

        /// <summary>
        /// Parse individual parameter from database
        /// </summary>
        private static void ParseParameter(VisionParameterSet parameters, string group, string name, string value)
        {
            try
            {
                switch (group.ToUpper())
                {
                    case "SETUP":
                        switch (name.ToUpper())
                        {
                            case "TOP_PADDING_MM":
                                parameters.TopSetupPaddingMm = double.Parse(value);
                                break;
                            case "TOP_LASER_RATIO_MM":
                                parameters.TopSetupLaserRatioMm = double.Parse(value);
                                break;
                            case "BOTTOM_PADDING_MM":
                                parameters.BottomSetupPaddingMm = double.Parse(value);
                                break;
                            case "BOTTOM_LASER_RATIO_MM":
                                parameters.BottomSetupLaserRatioMm = double.Parse(value);
                                break;
                        }
                        break;

                    case "CAMERA_TOP":
                        var coords = value.Split(',');
                        switch (name.ToUpper())
                        {
                            case "POSITION":
                                if (coords.Length == 3)
                                {
                                    parameters.CameraPositionTopMm = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                            case "ANGLES":
                                if (coords.Length == 3)
                                {
                                    parameters.CameraAnglesTop = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                        }
                        break;

                    case "LASER_TOP":
                        coords = value.Split(',');
                        switch (name.ToUpper())
                        {
                            case "POSITION":
                                if (coords.Length == 3)
                                {
                                    parameters.LaserPositionTopMm = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                            case "ANGLES":
                                if (coords.Length == 3)
                                {
                                    parameters.LaserAnglesTop = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                        }
                        break;

                    case "CAMERA_BOTTOM":
                        coords = value.Split(',');
                        switch (name.ToUpper())
                        {
                            case "POSITION":
                                if (coords.Length == 3)
                                {
                                    parameters.CameraPositionBottomMm = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                            case "ANGLES":
                                if (coords.Length == 3)
                                {
                                    parameters.CameraAnglesBottom = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                        }
                        break;

                    case "LASER_BOTTOM":
                        coords = value.Split(',');
                        switch (name.ToUpper())
                        {
                            case "POSITION":
                                if (coords.Length == 3)
                                {
                                    parameters.LaserPositionBottomMm = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                            case "ANGLES":
                                if (coords.Length == 3)
                                {
                                    parameters.LaserAnglesBottom = new Point3d(
                                        double.Parse(coords[0]),
                                        double.Parse(coords[1]),
                                        double.Parse(coords[2])
                                    );
                                }
                                break;
                        }
                        break;

                    case "ROI":
                        var roiCoords = value.Split(',');
                        switch (name.ToUpper())
                        {
                            case "INPUT_TOP":
                                if (roiCoords.Length == 4)
                                {
                                    parameters.InputTopROI = new Rectangle(
                                        int.Parse(roiCoords[0]),
                                        int.Parse(roiCoords[1]),
                                        int.Parse(roiCoords[2]),
                                        int.Parse(roiCoords[3])
                                    );
                                }
                                break;
                            case "INPUT_BOTTOM":
                                if (roiCoords.Length == 4)
                                {
                                    parameters.InputBottomROI = new Rectangle(
                                        int.Parse(roiCoords[0]),
                                        int.Parse(roiCoords[1]),
                                        int.Parse(roiCoords[2]),
                                        int.Parse(roiCoords[3])
                                    );
                                }
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error parsing parameter {group}.{name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Update VisionParameters static class with new values
        /// </summary>
        private static void UpdateVisionParameters(VisionParameterSet parameters)
        {
            // Calculate derived positions
            double topPadding = parameters.TopSetupPaddingMm;
            double topLaserRatio = parameters.TopSetupLaserRatioMm;
            double bottomPadding = parameters.BottomSetupPaddingMm;
            double bottomLaserRatio = parameters.BottomSetupLaserRatioMm;

            // Update top configuration
            VisionParameters.cameraPositionTopMm = new Point3d(0, 756 - topPadding, -404);
            VisionParameters.cameraAnglesTop = parameters.CameraAnglesTop;
            VisionParameters.laserPositionTopMm = new Point3d(10, 304.6 - topPadding - topLaserRatio, 360.4 + topLaserRatio);
            VisionParameters.laserAnglesTop = parameters.LaserAnglesTop;

            // Update bottom configuration
            VisionParameters.cameraPositionBottomMm = new Point3d(30.5, -747.9 + bottomPadding, 478.8);
            VisionParameters.cameraAnglesBottom = parameters.CameraAnglesBottom;
            VisionParameters.laserPositionBottomMm = new Point3d(-10, -442.5 + bottomPadding + bottomLaserRatio, -135.4 - bottomLaserRatio);
            VisionParameters.laserAnglesBottom = parameters.LaserAnglesBottom;

            // Update ROI
            VisionParameters.inputTopROI = parameters.InputTopROI;
            VisionParameters.inputBottomROI = parameters.InputBottomROI;
        }

        /// <summary>
        /// Log parameter changes for debugging
        /// </summary>
        private static void LogParameterChanges(VisionParameterSet oldParams, VisionParameterSet newParams)
        {
            if (oldParams == null || newParams == null) return;

            if (oldParams.TopSetupPaddingMm != newParams.TopSetupPaddingMm)
                Logging.LogWithTimestamp($"TopSetupPaddingMm changed: {oldParams.TopSetupPaddingMm} -> {newParams.TopSetupPaddingMm}");

            if (!oldParams.CameraPositionTopMm.Equals(newParams.CameraPositionTopMm))
                Logging.LogWithTimestamp($"CameraPositionTopMm changed");

            if (!oldParams.LaserAnglesTop.Equals(newParams.LaserAnglesTop))
                Logging.LogWithTimestamp($"LaserAnglesTop changed");

            // Add more change logging as needed
        }

        /// <summary>
        /// Stop periodic updates and cleanup
        /// </summary>
        public static void Cleanup()
        {
            updateTimer?.Dispose();
            updateTimer = null;
            cachedParameters = null;
            Logging.LogWithTimestamp("Vision parameters database manager cleaned up");
        }
    }
}