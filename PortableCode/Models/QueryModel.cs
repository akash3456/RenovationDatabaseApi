

namespace PortableCode.Models
{
    public class QueryModel
    {
        public required string QueryName { get; set; }
        public DateTime QueryDate { get; set; }
        public Dictionary<string, string> Keys { get; set; } = new Dictionary<string, string>();
        public DateTime Created { get; set; }
    }
}
