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


namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void mainCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(mainCanvas);

            if (p.X < mainCanvas.ActualWidth / 2)
            {
                Button btn = new Button();
                btn.Content = "кнопка";
                btn.Width = 80;
                btn.Height = 30;
                Canvas.SetLeft(btn, p.X);
                Canvas.SetTop(btn, p.Y);
                mainCanvas.Children.Add(btn);
            }
            else
            {
                TextBox tb = new TextBox();
                tb.Text = "поле";
                tb.Width = 100;
                tb.Height = 25;
                Canvas.SetLeft(tb, p.X);
                Canvas.SetTop(tb, p.Y);
                mainCanvas.Children.Add(tb);
            }
        }
    }
}
