using System;
using System.Collections.Generic;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using System.Threading.Tasks;
using System.Numerics; // For SIMD operations
using System.Threading;
using System.Runtime.CompilerServices;
using LINEXT.Conclusion;
using LINEXT.Models;

namespace LINEXT.LaserVisionSystem
{
    public class LaserCameraProjection
    {
        #region Parametreler

        // Kamera parametreleri
        public Point3d CameraPosition { get; set; }
        public Point3d CameraAngles { get; set; } // Yaw, Pitch, Roll (derece)
        public double HorizontalFOV { get; set; } // derece
        public double VerticalFOV { get; set; } // derece
        public Size CameraResolution { get; set; }

        // Lazer parametreleri
        public Point3d LaserPosition { get; set; }
        public Point3d LaserAngles { get; set; } // Yaw, Pitch, Roll (derece)

        // Düzlem denklemi katsayıları: ax + by + cz + d = 0
        private double _planeA;
        private double _planeB;
        private double _planeC;
        private double _planeD;

        // XY düzlemi çıktı parametreleri
        public Size OutputResolution { get; set; }
        public double OutputScale { get; set; } = 1.0; // mm/piksel
        public Rectangle OutputROI { get; set; } // XY düzleminin görüntülenecek bölgesi (mm)

        // Girdi görüntüsü için ROI (çalışma alanı) - Sadece constructor'dan ayarlanabilir
        public Rectangle InputROI { get; private set; } = Rectangle.Empty;

        // Paralel işleme için thread sayısı
        public int ThreadCount { get; set; } = Environment.ProcessorCount;

        // Eşik değeri
        public byte ThresholdValue { get; set; } = 10;

        // Önbelleğe alınmış değerler
        private Matrix<double> _cachedRotationMatrix;
        private double _cachedTanHFOV;
        private double _cachedTanVFOV;
        private double _cachedScaleX;
        private double _cachedScaleY;
        private bool _cacheValid = false;

        #endregion

        public LaserCameraProjection(
            Point3d cameraPosition,
            Point3d cameraAngles,
            double horizontalFOV,
            double verticalFOV,
            Size cameraResolution,
            Point3d laserPosition,
            Point3d laserAngles,
            Rectangle? inputROI = null)
        {
            CameraPosition = cameraPosition;
            CameraAngles = cameraAngles;
            HorizontalFOV = horizontalFOV;
            VerticalFOV = verticalFOV;
            CameraResolution = cameraResolution;
            LaserPosition = laserPosition;
            LaserAngles = laserAngles;

            // Eğer inputROI belirtilmişse ata, aksi halde varsayılan boş ROI kullan
            if (inputROI.HasValue)
            {
                InputROI = inputROI.Value;
            }

            // Varsayılan çıktı bölgesi ve çözünürlüğü
            OutputROI = new Rectangle(-1000, -1000, 2000, 2000); // -1000mm'den +1000mm'ye
            OutputResolution = new Size(1000, 1000); // 1000x1000 piksel (2mm/piksel çözünürlük)

            // Lazer düzlemi hesaplama
            CalculateLaserPlane();
        }



        // Lazer düzleminin denklemini hesaplar (ax + by + cz + d = 0)
        private void CalculateLaserPlane()
        {
            // Derece -> Radyan dönüşümü
            double yawRad = ToRadians(LaserAngles.X);
            double pitchRad = ToRadians(LaserAngles.Y);
            double rollRad = ToRadians(LaserAngles.Z);

            // Trigonometrik hesaplamalar
            double cosYaw = Math.Cos(yawRad);
            double sinYaw = Math.Sin(yawRad);
            double cosPitch = Math.Cos(pitchRad);
            double sinPitch = Math.Sin(pitchRad);
            double cosRoll = Math.Cos(rollRad);
            double sinRoll = Math.Sin(rollRad);

            // Düzlem normali
            double normalX = cosYaw * sinPitch * sinRoll - sinYaw * cosRoll;
            double normalY = sinYaw * sinPitch * sinRoll + cosYaw * cosRoll;
            double normalZ = cosPitch * sinRoll;

            // Normalize
            double length = Math.Sqrt(normalX * normalX + normalY * normalY + normalZ * normalZ);
            normalX /= length;
            normalY /= length;
            normalZ /= length;

            // Düzlem denklemi katsayıları
            _planeA = normalX;
            _planeB = normalY;
            _planeC = normalZ;
            _planeD = -(normalX * LaserPosition.X + normalY * LaserPosition.Y + normalZ * LaserPosition.Z);

            // Önbelleği yenileme ihtiyacı
            _cacheValid = false;
        }

