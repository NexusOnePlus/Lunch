using System.Text.Json.Serialization;
using System.Windows.Media;

namespace Lunch.Models
{
    public class AppItem : Item
    {
        public string? Path { get; set; }
        public string? Arguments { get; set; }
        
        private ImageSource? _icon;
        
        [JsonIgnore] // No guardamos la imagen en el JSON
        public ImageSource? Icon 
        { 
            get => _icon; 
            set 
            {
                _icon = value;
                OnPropertyChanged();
            }
        }
    }
}
