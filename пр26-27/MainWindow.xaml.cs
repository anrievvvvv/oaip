using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private User currentUser;
        private Book editingBook;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            currentUser = UserStorage.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoginPanel.Visibility = Visibility.Collapsed;
            ShowCurrentUserPanel();
        }

        private void ShowCurrentUserPanel()
        {
            if (currentUser is Client client)
            {
                ClientWelcomeText.Text = $"Клиент: {client.FullName} (Билет №{client.CardNumber})";
                RefreshClientList();
                ClientPanel.Visibility = Visibility.Visible;
            }
            else if (currentUser is Employee employee)
            {
                EmployeeWelcomeText.Text = $"Сотрудник: {employee.FullName} ({employee.Department?.Name})";
                RefreshEmployeeGrid();
                EmployeePanel.Visibility = Visibility.Visible;
            }
        }

        private void OpenRegister_Click(object sender, RoutedEventArgs e)
        {
            RegFullNameBox.Clear();
            RegLoginBox.Clear();
            RegPasswordBox.Clear();
            RegExtraBox.Clear();
            RegRoleComboBox.SelectedIndex = 0;

            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        private void RegRoleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RegExtraLabel == null) return;
            RegExtraLabel.Text = RegRoleComboBox.SelectedIndex == 0
                ? "Номер читательского билета:"
                : "Название отдела:";
        }

        private void RegisterSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RegFullNameBox.Text) ||
                string.IsNullOrWhiteSpace(RegLoginBox.Text) ||
                string.IsNullOrWhiteSpace(RegPasswordBox.Password) ||
                string.IsNullOrWhiteSpace(RegExtraBox.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User newUser;
            if (RegRoleComboBox.SelectedIndex == 0)
            {
                newUser = new Client
                {
                    FullName = RegFullNameBox.Text.Trim(),
                    Login = RegLoginBox.Text.Trim(),
                    Password = RegPasswordBox.Password,
                    CardNumber = RegExtraBox.Text.Trim()
                };
            }
            else
            {
                newUser = new Employee
                {
                    FullName = RegFullNameBox.Text.Trim(),
                    Login = RegLoginBox.Text.Trim(),
                    Password = RegPasswordBox.Password,
                    Department = new Department { Name = RegExtraBox.Text.Trim() }
                };
            }

            if (!UserStorage.RegisterUser(newUser))
            {
                MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Регистрация прошла успешно. Теперь вы можете войти", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        private void CancelRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        private void OpenChangePassword_Click(object sender, RoutedEventArgs e)
        {
            OldPasswordBox.Clear();
            NewPasswordBox.Clear();

            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            ChangePasswordPanel.Visibility = Visibility.Visible;
        }

        private void SaveNewPassword_Click(object sender, RoutedEventArgs e)
        {
            if (OldPasswordBox.Password != currentUser.Password)
            {
                MessageBox.Show("Текущий пароль введен неверно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
            {
                MessageBox.Show("Новый пароль не может быть пустым", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserStorage.ChangePassword(currentUser, NewPasswordBox.Password);
            MessageBox.Show("Пароль успешно изменен и сохранен в файл", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            ShowCurrentUserPanel();
        }

        private void CancelChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            ShowCurrentUserPanel();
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
            MessageBox.Show("Список книг обновлен", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show("Выберите книгу в таблице для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorBox.Text) ||
                !int.TryParse(YearBox.Text, out int year) ||
                !int.TryParse(CountBox.Text, out int count))
            {
                MessageBox.Show("Проверьте правильность заполнения всех полей", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            currentUser = null;
            LoginBox.Clear();
            PasswordBox.Clear();
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookFormPanel.Visibility = Visibility.Collapsed;
            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}
