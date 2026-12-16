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

namespace BookDealer.Pages.Profile
{
    public class OrderSummary
    {
        public List<Purchase> Items { get; set; }
        public DateTime OrderDate { get; set; }
        public string DeliveryAddress { get; set; }
        public string PaymentStatus { get; set; }
        public decimal Total => Items.Sum(item => item.Price);
        public int ItemCount => Items.Count;
    }

    public class ProfileDataItem
    {
        public string Icon { get; set; }
        public string Label { get; set; }
        public string Value { get; set; }
    }

    /// <summary>
    /// Interaction logic for ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }

        private void LoadProfile()
        {
            var user = Core.CurrentUser;
            if (user == null)
                return;

            PersonalDataItems.ItemsSource = new[]
            {
                new ProfileDataItem {  Label = "Имя", Value = user.DisplayName },
                new ProfileDataItem {  Label = "Электронная почта", Value = user.Email },
                new ProfileDataItem {  Label = "Логин", Value = user.Login },
                new ProfileDataItem {  Label = "Роль", Value = user.Role?.RoleName ?? "Пользователь" }
            };

            var purchases = Core.DB.Purchases.Include(p => p.Book)
                .Where(p => p.UserID == user.UserID)
                .OrderByDescending(p => p.PurchasedAt)
                .ToList();
            var orders = purchases.GroupBy(p => new
                {
                    Time = new DateTime(p.PurchasedAt.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond),
                    p.DeliveryAddress,
                    p.PaymentStatus
                })
                .Select(group => new OrderSummary
                {
                    Items = group.ToList(),
                    OrderDate = group.Min(p => p.PurchasedAt),
                    DeliveryAddress = group.Key.DeliveryAddress,
                    PaymentStatus = group.Key.PaymentStatus
                })
                .OrderByDescending(order => order.OrderDate)
                .ToList();
            PurchasesLb.ItemsSource = orders;
            EmptyPurchasesText.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            var reviews = Core.DB.Reviews.Include(r => r.Book)
                .Where(r => r.UserID == user.UserID)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            ReviewsIc.ItemsSource = reviews;
            EmptyReviewsText.Visibility = reviews.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void EditProfile_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditProfileWindow { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() == true)
                LoadProfile();
        }

        private void SaveReview_Click(object sender, RoutedEventArgs e)
        {
            var review = (sender as Button)?.Tag as Review;
            if (review == null || Core.CurrentUser == null || review.UserID != Core.CurrentUser.UserID)
                return;

            if (string.IsNullOrWhiteSpace(review.ReviewText))
            {
                MessageBox.Show("Текст отзыва не может быть пустым.");
                return;
            }
            if (review.Rating < 1 || review.Rating > 10)
            {
                MessageBox.Show("Оценка должна быть от 1 до 10.");
                return;
            }

            try
            {
                Core.DB.SaveChanges();
                MessageBox.Show("Отзыв сохранён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить отзыв: " + ex.GetBaseException().Message);
            }
        }

        private void DeleteReview_Click(object sender, RoutedEventArgs e)
        {
            var review = (sender as Button)?.Tag as Review;
            if (review == null || Core.CurrentUser == null || review.UserID != Core.CurrentUser.UserID)
                return;
            if (MessageBox.Show("Удалить этот отзыв?", "Удаление отзыва", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                Core.DB.Reviews.Remove(review);
                Core.DB.SaveChanges();
                LoadProfile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить отзыв: " + ex.GetBaseException().Message);
            }
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button)?.Tag as OrderSummary;
            if (order == null) return;

            var window = new OrderDetailsWindow(order) { Owner = Window.GetWindow(this) };
            window.ShowDialog();
        }
    }
}
