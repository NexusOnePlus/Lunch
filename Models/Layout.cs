using System.Collections.Generic;

namespace Lunch.Models
{
    public class Page
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
    }

    public class Layout
    {
        public List<Page> Pages { get; set; } = new List<Page>();
    }
}
