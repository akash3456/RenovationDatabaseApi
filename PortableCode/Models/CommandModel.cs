
namespace PortableCode.Models
{
    public class CommandModel
    {
        public required string Name { get; set; }

        public required Dictionary<string,string> Keys { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