        // Önbelleğe alınacak hesaplamaları gerçekleştirir
        private void UpdateCache()
        {
            if (_cacheValid) return;

            _cachedRotationMatrix = CalculateCameraRotationMatrix();
            _cachedTanHFOV = Math.Tan(ToRadians(HorizontalFOV) / 2.0);
            _cachedTanVFOV = Math.Tan(ToRadians(VerticalFOV) / 2.0);
            _cachedScaleX = OutputROI.Width / (double)OutputResolution.Width;
            _cachedScaleY = OutputROI.Height / (double)OutputResolution.Height;

            _cacheValid = true;
        }

        // Gri tonlamalı görüntüyü XY düzlemine projeksiyon yapar (Optimize Edilmiş)
        public Image<Gray, byte> ProcessImage(Image<Gray, byte> inputImage)
        {
            // Önbelleği güncelle
            UpdateCache();

            // İşlenecek ROI'yi belirle
            Rectangle processingROI;
            if (InputROI.IsEmpty)
            {
                // Tüm görüntüyü işle
                processingROI = new Rectangle(0, 0, inputImage.Width, inputImage.Height);
            }
            else
            {
                // Tanımlanan ROI'yi kullan, sınırları kontrol et
                processingROI = new Rectangle(
                    Math.Max(0, InputROI.X),
                    Math.Max(0, InputROI.Y),
                    Math.Min(inputImage.Width - InputROI.X, InputROI.Width),
                    Math.Min(inputImage.Height - InputROI.Y, InputROI.Height)
                );
            }

            //Logging.LogWithTimestamp($"İşlenecek ROI: {processingROI}");

            // Çıktı görüntüsü oluştur (Gray image)
            Image<Gray, byte> outputImage = new Image<Gray, byte>(OutputResolution.Width, OutputResolution.Height);
            outputImage.SetValue(0); // Siyah arkaplan

            // Görüntü boyutları
            int roiWidth = processingROI.Width;
            int roiHeight = processingROI.Height;
            int startX = processingROI.X;
            int startY = processingROI.Y;

            //Logging.LogWithTimestamp($"İşlenecek görüntü bölgesi: {roiWidth}x{roiHeight} (başlangıç: {startX},{startY})");

            // Hızlandırılmış piksel işleme için çoklu iş parçacığı kullanımı
            Parallel.For(0, roiHeight, new ParallelOptions { MaxDegreeOfParallelism = ThreadCount }, y =>
            {
                int actualY = y + startY;

                // Y koordinatının normalize edilmesi - ön hesaplama
                double normalizedY = 2.0 * actualY / inputImage.Height - 1.0;
                double yComponent = normalizedY * _cachedTanVFOV;

                for (int x = 0; x < roiWidth; x++)
                {
                    int actualX = x + startX;

                    // Pikselin parlaklık değerini al
                    byte pixelValue = (byte)inputImage[actualY, actualX].Intensity;

                    // Eşik değeri kontrolü - hızlı eleme için
                    if (pixelValue <= ThresholdValue) continue;

                    // X koordinatının normalize edilmesi
                    double normalizedX = 2.0 * actualX / inputImage.Width - 1.0;

                    // Lokal ışın vektörü oluşturma - daha az hesaplama
                    Point3d rayLocal = new Point3d(
                        normalizedX * _cachedTanHFOV,
                        yComponent, // Önceden hesaplanmış Y bileşeni
                        1.0
                    );

                    // Işın vektörünü dünya koordinatlarına dönüştür
                    Point3d rayWorld = TransformRayToWorldCoordinates(rayLocal, _cachedRotationMatrix);

                    // Işın vektörü ile lazer düzleminin kesişim noktasını hesapla
                    Point3d? intersectionPoint = CalculateIntersection(CameraPosition, rayWorld);

                    // Geçerli bir kesişim varsa
                    if (intersectionPoint.HasValue)
                    {
                        // Kesişim noktasını XY düzlemi üzerindeki çıktı görüntüsüne iz düşür
                        int projX = (int)((intersectionPoint.Value.X - OutputROI.X) / _cachedScaleX);
                        int projY = (int)((intersectionPoint.Value.Y - OutputROI.Y) / _cachedScaleY);

                        // Çıktı görüntüsü sınırları içindeyse piksel değerini ayarla
                        if (projX >= 0 && projX < OutputResolution.Width &&
                            projY >= 0 && projY < OutputResolution.Height)
                        {
                            // Thread güvenli bir şekilde piksel değerini güncelle
                            lock (outputImage)
                            {
                                byte currentValue = (byte)outputImage[projY, projX].Intensity;
                                if (currentValue == 0)
                                {
                                    outputImage[projY, projX] = new Gray(pixelValue);
                                }
                                else
                                {
                                    // Taşma korumalı toplama
                                    int sum = currentValue + pixelValue;
                                    byte blendedValue = (byte)Math.Min(255, sum);
                                    outputImage[projY, projX] = new Gray(blendedValue);
                                }
                            }
                        }
                    }
                }
            });

            // Sonuç görüntüsüne düzeltmeler (opsiyonel)
            try
            {
                // Eğer performans kritikse, bu filtrelemeyi atlayabilirsiniz
                Image<Gray, byte> filledImage = outputImage.SmoothMedian(3);
                return filledImage;
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Median filtre uygulanırken hata: {ex.Message}");
                return outputImage; // Filtresiz görüntüyü döndür
            }
        }

