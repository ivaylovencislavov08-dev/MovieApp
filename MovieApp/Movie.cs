using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp
{
    internal class Movie
    {
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public int Rating { get; set; }
        public bool IsWatched { get; set; }
    }
}
