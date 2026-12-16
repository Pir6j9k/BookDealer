using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookDealer.Pages.Profile
{
    public partial class PaymentPage : Page
    {
        private readonly List<CartLine> _lines;

        public PaymentPage(List<CartLine> lines)
        {
            InitializeComponent();
            _lines = lines;
            OrderItems.ItemsSource = _lines;
            TotalText.Text = "К оплате: " + _lines.Sum(line => line.LineTotal).ToString("N0") + " ₽";
        }

        private void ConfirmPayment_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
                return;

            string deliveryAddress = DeliveryAddressTb.Text.Trim();
            if (string.IsNullOrWhiteSpace(deliveryAddress))
            {
                MessageBox.Show("Укажите адрес доставки.");
                DeliveryAddressTb.Focus();
                return;
            }

            try
            {
                string method = (PaymentMethodCb.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Не выбран";
                DateTime orderTime = DateTime.Now;
                foreach (var line in _lines)
                {
                    for (int i = 0; i < line.Quantity; i++)
                    {
                        Core.DB.Purchases.Add(new Purchase
                        {
                            UserID = Core.CurrentUser.UserID,
                            BookID = line.CartItem.BookID,
                            Price = line.UnitPrice,
                            PaymentMethod = method,
                            PaymentStatus = "Ожидает оплаты",
                            DeliveryAddress = deliveryAddress,
                            PurchasedAt = orderTime
                        });
                    }
                    Core.DB.CartItems.Remove(line.CartItem);
                }

                Core.DB.SaveChanges();
                MessageBox.Show("Заказ оформлен. Статус оплаты: ожидает оплаты.");
                NavigationService.Navigate(new CartPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось оформить заказ: " + ex.GetBaseException().Message);
            }
        }
    }
}
