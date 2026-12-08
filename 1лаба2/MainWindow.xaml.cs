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

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void panelCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(panelCanvas);

            Button btn = new Button();
            btn.Content = "Кнопка";
            btn.Width = 75;
            btn.Height = 25;
            Canvas.SetLeft(btn, p.X);
            Canvas.SetTop(btn, p.Y);
            panelCanvas.Children.Add(btn);

            e.Handled = true;
        }

        private void windowCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(windowCanvas);

            TextBox tb = new TextBox();
            tb.Text = "Поле";
            tb.Width = 100;
            tb.Height = 25;
            Canvas.SetLeft(tb, p.X);
            Canvas.SetTop(tb, p.Y);
            windowCanvas.Children.Add(tb);
        }
    }
}
