using System.Linq;
using System.Windows;

namespace WpfApp3
{
    public partial class OrderWindow : Window
    {
        private readonly User currentUser;

        public OrderWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            OrdersDataGrid.ItemsSource = null;

            if (currentUser is Client client)
            {
                HeaderText.Text = $"Мои заказы ({client.FullName})";
                OrdersDataGrid.ItemsSource = OrderStorage.Orders
                    .Where(o => o.ClientLogin == client.Login)
                    .ToList();
            }
            else
            {
                HeaderText.Text = "Все активные заказы библиотеки";
                OrdersDataGrid.ItemsSource = OrderStorage.Orders.ToList();
            }
        }

        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                var result = MessageBox.Show(
                    $"Отменить заказ №{selectedOrder.Id} на книгу «{selectedOrder.BookTitle}»?\nЭкземпляр вернётся в библиотеку.",
                    "Подтверждение отмены",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    OrderStorage.CancelOrder(selectedOrder);
                    RefreshOrders();
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ в таблице для отмены.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
