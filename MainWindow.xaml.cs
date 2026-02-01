using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Lunch.ViewModels;

namespace Lunch;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private double _swipeStartX = 0;
    private const double SwipeThreshold = 150; // Aumentado para menos sensibilidad
    private const int WM_MOUSEHWHEEL = 0x020E;
    private DateTime _lastSwipeTime = DateTime.MinValue;
    private const int SwipeDebounceMs = 300; // Mínimo tiempo entre swipes

    public static MainWindow? Instance { get; private set; }

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;
        DataContext = new MainViewModel();

        // Ajustar al Area de Trabajo (Maximizado pero sin tapar barra de tareas)
        this.Left = SystemParameters.WorkArea.Left;
        this.Top = SystemParameters.WorkArea.Top;
        this.Width = SystemParameters.WorkArea.Width;
        this.Height = SystemParameters.WorkArea.Height;

        // Hook para capturar horizontal scroll
        ComponentDispatcher.ThreadFilterMessage += ComponentDispatcher_ThreadFilterMessage;
    }

    protected override void OnClosed(EventArgs e)
    {
        ComponentDispatcher.ThreadFilterMessage -= ComponentDispatcher_ThreadFilterMessage;
        base.OnClosed(e);
    }

    private void ComponentDispatcher_ThreadFilterMessage(ref MSG msg, ref bool handled)
    {
        // Capturar scroll horizontal del touchpad
        if (msg.message == WM_MOUSEHWHEEL)
        {
            // Debounce: evitar swipes muy rápidos
            if ((DateTime.Now - _lastSwipeTime).TotalMilliseconds < SwipeDebounceMs)
                return;

            int delta = (short)((msg.wParam.ToInt64() >> 16) & 0xFFFF);
            if (DataContext is MainViewModel vm && Math.Abs(delta) > 30) // Aumentado el threshold
            {
                if (delta > 0) // Swipe derecha = página anterior
                {
                    if (vm.PrevPageCommand.CanExecute(null))
                    {
                        vm.PrevPageCommand.Execute(null);
                        _lastSwipeTime = DateTime.Now;
                    }
                }
                else if (delta < 0) // Swipe izquierda = página siguiente
                {
                    if (vm.NextPageCommand.CanExecute(null))
                    {
                        vm.NextPageCommand.Execute(null);
                        _lastSwipeTime = DateTime.Now;
                    }
                }
                handled = true;
            }
        }
    }

    private void Grid_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        // Shift + Scroll para cambiar páginas
        if (Keyboard.Modifiers == ModifierKeys.Shift)
        {
            if (DataContext is MainViewModel vm)
            {
                if (e.Delta > 0)
                {
                    // Scroll up = previous page
                    if (vm.PrevPageCommand.CanExecute(null))
                        vm.PrevPageCommand.Execute(null);
                }
                else if (e.Delta < 0)
                {
                    // Scroll down = next page
                    if (vm.NextPageCommand.CanExecute(null))
                        vm.NextPageCommand.Execute(null);
                }
                e.Handled = true;
            }
        }
    }

    private void Grid_ManipulationStarting(object sender, ManipulationStartingEventArgs e)
    {
        e.ManipulationContainer = this;
        e.Handled = true;
    }

    private void Grid_ManipulationDelta(object sender, ManipulationDeltaEventArgs e)
    {
        // Capturar el delta horizontal del touchpad
        double deltaX = e.DeltaManipulation.Translation.X;
        
        // Acumular el movimiento
        _swipeStartX += deltaX;
        
        e.Handled = true;
    }

    private void Grid_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
    {
        // Debounce
        if ((DateTime.Now - _lastSwipeTime).TotalMilliseconds < SwipeDebounceMs)
        {
            _swipeStartX = 0;
            return;
        }

        var vm = DataContext as MainViewModel;
        if (vm != null)
        {
            // Swipe derecha (positivo) = página anterior
            if (_swipeStartX > SwipeThreshold)
            {
                if (vm.PrevPageCommand.CanExecute(null))
                {
                    vm.PrevPageCommand.Execute(null);
                    _lastSwipeTime = DateTime.Now;
                }
            }
            // Swipe izquierda (negativo) = página siguiente
            else if (_swipeStartX < -SwipeThreshold)
            {
                if (vm.NextPageCommand.CanExecute(null))
                {
                    vm.NextPageCommand.Execute(null);
                    _lastSwipeTime = DateTime.Now;
                }
            }
        }

        // Reset
        _swipeStartX = 0;
        e.Handled = true;
    }

    private void Window_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
    {
        // Desactivar el feedback visual de "rebote" de Windows
        e.Handled = true;
    }
}