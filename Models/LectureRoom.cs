using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class LectureRoom
    {
        public int Id { get; set; }
        public string Building { get; set; } = null!;
        public string Name { get; set; } = null!;

        public List<Schedule> Schedules { get; set; } = new();
    }
}
