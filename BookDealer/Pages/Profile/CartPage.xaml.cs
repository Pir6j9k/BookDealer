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
    public class CartLine
    {
        public CartItem CartItem { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice => CartItem.Book.Price;
        public decimal LineTotal => UnitPrice * Quantity;
    }

    /// <summary>
    /// Interaction logic for CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                if (Core.CurrentUser == null)
                {
                    CartLb.ItemsSource = null;
                    EmptyMessage.Text = "Войдите в аккаунт, чтобы увидеть корзину";
                    EmptyMessage.Visibility = Visibility.Visible;
                    TotalText.Text = "Итого: 0 ₽";
                    CheckoutBtn.IsEnabled = false;
                    return;
                }

                var items = Core.DB.CartItems.Include("Book")
                    .Where(item => item.UserID == Core.CurrentUser.UserID)
                    .OrderByDescending(item => item.AddedAt)
                    .ToList()
                    .Select(item => new CartLine { CartItem = item, Quantity = item.Quantity })
                    .ToList();

                CartLb.ItemsSource = items;
                EmptyMessage.Text = "Корзина пуста";
                EmptyMessage.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                TotalText.Text = "Итого: " + items.Sum(item => item.LineTotal).ToString("N0") + " ₽";
                CheckoutBtn.IsEnabled = items.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить корзину: " + ex.GetBaseException().Message);
            }
        }

        private void RemoveCartItem_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button)?.Tag as CartLine;
            if (line == null)
                return;

            try
            {
                Core.DB.CartItems.Remove(line.CartItem);
                Core.DB.SaveChanges();
                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить книгу из корзины: " + ex.GetBaseException().Message);
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button)?.Tag as CartLine;
            if (line == null) return;
            UpdateQuantity(line, line.Quantity + 1);
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button)?.Tag as CartLine;
            if (line == null) return;
            if (line.Quantity > 1) UpdateQuantity(line, line.Quantity - 1);
        }

        private void UpdateQuantity(CartLine line, int quantity)
        {
            try
            {
                line.Quantity = quantity;
                line.CartItem.Quantity = quantity;
                Core.DB.SaveChanges();
                RefreshTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить количество: " + ex.GetBaseException().Message);
                LoadCart();
            }
        }

        private void RefreshTotals()
        {
            var lines = CartLb.ItemsSource as List<CartLine>;
            if (lines == null) return;
            CartLb.Items.Refresh();
            TotalText.Text = "Итого: " + lines.Sum(line => line.LineTotal).ToString("N0") + " ₽";
        }

        private void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
                return;

            var lines = CartLb.ItemsSource as List<CartLine>;
            if (lines == null || lines.Count == 0)
            {
                LoadCart();
                return;
            }

            try
            {
                NavigationService.Navigate(new PaymentPage(lines));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось оформить заказ: " + ex.GetBaseException().Message);
            }
        }

        private void CartLb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var line = CartLb.SelectedItem as CartLine;
            if (line?.CartItem.Book == null)
                return;

            CartLb.SelectedItem = null;
            NavigationService.Navigate(new Pages.Books.BookCardPage(line.CartItem.Book));
        }
    }
}