        // Mat görüntüsünü işler - Image<Gray, byte> dönüştürülerek kullanılır
        public Mat ProcessImage(Mat inputImage)
        {
            // Giriş görüntüsünün gri tonlamalı olduğundan emin olalım
            Mat grayMat = new Mat();
            if (inputImage.NumberOfChannels > 1)
            {
                CvInvoke.CvtColor(inputImage, grayMat, ColorConversion.Bgr2Gray);
            }
            else
            {
                grayMat = inputImage.Clone();
            }

            // Mat -> Image<Gray, byte> dönüşümü
            Image<Gray, byte> grayImage = grayMat.ToImage<Gray, byte>();

            // Image<Gray, byte> -> Mat dönüşümü ve sonucu döndür
            Image<Gray, byte> resultImage = ProcessImage(grayImage);
            return resultImage.Mat;
        }

        // Bir ışın ile lazer düzlemi arasındaki kesişim noktasını hesaplar
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // İnline optimizasyonu
        private Point3d? CalculateIntersection(Point3d rayOrigin, Point3d rayDirection)
        {
            // Işın-düzlem kesişim denklemi
            double denominator = _planeA * rayDirection.X + _planeB * rayDirection.Y + _planeC * rayDirection.Z;

            // Işın düzleme paralelse kesişim yoktur - hızlı ret
            if (Math.Abs(denominator) < 1e-10)
                return null;

            double numerator = -(_planeA * rayOrigin.X + _planeB * rayOrigin.Y + _planeC * rayOrigin.Z + _planeD);
            double t = numerator / denominator;

            // Kesişim kameranın arkasındaysa geçersizdir - hızlı ret
            if (t < 0)
                return null;

            // Kesişim noktasını hesapla
            return new Point3d(
                rayOrigin.X + t * rayDirection.X,
                rayOrigin.Y + t * rayDirection.Y,
                rayOrigin.Z + t * rayDirection.Z
            );
        }

