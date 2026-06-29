using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Text.Json;

namespace LePetitBistro;

public partial class MainWindow : Window
{
    private List<Product> coffee = new()
    {
        new Product
        {
            Name = "Café au Lait",
            Price = 550,
            ImagePath = "Assets/Coffee/cafeaulait.jpg"
        },

        new Product
        {
            Name = "Espresso",
            Price = 450,
            ImagePath = "Assets/Coffee/espresso.jpg"
        },

        new Product
        {
            Name = "Mocha",
            Price = 700,
            ImagePath = "Assets/Coffee/mocha.jpg"
        },

        new Product
        {
            Name = "Cappuccino",
            Price = 650,
            ImagePath = "Assets/Coffee/cappuccino.jpg"
        }
    };

    private List<Product> bread = new()
    {
        new Product
        {
            Name = "Croissant",
            Price = 320,
            ImagePath = "Assets/Bread/croissant.jpg"
        },

        new Product
        {
            Name = "Baguette",
            Price = 280,
            ImagePath = "Assets/Bread/baguette.jpg"
        },

        new Product
        {
            Name = "Brioche",
            Price = 350,
            ImagePath = "Assets/Bread/brioche.jpg"
        }
    };

    private List<Product> smoking = new()
    {
        new Product
        {
            Name = "Marlboro Gold",
            Price = 600,
            ImagePath = "Assets/Smoking/marlboro.jpg"
        },

        new Product
        {
            Name = "IQOS HEETS",
            Price = 580,
            ImagePath = "Assets/Smoking/heets.jpg"
        }
    };

    private List<CartItem> cart = new();

    private List<Product> currentProducts = new();

    private List<Recommendation> recommendations = new()
    {
        new Recommendation
        {
            ProductName = "Espresso",
            RecommendedItems = new()
            {
                "Croissant",
                "Pain au Chocolat"
            }
        },

        new Recommendation
        {
            ProductName = "Café au Lait",
            RecommendedItems = new()
            {
                "Croissant",
                "Baguette"
            }
        },

        new Recommendation
        {
            ProductName = "Cappuccino",
            RecommendedItems = new()
            {
                "Brioche"
            }
        }
    };

    public MainWindow()
    {
        InitializeComponent();

        Opacity = 0;
        Loaded += MainWindow_Loaded;

        currentProducts = coffee;
        ProductsList.ItemsSource = currentProducts;
    }

    private void MainWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        DoubleAnimation fade =
            new()
            {
                From = 0,
                To = 1,
                Duration =
                    TimeSpan.FromMilliseconds(400)
            };

