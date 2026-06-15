using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        public string Class { get; set; } = null!;
        public string DayOfWeek { get; set; } = null!;
        public int Week { get; set; }

        public int LectureId { get; set; }
        public Lecture Lecture { get; set; } = null!;

        public int LectureRoomId { get; set; }
        public LectureRoom LectureRoom { get; set; } = null!;
    }
}
