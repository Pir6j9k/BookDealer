using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookDealer.Pages.Profile
{
    /// <summary>
    /// Interaction logic for FavoriteBooksPage.xaml
    /// </summary>
    public partial class FavoriteBooksPage : Page
    {
        public FavoriteBooksPage()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                if (Core.CurrentUser == null)
                {
                    BookLb.ItemsSource = null;
                    EmptyMessage.Text = "Войдите в аккаунт, чтобы увидеть избранное";
                    EmptyMessage.Visibility = Visibility.Visible;
                    return;
                }

                var books = Core.DB.ReadingLists.AsNoTracking()
                    .Where(item => item.UserID == Core.CurrentUser.UserID)
                    .OrderByDescending(item => item.AddedAt)
                    .Select(item => item.Book)
                    .ToList();

                BookLb.ItemsSource = books;
                EmptyMessage.Text = "В избранном пока нет книг";
                EmptyMessage.Visibility = books.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить избранное: " + ex.GetBaseException().Message);
            }
        }

        private void RemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button)?.Tag as Book;
            if (book == null || Core.CurrentUser == null)
                return;

            try
            {
                var item = Core.DB.ReadingLists.FirstOrDefault(r =>
                    r.UserID == Core.CurrentUser.UserID && r.BookID == book.BookID);
                if (item == null)
                    return;

                Core.DB.ReadingLists.Remove(item);
                Core.DB.SaveChanges();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось убрать книгу из избранного: " + ex.GetBaseException().Message);
            }
        }

        private void BookLb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var book = BookLb.SelectedItem as Book;
            if (book == null)
                return;

            BookLb.SelectedItem = null;
            NavigationService.Navigate(new Pages.Books.BookCardPage(book));
        }
    }
}
