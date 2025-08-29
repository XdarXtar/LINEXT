namespace LINEXT.Models
{
    public class LinextParameter
    {
        public string MachineId { get; set; }
        public string ParameterGroup { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValueRaw { get; set; }
        public string ParameterType { get; set; }
        public object ParsedValue { get; set; }
    }
}
