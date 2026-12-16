using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace BookDealer.Pages.Books
{
    /// <summary>
    /// Interaction logic for BookCardPage.xaml
    /// </summary>
    public partial class BookCardPage : Page
    {
        private Book currentBook;
        private int selectedRating;

        public BookCardPage(Book book)
        {
            currentBook = book;

            InitializeComponent();
            BuildRatingButtons();
            LoadBook();
            LoadReviews();
        }

        private void BuildRatingButtons()
        {
            StarsPanel.Children.Clear();
            for (int rating = 1; rating <= 10; rating++)
            {
                var button = new Button
                {
                    Content = rating.ToString(),
                    Tag = rating,
                    Margin = new Thickness(3),
                    MinWidth = 32,
                    ToolTip = "Оценка " + rating + " из 10"
                };
                button.Click += RatingButton_Click;
                StarsPanel.Children.Add(button);
            }
        }

        private void RatingButton_Click(object sender, RoutedEventArgs e)
        {
            selectedRating = (int)((Button)sender).Tag;
            foreach (Button button in StarsPanel.Children)
            {
                button.FontWeight = (int)button.Tag == selectedRating ? FontWeights.Bold : FontWeights.Normal;
                button.Background = (int)button.Tag == selectedRating
                    ? new SolidColorBrush(Color.FromRgb(185, 47, 32))
                    : Brushes.Transparent;
                button.Foreground = (int)button.Tag == selectedRating ? Brushes.White : Brushes.Black;
            }
        }

        private void LoadBook()
        {
            
            TitleTB.Text = currentBook.Title;
            AuthorTB.Text = currentBook.Author;
            DescriptionTB.Text = currentBook.Description;
            var reviews = Core.DB.Reviews.AsNoTracking().Where(r => r.BookID == currentBook.BookID).ToList();
            if (reviews.Any())
            {
                double avrRating = reviews.Average(r => r.Rating);
                RatingTB.Text = $"{avrRating:F1}/10";
            }
            else
            {
                RatingTB.Text = "Нет оценок";
            }

            GenresWP.Children.Clear();
            foreach (var genre in currentBook.Genres)
            {
                Border border = new Border();
                border.Child = new TextBlock()
                {
                    Text = genre.GenreName
                };

                GenresWP.Children.Add(border);
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(currentBook.CoverPath))
                {
                    CoverImage.Source = new BitmapImage(new Uri(currentBook.CoverPath, UriKind.RelativeOrAbsolute));
                }
            }
            catch { }
        }
        private void LoadReviews()
        {
            ReviewsIC.ItemsSource = Core.DB.Reviews.Include(r => r.User)
                .Where(r => r.BookID == currentBook.BookID)
                .OrderByDescending(r => r.CreatedAt).ToList();
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if(Core.CurrentUser == null)
            {
                MessageBox.Show("Пожалуйста, войдите в систему, чтобы добавить книгу в корзину.");
                return;
            }

            try
            {
                int userId = Core.CurrentUser.UserID;
                if (Core.DB.Purchases.Any(p => p.UserID == userId && p.BookID == currentBook.BookID
                                               && p.PaymentStatus == "Оплачено"))
                {
                    MessageBox.Show("Эта книга уже куплена — найдите её в личном кабинете.");
                    return;
                }
                if (Core.DB.CartItems.Any(c => c.UserID == userId && c.BookID == currentBook.BookID))
                {
                    MessageBox.Show("Эта книга уже в корзине.");
                    return;
                }

                Core.DB.CartItems.Add(new CartItem
                {
                    UserID = userId,
                    BookID = currentBook.BookID,
                    Quantity = 1,
                    AddedAt = DateTime.Now
                });
                Core.DB.SaveChanges();
                MessageBox.Show("«" + currentBook.Title + "» добавлена в корзину.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить книгу в корзину: " + ex.GetBaseException().Message);
            }
        }

        private void AddToWishlistButton_Click(object sender, RoutedEventArgs e)
        {
            if(Core.CurrentUser == null)
            {
                MessageBox.Show("Пожалуйста, войдите в систему, чтобы добавить книгу в список желаний.");
                return;
            }

            try
            {
                int userId = Core.CurrentUser.UserID;
                if (Core.DB.ReadingLists.Any(r => r.UserID == userId && r.BookID == currentBook.BookID))
                {
                    MessageBox.Show("Эта книга уже есть в списке желаний.");
                    return;
                }

                Core.DB.ReadingLists.Add(new ReadingList
                {
                    UserID = userId,
                    BookID = currentBook.BookID,
                    Status = "В планах",
                    AddedAt = DateTime.Now
                });
                Core.DB.SaveChanges();
                MessageBox.Show("«" + currentBook.Title + "» добавлена в список желаний.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить книгу в список желаний: " + ex.GetBaseException().Message);
            }
        }

        private void SubmitReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if(Core.CurrentUser == null)
            {
                MessageBox.Show("Пожалуйста, войдите в систему, чтобы оставить отзыв.");
                return;
            }

            string reviewText = ReviewTB.Text.Trim();
            if (selectedRating < 1 || selectedRating > 10)
            {
                MessageBox.Show("Выберите оценку от 1 до 10.");
                return;
            }
            if (string.IsNullOrWhiteSpace(reviewText))
            {
                MessageBox.Show("Напишите текст отзыва.");
                ReviewTB.Focus();
                return;
            }

            try
            {
                Core.DB.Reviews.Add(new Review
                {
                    BookID = currentBook.BookID,
                    UserID = Core.CurrentUser.UserID,
                    Rating = selectedRating,
                    ReviewText = reviewText,
                    CreatedAt = DateTime.Now
                });
                Core.DB.SaveChanges();
                ReviewTB.Clear();
                selectedRating = 0;
                BuildRatingButtons();
                LoadReviews();
                LoadBook();
                MessageBox.Show("Отзыв сохранён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить отзыв: " + ex.GetBaseException().Message);
            }
        }
    }
}
