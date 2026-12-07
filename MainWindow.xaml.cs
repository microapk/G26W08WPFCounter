using System.Windows;

namespace G26W08WPFCounter;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        // Model을 만들어서 ViewModel에 주입 (수동 DI)
        DataContext = new CounterViewModel(new CounterModel());
    }
}
