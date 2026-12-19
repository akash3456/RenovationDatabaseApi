using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortableCode.Models
{
    public class ResultDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }

        public List<string>? AuditMessages { get; set; }

        public Dictionary<string, string>? Keys { get; set; }

        public Dictionary<string, QueryModel> resultSet { get; set; }
    }
}
