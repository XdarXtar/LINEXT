using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINEXT.ContourOperations
{
    public class SearchGroup
    {
        private Point _centerPoint;
        private readonly object _lock = new();

        public SearchHeader[] searchHeaders { get; set; }
        public string directionX { get; set; }
        public List<Point> centerPoints { get; private set; } = new();

        public Point centerPoint
        {
            get => _centerPoint;
            set
            {
                lock (_lock)
                {
                    _centerPoint = value;
                    centerPoints.Add(value);
                    if (searchHeaders != null)
                    {
                        foreach (var header in searchHeaders)
                        {
                            header.UpdateCenterX(_centerPoint.X, directionX);
                        }
                    }
                }
            }
        }

        public bool isActive { get; set; } = true;

        public static Point? CircularSearch(Image<Gray, byte> image, Point center, string directionX)
        {
            int width = image.Width, height = image.Height;

            var imageData = image.Data;

            int startAngle = directionX == "left" ? 180 - Constants.contourCircularSearchAngle / 2 : -(Constants.contourCircularSearchAngle / 2);
            int endAngle = directionX == "left" ? 180 + Constants.contourCircularSearchAngle / 2 : Constants.contourCircularSearchAngle / 2;

            for (int radius = 1; radius <= Constants.contourCircularSearchRadius; radius++)
            {
                for (int angle = startAngle; angle <= endAngle; angle += 1)
                {
                    double radian = angle * Math.PI / 180.0;
                    int x = center.X + (int)(radius * Math.Cos(radian));
                    int y = center.Y - (int)(radius * Math.Sin(radian));

                    if (x >= 0 && x < width && y >= 0 && y < height)
                    {
                        if (imageData[y, x, 0] > ImageParameters.thresholdValueLow)
                        {
                            return new Point(x, y);
                        }
                    }
                }
            }

            return null;
        }

        public void SearchAndMoveWithCircularSearch(Image<Gray, byte> image)
        {
            if (!isActive) return;

            var imageData = image.Data;

            int topY = searchHeaders[0].SearchInWindow(imageData, image.Width, image.Height);
            int bottomY = searchHeaders[1].SearchInWindow(imageData, image.Width, image.Height);

            if (topY == -1 && bottomY == -1)
            {
                Point? foundPoint = CircularSearch(image, centerPoint, directionX);

                if (foundPoint.HasValue)
                {
                    centerPoint = foundPoint.Value;
                    searchHeaders[0].UpdateToGroupCenter(centerPoint.Y);
                    searchHeaders[1].UpdateToGroupCenter(centerPoint.Y);
                }
                else
                {
                    isActive = false;
                }

                return;
            }

            if (topY == -1) topY = bottomY;
            if (bottomY == -1) bottomY = topY;

            searchHeaders[0].UpdateToGroupCenter(topY);
            searchHeaders[1].UpdateToGroupCenter(bottomY);

            int averageY = (searchHeaders[0].centerPoint.Y + searchHeaders[1].centerPoint.Y) / 2;
            centerPoint = new Point(centerPoint.X, averageY);

            Move();
        }

        public void Move()
        {
            centerPoint = directionX == "left"
                ? new Point(centerPoint.X - 1, centerPoint.Y)
                : new Point(centerPoint.X + 1, centerPoint.Y);
        }

        public static double[] CombineGroupValues(SearchGroup leftGroup, SearchGroup rightGroup)
        {
            List<Point> combinedPoints = new(leftGroup.centerPoints);
            combinedPoints.AddRange(rightGroup.centerPoints);

            combinedPoints.Sort((p1, p2) => p1.X.CompareTo(p2.X));

            List<int> yValues = combinedPoints.ConvertAll(p => p.Y);
            //int maxY = yValues.Max();

            return yValues.ConvertAll(y => (double)(y)).ToArray();
        }
    }

    public class SearchHeader
    {
        public Point centerPoint { get; set; }
        public string directionY { get; set; }
        public SearchWindow searchWindow { get; set; }

        public void UpdateCenterX(int groupCenterX, string groupDirectionX)
        {
            centerPoint = new Point(groupCenterX, centerPoint.Y);
            searchWindow?.UpdateCenterPoint(centerPoint, groupDirectionX);
        }

        public int SearchInWindow(byte[,,] imageData, int imageWidth, int imageHeight)
        {
            int range = searchWindow.searchRange;

            int startY = Math.Max(0, centerPoint.Y - range);
            int endY = Math.Min(imageHeight - 1, centerPoint.Y + range);

            if (directionY == "up")
            {
                for (int y = startY; y <= endY; y++)
                {
                    if (imageData[y, centerPoint.X, 0] > ImageParameters.thresholdValueLow)
                    {
                        return y;
                    }
                }
            }
            else if (directionY == "down")
            {
                for (int y = endY; y >= startY; y--)
                {
                    if (imageData[y, centerPoint.X, 0] > ImageParameters.thresholdValueLow)
                    {
                        return y;
                    }
                }
            }

            return -1;
        }

        public void UpdateToGroupCenter(int groupCenterY)
        {
            centerPoint = new Point(centerPoint.X, groupCenterY);
        }
    }

    public class SearchWindow
    {
        public int searchRange { get; set; }
        public Point centerPoint { get; private set; }

        public void UpdateCenterPoint(Point headerCenter, string groupDirectionX)
        {
            centerPoint = new Point(headerCenter.X, headerCenter.Y);
        }
    }

    public class ContourSearch
    {
        public static double[] ProcessImageAndGenerateArray(Image<Gray, byte> inputImage)
        {
            var (leftGroup, rightGroup) = InitializeGroups(inputImage);

            while (leftGroup.isActive || rightGroup.isActive)
            {
                if (leftGroup.isActive)
                {
                    leftGroup.SearchAndMoveWithCircularSearch(inputImage);
                    if (leftGroup.centerPoint.X <= 0) leftGroup.isActive = false;
                }

                if (rightGroup.isActive)
                {
                    rightGroup.SearchAndMoveWithCircularSearch(inputImage);
                    if (rightGroup.centerPoint.X >= inputImage.Width - 1) rightGroup.isActive = false;
                }
            }

            return SearchGroup.CombineGroupValues(leftGroup, rightGroup);
        }

        public static (SearchGroup, SearchGroup) InitializeGroups(Image<Gray, byte> image)
        {
            int centerX = image.Width / 2;

            var leftCenters = FindInitialCenters(image, centerX);
            var rightCenters = FindInitialCenters(image, centerX);

            return (
                new SearchGroup
                {
                    directionX = "left",
                    searchHeaders = new[]
                    {
                    new SearchHeader { centerPoint = leftCenters.topCenter, directionY = "up", searchWindow = new SearchWindow { searchRange = Constants.contourSearchWindowRange } },
                    new SearchHeader { centerPoint = leftCenters.bottomCenter, directionY = "down", searchWindow = new SearchWindow { searchRange = Constants.contourSearchWindowRange } }
                    },
                    centerPoint = new Point(centerX, (leftCenters.topCenter.Y + leftCenters.bottomCenter.Y) / 2)
                },
                new SearchGroup
                {
                    directionX = "right",
                    searchHeaders = new[]
                    {
                    new SearchHeader { centerPoint = rightCenters.topCenter, directionY = "up", searchWindow = new SearchWindow { searchRange = Constants.contourSearchWindowRange } },
                    new SearchHeader { centerPoint = rightCenters.bottomCenter, directionY = "down", searchWindow = new SearchWindow { searchRange = Constants.contourSearchWindowRange } }
                    },
                    centerPoint = new Point(centerX, (rightCenters.topCenter.Y + rightCenters.bottomCenter.Y) / 2)
                }
            );
        }

        public static (Point topCenter, Point bottomCenter) FindInitialCenters(Image<Gray, byte> image, int centerX)
        {
            int height = image.Height;

            var imageData = image.Data;
            Point topCenter = Point.Empty, bottomCenter = Point.Empty;

            for (int y = 0; y < height; y++)
            {
                if (imageData[y, centerX, 0] > ImageParameters.thresholdValueLow)
                {
                    topCenter = new Point(centerX, y);
                    break;
                }
            }

            for (int y = height - 1; y >= 0; y--)
            {
                if (imageData[y, centerX, 0] > ImageParameters.thresholdValueLow)
                {
                    bottomCenter = new Point(centerX, y);
                    break;
                }
            }

            return (topCenter, bottomCenter);
        }
    }
}
