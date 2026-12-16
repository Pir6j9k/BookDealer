using System.Linq;
using System.Windows;

namespace BookDealer.Pages.Profile
{
    public partial class OrderDetailsWindow : Window
    {
        public OrderDetailsWindow(OrderSummary order)
        {
            InitializeComponent();
            OrderDateText.Text = "Заказ от " + order.OrderDate.ToString("dd.MM.yyyy HH:mm");
            StatusText.Text = "Статус: " + order.PaymentStatus;
            AddressText.Text = "Адрес доставки: " + (order.DeliveryAddress ?? "не указан");
            OrderItemsLb.ItemsSource = order.Items;
        }
    }
}
