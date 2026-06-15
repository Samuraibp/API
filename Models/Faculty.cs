using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string Building { get; set; } = null!;
        public string Name { get; set; } = null!;

        public List<Department> Departments { get; set; } = new();
    }
}
