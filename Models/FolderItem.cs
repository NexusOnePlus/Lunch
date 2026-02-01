using System.Collections.Generic;

namespace Lunch.Models
{
    public class FolderItem : Item
    {
        public List<Item> Contents { get; set; } = new List<Item>();
    }
}
