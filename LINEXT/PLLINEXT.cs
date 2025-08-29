//-----------------------------------------------------------------------------
//  Basler pylon SDK
//  Copyright (c) 2023 Basler AG
//  http://www.baslerweb.com
//-----------------------------------------------------------------------------

//-----------------------------------------------------------------------------
//  This file is generated automatically
//  Do not modify!
//-----------------------------------------------------------------------------

using System;
using System.ComponentModel;

namespace LINEXT
{
    /// <summary><para>List of all parameter names available for acA4096-30um</para>
    /// <para>
    /// Sources:
    /// acA4096-30um 107420-16;U;acA4096_30um;V1.5-2;0
    /// </para>
    /// </summary>
    public static class PLLINEXT
    {
        /// <summary><para>Number of frames to acquire for each Frame Burst Start trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionBurstFrameCount" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName AcquisitionBurstFrameCount
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/AcquisitionBurstFrameCount";
            }
        }

        /// <summary><para>Acquisition frame rate of the camera in frames per second.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionFrameRate" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AcquisitionFrameRate
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AcquisitionFrameRate";
            }
        }

        /// <summary><para>Enables setting the camera&#39;s acquisition frame rate to a specified value.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionFrameRateEnable" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName AcquisitionFrameRateEnable
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/AcquisitionFrameRateEnable";
            }
        }

        /// <summary><para>Sets the image acquisition mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static AcquisitionModeEnum AcquisitionMode
        {
            get
            {
                if (m_AcquisitionModeCached == null)
                {
                    m_AcquisitionModeCached = new AcquisitionModeEnum();
                }
                return m_AcquisitionModeCached;
            }
        }

        /// <summary><para>Starts the acquisition of images. If the camera is configured for single frame acquisition, it will start the acquisition of one frame. If the camera is configured for continuous frame acquisition, it will start the continuous acquisition of frames.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionStart" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName AcquisitionStart
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/AcquisitionStart";
            }
        }

        /// <summary><para>Indicates whether the camera is waiting for trigger signals. You should only use this feature if the camera is configured for software triggering. If the camera is configured for hardware triggering, monitor the camera&#39;s Trigger Wait signals instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: AcquisitionStatusSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName AcquisitionStatus
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/AcquisitionStatus";
            }
        }

        /// <summary><para>Sets the signal whose status you want to check. Its status can be checked by reading the Acquisition Status parameter value.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: AcquisitionStatus</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionStatusSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static AcquisitionStatusSelectorEnum AcquisitionStatusSelector
        {
            get
            {
                if (m_AcquisitionStatusSelectorCached == null)
                {
                    m_AcquisitionStatusSelectorCached = new AcquisitionStatusSelectorEnum();
                }
                return m_AcquisitionStatusSelectorCached;
            }
        }

        /// <summary><para>Stops the acquisition of images if a continuous image acquisition is in progress.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionStop" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName AcquisitionStop
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/AcquisitionStop";
            }
        }

        /// <summary><para>Lower limit of the Exposure Time parameter when the Exposure Auto auto function is active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoExposureTimeLowerLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AutoExposureTimeLowerLimit
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AutoExposureTimeLowerLimit";
            }
        }

        /// <summary><para>Upper limit of the Exposure Time parameter when the Exposure Auto auto function is active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoExposureTimeUpperLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AutoExposureTimeUpperLimit
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AutoExposureTimeUpperLimit";
            }
        }

        /// <summary><para>Sets how gain and exposure time will be balanced when the camera is making automatic adjustments.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionProfile" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static AutoFunctionProfileEnum AutoFunctionProfile
        {
            get
            {
                if (m_AutoFunctionProfileCached == null)
                {
                    m_AutoFunctionProfileCached = new AutoFunctionProfileEnum();
                }
                return m_AutoFunctionProfileCached;
            }
        }

        /// <summary><para>Height of the auto function ROI &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIHeight" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName AutoFunctionROIHeight
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/AutoFunctionROIHeight";
            }
        }

        /// <summary><para>Horizontal offset of the auto function ROI from the left side of the sensor &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIOffsetX" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName AutoFunctionROIOffsetX
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/AutoFunctionROIOffsetX";
            }
        }

        /// <summary><para>Vertical offset of the auto function ROI from the top of the sensor &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIOffsetY" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName AutoFunctionROIOffsetY
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/AutoFunctionROIOffsetY";
            }
        }

        /// <summary><para>Sets which auto function ROI can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: AutoFunctionROIWidth, AutoFunctionROIHeight, AutoFunctionROIOffsetX, AutoFunctionROIOffsetY, AutoFunctionROIUseBrightness and AutoFunctionROIUseWhiteBalance</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROISelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static AutoFunctionROISelectorEnum AutoFunctionROISelector
        {
            get
            {
                if (m_AutoFunctionROISelectorCached == null)
                {
                    m_AutoFunctionROISelectorCached = new AutoFunctionROISelectorEnum();
                }
                return m_AutoFunctionROISelectorCached;
            }
        }

        /// <summary><para>Assigns the Gain Auto and the Exposure Auto auto functions to the currently selected auto function ROI. For this parameter, Gain Auto and Exposure Auto are considered as a single auto function named &#39;Brightness&#39;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIUseBrightness" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName AutoFunctionROIUseBrightness
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/AutoFunctionROIUseBrightness";
            }
        }

        /// <summary><para>Assigns the Balance White Auto auto function to the currently selected auto function ROI.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIUseWhiteBalance" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName AutoFunctionROIUseWhiteBalance
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/AutoFunctionROIUseWhiteBalance";
            }
        }

        /// <summary><para>Width of the auto function ROI &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: AutoFunctionROISelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROIWidth" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName AutoFunctionROIWidth
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/AutoFunctionROIWidth";
            }
        }

        /// <summary><para>Lower limit of the Gain parameter when the Gain Auto auto function is active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoGainLowerLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AutoGainLowerLimit
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AutoGainLowerLimit";
            }
        }

        /// <summary><para>Upper limit of the Gain parameter when the Gain Auto auto function is active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoGainUpperLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AutoGainUpperLimit
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AutoGainUpperLimit";
            }
        }

        /// <summary><para>Target brightness for the Gain Auto and the Exposure Auto auto functions.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoTargetBrightness" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName AutoTargetBrightness
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/AutoTargetBrightness";
            }
        }

        /// <summary><para>A serial framing error occurred on reception.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialFramingError" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName BLCSerialFramingError
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/BLCSerialFramingError";
            }
        }

        /// <summary><para>A serial parity error occurred on reception.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialParityError" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName BLCSerialParityError
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/BLCSerialParityError";
            }
        }

        /// <summary><para>Reports the baud rate of the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortBaudRate" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialPortBaudRateEnum BLCSerialPortBaudRate
        {
            get
            {
                if (m_BLCSerialPortBaudRateCached == null)
                {
                    m_BLCSerialPortBaudRateCached = new BLCSerialPortBaudRateEnum();
                }
                return m_BLCSerialPortBaudRateCached;
            }
        }

        /// <summary><para>Clears the error flags of the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortClearErrors" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName BLCSerialPortClearErrors
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/BLCSerialPortClearErrors";
            }
        }

        /// <summary><para>Reports the parity bit configuration of the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortParity" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialPortParityEnum BLCSerialPortParity
        {
            get
            {
                if (m_BLCSerialPortParityCached == null)
                {
                    m_BLCSerialPortParityCached = new BLCSerialPortParityEnum();
                }
                return m_BLCSerialPortParityCached;
            }
        }

        /// <summary><para>Reads and removes the front byte value from the serial communication receive queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortReceiveCmd" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName BLCSerialPortReceiveCmd
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/BLCSerialPortReceiveCmd";
            }
        }

        /// <summary><para>Last byte value read from the serial communication receive queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortReceiveValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName BLCSerialPortReceiveValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/BLCSerialPortReceiveValue";
            }
        }

        /// <summary><para>Sets the signal source for the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialPortSourceEnum BLCSerialPortSource
        {
            get
            {
                if (m_BLCSerialPortSourceCached == null)
                {
                    m_BLCSerialPortSourceCached = new BLCSerialPortSourceEnum();
                }
                return m_BLCSerialPortSourceCached;
            }
        }

        /// <summary><para>Reports the number of stop bits used by the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortStopBits" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialPortStopBitsEnum BLCSerialPortStopBits
        {
            get
            {
                if (m_BLCSerialPortStopBitsCached == null)
                {
                    m_BLCSerialPortStopBitsCached = new BLCSerialPortStopBitsEnum();
                }
                return m_BLCSerialPortStopBitsCached;
            }
        }

        /// <summary><para>Writes the current byte value to the transmit queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortTransmitCmd" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName BLCSerialPortTransmitCmd
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/BLCSerialPortTransmitCmd";
            }
        }

        /// <summary><para>Byte value to be written to the transmit queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortTransmitValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName BLCSerialPortTransmitValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/BLCSerialPortTransmitValue";
            }
        }

        /// <summary><para>Reports the status of the serial communication receive queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialReceiveQueueStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialReceiveQueueStatusEnum BLCSerialReceiveQueueStatus
        {
            get
            {
                if (m_BLCSerialReceiveQueueStatusCached == null)
                {
                    m_BLCSerialReceiveQueueStatusCached = new BLCSerialReceiveQueueStatusEnum();
                }
                return m_BLCSerialReceiveQueueStatusCached;
            }
        }

        /// <summary><para>Reports the status of the serial communication transmit queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialTransmitQueueStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BLCSerialTransmitQueueStatusEnum BLCSerialTransmitQueueStatus
        {
            get
            {
                if (m_BLCSerialTransmitQueueStatusCached == null)
                {
                    m_BLCSerialTransmitQueueStatusCached = new BLCSerialTransmitQueueStatusEnum();
                }
                return m_BLCSerialTransmitQueueStatusCached;
            }
        }

        /// <summary><para>Balance Ratio value to be applied to the currently selected channel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: BalanceRatioSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BalanceRatio" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BalanceRatio
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BalanceRatio";
            }
        }

        /// <summary><para>Sets which color channel can be adjusted when performing manual white balance. All changes to the Balance Ratio parameter will be applied to the selected color channel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: BalanceRatio</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BalanceRatioSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BalanceRatioSelectorEnum BalanceRatioSelector
        {
            get
            {
                if (m_BalanceRatioSelectorCached == null)
                {
                    m_BalanceRatioSelectorCached = new BalanceRatioSelectorEnum();
                }
                return m_BalanceRatioSelectorCached;
            }
        }

        /// <summary><para>Sets the operation mode of the Balance White Auto auto function.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BalanceWhiteAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BalanceWhiteAutoEnum BalanceWhiteAuto
        {
            get
            {
                if (m_BalanceWhiteAutoCached == null)
                {
                    m_BalanceWhiteAutoCached = new BalanceWhiteAutoEnum();
                }
                return m_BalanceWhiteAutoCached;
            }
        }

        /// <summary><para>Number of adjacent horizontal pixels to be summed. Their charges will be summed and reported out of the camera as a single pixel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningHorizontal" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName BinningHorizontal
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/BinningHorizontal";
            }
        }

        /// <summary><para>Sets the binning mode for horizontal binning.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningHorizontalMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BinningHorizontalModeEnum BinningHorizontalMode
        {
            get
            {
                if (m_BinningHorizontalModeCached == null)
                {
                    m_BinningHorizontalModeCached = new BinningHorizontalModeEnum();
                }
                return m_BinningHorizontalModeCached;
            }
        }

        /// <summary><para>Number of adjacent vertical pixels to be summed. Their charges will be summed and reported out of the camera as a single pixel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningVertical" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName BinningVertical
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/BinningVertical";
            }
        }

        /// <summary><para>Sets the binning mode for vertical binning.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningVerticalMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BinningVerticalModeEnum BinningVerticalMode
        {
            get
            {
                if (m_BinningVerticalModeCached == null)
                {
                    m_BinningVerticalModeCached = new BinningVerticalModeEnum();
                }
                return m_BinningVerticalModeCached;
            }
        }

        /// <summary><para>Black level value to be applied to the currently selected sensor tap.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: BlackLevelSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BlackLevel" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BlackLevel
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BlackLevel";
            }
        }

        /// <summary><para>Sets which sensor tap can be configured. All changes to the Black Level parameter will be applied to the selected sensor tap.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: BlackLevel</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BlackLevelSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BlackLevelSelectorEnum BlackLevelSelector
        {
            get
            {
                if (m_BlackLevelSelectorCached == null)
                {
                    m_BlackLevelSelectorCached = new BlackLevelSelectorEnum();
                }
                return m_BlackLevelSelectorCached;
            }
        }

        /// <summary><para>Adjusting the brightness lightens or darkens the entire image.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslBrightness" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslBrightness
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslBrightness";
            }
        }

        /// <summary><para>Adjusting the contrast increases the difference between light and dark areas in the image.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslContrast" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslContrast
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslContrast";
            }
        }

        /// <summary><para>Sets the contrast mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslContrastMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslContrastModeEnum BslContrastMode
        {
            get
            {
                if (m_BslContrastModeCached == null)
                {
                    m_BslContrastModeCached = new BslContrastModeEnum();
                }
                return m_BslContrastModeCached;
            }
        }

        /// <summary><para>Adjusting the hue shifts the colors of the image. This can be useful, e.g., to correct minor color shifts or to create false-color images.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslHue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslHue
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslHue";
            }
        }

        /// <summary><para>Searches for light devices connected to your camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlEnumerateDevices" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName BslLightControlEnumerateDevices
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/BslLightControlEnumerateDevices";
            }
        }

        /// <summary><para>Indicates whether any of the light devices are currently experiencing problems.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlErrorStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightControlErrorStatusEnum BslLightControlErrorStatus
        {
            get
            {
                if (m_BslLightControlErrorStatusCached == null)
                {
                    m_BslLightControlErrorStatusCached = new BslLightControlErrorStatusEnum();
                }
                return m_BslLightControlErrorStatusCached;
            }
        }

        /// <summary><para>Enables/disables the light control features.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightControlModeEnum BslLightControlMode
        {
            get
            {
                if (m_BslLightControlModeCached == null)
                {
                    m_BslLightControlModeCached = new BslLightControlModeEnum();
                }
                return m_BslLightControlModeCached;
            }
        }

        /// <summary><para>Sets which line is used to control the light features.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightControlSourceEnum BslLightControlSource
        {
            get
            {
                if (m_BslLightControlSourceCached == null)
                {
                    m_BslLightControlSourceCached = new BslLightControlSourceEnum();
                }
                return m_BslLightControlSourceCached;
            }
        }

        /// <summary><para>Indicates the current state of the light control mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightControlStatusEnum BslLightControlStatus
        {
            get
            {
                if (m_BslLightControlStatusCached == null)
                {
                    m_BslLightControlStatusCached = new BslLightControlStatusEnum();
                }
                return m_BslLightControlStatusCached;
            }
        }

        /// <summary><para>Sets which signal is used to trigger the light in strobe mode. The default setting is Exposure Active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlTriggerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightControlTriggerModeEnum BslLightControlTriggerMode
        {
            get
            {
                if (m_BslLightControlTriggerModeCached == null)
                {
                    m_BslLightControlTriggerModeCached = new BslLightControlTriggerModeEnum();
                }
                return m_BslLightControlTriggerModeCached;
            }
        }

        /// <summary><para>Brightness of the light in percent of total brightness available. Setting this parameter to 100 &#37; means that the light device draws the maximum current as specified by the the Light Device Max Current parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceBrightness" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslLightDeviceBrightness
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslLightDeviceBrightness";
            }
        }

        /// <summary><para>Changes the ID of the currently selected light device. The new ID will be assigned immediately.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceChangeID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceChangeIDEnum BslLightDeviceChangeID
        {
            get
            {
                if (m_BslLightDeviceChangeIDCached == null)
                {
                    m_BslLightDeviceChangeIDCached = new BslLightDeviceChangeIDEnum();
                }
                return m_BslLightDeviceChangeIDCached;
            }
        }

        /// <summary><para>Clears the last light device error.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceClearLastError" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName BslLightDeviceClearLastError
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/BslLightDeviceClearLastError";
            }
        }

        /// <summary><para>Sets how the light device is controlled.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceControlMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceControlModeEnum BslLightDeviceControlMode
        {
            get
            {
                if (m_BslLightDeviceControlModeCached == null)
                {
                    m_BslLightDeviceControlModeCached = new BslLightDeviceControlModeEnum();
                }
                return m_BslLightDeviceControlModeCached;
            }
        }

        /// <summary><para>Version of the light device&#39;s firmware.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceFirmwareVersion" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName BslLightDeviceFirmwareVersion
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/BslLightDeviceFirmwareVersion";
            }
        }

        /// <summary><para>Indicates the last light device error.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceLastError" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceLastErrorEnum BslLightDeviceLastError
        {
            get
            {
                if (m_BslLightDeviceLastErrorCached == null)
                {
                    m_BslLightDeviceLastErrorCached = new BslLightDeviceLastErrorEnum();
                }
                return m_BslLightDeviceLastErrorCached;
            }
        }

        /// <summary><para>Maximum current that the light device is going to use. The value should not exceed the power rating of the device. To change the setting, the Light Device Operation Mode parameter must be set to Off.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceMaxCurrent" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslLightDeviceMaxCurrent
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslLightDeviceMaxCurrent";
            }
        }

        /// <summary><para>Name of the light device model.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceModelName" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName BslLightDeviceModelName
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/BslLightDeviceModelName";
            }
        }

        /// <summary><para>Sets the operation mode of the light device.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceOperationMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceOperationModeEnum BslLightDeviceOperationMode
        {
            get
            {
                if (m_BslLightDeviceOperationModeCached == null)
                {
                    m_BslLightDeviceOperationModeCached = new BslLightDeviceOperationModeEnum();
                }
                return m_BslLightDeviceOperationModeCached;
            }
        }

        /// <summary><para>Maximum current to be used when operating the light device in overdrive. This parameter value is relative to the value of the Light Device Max Current parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceOverdriveLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslLightDeviceOverdriveLimit
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslLightDeviceOverdriveLimit";
            }
        }

        /// <summary><para>Sets which light device can be configured. To populate the list, use the Light Control Enumerate Devices command first. All subsequent parameter changes in this category will be applied to the device selected here.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: BslLightDeviceControlMode, BslLightDeviceMaxCurrent, BslLightDeviceBrightness, BslLightDeviceOperationMode, BslLightDeviceStrobeMode, BslLightDeviceStrobeDuration, BslLightDeviceOverdriveLimit, BslLightDeviceLastError, BslLightDeviceClearLastError, BslLightDeviceChangeID, BslLightDeviceModelName and BslLightDeviceFirmwareVersion</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceSelectorEnum BslLightDeviceSelector
        {
            get
            {
                if (m_BslLightDeviceSelectorCached == null)
                {
                    m_BslLightDeviceSelectorCached = new BslLightDeviceSelectorEnum();
                }
                return m_BslLightDeviceSelectorCached;
            }
        }

        /// <summary><para>Duration of the individual strobe pulses. The maximum value is 655 350 microseconds.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceStrobeDuration" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslLightDeviceStrobeDuration
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslLightDeviceStrobeDuration";
            }
        }

        /// <summary><para>Sets the strobe mode of the light device.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceStrobeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslLightDeviceStrobeModeEnum BslLightDeviceStrobeMode
        {
            get
            {
                if (m_BslLightDeviceStrobeModeCached == null)
                {
                    m_BslLightDeviceStrobeModeCached = new BslLightDeviceStrobeModeEnum();
                }
                return m_BslLightDeviceStrobeModeCached;
            }
        }

        /// <summary><para>Adjusting the saturation changes the colorfulness &#40;intensity&#41; of the colors. A higher saturation, for example, makes colors easier to distinguish.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslSaturation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName BslSaturation
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/BslSaturation";
            }
        }

        /// <summary><para>Indicates the speed mode of the USB port.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslUSBSpeedMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static BslUSBSpeedModeEnum BslUSBSpeedMode
        {
            get
            {
                if (m_BslUSBSpeedModeCached == null)
                {
                    m_BslUSBSpeedModeCached = new BslUSBSpeedModeEnum();
                }
                return m_BslUSBSpeedModeCached;
            }
        }

        /// <summary><para>Centers the image horizontally.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CenterX" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName CenterX
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/CenterX";
            }
        }

        /// <summary><para>Centers the image vertically.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CenterY" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName CenterY
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/CenterY";
            }
        }

        /// <summary><para>Sets which counter to retrieve chunk data from.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ChunkCounterValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkCounterSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ChunkCounterSelectorEnum ChunkCounterSelector
        {
            get
            {
                if (m_ChunkCounterSelectorCached == null)
                {
                    m_ChunkCounterSelectorCached = new ChunkCounterSelectorEnum();
                }
                return m_ChunkCounterSelectorCached;
            }
        }

        /// <summary><para>Value of the selected chunk counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: ChunkCounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkCounterValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ChunkCounterValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ChunkCounterValue";
            }
        }

        /// <summary><para>Includes the currently selected chunk in the payload data.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: ChunkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkEnable" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName ChunkEnable
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/ChunkEnable";
            }
        }

        /// <summary><para>Exposure time used to acquire the image.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkExposureTime" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ChunkExposureTime
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ChunkExposureTime";
            }
        }

        /// <summary><para>Gain used during image acquisition.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: ChunkGainSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkGain" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ChunkGain
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ChunkGain";
            }
        }

        /// <summary><para>Sets which gain channel to retrieve chunk data from.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ChunkGain</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkGainSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ChunkGainSelectorEnum ChunkGainSelector
        {
            get
            {
                if (m_ChunkGainSelectorCached == null)
                {
                    m_ChunkGainSelectorCached = new ChunkGainSelectorEnum();
                }
                return m_ChunkGainSelectorCached;
            }
        }

        /// <summary><para>Bit field that indicates the status of all of the camera&#39;s input and output lines when the image was acquired.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkLineStatusAll" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ChunkLineStatusAll
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ChunkLineStatusAll";
            }
        }

        /// <summary><para>Enables the chunk mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkModeActive" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName ChunkModeActive
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/ChunkModeActive";
            }
        }

        /// <summary><para>CRC checksum of the acquired image. The checksum is calculated using all of the image data and all of the appended chunks except for the checksum itself.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkPayloadCRC16" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ChunkPayloadCRC16
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ChunkPayloadCRC16";
            }
        }

        /// <summary><para>Sets which chunk can be enabled. The chunk can be enabled using the Chunk Enable parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: ChunkEnable</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ChunkSelectorEnum ChunkSelector
        {
            get
            {
                if (m_ChunkSelectorCached == null)
                {
                    m_ChunkSelectorCached = new ChunkSelectorEnum();
                }
                return m_ChunkSelectorCached;
            }
        }

        /// <summary><para>Index of the active sequencer set.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkSequencerSetActive" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ChunkSequencerSetActive
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ChunkSequencerSetActive";
            }
        }

        /// <summary><para>Value of the timestamp when the image was acquired.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ChunkTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ChunkTimestamp";
            }
        }

        /// <summary><para>Hue adjustment value to be applied to the currently selected color channel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ColorAdjustmentSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorAdjustmentHue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ColorAdjustmentHue
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ColorAdjustmentHue";
            }
        }

        /// <summary><para>Saturation adjustment value  to be applied to the currently selected color channel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ColorAdjustmentSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorAdjustmentSaturation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ColorAdjustmentSaturation
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ColorAdjustmentSaturation";
            }
        }

        /// <summary><para>Sets which color in your images will be adjusted.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ColorAdjustmentHue and ColorAdjustmentSaturation</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorAdjustmentSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ColorAdjustmentSelectorEnum ColorAdjustmentSelector
        {
            get
            {
                if (m_ColorAdjustmentSelectorCached == null)
                {
                    m_ColorAdjustmentSelectorCached = new ColorAdjustmentSelectorEnum();
                }
                return m_ColorAdjustmentSelectorCached;
            }
        }

        /// <summary><para>Sets the color space for image acquisitions. Note that the gamma correction value also influences the perception of brightness in the resulting images.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorSpace" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ColorSpaceEnum ColorSpace
        {
            get
            {
                if (m_ColorSpaceCached == null)
                {
                    m_ColorSpaceCached = new ColorSpaceEnum();
                }
                return m_ColorSpaceCached;
            }
        }

        /// <summary><para>Sets which type of color transformation will be performed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: ColorTransformationValueSelector and ColorTransformationValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorTransformationSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ColorTransformationSelectorEnum ColorTransformationSelector
        {
            get
            {
                if (m_ColorTransformationSelectorCached == null)
                {
                    m_ColorTransformationSelectorCached = new ColorTransformationSelectorEnum();
                }
                return m_ColorTransformationSelectorCached;
            }
        }

        /// <summary><para>Transformation value for the selected element in the color transformation matrix.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: ColorTransformationSelector and ColorTransformationValueSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorTransformationValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ColorTransformationValue
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ColorTransformationValue";
            }
        }

        /// <summary><para>Sets which element will be entered in the color transformation matrix. Depending on the camera model, some elements in the color transformation matrix may be preset and can&#39;t be changed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: ColorTransformationSelector</para>
        /// <para>Selecting Parameters: ColorTransformationValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorTransformationValueSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ColorTransformationValueSelectorEnum ColorTransformationValueSelector
        {
            get
            {
                if (m_ColorTransformationValueSelectorCached == null)
                {
                    m_ColorTransformationValueSelectorCached = new ColorTransformationValueSelectorEnum();
                }
                return m_ColorTransformationValueSelectorCached;
            }
        }

        /// <summary><para>Number of times a sequencer set is used before the Counter End event is generated.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterDuration" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName CounterDuration
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/CounterDuration";
            }
        }

        /// <summary><para>Sets which event that increases the currently selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterEventSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static CounterEventSourceEnum CounterEventSource
        {
            get
            {
                if (m_CounterEventSourceCached == null)
                {
                    m_CounterEventSourceCached = new CounterEventSourceEnum();
                }
                return m_CounterEventSourceCached;
            }
        }

        /// <summary><para>Immediately resets the selected counter. The counter starts counting again immediately after the reset.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterReset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName CounterReset
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/CounterReset";
            }
        }

        /// <summary><para>Sets which type of signal transition will reset the counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterResetActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static CounterResetActivationEnum CounterResetActivation
        {
            get
            {
                if (m_CounterResetActivationCached == null)
                {
                    m_CounterResetActivationCached = new CounterResetActivationEnum();
                }
                return m_CounterResetActivationCached;
            }
        }

        /// <summary><para>Sets which source signal will reset the currently selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterResetSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static CounterResetSourceEnum CounterResetSource
        {
            get
            {
                if (m_CounterResetSourceCached == null)
                {
                    m_CounterResetSourceCached = new CounterResetSourceEnum();
                }
                return m_CounterResetSourceCached;
            }
        }

        /// <summary><para>Sets which counter can be configured. All changes to the counter settings will be applied to the selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: CounterEventSource, CounterResetSource, CounterResetActivation, CounterReset and CounterDuration</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static CounterSelectorEnum CounterSelector
        {
            get
            {
                if (m_CounterSelectorCached == null)
                {
                    m_CounterSelectorCached = new CounterSelectorEnum();
                }
                return m_CounterSelectorCached;
            }
        }

        /// <summary><para>Horizontal decimation factor. This specifies the extent of horizontal sub-sampling of the acquired frame, i.e., it defines how many pixel columns are left out of transmission. This has the net effect of reducing the horizontal resolution &#40;width&#41; of the image by the specified decimation factor. A value of 1 means that the camera performs no horizontal decimation.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DecimationHorizontal" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DecimationHorizontal
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DecimationHorizontal";
            }
        }

        /// <summary><para>Vertical decimation factor. This specifies the extent of vertical sub-sampling of the acquired frame, i.e., it defines how many rows are left out of transmission. This has the net effect of reducing the vertical resolution &#40;height&#41; of the image by the specified decimation factor. A value of 1 means that the camera performs no vertical decimation.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DecimationVertical" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DecimationVertical
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DecimationVertical";
            }
        }

        /// <summary><para>Sets the demosaicing mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DemosaicingMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static DemosaicingModeEnum DemosaicingMode
        {
            get
            {
                if (m_DemosaicingModeCached == null)
                {
                    m_DemosaicingModeCached = new DemosaicingModeEnum();
                }
                return m_DemosaicingModeCached;
            }
        }

        /// <summary><para>Version of the camera&#39;s firmware.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceFirmwareVersion" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceFirmwareVersion
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceFirmwareVersion";
            }
        }

        /// <summary><para>Actual bandwidth &#40;in bytes per second&#41; that the camera will use to transmit image data and chunk data with the current camera settings.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: DeviceLinkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkCurrentThroughput" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceLinkCurrentThroughput
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceLinkCurrentThroughput";
            }
        }

        /// <summary><para>Device link to be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: DeviceLinkCurrentThroughput, DeviceLinkThroughputLimit, DeviceLinkThroughputLimitMode and DeviceLinkSpeed</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceLinkSelector
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceLinkSelector";
            }
        }

        /// <summary><para>Speed of transmission negotiated on the selected link.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: DeviceLinkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkSpeed" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceLinkSpeed
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceLinkSpeed";
            }
        }

        /// <summary><para>Bandwidth limit for data transmission &#40;in bytes per second&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: DeviceLinkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkThroughputLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceLinkThroughputLimit
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceLinkThroughputLimit";
            }
        }

        /// <summary><para>Enables/disables the device link throughput limit. If disabled, the bandwidth used is determined by the settings of various other parameters, e.g., exposure time or frame rate.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: DeviceLinkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkThroughputLimitMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static DeviceLinkThroughputLimitModeEnum DeviceLinkThroughputLimitMode
        {
            get
            {
                if (m_DeviceLinkThroughputLimitModeCached == null)
                {
                    m_DeviceLinkThroughputLimitModeCached = new DeviceLinkThroughputLimitModeEnum();
                }
                return m_DeviceLinkThroughputLimitModeCached;
            }
        }

        /// <summary><para>Additional information from the vendor about the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceManufacturerInfo" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceManufacturerInfo
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceManufacturerInfo";
            }
        }

        /// <summary><para>Model name of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceModelName" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceModelName
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceModelName";
            }
        }

        /// <summary><para>Immediately resets and restarts the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceReset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName DeviceReset
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/DeviceReset";
            }
        }

        /// <summary><para>Major version number of the Standard Features Naming Convention &#40;SFNC&#41; specification that the camera is compatible with.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceSFNCVersionMajor" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceSFNCVersionMajor
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceSFNCVersionMajor";
            }
        }

        /// <summary><para>Minor version number of the Standard Features Naming Convention &#40;SFNC&#41; specification that the camera is compatible with.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceSFNCVersionMinor" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceSFNCVersionMinor
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceSFNCVersionMinor";
            }
        }

        /// <summary><para>Subminor version number of the Standard Features Naming Convention &#40;SFNC&#41; specification that the camera is compatible with.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceSFNCVersionSubMinor" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DeviceSFNCVersionSubMinor
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DeviceSFNCVersionSubMinor";
            }
        }

        /// <summary><para>Indicates the scan type of the camera&#39;s sensor &#40;area or line scan&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceScanType" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static DeviceScanTypeEnum DeviceScanType
        {
            get
            {
                if (m_DeviceScanTypeCached == null)
                {
                    m_DeviceScanTypeCached = new DeviceScanTypeEnum();
                }
                return m_DeviceScanTypeCached;
            }
        }

        /// <summary><para>Serial number of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceSerialNumber" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceSerialNumber
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceSerialNumber";
            }
        }

        /// <summary><para>Temperature at the selected location in the camera &#40;in degrees centigrade&#41;. The temperature is measured at the location specified by the Device Temperature Selector parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: DeviceTemperatureSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceTemperature" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName DeviceTemperature
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/DeviceTemperature";
            }
        }

        /// <summary><para>Sets the location in the camera where the temperature will be measured. The temperature can be retrieved using the Device Temperature parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: DeviceTemperature</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceTemperatureSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static DeviceTemperatureSelectorEnum DeviceTemperatureSelector
        {
            get
            {
                if (m_DeviceTemperatureSelectorCached == null)
                {
                    m_DeviceTemperatureSelectorCached = new DeviceTemperatureSelectorEnum();
                }
                return m_DeviceTemperatureSelectorCached;
            }
        }

        /// <summary><para>User-settable ID of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceUserID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceUserID
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceUserID";
            }
        }

        /// <summary><para>Name of the camera vendor.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceVendorName" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceVendorName
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceVendorName";
            }
        }

        /// <summary><para>Version of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceVersion" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.StringName DeviceVersion
        {
            get
            {
                return (Basler.Pylon.StringName)"@CameraDevice/DeviceVersion";
            }
        }

        /// <summary><para>Digital shift allows you to multiply the pixel values in an image. This increases the brightness of the image. If the parameter is set to zero, digital shift is disabled.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DigitalShift" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName DigitalShift
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/DigitalShift";
            }
        }

        /// <summary><para>Unique identifier of the Critical Temperature event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventCriticalTemperature" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventCriticalTemperature
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventCriticalTemperature";
            }
        }

        /// <summary><para>Timestamp of the Critical Temperature event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventCriticalTemperatureTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventCriticalTemperatureTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventCriticalTemperatureTimestamp";
            }
        }

        /// <summary><para>Unique identifier of the Exposure End event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventExposureEnd" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventExposureEnd
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventExposureEnd";
            }
        }

        /// <summary><para>Frame ID of the Exposure End event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventExposureEndFrameID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventExposureEndFrameID
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventExposureEndFrameID";
            }
        }

        /// <summary><para>Timestamp of the Exposure End event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventExposureEndTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventExposureEndTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventExposureEndTimestamp";
            }
        }

        /// <summary><para>Unique identifier of the Frame Burst Start event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStart" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStart
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStart";
            }
        }

        /// <summary><para>Frame ID of the Frame Burst Start event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartFrameID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartFrameID
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartFrameID";
            }
        }

        /// <summary><para>Unique identifier of the Frame Burst Start Overtrigger event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartOvertrigger" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartOvertrigger
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartOvertrigger";
            }
        }

        /// <summary><para>Frame ID of the Frame Burst Start Overtrigger event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartOvertriggerFrameID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartOvertriggerFrameID
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartOvertriggerFrameID";
            }
        }

        /// <summary><para>Timestamp of the Frame Burst Start Overtrigger event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartOvertriggerTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartOvertriggerTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartOvertriggerTimestamp";
            }
        }

        /// <summary><para>Timestamp of the Frame Burst Start event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartTimestamp";
            }
        }

        /// <summary><para>Unique identifier of the Frame Burst Start Wait event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartWait" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartWait
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartWait";
            }
        }

        /// <summary><para>Timestamp of the Frame Burst Start Wait event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameBurstStartWaitTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameBurstStartWaitTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameBurstStartWaitTimestamp";
            }
        }

        /// <summary><para>Unique identifier of the Frame Start event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStart" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStart
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStart";
            }
        }

        /// <summary><para>Frame ID of the Frame Start event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartFrameID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartFrameID
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartFrameID";
            }
        }

        /// <summary><para>Unique identifier of the Frame Start Overtrigger event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartOvertrigger" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartOvertrigger
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartOvertrigger";
            }
        }

        /// <summary><para>Frame ID of the Frame Start Overtrigger event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartOvertriggerFrameID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartOvertriggerFrameID
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartOvertriggerFrameID";
            }
        }

        /// <summary><para>Timestamp of the Frame Start Overtrigger event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartOvertriggerTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartOvertriggerTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartOvertriggerTimestamp";
            }
        }

        /// <summary><para>Timestamp of the Frame Start event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartTimestamp";
            }
        }

        /// <summary><para>Unique identifier of the Frame Start Wait event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartWait" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartWait
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartWait";
            }
        }

        /// <summary><para>Timestamp of the Frame Start Wait event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventFrameStartWaitTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventFrameStartWaitTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventFrameStartWaitTimestamp";
            }
        }

        /// <summary><para>Enables event notifications for the currently selected event. The event can selected using the Event Selector parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: EventSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventNotification" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static EventNotificationEnum EventNotification
        {
            get
            {
                if (m_EventNotificationCached == null)
                {
                    m_EventNotificationCached = new EventNotificationEnum();
                }
                return m_EventNotificationCached;
            }
        }

        /// <summary><para>Unique identifier of the Over Temperature event. Use this parameter to get notified when the event occurs.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventOverTemperature" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventOverTemperature
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventOverTemperature";
            }
        }

        /// <summary><para>Timestamp of the Over Temperature event.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventOverTemperatureTimestamp" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName EventOverTemperatureTimestamp
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/EventOverTemperatureTimestamp";
            }
        }

        /// <summary><para>Sets the event notification to be enabled. The notification can be enabled using the Event Notification parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: EventNotification</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static EventSelectorEnum EventSelector
        {
            get
            {
                if (m_EventSelectorCached == null)
                {
                    m_EventSelectorCached = new EventSelectorEnum();
                }
                return m_EventSelectorCached;
            }
        }

        /// <summary><para>Key for making the selected expert feature available.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: ExpertFeatureAccessSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExpertFeatureAccessKey" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ExpertFeatureAccessKey
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ExpertFeatureAccessKey";
            }
        }

        /// <summary><para>Sets the expert feature to be made available. All changes will be applied to the selected feature.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: ExpertFeatureEnable and ExpertFeatureAccessKey</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExpertFeatureAccessSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ExpertFeatureAccessSelectorEnum ExpertFeatureAccessSelector
        {
            get
            {
                if (m_ExpertFeatureAccessSelectorCached == null)
                {
                    m_ExpertFeatureAccessSelectorCached = new ExpertFeatureAccessSelectorEnum();
                }
                return m_ExpertFeatureAccessSelectorCached;
            }
        }

        /// <summary><para>Enables the currently selected expert feature.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: ExpertFeatureAccessSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExpertFeatureEnable" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName ExpertFeatureEnable
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/ExpertFeatureEnable";
            }
        }

        /// <summary><para>Sets the operation mode of the Exposure Auto auto function. The Exposure Auto auto function automatically adjusts the exposure time within set limits until a target brightness value has been reached.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ExposureAutoEnum ExposureAuto
        {
            get
            {
                if (m_ExposureAutoCached == null)
                {
                    m_ExposureAutoCached = new ExposureAutoEnum();
                }
                return m_ExposureAutoCached;
            }
        }

        /// <summary><para>Sets the exposure mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ExposureModeEnum ExposureMode
        {
            get
            {
                if (m_ExposureModeCached == null)
                {
                    m_ExposureModeCached = new ExposureModeEnum();
                }
                return m_ExposureModeCached;
            }
        }

        /// <summary><para>Maximum overlap of the sensor exposure with sensor readout in Trigger Width exposure mode &#40;in microseconds&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureOverlapTimeMax" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ExposureOverlapTimeMax
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ExposureOverlapTimeMax";
            }
        }

        /// <summary><para>Sets the exposure overlap time mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureOverlapTimeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ExposureOverlapTimeModeEnum ExposureOverlapTimeMode
        {
            get
            {
                if (m_ExposureOverlapTimeModeCached == null)
                {
                    m_ExposureOverlapTimeModeCached = new ExposureOverlapTimeModeEnum();
                }
                return m_ExposureOverlapTimeModeCached;
            }
        }

        /// <summary><para>Exposure time of the camera in microseconds.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureTime" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ExposureTime
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ExposureTime";
            }
        }

        /// <summary><para>Sets the exposure time mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureTimeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ExposureTimeModeEnum ExposureTimeMode
        {
            get
            {
                if (m_ExposureTimeModeCached == null)
                {
                    m_ExposureTimeModeCached = new ExposureTimeModeEnum();
                }
                return m_ExposureTimeModeCached;
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileAccessLength" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName FileAccessLength
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/FileAccessLength";
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileAccessOffset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName FileAccessOffset
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/FileAccessOffset";
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOpenMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static FileOpenModeEnum FileOpenMode
        {
            get
            {
                if (m_FileOpenModeCached == null)
                {
                    m_FileOpenModeCached = new FileOpenModeEnum();
                }
                return m_FileOpenModeCached;
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationExecute" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName FileOperationExecute
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/FileOperationExecute";
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationResult" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName FileOperationResult
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/FileOperationResult";
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector</para>
        /// <para>Selecting Parameters: FileOperationExecute, FileOperationResult, FileOperationStatus, FileAccessLength and FileAccessOffset</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static FileOperationSelectorEnum FileOperationSelector
        {
            get
            {
                if (m_FileOperationSelectorCached == null)
                {
                    m_FileOperationSelectorCached = new FileOperationSelectorEnum();
                }
                return m_FileOperationSelectorCached;
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static FileOperationStatusEnum FileOperationStatus
        {
            get
            {
                if (m_FileOperationStatusCached == null)
                {
                    m_FileOperationStatusCached = new FileOperationStatusEnum();
                }
                return m_FileOperationStatusCached;
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: FileOperationExecute, FileSize, FileOperationResult, FileOperationStatus, FileAccessLength, FileAccessOffset, FileAccessBuffer, FileOpenMode and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static FileSelectorEnum FileSelector
        {
            get
            {
                if (m_FileSelectorCached == null)
                {
                    m_FileSelectorCached = new FileSelectorEnum();
                }
                return m_FileSelectorCached;
            }
        }

        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName FileSize
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/FileSize";
            }
        }

        /// <summary><para>Value of the currently selected gain in dB.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: GainSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=Gain" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName Gain
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/Gain";
            }
        }

        /// <summary><para>Sets the operation mode of the Gain Auto auto function. The Gain Auto auto function automatically adjusts the gain within set limits until a target brightness value has been reached.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=GainAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static GainAutoEnum GainAuto
        {
            get
            {
                if (m_GainAutoCached == null)
                {
                    m_GainAutoCached = new GainAutoEnum();
                }
                return m_GainAutoCached;
            }
        }

        /// <summary><para>Sets the gain type to be adjusted. All changes to the Gain parameter will be applied to the selected gain type.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: Gain</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=GainSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static GainSelectorEnum GainSelector
        {
            get
            {
                if (m_GainSelectorCached == null)
                {
                    m_GainSelectorCached = new GainSelectorEnum();
                }
                return m_GainSelectorCached;
            }
        }

        /// <summary><para>Gamma correction to be applied. Gamma correction allows you to optimize the brightness of acquired images for display on a monitor.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=Gamma" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName Gamma
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/Gamma";
            }
        }

        /// <summary><para>Height of the camera&#39;s region of interest &#40;area of interest&#41; in pixels. Depending on the camera model, the parameter can be set in different increments.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=Height" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName Height
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/Height";
            }
        }

        /// <summary><para>Maximum height of the region of interest &#40;area of interest&#41; in pixels. The value takes into account any features that may limit the maximum height, e.g., binning.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=HeightMax" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName HeightMax
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/HeightMax";
            }
        }

        /// <summary><para>Enables the selected lookup table &#40;LUT&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: LUTSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LUTEnable" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName LUTEnable
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/LUTEnable";
            }
        }

        /// <summary><para>Pixel value to be replaced with the LUT Value pixel value.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: LUTSelector</para>
        /// <para>Selecting Parameters: LUTValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LUTIndex" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName LUTIndex
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/LUTIndex";
            }
        }

        /// <summary><para>Sets the lookup table &#40;LUT&#41; to be configured. All changes to the LUT settings will be applied to the selected LUT.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: LUTEnable, LUTIndex, LUTValue and LUTValueAll</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LUTSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LUTSelectorEnum LUTSelector
        {
            get
            {
                if (m_LUTSelectorCached == null)
                {
                    m_LUTSelectorCached = new LUTSelectorEnum();
                }
                return m_LUTSelectorCached;
            }
        }

        /// <summary><para>New pixel value to replace the LUT Index pixel value.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: LUTSelector and LUTIndex</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LUTValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName LUTValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/LUTValue";
            }
        }

        /// <summary><para>Sets the light source preset. The colors in the image will be corrected so that they are appropriate for the selected light source.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LightSourcePreset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LightSourcePresetEnum LightSourcePreset
        {
            get
            {
                if (m_LightSourcePresetCached == null)
                {
                    m_LightSourcePresetCached = new LightSourcePresetEnum();
                }
                return m_LightSourcePresetCached;
            }
        }

        /// <summary><para>Line debouncer time in microseconds. The Line Debouncer allows you to filter out invalid hardware signals by specifying a minimum signal length.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineDebouncerTime" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName LineDebouncerTime
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/LineDebouncerTime";
            }
        }

        /// <summary><para>Indicates the electrical configuration of the currently selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineFormat" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LineFormatEnum LineFormat
        {
            get
            {
                if (m_LineFormatCached == null)
                {
                    m_LineFormatCached = new LineFormatEnum();
                }
                return m_LineFormatCached;
            }
        }

        /// <summary><para>Enables the signal inverter function for the currently selected input or output line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineInverter" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName LineInverter
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/LineInverter";
            }
        }

        /// <summary><para>Indicates the line logic of the currently selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineLogic" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LineLogicEnum LineLogic
        {
            get
            {
                if (m_LineLogicCached == null)
                {
                    m_LineLogicCached = new LineLogicEnum();
                }
                return m_LineLogicCached;
            }
        }

        /// <summary><para>Minimum signal width of an output signal &#40;in microseconds&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineMinimumOutputPulseWidth" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName LineMinimumOutputPulseWidth
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/LineMinimumOutputPulseWidth";
            }
        }

        /// <summary><para>Sets the mode for the selected line. This controls whether the physical line is used to input or output a signal.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LineModeEnum LineMode
        {
            get
            {
                if (m_LineModeCached == null)
                {
                    m_LineModeCached = new LineModeEnum();
                }
                return m_LineModeCached;
            }
        }

        /// <summary><para>Indicates whether an overload condition has been detected on the selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineOverloadStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName LineOverloadStatus
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/LineOverloadStatus";
            }
        }

        /// <summary><para>Sets the I/O line to be configured. All changes to the line settings will be applied to the selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: LineMode, LineFormat, LineLogic, LineSource, LineInverter, LineDebouncerTime, LineMinimumOutputPulseWidth, LineOverloadStatus and LineStatus</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LineSelectorEnum LineSelector
        {
            get
            {
                if (m_LineSelectorCached == null)
                {
                    m_LineSelectorCached = new LineSelectorEnum();
                }
                return m_LineSelectorCached;
            }
        }

        /// <summary><para>Sets the source signal for the currently selected line. The currently selected line must be an output line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static LineSourceEnum LineSource
        {
            get
            {
                if (m_LineSourceCached == null)
                {
                    m_LineSourceCached = new LineSourceEnum();
                }
                return m_LineSourceCached;
            }
        }

        /// <summary><para>Indicates the current logical state of the selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName LineStatus
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/LineStatus";
            }
        }

        /// <summary><para>Single bit field indicating the current logical state of all available line signals at time of polling.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineStatusAll" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName LineStatusAll
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/LineStatusAll";
            }
        }

        /// <summary><para>Amount of noise reduction to be applied. The higher the value, the less chroma noise will be visible in your images. However, excessively high values may result in image information loss.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=NoiseReduction" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName NoiseReduction
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/NoiseReduction";
            }
        }

        /// <summary><para>Horizontal offset from the left side of the sensor to the region of interest &#40;area of interest&#41; &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=OffsetX" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName OffsetX
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/OffsetX";
            }
        }

        /// <summary><para>Vertical offset from the top of the sensor to the region of interest &#40;area of interest&#41; &#40;in pixels&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=OffsetY" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName OffsetY
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/OffsetY";
            }
        }

        /// <summary><para>Size of the payload in bytes. This is the total number of bytes sent in the payload.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PayloadSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName PayloadSize
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/PayloadSize";
            }
        }

        /// <summary><para>Enables Basler PGI image optimizations.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PgiMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static PgiModeEnum PgiMode
        {
            get
            {
                if (m_PgiModeCached == null)
                {
                    m_PgiModeCached = new PgiModeEnum();
                }
                return m_PgiModeCached;
            }
        }

        /// <summary><para>Indicates the alignment of the camera&#39;s Bayer filter to the pixels in the acquired images.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelColorFilter" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static PixelColorFilterEnum PixelColorFilter
        {
            get
            {
                if (m_PixelColorFilterCached == null)
                {
                    m_PixelColorFilterCached = new PixelColorFilterEnum();
                }
                return m_PixelColorFilterCached;
            }
        }

        /// <summary><para>Maximum possible pixel value that can be transferred from the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelDynamicRangeMax" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName PixelDynamicRangeMax
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/PixelDynamicRangeMax";
            }
        }

        /// <summary><para>Minimum possible pixel value that can be transferred from the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelDynamicRangeMin" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName PixelDynamicRangeMin
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/PixelDynamicRangeMin";
            }
        }

        /// <summary><para>Sets the format of the pixel data transmitted by the camera. The available pixel formats depend on the camera model and whether the camera is monochrome or color.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelFormat" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static PixelFormatEnum PixelFormat
        {
            get
            {
                if (m_PixelFormatCached == null)
                {
                    m_PixelFormatCached = new PixelFormatEnum();
                }
                return m_PixelFormatCached;
            }
        }

        /// <summary><para>Indicates the depth of the pixel values in the image &#40;in bits per pixel&#41;. The potential values depend on the pixel format setting.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static PixelSizeEnum PixelSize
        {
            get
            {
                if (m_PixelSizeCached == null)
                {
                    m_PixelSizeCached = new PixelSizeEnum();
                }
                return m_PixelSizeCached;
            }
        }

        /// <summary><para>Enables the output of color-improved raw image data. If enabled, color transformation and color adjustment will be applied to Bayer pixel formats.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ROIZoneSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ROIZoneModeEnum ROIZoneMode
        {
            get
            {
                if (m_ROIZoneModeCached == null)
                {
                    m_ROIZoneModeCached = new ROIZoneModeEnum();
                }
                return m_ROIZoneModeCached;
            }
        }

        /// <summary><para>Vertical offset of the currently selected ROI zone.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ROIZoneSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneOffset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ROIZoneOffset
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ROIZoneOffset";
            }
        }

        /// <summary><para>Sets the ROI zone that can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ROIZoneMode, ROIZoneSize and ROIZoneOffset</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ROIZoneSelectorEnum ROIZoneSelector
        {
            get
            {
                if (m_ROIZoneSelectorCached == null)
                {
                    m_ROIZoneSelectorCached = new ROIZoneSelectorEnum();
                }
                return m_ROIZoneSelectorCached;
            }
        }

        /// <summary><para>Height of the currently selected ROI zone.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ROIZoneSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName ROIZoneSize
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/ROIZoneSize";
            }
        }

        /// <summary><para>Removes the factory-set limit of the selected parameter. If the factory limits are removed, a wider range of parameter values is available and only subect to technical restrictions. Choosing parameter values outside of the factory limits may affect image quality.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: RemoveParameterLimitSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=RemoveParameterLimit" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName RemoveParameterLimit
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/RemoveParameterLimit";
            }
        }

        /// <summary><para>Sets the parameter whose factory limits can be removed. The factory limits can be removed using the Remove Limits parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: RemoveParameterLimit</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=RemoveParameterLimitSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static RemoveParameterLimitSelectorEnum RemoveParameterLimitSelector
        {
            get
            {
                if (m_RemoveParameterLimitSelectorCached == null)
                {
                    m_RemoveParameterLimitSelectorCached = new RemoveParameterLimitSelectorEnum();
                }
                return m_RemoveParameterLimitSelectorCached;
            }
        }

        /// <summary><para>Maximum frame acquisition rate with current camera settings &#40;in frames per second&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ResultingFrameRate" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ResultingFrameRate
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ResultingFrameRate";
            }
        }

        /// <summary><para>Enables horizontal mirroring of the image. The pixel values of every line in a captured image will be swapped along the line&#39;s center. You can use the ROI feature when using the Reverse X feature. The position of the ROI relative to the sensor remains the same.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ReverseX" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName ReverseX
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/ReverseX";
            }
        }

        /// <summary><para>Enables vertical mirroring of the image. The pixel values of every column in a captured image will be swapped along the column&#39;s center. You can use the ROI feature when using the Reverse Y feature. The position of the ROI relative to the sensor remains the same.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ReverseY" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName ReverseY
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/ReverseY";
            }
        }

        /// <summary><para>For information only. May be required when contacting Basler support.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SIPayloadFinalTransfer1Size" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SIPayloadFinalTransfer1Size
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SIPayloadFinalTransfer1Size";
            }
        }

        /// <summary><para>For information only. May be required when contacting Basler support.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SIPayloadFinalTransfer2Size" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SIPayloadFinalTransfer2Size
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SIPayloadFinalTransfer2Size";
            }
        }

        /// <summary><para>For information only. May be required when contacting Basler support.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SIPayloadTransferCount" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SIPayloadTransferCount
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SIPayloadTransferCount";
            }
        }

        /// <summary><para>For information only. May be required when contacting Basler support.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SIPayloadTransferSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SIPayloadTransferSize
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SIPayloadTransferSize";
            }
        }

        /// <summary><para>Horizontal scaling factor.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ScalingHorizontal" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ScalingHorizontal
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ScalingHorizontal";
            }
        }

        /// <summary><para>Vertical scaling factor.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ScalingVertical" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName ScalingVertical
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/ScalingVertical";
            }
        }

        /// <summary><para>Height of the camera&#39;s sensor in pixels.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SensorHeight" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SensorHeight
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SensorHeight";
            }
        }

        /// <summary><para>Sets the sensor readout mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SensorReadoutMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SensorReadoutModeEnum SensorReadoutMode
        {
            get
            {
                if (m_SensorReadoutModeCached == null)
                {
                    m_SensorReadoutModeCached = new SensorReadoutModeEnum();
                }
                return m_SensorReadoutModeCached;
            }
        }

        /// <summary><para>Sensor readout time with current settings.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SensorReadoutTime" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName SensorReadoutTime
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/SensorReadoutTime";
            }
        }

        /// <summary><para>Width of the camera&#39;s sensor in pixels.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SensorWidth" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SensorWidth
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SensorWidth";
            }
        }

        /// <summary><para>Sets whether the sequencer can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerConfigurationMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SequencerConfigurationModeEnum SequencerConfigurationMode
        {
            get
            {
                if (m_SequencerConfigurationModeCached == null)
                {
                    m_SequencerConfigurationModeCached = new SequencerConfigurationModeEnum();
                }
                return m_SequencerConfigurationModeCached;
            }
        }

        /// <summary><para>Sets whether the sequencer can be used for image acquisition.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SequencerModeEnum SequencerMode
        {
            get
            {
                if (m_SequencerModeCached == null)
                {
                    m_SequencerModeCached = new SequencerModeEnum();
                }
                return m_SequencerModeCached;
            }
        }

        /// <summary><para>Sequencer path to be used.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector</para>
        /// <para>Selecting Parameters: SequencerSetNext, SequencerTriggerSource and SequencerTriggerActivation</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerPathSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SequencerPathSelector
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SequencerPathSelector";
            }
        }

        /// <summary><para>Index number of the current sequencer set, i.e., of the sequencer set whose parameter values are currently in the active set.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetActive" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SequencerSetActive
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SequencerSetActive";
            }
        }

        /// <summary><para>Loads the parameter values of a sequencer set into the active set. The sequencer set will then be the current set.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetLoad" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName SequencerSetLoad
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/SequencerSetLoad";
            }
        }

        /// <summary><para>Sequencer set that follows the current sequence set.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector and SequencerPathSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetNext" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SequencerSetNext
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SequencerSetNext";
            }
        }

        /// <summary><para>Saves the sequencer parameter values that are currently in the active set. The values will be saved in the sequencer set whose sequencer set index number is currently selected.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetSave" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName SequencerSetSave
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/SequencerSetSave";
            }
        }

        /// <summary><para>The sequencer set to be configured. Sequencer sets are identified by their sequencer set index numbers.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: SequencerTriggerActivation, SequencerTriggerSource, SequencerSetNext, SequencerPathSelector, SequencerSetSave and SequencerSetLoad</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SequencerSetSelector
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SequencerSetSelector";
            }
        }

        /// <summary><para>Sequencer set that will be used with the first Frame Start trigger after the Sequencer Mode parameter was set to On. Only sequencer set 0 is available.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerSetStart" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName SequencerSetStart
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/SequencerSetStart";
            }
        }

        /// <summary><para>Sets the logical state that makes the sequencer advance to the next. Currently, only High is available.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector and SequencerPathSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerTriggerActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SequencerTriggerActivationEnum SequencerTriggerActivation
        {
            get
            {
                if (m_SequencerTriggerActivationCached == null)
                {
                    m_SequencerTriggerActivationCached = new SequencerTriggerActivationEnum();
                }
                return m_SequencerTriggerActivationCached;
            }
        }

        /// <summary><para>Sets the trigger source for sequencer set advance with the currently selected path.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector and SequencerPathSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerTriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SequencerTriggerSourceEnum SequencerTriggerSource
        {
            get
            {
                if (m_SequencerTriggerSourceCached == null)
                {
                    m_SequencerTriggerSourceCached = new SequencerTriggerSourceEnum();
                }
                return m_SequencerTriggerSourceCached;
            }
        }

        /// <summary><para>Sharpening value to be applied. The higher the sharpness, the more distinct the image subject&#39;s contours will be. However, excessively high values may result in image information loss.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SharpnessEnhancement" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName SharpnessEnhancement
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/SharpnessEnhancement";
            }
        }

        /// <summary><para>Sets the shutter mode of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ShutterMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static ShutterModeEnum ShutterMode
        {
            get
            {
                if (m_ShutterModeCached == null)
                {
                    m_ShutterModeCached = new ShutterModeEnum();
                }
                return m_ShutterModeCached;
            }
        }

        /// <summary><para>Executes the selected software signal.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: SoftwareSignalSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SoftwareSignalPulse" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName SoftwareSignalPulse
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/SoftwareSignalPulse";
            }
        }

        /// <summary><para>Sets the software signal to be executed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: SoftwareSignalPulse</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SoftwareSignalSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static SoftwareSignalSelectorEnum SoftwareSignalSelector
        {
            get
            {
                if (m_SoftwareSignalSelectorCached == null)
                {
                    m_SoftwareSignalSelectorCached = new SoftwareSignalSelectorEnum();
                }
                return m_SoftwareSignalSelectorCached;
            }
        }

        /// <summary><para>Indicates the temperature state.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TemperatureState" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TemperatureStateEnum TemperatureState
        {
            get
            {
                if (m_TemperatureStateCached == null)
                {
                    m_TemperatureStateCached = new TemperatureStateEnum();
                }
                return m_TemperatureStateCached;
            }
        }

        /// <summary><para>Allows you to turn a moving test image into a fixed one. The test image will be displayed at its starting position and will stay fixed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TestImageResetAndHold" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName TestImageResetAndHold
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/TestImageResetAndHold";
            }
        }

        /// <summary><para>Sets the test image to display.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TestImageSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TestImageSelectorEnum TestImageSelector
        {
            get
            {
                if (m_TestImageSelectorCached == null)
                {
                    m_TestImageSelectorCached = new TestImageSelectorEnum();
                }
                return m_TestImageSelectorCached;
            }
        }

        /// <summary><para>Delay of the currently selected timer in microseconds.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: TimerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerDelay" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName TimerDelay
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/TimerDelay";
            }
        }

        /// <summary><para>Duration of the currently selected timer in microseconds.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: TimerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerDuration" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName TimerDuration
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/TimerDuration";
            }
        }

        /// <summary><para>Sets the timer to be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: TimerDuration, TimerDelay and TimerTriggerSource</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TimerSelectorEnum TimerSelector
        {
            get
            {
                if (m_TimerSelectorCached == null)
                {
                    m_TimerSelectorCached = new TimerSelectorEnum();
                }
                return m_TimerSelectorCached;
            }
        }

        /// <summary><para>Sets the internal camera signal used to trigger the selected timer.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: TimerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerTriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TimerTriggerSourceEnum TimerTriggerSource
        {
            get
            {
                if (m_TimerTriggerSourceCached == null)
                {
                    m_TimerTriggerSourceCached = new TimerTriggerSourceEnum();
                }
                return m_TimerTriggerSourceCached;
            }
        }

        /// <summary><para>Latches the current timestamp counter and stores its value in the Timestamp Latch Value parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimestampLatch" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName TimestampLatch
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/TimestampLatch";
            }
        }

        /// <summary><para>Latched value of the timestamp counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimestampLatchValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName TimestampLatchValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/TimestampLatchValue";
            }
        }

        /// <summary><para>Sets the type of signal transition that will activate the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TriggerActivationEnum TriggerActivation
        {
            get
            {
                if (m_TriggerActivationCached == null)
                {
                    m_TriggerActivationCached = new TriggerActivationEnum();
                }
                return m_TriggerActivationCached;
            }
        }

        /// <summary><para>Trigger delay time in microseconds. The delay is applied after the trigger has been received and before effectively activating the trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerDelay" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.FloatName TriggerDelay
        {
            get
            {
                return (Basler.Pylon.FloatName)"@CameraDevice/TriggerDelay";
            }
        }

        /// <summary><para>Sets the mode for the currently selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TriggerModeEnum TriggerMode
        {
            get
            {
                if (m_TriggerModeCached == null)
                {
                    m_TriggerModeCached = new TriggerModeEnum();
                }
                return m_TriggerModeCached;
            }
        }

        /// <summary><para>Sets the trigger type to be configured. All changes to the trigger settings will be applied to the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: TriggerMode, TriggerSoftware, TriggerSource and TriggerActivation</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TriggerSelectorEnum TriggerSelector
        {
            get
            {
                if (m_TriggerSelectorCached == null)
                {
                    m_TriggerSelectorCached = new TriggerSelectorEnum();
                }
                return m_TriggerSelectorCached;
            }
        }

        /// <summary><para>Generates a software trigger signal. The software trigger signal will be used if the Trigger Source parameter is set to Trigger Software.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerSoftware" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName TriggerSoftware
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/TriggerSoftware";
            }
        }

        /// <summary><para>Sets the source signal for the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static TriggerSourceEnum TriggerSource
        {
            get
            {
                if (m_TriggerSourceCached == null)
                {
                    m_TriggerSourceCached = new TriggerSourceEnum();
                }
                return m_TriggerSourceCached;
            }
        }

        /// <summary><para>User-defined value. The value can serve as storage location for the camera user. It has no impact on the operation of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: UserDefinedValueSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserDefinedValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName UserDefinedValue
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/UserDefinedValue";
            }
        }

        /// <summary><para>Sets the user-defined value to set or read.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: UserDefinedValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserDefinedValueSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static UserDefinedValueSelectorEnum UserDefinedValueSelector
        {
            get
            {
                if (m_UserDefinedValueSelectorCached == null)
                {
                    m_UserDefinedValueSelectorCached = new UserDefinedValueSelectorEnum();
                }
                return m_UserDefinedValueSelectorCached;
            }
        }

        /// <summary><para>Sets the user-settable output signal to be configured. All changes to the user-settable output signal settings will be applied to the selected user-settable output signal.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: UserOutputValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserOutputSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static UserOutputSelectorEnum UserOutputSelector
        {
            get
            {
                if (m_UserOutputSelectorCached == null)
                {
                    m_UserOutputSelectorCached = new UserOutputSelectorEnum();
                }
                return m_UserOutputSelectorCached;
            }
        }

        /// <summary><para>Enables the selected user-settable output line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: UserOutputSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserOutputValue" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.BooleanName UserOutputValue
        {
            get
            {
                return (Basler.Pylon.BooleanName)"@CameraDevice/UserOutputValue";
            }
        }

        /// <summary><para>Single bit field that sets the state of all user-settable output signals in one access.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserOutputValueAll" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName UserOutputValueAll
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/UserOutputValueAll";
            }
        }

        /// <summary><para>Sets the user set or the factory set to be used as the startup set. The startup set will be loaded as the active set whenever the camera is powered on or reset.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetDefault" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static UserSetDefaultEnum UserSetDefault
        {
            get
            {
                if (m_UserSetDefaultCached == null)
                {
                    m_UserSetDefaultCached = new UserSetDefaultEnum();
                }
                return m_UserSetDefaultCached;
            }
        }

        /// <summary><para>Loads the selected set into the camera&#39;s volatile memory and makes it the active configuration set. After the selected set has been loaded, the parameters in that set will control the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: UserSetSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetLoad" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName UserSetLoad
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/UserSetLoad";
            }
        }

        /// <summary><para>Saves the current active set as the selected user set.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: UserSetSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetSave" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName UserSetSave
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/UserSetSave";
            }
        }

        /// <summary><para>Sets the user set or the factory set to load, save, or configure.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: UserSetSave and UserSetLoad</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static UserSetSelectorEnum UserSetSelector
        {
            get
            {
                if (m_UserSetSelectorCached == null)
                {
                    m_UserSetSelectorCached = new UserSetSelectorEnum();
                }
                return m_UserSetSelectorCached;
            }
        }

        /// <summary><para>Loads the vignetting correction data into the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=VignettingCorrectionLoad" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.CommandName VignettingCorrectionLoad
        {
            get
            {
                return (Basler.Pylon.CommandName)"@CameraDevice/VignettingCorrectionLoad";
            }
        }

        /// <summary><para>The Vignetting Correction feature allows you to remove vignetting artifacts from your images. To do this, you first have to create vignetting correction data. For more information, see the Basler Product Documentation.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=VignettingCorrectionMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static VignettingCorrectionModeEnum VignettingCorrectionMode
        {
            get
            {
                if (m_VignettingCorrectionModeCached == null)
                {
                    m_VignettingCorrectionModeCached = new VignettingCorrectionModeEnum();
                }
                return m_VignettingCorrectionModeCached;
            }
        }

        /// <summary><para>Width of the camera&#39;s region of interest &#40;area of interest&#41; in pixels. Depending on the camera model, the parameter can be set in different increments.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=Width" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName Width
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/Width";
            }
        }

        /// <summary><para>Maximum width of the region of interest &#40;area of interest&#41; in pixels. The value takes into account any function that may limit the maximum width.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=WidthMax" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        public static Basler.Pylon.IntegerName WidthMax
        {
            get
            {
                return (Basler.Pylon.IntegerName)"@CameraDevice/WidthMax";
            }
        }



        /// <tocexclude/>
        /// <summary><para>Sets the image acquisition mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class AcquisitionModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The acquisition mode is set to Continuous. The camera will acquire images until acquisition is stopped.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Continuous
            {
                get
                {
                    return "Continuous";
                }
            }

            /// <summary><para>The acquisition mode is set to Single Frame. The camera will acquire a single image.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SingleFrame
            {
                get
                {
                    return "SingleFrame";
                }
            }

            /// <summary>The full name of AcquisitionMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/AcquisitionMode";
                }
            }

            /// <summary>The full name of AcquisitionMode</summary>
            /// <returns>Returns the full name of AcquisitionMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static AcquisitionModeEnum m_AcquisitionModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the signal whose status you want to check. Its status can be checked by reading the Acquisition Status parameter value.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: AcquisitionStatus</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AcquisitionStatusSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class AcquisitionStatusSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>A check determines whether the camera is currently waiting for a frame burst trigger.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameBurstTriggerWait
            {
                get
                {
                    return "FrameBurstTriggerWait";
                }
            }

            /// <summary><para>A check determines whether the camera is currently waiting for a frame trigger.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameTriggerWait
            {
                get
                {
                    return "FrameTriggerWait";
                }
            }

            /// <summary>The full name of AcquisitionStatusSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/AcquisitionStatusSelector";
                }
            }

            /// <summary>The full name of AcquisitionStatusSelector</summary>
            /// <returns>Returns the full name of AcquisitionStatusSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static AcquisitionStatusSelectorEnum m_AcquisitionStatusSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets how gain and exposure time will be balanced when the camera is making automatic adjustments.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionProfile" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class AutoFunctionProfileEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Exposure time is kept as low as possible during automatic adjustments.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String MinimizeExposureTime
            {
                get
                {
                    return "MinimizeExposureTime";
                }
            }

            /// <summary><para>Gain is kept as low as possible during automatic adjustments.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String MinimizeGain
            {
                get
                {
                    return "MinimizeGain";
                }
            }

            /// <summary>The full name of AutoFunctionProfile</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/AutoFunctionProfile";
                }
            }

            /// <summary>The full name of AutoFunctionProfile</summary>
            /// <returns>Returns the full name of AutoFunctionProfile</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static AutoFunctionProfileEnum m_AutoFunctionProfileCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which auto function ROI can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: AutoFunctionROIWidth, AutoFunctionROIHeight, AutoFunctionROIOffsetX, AutoFunctionROIOffsetY, AutoFunctionROIUseBrightness and AutoFunctionROIUseWhiteBalance</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=AutoFunctionROISelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class AutoFunctionROISelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Auto function ROI 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ROI1
            {
                get
                {
                    return "ROI1";
                }
            }

            /// <summary><para>Auto function ROI 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ROI2
            {
                get
                {
                    return "ROI2";
                }
            }

            /// <summary>The full name of AutoFunctionROISelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/AutoFunctionROISelector";
                }
            }

            /// <summary>The full name of AutoFunctionROISelector</summary>
            /// <returns>Returns the full name of AutoFunctionROISelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static AutoFunctionROISelectorEnum m_AutoFunctionROISelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Reports the baud rate of the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortBaudRate" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialPortBaudRateEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialPortBaudRate</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialPortBaudRate";
                }
            }

            /// <summary>The full name of BLCSerialPortBaudRate</summary>
            /// <returns>Returns the full name of BLCSerialPortBaudRate</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialPortBaudRateEnum m_BLCSerialPortBaudRateCached = null;

        /// <tocexclude/>
        /// <summary><para>Reports the parity bit configuration of the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortParity" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialPortParityEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialPortParity</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialPortParity";
                }
            }

            /// <summary>The full name of BLCSerialPortParity</summary>
            /// <returns>Returns the full name of BLCSerialPortParity</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialPortParityEnum m_BLCSerialPortParityCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the signal source for the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialPortSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialPortSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialPortSource";
                }
            }

            /// <summary>The full name of BLCSerialPortSource</summary>
            /// <returns>Returns the full name of BLCSerialPortSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialPortSourceEnum m_BLCSerialPortSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Reports the number of stop bits used by the serial communication module.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialPortStopBits" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialPortStopBitsEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialPortStopBits</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialPortStopBits";
                }
            }

            /// <summary>The full name of BLCSerialPortStopBits</summary>
            /// <returns>Returns the full name of BLCSerialPortStopBits</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialPortStopBitsEnum m_BLCSerialPortStopBitsCached = null;

        /// <tocexclude/>
        /// <summary><para>Reports the status of the serial communication receive queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialReceiveQueueStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialReceiveQueueStatusEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialReceiveQueueStatus</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialReceiveQueueStatus";
                }
            }

            /// <summary>The full name of BLCSerialReceiveQueueStatus</summary>
            /// <returns>Returns the full name of BLCSerialReceiveQueueStatus</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialReceiveQueueStatusEnum m_BLCSerialReceiveQueueStatusCached = null;

        /// <tocexclude/>
        /// <summary><para>Reports the status of the serial communication transmit queue.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BLCSerialTransmitQueueStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BLCSerialTransmitQueueStatusEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BLCSerialTransmitQueueStatus</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BLCSerialTransmitQueueStatus";
                }
            }

            /// <summary>The full name of BLCSerialTransmitQueueStatus</summary>
            /// <returns>Returns the full name of BLCSerialTransmitQueueStatus</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BLCSerialTransmitQueueStatusEnum m_BLCSerialTransmitQueueStatusCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which color channel can be adjusted when performing manual white balance. All changes to the Balance Ratio parameter will be applied to the selected color channel.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: BalanceRatio</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BalanceRatioSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BalanceRatioSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BalanceRatioSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BalanceRatioSelector";
                }
            }

            /// <summary>The full name of BalanceRatioSelector</summary>
            /// <returns>Returns the full name of BalanceRatioSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BalanceRatioSelectorEnum m_BalanceRatioSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the operation mode of the Balance White Auto auto function.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BalanceWhiteAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BalanceWhiteAutoEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BalanceWhiteAuto</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BalanceWhiteAuto";
                }
            }

            /// <summary>The full name of BalanceWhiteAuto</summary>
            /// <returns>Returns the full name of BalanceWhiteAuto</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BalanceWhiteAutoEnum m_BalanceWhiteAutoCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the binning mode for horizontal binning.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningHorizontalMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BinningHorizontalModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The values of the binned pixels are averaged. This increases the signal-to-noise ratio without affecting the camera&#39;s response to light.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Average
            {
                get
                {
                    return "Average";
                }
            }

            /// <summary><para>The values of the binned pixels are summed. This increases the camera&#39;s response to light and the signal-to-noise ratio.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Sum
            {
                get
                {
                    return "Sum";
                }
            }

            /// <summary>The full name of BinningHorizontalMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BinningHorizontalMode";
                }
            }

            /// <summary>The full name of BinningHorizontalMode</summary>
            /// <returns>Returns the full name of BinningHorizontalMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BinningHorizontalModeEnum m_BinningHorizontalModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the binning mode for vertical binning.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BinningVerticalMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BinningVerticalModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The values of the binned pixels are averaged. This increases the signal-to-noise ratio without affecting the camera&#39;s response to light.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Average
            {
                get
                {
                    return "Average";
                }
            }

            /// <summary><para>The values of the binned pixels are summed. This increases the camera&#39;s response to light and the signal-to-noise ratio.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Sum
            {
                get
                {
                    return "Sum";
                }
            }

            /// <summary>The full name of BinningVerticalMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BinningVerticalMode";
                }
            }

            /// <summary>The full name of BinningVerticalMode</summary>
            /// <returns>Returns the full name of BinningVerticalMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BinningVerticalModeEnum m_BinningVerticalModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which sensor tap can be configured. All changes to the Black Level parameter will be applied to the selected sensor tap.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: BlackLevel</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BlackLevelSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BlackLevelSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The black level value is applied to all sensor taps.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String All
            {
                get
                {
                    return "All";
                }
            }

            /// <summary>The full name of BlackLevelSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BlackLevelSelector";
                }
            }

            /// <summary>The full name of BlackLevelSelector</summary>
            /// <returns>Returns the full name of BlackLevelSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BlackLevelSelectorEnum m_BlackLevelSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the contrast mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslContrastMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslContrastModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslContrastMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslContrastMode";
                }
            }

            /// <summary>The full name of BslContrastMode</summary>
            /// <returns>Returns the full name of BslContrastMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslContrastModeEnum m_BslContrastModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates whether any of the light devices are currently experiencing problems.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlErrorStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightControlErrorStatusEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Light device 1 is experiencing problems. For more information, select the device using the Light Device Selector parameter and then check the Light Device Last Error parameter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Device1
            {
                get
                {
                    return "Device1";
                }
            }

            /// <summary><para>Light device 2 is experiencing problems. For more information, select the device using the Light Device Selector parameter and then check the Light Device Last Error parameter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Device2
            {
                get
                {
                    return "Device2";
                }
            }

            /// <summary><para>Light device 3 is experiencing problems. For more information, select the device using the Light Device Selector parameter and then check the Light Device Last Error parameter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Device3
            {
                get
                {
                    return "Device3";
                }
            }

            /// <summary><para>Light device 4 is experiencing problems. For more information, select the device using the Light Device Selector parameter and then check the Light Device Last Error parameter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Device4
            {
                get
                {
                    return "Device4";
                }
            }

            /// <summary><para>Multiple light devices are experiencing problems. For more information, select one device after the other using the Light Device Selector parameter and check the Light Device Last Error parameter to find out which devices are experiencing problems.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String MultipleDevices
            {
                get
                {
                    return "MultipleDevices";
                }
            }

            /// <summary><para>No error was detected.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String NoError
            {
                get
                {
                    return "NoError";
                }
            }

            /// <summary>The full name of BslLightControlErrorStatus</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightControlErrorStatus";
                }
            }

            /// <summary>The full name of BslLightControlErrorStatus</summary>
            /// <returns>Returns the full name of BslLightControlErrorStatus</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightControlErrorStatusEnum m_BslLightControlErrorStatusCached = null;

        /// <tocexclude/>
        /// <summary><para>Enables/disables the light control features.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightControlModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The light control features are disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The light control features are enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of BslLightControlMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightControlMode";
                }
            }

            /// <summary>The full name of BslLightControlMode</summary>
            /// <returns>Returns the full name of BslLightControlMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightControlModeEnum m_BslLightControlModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which line is used to control the light features.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightControlSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Line 3 is used to control the light features.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line3
            {
                get
                {
                    return "Line3";
                }
            }

            /// <summary><para>Line 4 is used to control the light features.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line4
            {
                get
                {
                    return "Line4";
                }
            }

            /// <summary><para>No line is used to control the light features.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary>The full name of BslLightControlSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightControlSource";
                }
            }

            /// <summary>The full name of BslLightControlSource</summary>
            /// <returns>Returns the full name of BslLightControlSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightControlSourceEnum m_BslLightControlSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the current state of the light control mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightControlStatusEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>No light device has been detected. This could be because no light device is connected to your computer or because the device enumeration failed.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Idle
            {
                get
                {
                    return "Idle";
                }
            }

            /// <summary><para>The light control mode is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The light device is ready for use.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Ready
            {
                get
                {
                    return "Ready";
                }
            }

            /// <summary><para>The controller ist searching for light devices connected to your camera.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Searching
            {
                get
                {
                    return "Searching";
                }
            }

            /// <summary><para>Parameters are being updated.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Updating
            {
                get
                {
                    return "Updating";
                }
            }

            /// <summary>The full name of BslLightControlStatus</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightControlStatus";
                }
            }

            /// <summary>The full name of BslLightControlStatus</summary>
            /// <returns>Returns the full name of BslLightControlStatus</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightControlStatusEnum m_BslLightControlStatusCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which signal is used to trigger the light in strobe mode. The default setting is Exposure Active.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightControlTriggerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightControlTriggerModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Exposure Active signal is used to trigger the light in strobe mode.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExposureActive
            {
                get
                {
                    return "ExposureActive";
                }
            }

            /// <summary><para>The Flash Window signal is used to trigger the light in strobe mode.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FlashWindow
            {
                get
                {
                    return "FlashWindow";
                }
            }

            /// <summary>The full name of BslLightControlTriggerMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightControlTriggerMode";
                }
            }

            /// <summary>The full name of BslLightControlTriggerMode</summary>
            /// <returns>Returns the full name of BslLightControlTriggerMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightControlTriggerModeEnum m_BslLightControlTriggerModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Changes the ID of the currently selected light device. The new ID will be assigned immediately.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceChangeID" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceChangeIDEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceChangeID</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceChangeID";
                }
            }

            /// <summary>The full name of BslLightDeviceChangeID</summary>
            /// <returns>Returns the full name of BslLightDeviceChangeID</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceChangeIDEnum m_BslLightDeviceChangeIDCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets how the light device is controlled.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceControlMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceControlModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceControlMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceControlMode";
                }
            }

            /// <summary>The full name of BslLightDeviceControlMode</summary>
            /// <returns>Returns the full name of BslLightDeviceControlMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceControlModeEnum m_BslLightDeviceControlModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the last light device error.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceLastError" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceLastErrorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceLastError</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceLastError";
                }
            }

            /// <summary>The full name of BslLightDeviceLastError</summary>
            /// <returns>Returns the full name of BslLightDeviceLastError</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceLastErrorEnum m_BslLightDeviceLastErrorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the operation mode of the light device.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceOperationMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceOperationModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceOperationMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceOperationMode";
                }
            }

            /// <summary>The full name of BslLightDeviceOperationMode</summary>
            /// <returns>Returns the full name of BslLightDeviceOperationMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceOperationModeEnum m_BslLightDeviceOperationModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which light device can be configured. To populate the list, use the Light Control Enumerate Devices command first. All subsequent parameter changes in this category will be applied to the device selected here.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: BslLightDeviceControlMode, BslLightDeviceMaxCurrent, BslLightDeviceBrightness, BslLightDeviceOperationMode, BslLightDeviceStrobeMode, BslLightDeviceStrobeDuration, BslLightDeviceOverdriveLimit, BslLightDeviceLastError, BslLightDeviceClearLastError, BslLightDeviceChangeID, BslLightDeviceModelName and BslLightDeviceFirmwareVersion</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceSelector";
                }
            }

            /// <summary>The full name of BslLightDeviceSelector</summary>
            /// <returns>Returns the full name of BslLightDeviceSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceSelectorEnum m_BslLightDeviceSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the strobe mode of the light device.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: BslLightDeviceSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslLightDeviceStrobeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslLightDeviceStrobeModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of BslLightDeviceStrobeMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslLightDeviceStrobeMode";
                }
            }

            /// <summary>The full name of BslLightDeviceStrobeMode</summary>
            /// <returns>Returns the full name of BslLightDeviceStrobeMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslLightDeviceStrobeModeEnum m_BslLightDeviceStrobeModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the speed mode of the USB port.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=BslUSBSpeedMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class BslUSBSpeedModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The USB port is operating at High Speed &#40;as specified in the USB standard&#41;.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String HighSpeed
            {
                get
                {
                    return "HighSpeed";
                }
            }

            /// <summary><para>The USB port is operating at SuperSpeed &#40;as specified in the USB standard&#41;.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SuperSpeed
            {
                get
                {
                    return "SuperSpeed";
                }
            }

            /// <summary>The full name of BslUSBSpeedMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/BslUSBSpeedMode";
                }
            }

            /// <summary>The full name of BslUSBSpeedMode</summary>
            /// <returns>Returns the full name of BslUSBSpeedMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static BslUSBSpeedModeEnum m_BslUSBSpeedModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which counter to retrieve chunk data from.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ChunkCounterValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkCounterSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ChunkCounterSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ChunkCounterSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ChunkCounterSelector";
                }
            }

            /// <summary>The full name of ChunkCounterSelector</summary>
            /// <returns>Returns the full name of ChunkCounterSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ChunkCounterSelectorEnum m_ChunkCounterSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which gain channel to retrieve chunk data from.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ChunkGain</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkGainSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ChunkGainSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ChunkGainSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ChunkGainSelector";
                }
            }

            /// <summary>The full name of ChunkGainSelector</summary>
            /// <returns>Returns the full name of ChunkGainSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ChunkGainSelectorEnum m_ChunkGainSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which chunk can be enabled. The chunk can be enabled using the Chunk Enable parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: ChunkEnable</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ChunkSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ChunkSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Counter Value chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String CounterValue
            {
                get
                {
                    return "CounterValue";
                }
            }

            /// <summary><para>The Exposure Time chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExposureTime
            {
                get
                {
                    return "ExposureTime";
                }
            }

            /// <summary><para>The Gain chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Gain
            {
                get
                {
                    return "Gain";
                }
            }

            /// <summary><para>The Line Status All chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String LineStatusAll
            {
                get
                {
                    return "LineStatusAll";
                }
            }

            /// <summary><para>The CRC Checksum chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String PayloadCRC16
            {
                get
                {
                    return "PayloadCRC16";
                }
            }

            /// <summary><para>The Sequencer Set Active chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SequencerSetActive
            {
                get
                {
                    return "SequencerSetActive";
                }
            }

            /// <summary><para>The Timestamp chunk can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Timestamp
            {
                get
                {
                    return "Timestamp";
                }
            }

            /// <summary>The full name of ChunkSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ChunkSelector";
                }
            }

            /// <summary>The full name of ChunkSelector</summary>
            /// <returns>Returns the full name of ChunkSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ChunkSelectorEnum m_ChunkSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which color in your images will be adjusted.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ColorAdjustmentHue and ColorAdjustmentSaturation</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorAdjustmentSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ColorAdjustmentSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ColorAdjustmentSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ColorAdjustmentSelector";
                }
            }

            /// <summary>The full name of ColorAdjustmentSelector</summary>
            /// <returns>Returns the full name of ColorAdjustmentSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ColorAdjustmentSelectorEnum m_ColorAdjustmentSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the color space for image acquisitions. Note that the gamma correction value also influences the perception of brightness in the resulting images.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorSpace" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ColorSpaceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ColorSpace</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ColorSpace";
                }
            }

            /// <summary>The full name of ColorSpace</summary>
            /// <returns>Returns the full name of ColorSpace</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ColorSpaceEnum m_ColorSpaceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which type of color transformation will be performed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: ColorTransformationValueSelector and ColorTransformationValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorTransformationSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ColorTransformationSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ColorTransformationSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ColorTransformationSelector";
                }
            }

            /// <summary>The full name of ColorTransformationSelector</summary>
            /// <returns>Returns the full name of ColorTransformationSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ColorTransformationSelectorEnum m_ColorTransformationSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which element will be entered in the color transformation matrix. Depending on the camera model, some elements in the color transformation matrix may be preset and can&#39;t be changed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: ColorTransformationSelector</para>
        /// <para>Selecting Parameters: ColorTransformationValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ColorTransformationValueSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ColorTransformationValueSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ColorTransformationValueSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ColorTransformationValueSelector";
                }
            }

            /// <summary>The full name of ColorTransformationValueSelector</summary>
            /// <returns>Returns the full name of ColorTransformationValueSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ColorTransformationValueSelectorEnum m_ColorTransformationValueSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which event that increases the currently selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterEventSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class CounterEventSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The selected counter counts the number of Frame Start events.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStart
            {
                get
                {
                    return "FrameStart";
                }
            }

            /// <summary>The full name of CounterEventSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/CounterEventSource";
                }
            }

            /// <summary>The full name of CounterEventSource</summary>
            /// <returns>Returns the full name of CounterEventSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static CounterEventSourceEnum m_CounterEventSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which type of signal transition will reset the counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterResetActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class CounterResetActivationEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The counter is reset on the rising edge of the signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String RisingEdge
            {
                get
                {
                    return "RisingEdge";
                }
            }

            /// <summary>The full name of CounterResetActivation</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/CounterResetActivation";
                }
            }

            /// <summary>The full name of CounterResetActivation</summary>
            /// <returns>Returns the full name of CounterResetActivation</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static CounterResetActivationEnum m_CounterResetActivationCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which source signal will reset the currently selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: CounterSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterResetSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class CounterResetSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The selected counter can be reset by a Counter End 2 signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Counter2End
            {
                get
                {
                    return "Counter2End";
                }
            }

            /// <summary><para>The selected counter can be reset by a signal applied to Line 1.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line1
            {
                get
                {
                    return "Line1";
                }
            }

            /// <summary><para>The selected counter can be reset by a signal applied to Line 3.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line3
            {
                get
                {
                    return "Line3";
                }
            }

            /// <summary><para>The selected counter can be reset by a signal applied to Line 4.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line4
            {
                get
                {
                    return "Line4";
                }
            }

            /// <summary><para>The counter reset is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The selected counter can be reset by a software command.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Software
            {
                get
                {
                    return "Software";
                }
            }

            /// <summary>The full name of CounterResetSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/CounterResetSource";
                }
            }

            /// <summary>The full name of CounterResetSource</summary>
            /// <returns>Returns the full name of CounterResetSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static CounterResetSourceEnum m_CounterResetSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets which counter can be configured. All changes to the counter settings will be applied to the selected counter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: CounterEventSource, CounterResetSource, CounterResetActivation, CounterReset and CounterDuration</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=CounterSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class CounterSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Counter 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Counter1
            {
                get
                {
                    return "Counter1";
                }
            }

            /// <summary><para>Counter 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Counter2
            {
                get
                {
                    return "Counter2";
                }
            }

            /// <summary>The full name of CounterSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/CounterSelector";
                }
            }

            /// <summary>The full name of CounterSelector</summary>
            /// <returns>Returns the full name of CounterSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static CounterSelectorEnum m_CounterSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the demosaicing mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DemosaicingMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class DemosaicingModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of DemosaicingMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/DemosaicingMode";
                }
            }

            /// <summary>The full name of DemosaicingMode</summary>
            /// <returns>Returns the full name of DemosaicingMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static DemosaicingModeEnum m_DemosaicingModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Enables/disables the device link throughput limit. If disabled, the bandwidth used is determined by the settings of various other parameters, e.g., exposure time or frame rate.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: DeviceLinkSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceLinkThroughputLimitMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class DeviceLinkThroughputLimitModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Device Link Throughput Limit parameter is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The Device Link Throughput Limit parameter is enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of DeviceLinkThroughputLimitMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/DeviceLinkThroughputLimitMode";
                }
            }

            /// <summary>The full name of DeviceLinkThroughputLimitMode</summary>
            /// <returns>Returns the full name of DeviceLinkThroughputLimitMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static DeviceLinkThroughputLimitModeEnum m_DeviceLinkThroughputLimitModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the scan type of the camera&#39;s sensor &#40;area or line scan&#41;.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceScanType" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class DeviceScanTypeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The camera has an area scan sensor.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Areascan
            {
                get
                {
                    return "Areascan";
                }
            }

            /// <summary><para>The camera has a line scan sensor.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Linescan
            {
                get
                {
                    return "Linescan";
                }
            }

            /// <summary>The full name of DeviceScanType</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/DeviceScanType";
                }
            }

            /// <summary>The full name of DeviceScanType</summary>
            /// <returns>Returns the full name of DeviceScanType</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static DeviceScanTypeEnum m_DeviceScanTypeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the location in the camera where the temperature will be measured. The temperature can be retrieved using the Device Temperature parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: DeviceTemperature</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=DeviceTemperatureSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class DeviceTemperatureSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The temperature is measured on the core board.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Coreboard
            {
                get
                {
                    return "Coreboard";
                }
            }

            /// <summary>The full name of DeviceTemperatureSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/DeviceTemperatureSelector";
                }
            }

            /// <summary>The full name of DeviceTemperatureSelector</summary>
            /// <returns>Returns the full name of DeviceTemperatureSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static DeviceTemperatureSelectorEnum m_DeviceTemperatureSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Enables event notifications for the currently selected event. The event can selected using the Event Selector parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: EventSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventNotification" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class EventNotificationEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Event notifications are disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>Event notifications are enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of EventNotification</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/EventNotification";
                }
            }

            /// <summary>The full name of EventNotification</summary>
            /// <returns>Returns the full name of EventNotification</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static EventNotificationEnum m_EventNotificationCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the event notification to be enabled. The notification can be enabled using the Event Notification parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: EventNotification</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=EventSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class EventSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Event notifications for the Critical Temperature event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String CriticalTemperature
            {
                get
                {
                    return "CriticalTemperature";
                }
            }

            /// <summary><para>Event notifications for the Exposure End event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExposureEnd
            {
                get
                {
                    return "ExposureEnd";
                }
            }

            /// <summary><para>Event notifications for the Frame Burst Start event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameBurstStart
            {
                get
                {
                    return "FrameBurstStart";
                }
            }

            /// <summary><para>Event notifications for the Frame Burst Start Overtrigger event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameBurstStartOvertrigger
            {
                get
                {
                    return "FrameBurstStartOvertrigger";
                }
            }

            /// <summary><para>Event notifications for the Frame Burst Start Wait event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameBurstStartWait
            {
                get
                {
                    return "FrameBurstStartWait";
                }
            }

            /// <summary><para>Event notifications for the Frame Start event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStart
            {
                get
                {
                    return "FrameStart";
                }
            }

            /// <summary><para>Event notifications for the Frame Start Overtrigger event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStartOvertrigger
            {
                get
                {
                    return "FrameStartOvertrigger";
                }
            }

            /// <summary><para>Event notifications for the Frame Start Wait event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStartWait
            {
                get
                {
                    return "FrameStartWait";
                }
            }

            /// <summary><para>Event notifications for the Over Temperature event can be enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String OverTemperature
            {
                get
                {
                    return "OverTemperature";
                }
            }

            /// <summary>The full name of EventSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/EventSelector";
                }
            }

            /// <summary>The full name of EventSelector</summary>
            /// <returns>Returns the full name of EventSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static EventSelectorEnum m_EventSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the expert feature to be made available. All changes will be applied to the selected feature.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: ExpertFeatureEnable and ExpertFeatureAccessKey</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExpertFeatureAccessSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExpertFeatureAccessSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Expert Feature 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature1
            {
                get
                {
                    return "ExpertFeature1";
                }
            }

            /// <summary><para>Expert Feature 10 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature10
            {
                get
                {
                    return "ExpertFeature10";
                }
            }

            /// <summary><para>Expert Feature 11 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature11
            {
                get
                {
                    return "ExpertFeature11";
                }
            }

            /// <summary><para>Expert Feature 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature2
            {
                get
                {
                    return "ExpertFeature2";
                }
            }

            /// <summary><para>Expert Feature 3 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature3
            {
                get
                {
                    return "ExpertFeature3";
                }
            }

            /// <summary><para>Expert Feature 4 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature4
            {
                get
                {
                    return "ExpertFeature4";
                }
            }

            /// <summary><para>Expert Feature 5 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature5
            {
                get
                {
                    return "ExpertFeature5";
                }
            }

            /// <summary><para>Expert Feature 6 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature6
            {
                get
                {
                    return "ExpertFeature6";
                }
            }

            /// <summary><para>Expert Feature 7 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature7
            {
                get
                {
                    return "ExpertFeature7";
                }
            }

            /// <summary><para>Expert Feature 8 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature8
            {
                get
                {
                    return "ExpertFeature8";
                }
            }

            /// <summary><para>Expert Feature 9 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature9
            {
                get
                {
                    return "ExpertFeature9";
                }
            }

            /// <summary>The full name of ExpertFeatureAccessSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ExpertFeatureAccessSelector";
                }
            }

            /// <summary>The full name of ExpertFeatureAccessSelector</summary>
            /// <returns>Returns the full name of ExpertFeatureAccessSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ExpertFeatureAccessSelectorEnum m_ExpertFeatureAccessSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the operation mode of the Exposure Auto auto function. The Exposure Auto auto function automatically adjusts the exposure time within set limits until a target brightness value has been reached.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExposureAutoEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The exposure time is adjusted continuously while images are being acquired. The adjustment process will continue until the parameter is set to Once or Off.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Continuous
            {
                get
                {
                    return "Continuous";
                }
            }

            /// <summary><para>Automatic exposure time adjustment is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The exposure time is adjusted automatically to reach the specified target value. When the target value has been reached, the auto function will automatically be set to Off and the new parameter value will be applied to the following images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Once
            {
                get
                {
                    return "Once";
                }
            }

            /// <summary>The full name of ExposureAuto</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ExposureAuto";
                }
            }

            /// <summary>The full name of ExposureAuto</summary>
            /// <returns>Returns the full name of ExposureAuto</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ExposureAutoEnum m_ExposureAutoCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the exposure mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExposureModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The exposure mode is set to Timed. In this mode, the exposure time for each frame acquisition is determined by the value of the camera&#39;s Exposure Time &#40;Abs&#41; parameter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Timed
            {
                get
                {
                    return "Timed";
                }
            }

            /// <summary><para>The exposure mode is set to Trigger Width. In this mode, the exposure time for each frame acquisition will be directly controlled by the ExFSTrig signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String TriggerWidth
            {
                get
                {
                    return "TriggerWidth";
                }
            }

            /// <summary>The full name of ExposureMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ExposureMode";
                }
            }

            /// <summary>The full name of ExposureMode</summary>
            /// <returns>Returns the full name of ExposureMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ExposureModeEnum m_ExposureModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the exposure overlap time mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureOverlapTimeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExposureOverlapTimeModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ExposureOverlapTimeMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ExposureOverlapTimeMode";
                }
            }

            /// <summary>The full name of ExposureOverlapTimeMode</summary>
            /// <returns>Returns the full name of ExposureOverlapTimeMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ExposureOverlapTimeModeEnum m_ExposureOverlapTimeModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the exposure time mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ExposureTimeMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExposureTimeModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The exposure time mode is set to Standard.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Standard
            {
                get
                {
                    return "Standard";
                }
            }

            /// <summary><para>The exposure time mode is set to Ultra Short.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UltraShort
            {
                get
                {
                    return "UltraShort";
                }
            }

            /// <summary>The full name of ExposureTimeMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ExposureTimeMode";
                }
            }

            /// <summary>The full name of ExposureTimeMode</summary>
            /// <returns>Returns the full name of ExposureTimeMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ExposureTimeModeEnum m_ExposureTimeModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOpenMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class FileOpenModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Read
            {
                get
                {
                    return "Read";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Write
            {
                get
                {
                    return "Write";
                }
            }

            /// <summary>The full name of FileOpenMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/FileOpenMode";
                }
            }

            /// <summary>The full name of FileOpenMode</summary>
            /// <returns>Returns the full name of FileOpenMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static FileOpenModeEnum m_FileOpenModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector</para>
        /// <para>Selecting Parameters: FileOperationExecute, FileOperationResult, FileOperationStatus, FileAccessLength and FileAccessOffset</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class FileOperationSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Close
            {
                get
                {
                    return "Close";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Open
            {
                get
                {
                    return "Open";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Read
            {
                get
                {
                    return "Read";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Write
            {
                get
                {
                    return "Write";
                }
            }

            /// <summary>The full name of FileOperationSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/FileOperationSelector";
                }
            }

            /// <summary>The full name of FileOperationSelector</summary>
            /// <returns>Returns the full name of FileOperationSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static FileOperationSelectorEnum m_FileOperationSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selected by: FileSelector and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileOperationStatus" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class FileOperationStatusEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Failure
            {
                get
                {
                    return "Failure";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Success
            {
                get
                {
                    return "Success";
                }
            }

            /// <summary>The full name of FileOperationStatus</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/FileOperationStatus";
                }
            }

            /// <summary>The full name of FileOperationStatus</summary>
            /// <returns>Returns the full name of FileOperationStatus</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static FileOperationStatusEnum m_FileOperationStatusCached = null;

        /// <tocexclude/>
        /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: FileOperationExecute, FileSize, FileOperationResult, FileOperationStatus, FileAccessLength, FileAccessOffset, FileAccessBuffer, FileOpenMode and FileOperationSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=FileSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class FileSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExpertFeature7File
            {
                get
                {
                    return "ExpertFeature7File";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserData
            {
                get
                {
                    return "UserData";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserGainShading1
            {
                get
                {
                    return "UserGainShading1";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserGainShading2
            {
                get
                {
                    return "UserGainShading2";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserOffsetShading1
            {
                get
                {
                    return "UserOffsetShading1";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserOffsetShading2
            {
                get
                {
                    return "UserOffsetShading2";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet1
            {
                get
                {
                    return "UserSet1";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet2
            {
                get
                {
                    return "UserSet2";
                }
            }

            /// <summary><para>Basler advises against using this parameter. Use the appropriate feature for file access operations instead.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet3
            {
                get
                {
                    return "UserSet3";
                }
            }

            /// <summary><para>The &#39;VignettingCorrection&#39; file is set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String VignettingCorrection
            {
                get
                {
                    return "VignettingCorrection";
                }
            }

            /// <summary>The full name of FileSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/FileSelector";
                }
            }

            /// <summary>The full name of FileSelector</summary>
            /// <returns>Returns the full name of FileSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static FileSelectorEnum m_FileSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the operation mode of the Gain Auto auto function. The Gain Auto auto function automatically adjusts the gain within set limits until a target brightness value has been reached.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=GainAuto" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class GainAutoEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The gain is adjusted continuously while images are being acquired. The adjustment process will continue until the parameter is set to Once or Off.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Continuous
            {
                get
                {
                    return "Continuous";
                }
            }

            /// <summary><para>Automatic gain adjustment is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The gain is adjusted automatically to reach the specifed target value. When the target value has been reached, the auto function will automatically be set to Off and the new parameter value will be applied to the following images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Once
            {
                get
                {
                    return "Once";
                }
            }

            /// <summary>The full name of GainAuto</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/GainAuto";
                }
            }

            /// <summary>The full name of GainAuto</summary>
            /// <returns>Returns the full name of GainAuto</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static GainAutoEnum m_GainAutoCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the gain type to be adjusted. All changes to the Gain parameter will be applied to the selected gain type.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: Gain</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=GainSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class GainSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Changes to the gain will be applied universally.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String All
            {
                get
                {
                    return "All";
                }
            }

            /// <summary>The full name of GainSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/GainSelector";
                }
            }

            /// <summary>The full name of GainSelector</summary>
            /// <returns>Returns the full name of GainSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static GainSelectorEnum m_GainSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the lookup table &#40;LUT&#41; to be configured. All changes to the LUT settings will be applied to the selected LUT.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: LUTEnable, LUTIndex, LUTValue and LUTValueAll</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LUTSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LUTSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The luminance lookup table can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Luminance
            {
                get
                {
                    return "Luminance";
                }
            }

            /// <summary>The full name of LUTSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LUTSelector";
                }
            }

            /// <summary>The full name of LUTSelector</summary>
            /// <returns>Returns the full name of LUTSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LUTSelectorEnum m_LUTSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the light source preset. The colors in the image will be corrected so that they are appropriate for the selected light source.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LightSourcePreset" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LightSourcePresetEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of LightSourcePreset</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LightSourcePreset";
                }
            }

            /// <summary>The full name of LightSourcePreset</summary>
            /// <returns>Returns the full name of LightSourcePreset</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LightSourcePresetEnum m_LightSourcePresetCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the electrical configuration of the currently selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineFormat" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LineFormatEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The line is opto-coupled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String OptoCoupled
            {
                get
                {
                    return "OptoCoupled";
                }
            }

            /// <summary><para>The line is currently accepting or sending TTL level signals.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String TTL
            {
                get
                {
                    return "TTL";
                }
            }

            /// <summary>The full name of LineFormat</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LineFormat";
                }
            }

            /// <summary>The full name of LineFormat</summary>
            /// <returns>Returns the full name of LineFormat</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LineFormatEnum m_LineFormatCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the line logic of the currently selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineLogic" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LineLogicEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The line logic of the currently selected line is negative.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Negative
            {
                get
                {
                    return "Negative";
                }
            }

            /// <summary><para>The line logic of the currently selected line is positive.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Positive
            {
                get
                {
                    return "Positive";
                }
            }

            /// <summary>The full name of LineLogic</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LineLogic";
                }
            }

            /// <summary>The full name of LineLogic</summary>
            /// <returns>Returns the full name of LineLogic</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LineLogicEnum m_LineLogicCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the mode for the selected line. This controls whether the physical line is used to input or output a signal.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LineModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The selected physical line can be used to input an electrical signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Input
            {
                get
                {
                    return "Input";
                }
            }

            /// <summary><para>The selected physical line can be used to output an electrical signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Output
            {
                get
                {
                    return "Output";
                }
            }

            /// <summary>The full name of LineMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LineMode";
                }
            }

            /// <summary>The full name of LineMode</summary>
            /// <returns>Returns the full name of LineMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LineModeEnum m_LineModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the I/O line to be configured. All changes to the line settings will be applied to the selected line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: LineMode, LineFormat, LineLogic, LineSource, LineInverter, LineDebouncerTime, LineMinimumOutputPulseWidth, LineOverloadStatus and LineStatus</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LineSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Line 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line1
            {
                get
                {
                    return "Line1";
                }
            }

            /// <summary><para>Line 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line2
            {
                get
                {
                    return "Line2";
                }
            }

            /// <summary><para>Line 3 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line3
            {
                get
                {
                    return "Line3";
                }
            }

            /// <summary><para>Line 4 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line4
            {
                get
                {
                    return "Line4";
                }
            }

            /// <summary>The full name of LineSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LineSelector";
                }
            }

            /// <summary>The full name of LineSelector</summary>
            /// <returns>Returns the full name of LineSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LineSelectorEnum m_LineSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the source signal for the currently selected line. The currently selected line must be an output line.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: LineSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=LineSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class LineSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of LineSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/LineSource";
                }
            }

            /// <summary>The full name of LineSource</summary>
            /// <returns>Returns the full name of LineSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static LineSourceEnum m_LineSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Enables Basler PGI image optimizations.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PgiMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class PgiModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Basler PGI image optimizations are disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>Basler PGI image optimizations are enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of PgiMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/PgiMode";
                }
            }

            /// <summary>The full name of PgiMode</summary>
            /// <returns>Returns the full name of PgiMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static PgiModeEnum m_PgiModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the alignment of the camera&#39;s Bayer filter to the pixels in the acquired images.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelColorFilter" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class PixelColorFilterEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Bayer filter has a BG/GR alignment to the pixels in the acquired images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String BayerBG
            {
                get
                {
                    return "BayerBG";
                }
            }

            /// <summary><para>The Bayer filter has a GB/RG alignment to the pixels in the acquired images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String BayerGB
            {
                get
                {
                    return "BayerGB";
                }
            }

            /// <summary><para>The Bayer filter has a GR/BG alignment to the pixels in the acquired images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String BayerGR
            {
                get
                {
                    return "BayerGR";
                }
            }

            /// <summary><para>The Bayer filter has an RG/GB alignment to the pixels in the acquired images.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String BayerRG
            {
                get
                {
                    return "BayerRG";
                }
            }

            /// <summary><para>The camera doesn&#39;t have a Bayer filter.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String None
            {
                get
                {
                    return "None";
                }
            }

            /// <summary>The full name of PixelColorFilter</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/PixelColorFilter";
                }
            }

            /// <summary>The full name of PixelColorFilter</summary>
            /// <returns>Returns the full name of PixelColorFilter</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static PixelColorFilterEnum m_PixelColorFilterCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the format of the pixel data transmitted by the camera. The available pixel formats depend on the camera model and whether the camera is monochrome or color.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelFormat" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class PixelFormatEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The pixel format is set to Mono 12.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Mono12
            {
                get
                {
                    return "Mono12";
                }
            }

            /// <summary><para>The pixel format is set to Mono 12p.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Mono12p
            {
                get
                {
                    return "Mono12p";
                }
            }

            /// <summary><para>The pixel format is set to Mono 8.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Mono8
            {
                get
                {
                    return "Mono8";
                }
            }

            /// <summary>The full name of PixelFormat</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/PixelFormat";
                }
            }

            /// <summary>The full name of PixelFormat</summary>
            /// <returns>Returns the full name of PixelFormat</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static PixelFormatEnum m_PixelFormatCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the depth of the pixel values in the image &#40;in bits per pixel&#41;. The potential values depend on the pixel format setting.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=PixelSize" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class PixelSizeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The pixel depth in the acquired images is 10 bits per pixel.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Bpp10
            {
                get
                {
                    return "Bpp10";
                }
            }

            /// <summary><para>The pixel depth in the acquired images is 12 bits per pixel.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Bpp12
            {
                get
                {
                    return "Bpp12";
                }
            }

            /// <summary><para>The pixel depth in the acquired images is 16 bits per pixel.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Bpp16
            {
                get
                {
                    return "Bpp16";
                }
            }

            /// <summary><para>The pixel depth in the acquired images is 24 bits per pixel.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Bpp24
            {
                get
                {
                    return "Bpp24";
                }
            }

            /// <summary><para>The pixel depth in the acquired images is 8 bits per pixel.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Bpp8
            {
                get
                {
                    return "Bpp8";
                }
            }

            /// <summary>The full name of PixelSize</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/PixelSize";
                }
            }

            /// <summary>The full name of PixelSize</summary>
            /// <returns>Returns the full name of PixelSize</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static PixelSizeEnum m_PixelSizeCached = null;

        /// <tocexclude/>
        /// <summary><para>Enables the output of color-improved raw image data. If enabled, color transformation and color adjustment will be applied to Bayer pixel formats.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: ROIZoneSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ROIZoneModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ROIZoneMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ROIZoneMode";
                }
            }

            /// <summary>The full name of ROIZoneMode</summary>
            /// <returns>Returns the full name of ROIZoneMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ROIZoneModeEnum m_ROIZoneModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the ROI zone that can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: ROIZoneMode, ROIZoneSize and ROIZoneOffset</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ROIZoneSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ROIZoneSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of ROIZoneSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ROIZoneSelector";
                }
            }

            /// <summary>The full name of ROIZoneSelector</summary>
            /// <returns>Returns the full name of ROIZoneSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ROIZoneSelectorEnum m_ROIZoneSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the parameter whose factory limits can be removed. The factory limits can be removed using the Remove Limits parameter.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: RemoveParameterLimit</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=RemoveParameterLimitSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class RemoveParameterLimitSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The factory limits of the Gain parameter can be removed.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Gain
            {
                get
                {
                    return "Gain";
                }
            }

            /// <summary>The full name of RemoveParameterLimitSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/RemoveParameterLimitSelector";
                }
            }

            /// <summary>The full name of RemoveParameterLimitSelector</summary>
            /// <returns>Returns the full name of RemoveParameterLimitSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static RemoveParameterLimitSelectorEnum m_RemoveParameterLimitSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the sensor readout mode.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SensorReadoutMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SensorReadoutModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>TODO</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Todo
            {
                get
                {
                    return "Todo";
                }
            }

            /// <summary>The full name of SensorReadoutMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SensorReadoutMode";
                }
            }

            /// <summary>The full name of SensorReadoutMode</summary>
            /// <returns>Returns the full name of SensorReadoutMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SensorReadoutModeEnum m_SensorReadoutModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets whether the sequencer can be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerConfigurationMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SequencerConfigurationModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The sequencer can&#39;t be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The sequencer can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of SequencerConfigurationMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SequencerConfigurationMode";
                }
            }

            /// <summary>The full name of SequencerConfigurationMode</summary>
            /// <returns>Returns the full name of SequencerConfigurationMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SequencerConfigurationModeEnum m_SequencerConfigurationModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets whether the sequencer can be used for image acquisition.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SequencerModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Image acquisitions can&#39;t be controlled by the sequencer. The sequencer mode must be set to Off if you want to configure the sequencer.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>Image acquisitions will be controlled by the sequencer.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of SequencerMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SequencerMode";
                }
            }

            /// <summary>The full name of SequencerMode</summary>
            /// <returns>Returns the full name of SequencerMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SequencerModeEnum m_SequencerModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the logical state that makes the sequencer advance to the next. Currently, only High is available.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector and SequencerPathSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerTriggerActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SequencerTriggerActivationEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The sequence set will advance when the source signal is high.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String LevelHigh
            {
                get
                {
                    return "LevelHigh";
                }
            }

            /// <summary>The full name of SequencerTriggerActivation</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SequencerTriggerActivation";
                }
            }

            /// <summary>The full name of SequencerTriggerActivation</summary>
            /// <returns>Returns the full name of SequencerTriggerActivation</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SequencerTriggerActivationEnum m_SequencerTriggerActivationCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the trigger source for sequencer set advance with the currently selected path.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: SequencerSetSelector and SequencerPathSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SequencerTriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SequencerTriggerSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Sequencer set advance is controlled using Counter 2 End.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Counter2End
            {
                get
                {
                    return "Counter2End";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using Frame Start signals.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStart
            {
                get
                {
                    return "FrameStart";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using Line 1.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line1
            {
                get
                {
                    return "Line1";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using Line 3.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line3
            {
                get
                {
                    return "Line3";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using Line 4.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line4
            {
                get
                {
                    return "Line4";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using software signal 1.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal1
            {
                get
                {
                    return "SoftwareSignal1";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using software signal 2.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal2
            {
                get
                {
                    return "SoftwareSignal2";
                }
            }

            /// <summary><para>Sequencer set advance is controlled using software signal 3.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal3
            {
                get
                {
                    return "SoftwareSignal3";
                }
            }

            /// <summary>The full name of SequencerTriggerSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SequencerTriggerSource";
                }
            }

            /// <summary>The full name of SequencerTriggerSource</summary>
            /// <returns>Returns the full name of SequencerTriggerSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SequencerTriggerSourceEnum m_SequencerTriggerSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the shutter mode of the camera.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=ShutterMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ShutterModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The shutter opens and closes at the same time for all pixels. All pixels are exposed at the same time and for the same length of time.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Global
            {
                get
                {
                    return "Global";
                }
            }

            /// <summary>The full name of ShutterMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/ShutterMode";
                }
            }

            /// <summary>The full name of ShutterMode</summary>
            /// <returns>Returns the full name of ShutterMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static ShutterModeEnum m_ShutterModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the software signal to be executed.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: SoftwareSignalPulse</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=SoftwareSignalSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class SoftwareSignalSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Software signal 1 can be executed.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal1
            {
                get
                {
                    return "SoftwareSignal1";
                }
            }

            /// <summary><para>Software signal 2 can be executed.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal2
            {
                get
                {
                    return "SoftwareSignal2";
                }
            }

            /// <summary><para>Software signal 3 can be executed.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal3
            {
                get
                {
                    return "SoftwareSignal3";
                }
            }

            /// <summary>The full name of SoftwareSignalSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/SoftwareSignalSelector";
                }
            }

            /// <summary>The full name of SoftwareSignalSelector</summary>
            /// <returns>Returns the full name of SoftwareSignalSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static SoftwareSignalSelectorEnum m_SoftwareSignalSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Indicates the temperature state.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TemperatureState" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TemperatureStateEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The temperature is critical.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Critical
            {
                get
                {
                    return "Critical";
                }
            }

            /// <summary><para>The temperature state could not be retrieved.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Error
            {
                get
                {
                    return "Error";
                }
            }

            /// <summary><para>The temperature is normal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Ok
            {
                get
                {
                    return "Ok";
                }
            }

            /// <summary>The full name of TemperatureState</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TemperatureState";
                }
            }

            /// <summary>The full name of TemperatureState</summary>
            /// <returns>Returns the full name of TemperatureState</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TemperatureStateEnum m_TemperatureStateCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the test image to display.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TestImageSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TestImageSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The camera doesn&#39;t display a test image.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The camera generates a test image with the test image 1 pattern.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Testimage1
            {
                get
                {
                    return "Testimage1";
                }
            }

            /// <summary><para>The camera generates a test image with the test image 2 pattern.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Testimage2
            {
                get
                {
                    return "Testimage2";
                }
            }

            /// <summary><para>The camera generates a test image with the test image 3 pattern.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Testimage3
            {
                get
                {
                    return "Testimage3";
                }
            }

            /// <summary><para>The camera generates a test image with the test image 4 pattern.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Testimage4
            {
                get
                {
                    return "Testimage4";
                }
            }

            /// <summary><para>The camera generates a test image with the test image 5 pattern.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Testimage5
            {
                get
                {
                    return "Testimage5";
                }
            }

            /// <summary>The full name of TestImageSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TestImageSelector";
                }
            }

            /// <summary>The full name of TestImageSelector</summary>
            /// <returns>Returns the full name of TestImageSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TestImageSelectorEnum m_TestImageSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the timer to be configured.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: TimerDuration, TimerDelay and TimerTriggerSource</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TimerSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>Timer 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Timer1
            {
                get
                {
                    return "Timer1";
                }
            }

            /// <summary>The full name of TimerSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TimerSelector";
                }
            }

            /// <summary>The full name of TimerSelector</summary>
            /// <returns>Returns the full name of TimerSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TimerSelectorEnum m_TimerSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the internal camera signal used to trigger the selected timer.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selected by: TimerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TimerTriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TimerTriggerSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The timer will start at an Exposure Start signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String ExposureStart
            {
                get
                {
                    return "ExposureStart";
                }
            }

            /// <summary>The full name of TimerTriggerSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TimerTriggerSource";
                }
            }

            /// <summary>The full name of TimerTriggerSource</summary>
            /// <returns>Returns the full name of TimerTriggerSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TimerTriggerSourceEnum m_TimerTriggerSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the type of signal transition that will activate the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerActivation" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TriggerActivationEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The selected trigger is activated by the falling edge of the source signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FallingEdge
            {
                get
                {
                    return "FallingEdge";
                }
            }

            /// <summary><para>The selected trigger is activated by the rising edge of the source signal.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String RisingEdge
            {
                get
                {
                    return "RisingEdge";
                }
            }

            /// <summary>The full name of TriggerActivation</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TriggerActivation";
                }
            }

            /// <summary>The full name of TriggerActivation</summary>
            /// <returns>Returns the full name of TriggerActivation</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TriggerActivationEnum m_TriggerActivationCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the mode for the currently selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TriggerModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The currently selected trigger is turned off.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The currently selected trigger is turned on.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of TriggerMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TriggerMode";
                }
            }

            /// <summary>The full name of TriggerMode</summary>
            /// <returns>Returns the full name of TriggerMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TriggerModeEnum m_TriggerModeCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the trigger type to be configured. All changes to the trigger settings will be applied to the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selecting Parameters: TriggerMode, TriggerSoftware, TriggerSource and TriggerActivation</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TriggerSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Frame Burst Start trigger can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameBurstStart
            {
                get
                {
                    return "FrameBurstStart";
                }
            }

            /// <summary><para>The Frame Start trigger can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String FrameStart
            {
                get
                {
                    return "FrameStart";
                }
            }

            /// <summary>The full name of TriggerSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TriggerSelector";
                }
            }

            /// <summary>The full name of TriggerSelector</summary>
            /// <returns>Returns the full name of TriggerSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TriggerSelectorEnum m_TriggerSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the source signal for the selected trigger.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>Selected by: TriggerSelector</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=TriggerSource" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class TriggerSourceEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The source signal for the selected trigger is set to Line 1.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line1
            {
                get
                {
                    return "Line1";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to Line 3.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line3
            {
                get
                {
                    return "Line3";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to Line 4.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Line4
            {
                get
                {
                    return "Line4";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to software triggering.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Software
            {
                get
                {
                    return "Software";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to software signal 1.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal1
            {
                get
                {
                    return "SoftwareSignal1";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to software signal 2.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal2
            {
                get
                {
                    return "SoftwareSignal2";
                }
            }

            /// <summary><para>The source signal for the selected trigger is set to software signal 3.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String SoftwareSignal3
            {
                get
                {
                    return "SoftwareSignal3";
                }
            }

            /// <summary>The full name of TriggerSource</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/TriggerSource";
                }
            }

            /// <summary>The full name of TriggerSource</summary>
            /// <returns>Returns the full name of TriggerSource</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static TriggerSourceEnum m_TriggerSourceCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the user-defined value to set or read.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Guru</para>
        /// <para>Selecting Parameters: UserDefinedValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserDefinedValueSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class UserDefinedValueSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The user-defined value 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Value1
            {
                get
                {
                    return "Value1";
                }
            }

            /// <summary><para>The user-defined value 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Value2
            {
                get
                {
                    return "Value2";
                }
            }

            /// <summary><para>The user-defined value 3 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Value3
            {
                get
                {
                    return "Value3";
                }
            }

            /// <summary><para>The user-defined value 4 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Value4
            {
                get
                {
                    return "Value4";
                }
            }

            /// <summary><para>The user-defined value 5 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Value5
            {
                get
                {
                    return "Value5";
                }
            }

            /// <summary>The full name of UserDefinedValueSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/UserDefinedValueSelector";
                }
            }

            /// <summary>The full name of UserDefinedValueSelector</summary>
            /// <returns>Returns the full name of UserDefinedValueSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static UserDefinedValueSelectorEnum m_UserDefinedValueSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the user-settable output signal to be configured. All changes to the user-settable output signal settings will be applied to the selected user-settable output signal.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: UserOutputValue</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserOutputSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class UserOutputSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The user-settable output signal 1 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserOutput1
            {
                get
                {
                    return "UserOutput1";
                }
            }

            /// <summary><para>The user-settable output signal 2 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserOutput2
            {
                get
                {
                    return "UserOutput2";
                }
            }

            /// <summary><para>The user-settable output signal 3 can be configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserOutput3
            {
                get
                {
                    return "UserOutput3";
                }
            }

            /// <summary>The full name of UserOutputSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/UserOutputSelector";
                }
            }

            /// <summary>The full name of UserOutputSelector</summary>
            /// <returns>Returns the full name of UserOutputSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static UserOutputSelectorEnum m_UserOutputSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the user set or the factory set to be used as the startup set. The startup set will be loaded as the active set whenever the camera is powered on or reset.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetDefault" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class UserSetDefaultEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Auto Functions factory set is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String AutoFunctions
            {
                get
                {
                    return "AutoFunctions";
                }
            }

            /// <summary><para>The Default User Set factory set is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Default
            {
                get
                {
                    return "Default";
                }
            }

            /// <summary><para>The High Gain factory set is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String HighGain
            {
                get
                {
                    return "HighGain";
                }
            }

            /// <summary><para>User set 1 is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet1
            {
                get
                {
                    return "UserSet1";
                }
            }

            /// <summary><para>User set 2 is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet2
            {
                get
                {
                    return "UserSet2";
                }
            }

            /// <summary><para>User set 3 is set as the default startup set.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet3
            {
                get
                {
                    return "UserSet3";
                }
            }

            /// <summary>The full name of UserSetDefault</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/UserSetDefault";
                }
            }

            /// <summary>The full name of UserSetDefault</summary>
            /// <returns>Returns the full name of UserSetDefault</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static UserSetDefaultEnum m_UserSetDefaultCached = null;

        /// <tocexclude/>
        /// <summary><para>Sets the user set or the factory set to load, save, or configure.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Beginner</para>
        /// <para>Selecting Parameters: UserSetSave and UserSetLoad</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=UserSetSelector" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class UserSetSelectorEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The Auto Functions factory set can be loaded. This user set enables the camera&#39;s Exposure Auto and Gain Auto auto functions.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String AutoFunctions
            {
                get
                {
                    return "AutoFunctions";
                }
            }

            /// <summary><para>The Default User Set factory set can be loaded. This user set configures the camera to provide good camera performance in many common applications under normal conditions.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Default
            {
                get
                {
                    return "Default";
                }
            }

            /// <summary><para>The High Gain factory set can be loaded. This user set increases the gain by 6 dB.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String HighGain
            {
                get
                {
                    return "HighGain";
                }
            }

            /// <summary><para>User set 1 can be saved, loaded, or configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet1
            {
                get
                {
                    return "UserSet1";
                }
            }

            /// <summary><para>User set 2 can be saved, loaded, or configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet2
            {
                get
                {
                    return "UserSet2";
                }
            }

            /// <summary><para>User set 3 can be saved, loaded, or configured.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String UserSet3
            {
                get
                {
                    return "UserSet3";
                }
            }

            /// <summary>The full name of UserSetSelector</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/UserSetSelector";
                }
            }

            /// <summary>The full name of UserSetSelector</summary>
            /// <returns>Returns the full name of UserSetSelector</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static UserSetSelectorEnum m_UserSetSelectorCached = null;

        /// <tocexclude/>
        /// <summary><para>The Vignetting Correction feature allows you to remove vignetting artifacts from your images. To do this, you first have to create vignetting correction data. For more information, see the Basler Product Documentation.</para>
        /// <para>Applies to: acA4096-30um</para>
        /// <para>Visibility: Expert</para>
        /// <para>The <a href="https://docs.baslerweb.com/?rhcsh=1&amp;rhmapid=VignettingCorrectionMode" target="_blank">Basler Product Documentation</a> may provide more information.</para>
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public class VignettingCorrectionModeEnum : Basler.Pylon.ParameterListEnum
        {

            /// <summary><para>The vignetting correction is disabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String Off
            {
                get
                {
                    return "Off";
                }
            }

            /// <summary><para>The vignetting correction is enabled.</para>
            /// <para>Applies to: acA4096-30um</para>
            /// </summary>
            public String On
            {
                get
                {
                    return "On";
                }
            }

            /// <summary>The full name of VignettingCorrectionMode</summary>
            public override String Name
            {
                get
                {
                    return "@CameraDevice/VignettingCorrectionMode";
                }
            }

            /// <summary>The full name of VignettingCorrectionMode</summary>
            /// <returns>Returns the full name of VignettingCorrectionMode</returns>
            public override String ToString()
            {
                return this.Name;
            }
        }
        private static VignettingCorrectionModeEnum m_VignettingCorrectionModeCached = null;




    }
} // namespace LINEXT
