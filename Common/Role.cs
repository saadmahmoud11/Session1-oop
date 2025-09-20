using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class Role
    {
        public string Name { get; set; }
        public List<Permission>? Permissions { get; set; } = new List<Permission>();
    }
}
