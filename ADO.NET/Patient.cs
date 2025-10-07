using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NET_Day1
{
    public class Patient
    {
        public int id { get; set; }
        public string Nat_id { get; set; }
        public string umn { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string address { get; set; }
        public string number { get; set; }

        public override string ToString()
        {
            return $"{id}:{Nat_id}:{umn}:{name}:{age}:{address}:{number}";
        }

    }
}
