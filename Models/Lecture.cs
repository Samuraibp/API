using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Lecture
    {
        public int Id { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public List<GroupLecture> GroupLectures { get; set; } = new();
        public List<Schedule> Schedules { get; set; } = new();
    }
}
