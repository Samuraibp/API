using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;

        public Assistant? Assistant { get; set; }
        public Dean? Dean { get; set; }
        public Curator? Curator { get; set; }
        public Head? Head { get; set; }

        public List<Lecture> Lectures { get; set; } = new();

    }
}
