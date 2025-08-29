using LINEXT.Models;
using System.Drawing;

namespace LINEXT.Services
{
    public class ParameterParser
    {
        public object Parse(string rawValue, string type)
        {
            switch (type.ToUpper())
            {
                case "DOUBLE":
                    return double.TryParse(rawValue, out var d) ? d : 0.0;
                case "INTEGER":
                    return int.TryParse(rawValue, out var i) ? i : 0;
                case "BOOLEAN":
                    return rawValue == "1";
                case "POINT3D":
                    var coords = rawValue.Split(',');
                    if (coords.Length == 3 &&
                        double.TryParse(coords[0], out var x) &&
                        double.TryParse(coords[1], out var y) &&
                        double.TryParse(coords[2], out var z))
                    {
                        return new Point3d { X = x, Y = y, Z = z };
                    }
                    break;
                case "RECTANGLE":
                    var rect = rawValue.Split(',');
                    if (rect.Length == 4 &&
                        int.TryParse(rect[0], out var rx) &&
                        int.TryParse(rect[1], out var ry) &&
                        int.TryParse(rect[2], out var rw) &&
                        int.TryParse(rect[3], out var rh))
                    {
                        return new Rectangle { X = rx, Y = ry, Width = rw, Height = rh };
                    }
                    break;
            }

            return rawValue; // fallback
        }
    }
}
