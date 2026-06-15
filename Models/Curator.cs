using System;
using System.Collections.Generic;
using System.Text;

namespace API.Models
{
    public class Curator
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
    }
}
