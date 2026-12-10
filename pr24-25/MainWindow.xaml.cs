using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp3;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private List<User> users;
        private Book editingBook;

        public MainWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var dept = new Department { Name = "Отдел выдачи литературы" };

            users = new List<User>
            {
                new Client
                {
                    Login = "client",
                    Password = "123",
                    FullName = "Иванов Иван",
                    CardNumber = "ЧБ-001"
                },
                new Employee
                {
                    Login = "emp",
                    Password = "123",
                    FullName = "Петрова Анна",
                    Department = dept
                }
            };
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            User currentUser = users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoginPanel.Visibility = Visibility.Collapsed;

            if (currentUser is Client client)
            {
                ClientWelcomeText.Text = $"Клиент: {client.FullName} (Билет №{client.CardNumber})";
                RefreshClientList();
                ClientPanel.Visibility = Visibility.Visible;
            }
            else if (currentUser is Employee employee)
            {
                EmployeeWelcomeText.Text = $"Сотрудник: {employee.FullName} ({employee.Department.Name})";
                RefreshEmployeeGrid();
                EmployeePanel.Visibility = Visibility.Visible;
            }
        }

        private void RefreshClientList()
        {
            BooksListBox.ItemsSource = null;
            BooksListBox.ItemsSource = BookStorage.Books;
        }

        private void RefreshEmployeeGrid()
        {
            BooksDataGrid.ItemsSource = null;
            BooksDataGrid.ItemsSource = BookStorage.Books;
        }

        private void RefreshClientBooks_Click(object sender, RoutedEventArgs e)
        {
            RefreshClientList();
            MessageBox.Show("Список книг обновлен!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddBookPage_Click(object sender, RoutedEventArgs e)
        {
            editingBook = null;
            FormTitleText.Text = "Добавление книги";
            TitleBox.Clear();
            AuthorBox.Clear();
            YearBox.Clear();
            CountBox.Clear();

            EmployeePanel.Visibility = Visibility.Collapsed;
            BookFormPanel.Visibility = Visibility.Visible;
        }

        private void EditBookPage_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book selectedBook)
            {
                editingBook = selectedBook;
                FormTitleText.Text = "Редактирование книги";
                TitleBox.Text = selectedBook.Title;
                AuthorBox.Text = selectedBook.Author;
                YearBox.Text = selectedBook.Year.ToString();
                CountBox.Text = selectedBook.Count.ToString();

                EmployeePanel.Visibility = Visibility.Collapsed;
                BookFormPanel.Visibility = Visibility.Visible;
            }
            else
            {
                MessageBox.Show("Выберите книгу в таблице для редактирования!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorBox.Text) ||
                !int.TryParse(YearBox.Text, out int year) ||
                !int.TryParse(CountBox.Text, out int count))
            {
                MessageBox.Show("Проверьте правильность заполнения всех полей!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (editingBook == null)
            {
                Book newBook = new Book
                {
                    Title = TitleBox.Text,
                    Author = AuthorBox.Text,
                    Year = year,
                    Count = count
                };
                BookStorage.AddBook(newBook);
            }
            else
            {
                BookStorage.UpdateBook(editingBook, TitleBox.Text, AuthorBox.Text, year, count);
            }

            RefreshEmployeeGrid();
            BookFormPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Visible;
        }

        private void CancelBookForm_Click(object sender, RoutedEventArgs e)
        {
            BookFormPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Visible;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginBox.Clear();
            PasswordBox.Clear();
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookFormPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}
