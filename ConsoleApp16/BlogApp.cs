using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp16
{
    internal class BlogApp
    {
        public int id { get; set;  }
        public string title { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
        public string author { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public int Views { get; set; }
    }
}