        // Kamera rotasyon matrisini hesaplar - önbelleğe alındı!
        private Matrix<double> CalculateCameraRotationMatrix()
        {
            double yawRad = ToRadians(CameraAngles.X);
            double pitchRad = ToRadians(CameraAngles.Y);
            double rollRad = ToRadians(CameraAngles.Z);

            // Sin/Cos değerlerini bir kez hesapla
            double cosYaw = Math.Cos(yawRad);
            double sinYaw = Math.Sin(yawRad);
            double cosPitch = Math.Cos(pitchRad);
            double sinPitch = Math.Sin(pitchRad);
            double cosRoll = Math.Cos(rollRad);
            double sinRoll = Math.Sin(rollRad);

            // Rotasyon matrisleri (sırayla Roll, Pitch, Yaw)
            Matrix<double> rx = new Matrix<double>(3, 3);
            rx.Data[0, 0] = 1; rx.Data[0, 1] = 0; rx.Data[0, 2] = 0;
            rx.Data[1, 0] = 0; rx.Data[1, 1] = cosRoll; rx.Data[1, 2] = -sinRoll;
            rx.Data[2, 0] = 0; rx.Data[2, 1] = sinRoll; rx.Data[2, 2] = cosRoll;

            Matrix<double> ry = new Matrix<double>(3, 3);
            ry.Data[0, 0] = cosPitch; ry.Data[0, 1] = 0; ry.Data[0, 2] = sinPitch;
            ry.Data[1, 0] = 0; ry.Data[1, 1] = 1; ry.Data[1, 2] = 0;
            ry.Data[2, 0] = -sinPitch; ry.Data[2, 1] = 0; ry.Data[2, 2] = cosPitch;

            Matrix<double> rz = new Matrix<double>(3, 3);
            rz.Data[0, 0] = cosYaw; rz.Data[0, 1] = -sinYaw; rz.Data[0, 2] = 0;
            rz.Data[1, 0] = sinYaw; rz.Data[1, 1] = cosYaw; rz.Data[1, 2] = 0;
            rz.Data[2, 0] = 0; rz.Data[2, 1] = 0; rz.Data[2, 2] = 1;

            // Birleşik rotasyon matrisi: R = Rz * Ry * Rx
            Matrix<double> rotMat = rz.Mul(ry.Mul(rx));
            return rotMat;
        }

        // Yerel ışın vektörünü dünya koordinatlarına dönüştürür - optimize edilmiş
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // İnline optimizasyonu
        private Point3d TransformRayToWorldCoordinates(Point3d rayLocal, Matrix<double> rotMatrix)
        {
            // Rotasyon matrisini kullanarak lokal vektörü dünya koordinatlarına dönüştür
            double worldX = rotMatrix.Data[0, 0] * rayLocal.X + rotMatrix.Data[0, 1] * rayLocal.Y + rotMatrix.Data[0, 2] * rayLocal.Z;
            double worldY = rotMatrix.Data[1, 0] * rayLocal.X + rotMatrix.Data[1, 1] * rayLocal.Y + rotMatrix.Data[1, 2] * rayLocal.Z;
            double worldZ = rotMatrix.Data[2, 0] * rayLocal.X + rotMatrix.Data[2, 1] * rayLocal.Y + rotMatrix.Data[2, 2] * rayLocal.Z;

            // Normalize et
            double lengthSquared = worldX * worldX + worldY * worldY + worldZ * worldZ;
            double invLength = 1.0 / Math.Sqrt(lengthSquared); // Tek bir bölme işlemi

            return new Point3d(worldX * invLength, worldY * invLength, worldZ * invLength);
        }

        // Dereceyi radyana çevirir - inline
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }
    }
}