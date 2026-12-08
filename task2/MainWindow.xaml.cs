using System.Data;
using System.Security.Claims;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double[,] b = new double[10, 10];
            Random rand = new Random();

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    b[i, j] = rand.Next(-5, 6);
                }
            }

            double s = 0;
            for (int i = 0; i < 10; i++)
            {
                s += b[i, i];
            }

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (s > 10)
                    {
                        b[i, j] = b[i, j] + 13.5;
                    }
                    else
                    {
                        b[i, j] = b[i, j] * b[i, j] - 1.5;
                    }
                }
            }

            DataTable dt = new DataTable();
            for (int j = 0; j < 10; j++)
            {
                dt.Columns.Add(j.ToString(), typeof(double));
            }

            for (int i = 0; i < 10; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < 10; j++)
                {
                    row[j] = b[i, j];
                }
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;
            textBoxSum.Text = s.ToString();
        }
    }
}
