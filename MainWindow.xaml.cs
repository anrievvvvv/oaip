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

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int[,] a = new int[3, 3];
            Random rand = new Random();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    a[i, j] = rand.Next(-10, 11);
                }
            }

            DataTable dt = new DataTable();
            for (int j = 0; j < 3; j++)
            {
                dt.Columns.Add(j.ToString(), typeof(int));
            }

            for (int i = 0; i < 3; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < 3; j++)
                {
                    row[j] = a[i, j];
                }
                dt.Rows.Add(row);
            }
            dataGrid1.ItemsSource = dt.DefaultView;

            int sumRow2 = 0;
            for (int j = 0; j < 3; j++)
            {
                sumRow2 += a[1, j];
            }

            int prodCol1 = 1;
            for (int i = 0; i < 3; i++)
            {
                prodCol1 *= a[i, 0];
            }

            textBoxSum.Text = sumRow2.ToString();
            textBoxProd.Text = prodCol1.ToString();
        }
    }
}
