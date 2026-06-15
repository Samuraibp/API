using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Building { get; set; } = null!;
        public string Name { get; set; } = null!;

        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; } = null!;

        public int HeadId { get; set; }
        public Head Head { get; set; } = null!;

        public List<Group> Groups { get; set; } = new();
    }
}
