using System.Windows;
using QRCoder;
using System.IO;
using System.Text.Json;
using System.Windows.Media.Imaging;

namespace LePetitBistro;

public partial class PaymentWindow : Window
{
    private int _total;

    public PaymentWindow(int total)
    {
        InitializeComponent();

        _total = total;

        TotalText.Text = $"Total: ¥{total}";
    }

    private void CardButton_Click(object sender,
                                  RoutedEventArgs e)
    {
        MessageBox.Show(
            $"Card Payment Successful!\n\n¥{_total}");

        DialogResult = true;
    }

    private void QrButton_Click(object sender,
                                RoutedEventArgs e)
    {
        MessageBox.Show(
            $"Pretend to scan PayPay QR.\n\n¥{_total}");

        DialogResult = true;
    }

    private void CashButton_Click(object sender,
                              RoutedEventArgs e)
    {
        string orderNumber =
            $"A{DateTime.Now:HHmmss}";

        var qrData = new
        {
            OrderNumber = orderNumber,
            Amount = _total,
            Status = "WaitingForCashPayment"
        };

        string json =
            JsonSerializer.Serialize(qrData);

        QRCodeGenerator generator =
            new QRCodeGenerator();

        QRCodeData data =
            generator.CreateQrCode(
                json,
                QRCodeGenerator.ECCLevel.Q);

        PngByteQRCode qrCode =
            new PngByteQRCode(data);

        byte[] bytes =
            qrCode.GetGraphic(20);

        using MemoryStream ms =
            new MemoryStream(bytes);

        BitmapImage image =
            new BitmapImage();

        image.BeginInit();
        image.CacheOption =
            BitmapCacheOption.OnLoad;
        image.StreamSource = ms;
        image.EndInit();

        QrImage.Source = image;
        QrImage.Visibility =
            Visibility.Visible;

        MessageBox.Show(
            $"Order Number: {orderNumber}\n\nPlease bring this QR code to the cashier.");
    }

    private void CompletePayment_Click(
    object sender,
    RoutedEventArgs e)
    {
        DialogResult = true;
    }
}