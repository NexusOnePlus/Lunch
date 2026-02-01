using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Lunch.Models;
using Lunch.Services;

namespace Lunch.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataService _dataService;
        private List<Page> _allPages = new List<Page>();
        private List<Item> _allItems = new List<Item>(); // Para búsqueda
        private int _currentPageIndex = 0;
        private double _swipeThreshold = 50;
        private string _searchText = "";

        public ObservableCollection<Item> CurrentPageItems { get; set; } = new ObservableCollection<Item>();
        public ObservableCollection<PageDot> PageDots { get; set; } = new ObservableCollection<PageDot>();
        
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterApps();
            }
        }
        
        // Comandos
        public ICommand NextPageCommand { get; }
        public ICommand PrevPageCommand { get; }
        public ICommand LaunchAppCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand MouseWheelCommand { get; }

        /// <summary>
        /// Inicializa el ViewModel, comandos y carga los datos iniciales.
        /// </summary>
        public MainViewModel()
        {
            _dataService = new DataService();
            
            NextPageCommand = new RelayCommand(_ => NextPage(), _ => CanGoNext());
            PrevPageCommand = new RelayCommand(_ => PrevPage(), _ => CanGoPrev());
            LaunchAppCommand = new RelayCommand(param => LaunchApp(param as string));
            CloseCommand = new RelayCommand(_ => Application.Current.Shutdown());
            MouseWheelCommand = new RelayCommand(param => HandleMouseWheel(param));

            LoadData();
        }

        /// <summary>
        /// Carga los datos iniciales desde el servicio y repagina los items.
        /// </summary>
        private async void LoadData()
        {
            Logger.Log("Cargando datos...");
            var layout = _dataService.LoadLayout();
            
            if (layout.Pages.Count > 0)
            {
                // Guardar todos los items para búsqueda
                _allItems = layout.Pages.SelectMany(p => p.Items).ToList();
                RebuildPages();
                _currentPageIndex = 0;
                LoadCurrentPage();
                // Cargar iconos en background (priorizando la pagina actual)
                await LoadIconsAsync();
            }
        }

        /// <summary>
        /// Filtra las aplicaciones según el texto de búsqueda. Si está vacío, restaura la paginación normal.
        /// </summary>
        private void FilterApps()
        {
            if (string.IsNullOrWhiteSpace(_searchText))
            {
                RebuildPages();
                _currentPageIndex = 0;
                LoadCurrentPage();
            }
            else
            {
                // Filtrar apps
                var filtered = _allItems
                    .Where(item => !string.IsNullOrEmpty(item.Name) && item.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Mostrar resultados en la página actual
                CurrentPageItems.Clear();
                foreach (var item in filtered.Take(24)) // Máximo 24 resultados
                {
                    CurrentPageItems.Add(item);
                }

                // Ocultar dots cuando se busca
                PageDots.Clear();
            }
        }

        /// <summary>
        /// Repagina todos los items en grupos de 24.
        /// </summary>
        private void RebuildPages()
        {
            int itemsPerPage = 24;
            _allPages.Clear();
            for (int i = 0; i < _allItems.Count; i += itemsPerPage)
            {
                var pageItems = _allItems.Skip(i).Take(itemsPerPage).ToList();
                _allPages.Add(new Page { Id = (i / itemsPerPage) + 1, Items = pageItems });
            }
        }

        /// <summary>
        /// Carga los items de la página actual en la colección observable.
        /// </summary>
        private void LoadCurrentPage()
        {
            if (_currentPageIndex >= 0 && _currentPageIndex < _allPages.Count)
            {
                CurrentPageItems.Clear();
                foreach (var item in _allPages[_currentPageIndex].Items)
                {
                    CurrentPageItems.Add(item);
                }
                UpdatePageDots();
                OnPropertyChanged(nameof(PageIndicatorText));
            }
        }

        private void UpdatePageDots()
        {
            PageDots.Clear();
            for (int i = 0; i < _allPages.Count; i++)
            {
                PageDots.Add(new PageDot 
                { 
                    IsCurrent = i == _currentPageIndex,
                    DotColor = i == _currentPageIndex ? "#FFFFFFFF" : "#88FFFFFF",
                    DotOpacity = i == _currentPageIndex ? 1.0 : 0.5,
                    DotSize = i == _currentPageIndex ? 24.0 : 8.0
                });
            }
        }

        public string PageIndicatorText => $"{_currentPageIndex + 1} / {_allPages.Count}";

        private void NextPage()
        {
            if (CanGoNext())
            {
                AnimatePageTransition(() =>
                {
                    _currentPageIndex++;
                    LoadCurrentPage();
                }, isNext: true);
            }
        }

        private void PrevPage()
        {
            if (CanGoPrev())
            {
                AnimatePageTransition(() =>
                {
                    _currentPageIndex--;
                    LoadCurrentPage();
                }, isNext: false);
            }
        }

        /// <summary>
        /// Realiza la animación de transición de página (fade y slide). Si no es posible, hace el cambio directo.
        /// </summary>
        private void AnimatePageTransition(Action loadPage, bool isNext)
        {
            // Fade out actual
            var window = MainWindow.Instance;
            if (window != null)
            {
                var grid = window.FindName("AppsGrid") as FrameworkElement;
                if (grid != null)
                {
                    var fadeOut = new DoubleAnimation
                    {
                        From = 1,
                        To = 0,
                        Duration = TimeSpan.FromMilliseconds(150)
                    };

                    var slideOut = new DoubleAnimation
                    {
                        From = 0,
                        To = isNext ? -50 : 50,
                        Duration = TimeSpan.FromMilliseconds(150)
                    };

                    fadeOut.Completed += (s, e) =>
                    {
                        // Cambiar página
                        loadPage();

                        // Fade in nueva página
                        var fadeIn = new DoubleAnimation
                        {
                            From = 0,
                            To = 1,
                            Duration = TimeSpan.FromMilliseconds(150)
                        };

                        var slideIn = new DoubleAnimation
                        {
                            From = isNext ? 50 : -50,
                            To = 0,
                            Duration = TimeSpan.FromMilliseconds(150),
                            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        };

                        grid.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                        if (grid.RenderTransform is TranslateTransform transform)
                        {
                            transform.BeginAnimation(TranslateTransform.XProperty, slideIn);
                        }
                    };

                    grid.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                    if (grid.RenderTransform is TranslateTransform transform)
                    {
                        transform.BeginAnimation(TranslateTransform.XProperty, slideOut);
                    }
                }
                else
                {
                    loadPage();
                }
            }
            else
            {
                loadPage();
            }
        }

        private bool CanGoNext() => _currentPageIndex < _allPages.Count - 1;
        private bool CanGoPrev() => _currentPageIndex > 0;

        private void HandleMouseWheel(object? param)
        {
            if (param is MouseWheelEventArgs e)
            {
                // Horizontal scrolling (touchpad swipe) has Delta
                // Positive = swipe right (go to previous page)
                // Negative = swipe left (go to next page)
                if (Math.Abs(e.Delta) > _swipeThreshold)
                {
                    if (e.Delta > 0 && CanGoPrev())
                    {
                        PrevPage();
                    }
                    else if (e.Delta < 0 && CanGoNext())
                    {
                        NextPage();
                    }
                }
            }
        }

        private void LaunchApp(string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                // Truco para lanzar UWP y Exe por igual: explorer.exe shell:AppsFolder\ID
                if (!path.Contains(":") && !path.StartsWith("\\")) 
                {
                     // Es un AUMID (UWP)
                     Process.Start("explorer.exe", $@"shell:appsfolder\{path}");
                }
                else 
                {
                    // Es un Exe normal
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error lanzando app: {path}");
                MessageBox.Show("No se pudo iniciar la aplicación.");
            }
        }

        private async Task LoadIconsAsync()
        {
            await Task.Run(() =>
            {
                // Cargar iconos de TODAS las paginas, pero el usuario ya puede ver la UI
                foreach (var page in _allPages)
                {
                    foreach (var item in page.Items)
                    {
                        if (item is AppItem appItem && !string.IsNullOrEmpty(appItem.Path))
                        {
                            var icon = IconService.GetJumboIcon(appItem.Path);
                            if (icon != null)
                            {
                                Application.Current.Dispatcher.Invoke(() => appItem.Icon = icon);
                            }
                        }
                    }
                }
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // Helper simple para Comandos
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    // Page Dot para el indicador
    public class PageDot : INotifyPropertyChanged
    {
        private bool _isCurrent;
        private string _dotColor = "#88FFFFFF";
        private double _dotOpacity = 0.5;
        private double _dotSize = 8.0;

        public bool IsCurrent 
        { 
            get => _isCurrent; 
            set 
            { 
                _isCurrent = value;
                OnPropertyChanged();
            }
        }

        public string DotColor 
        { 
            get => _dotColor; 
            set 
            { 
                _dotColor = value;
                OnPropertyChanged();
            }
        }

        public double DotOpacity 
        { 
            get => _dotOpacity; 
            set 
            { 
                _dotOpacity = value;
                OnPropertyChanged();
            }
        }

        public double DotSize 
        { 
            get => _dotSize; 
            set 
            { 
                _dotSize = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
