using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DreamySweets.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string Image { get; set; }
    }
}