        BeginAnimation(
            OpacityProperty,
            fade);
    }

    private void CoffeeButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        currentProducts = coffee;
        ProductsList.ItemsSource =
            currentProducts;

        AnimateProducts();
    }

    private void BreadButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        currentProducts = bread;
        ProductsList.ItemsSource =
            currentProducts;

        AnimateProducts();
    }

    private void SmokingButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var result =
            MessageBox.Show(
                "You must be 20 years or older.\nAre you over 20?",
                "Age Verification",
                MessageBoxButton.YesNo);

        if (result == MessageBoxResult.Yes)
        {
            currentProducts = smoking;
            ProductsList.ItemsSource =
                currentProducts;

            AnimateProducts();
        }
    }

    private void SearchBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string text =
            SearchBox.Text.ToLower();

        ProductsList.ItemsSource =
            currentProducts
            .Where(x =>
                x.Name.ToLower().Contains(text))
            .ToList();
    }

    private void AddToCart_Click(
        object sender,
        RoutedEventArgs e)
    {
        var button =
            sender as Button;

        if (button?.Tag is Product product)
        {
            var item =
                cart.FirstOrDefault(
                    x => x.Product.Name ==
                         product.Name);

            if (item == null)
            {
                cart.Add(
                    new CartItem
                    {
                        Product = product,
                        Quantity = 1
                    });
            }
            else
            {
                item.Quantity++;
            }

            RefreshCart();
            AnimateCartBar();
            ShowRecommendations(product);
        }
    }

    private void RefreshCart()
    {
        int total =
            cart.Sum(
                x => x.TotalPrice);

        int items =
            cart.Sum(
                x => x.Quantity);

        TotalText.Text =
            $"🛒 {items} Items • ¥{total}";
    }

    private void CheckoutButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        int total =
            cart.Sum(
                x => x.TotalPrice);

        if (total == 0)
        {
            MessageBox.Show(
                "Cart is empty.");

            return;
        }

        CheckoutTotalText.Text =
            $"Total: ¥{total}";

        ShowCheckoutPanel();
    }

    private void ShowCheckoutPanel()
    {
        Overlay.Visibility =
            Visibility.Visible;

        Overlay.Opacity = 0;

        DoubleAnimation overlay =
            new(0, 1,
                TimeSpan.FromMilliseconds(250));

        Overlay.BeginAnimation(
            OpacityProperty,
            overlay);

        DoubleAnimation slide =
            new()
            {
                To = 0,
                Duration =
                    TimeSpan.FromMilliseconds(250),
                EasingFunction =
                    new CubicEase
                    {
                        EasingMode =
                            EasingMode.EaseOut
                    }
            };

        CheckoutTransform.BeginAnimation(
            TranslateTransform.YProperty,
            slide);
    }

    private void HideCheckoutPanel()
    {
        DoubleAnimation overlay =
            new(1, 0,
                TimeSpan.FromMilliseconds(250));

        overlay.Completed +=
            (s, e) =>
            {
                Overlay.Visibility =
                    Visibility.Collapsed;
            };

        Overlay.BeginAnimation(
            OpacityProperty,
            overlay);

        DoubleAnimation slide =
            new()
            {
                To = 350,
                Duration =
                    TimeSpan.FromMilliseconds(250)
            };

        CheckoutTransform.BeginAnimation(
            TranslateTransform.YProperty,
            slide);
    }

    private void CloseCheckout_Click(
        object sender,
        RoutedEventArgs e)
    {
        HideCheckoutPanel();
    }

    private void CashPayment_Click(
    object sender,
    RoutedEventArgs e)
    {
        int total = cart.Sum(x => x.TotalPrice);

        string orderNumber =
            $"A{DateTime.Now:HHmmss}";

        var qrObject = new
        {
            OrderNumber = orderNumber,
            Amount = total,
            Status = "WaitingForCashPayment"
        };

        string qr =
            JsonSerializer.Serialize(qrObject);

        var window =
            new QrCodeWindow(
                "Cash Payment",
                "Please bring this QR code to the cashier.",
                qr);

        window.Owner = this;
        window.ShowDialog();

        cart.Clear();
        RefreshCart();
        HideCheckoutPanel();
    }

    private void CardPayment_Click(
    object sender,
    RoutedEventArgs e)
    {
        MessageBox.Show(
            "Payment Successful!");

        cart.Clear();
        RefreshCart();

        HideCheckoutPanel();
    }
    private void QrPayment_Click(
    object sender,
    RoutedEventArgs e)
    {
        int total = cart.Sum(x => x.TotalPrice);

        string orderNumber =
            $"Q{DateTime.Now:HHmmss}";

        string paymentUrl =
            $"https://pay.lepetitbistro.com/pay?order={orderNumber}&amount={total}";

        var window =
            new QrCodeWindow(
                "QR Payment",
                "Scan this QR code to pay.",
                paymentUrl);

        window.Owner = this;
        window.ShowDialog();

        cart.Clear();
        RefreshCart();
        HideCheckoutPanel();
    }



    private void FinishOrder(
        string paymentMethod)
    {
        MessageBox.Show(
            $"Payment completed.\nMethod: {paymentMethod}");

        cart.Clear();

        RefreshCart();

        HideCheckoutPanel();
    }

    private void AnimateProducts()
    {
        ProductsList.Opacity = 0;

        TranslateTransform transform =
            new();

        ProductsList.RenderTransform =
            transform;

        DoubleAnimation fade =
            new(
                0,
                1,
                TimeSpan.FromMilliseconds(250));

        DoubleAnimation slide =
            new(
                20,
                0,
                TimeSpan.FromMilliseconds(250));

        ProductsList.BeginAnimation(
            OpacityProperty,
            fade);

        transform.BeginAnimation(
            TranslateTransform.YProperty,
            slide);
    }

    private void AnimateCartBar()
    {
        ScaleTransform scale =
            new(1, 1);

        TotalText.RenderTransform =
            scale;

        TotalText.RenderTransformOrigin =
            new Point(0.5, 0.5);

        DoubleAnimation animation =
            new()
            {
                From = 1,
                To = 1.08,
                Duration =
                    TimeSpan.FromMilliseconds(120),
                AutoReverse = true
            };

        scale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            animation);

        scale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            animation);
    }

    private void ShowRecommendations(
        Product product)
    {
        var recommendation =
            recommendations
            .FirstOrDefault(
                x => x.ProductName ==
                     product.Name);

        if (recommendation == null)
            return;

        string text =
            string.Join(
                "\n",
                recommendation
                .RecommendedItems);

        MessageBox.Show(
            $"Customers also ordered:\n\n{text}",
            "Recommended Pairings");
    }
}