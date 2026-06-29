using QRCoder;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace LePetitBistro;

public partial class QrCodeWindow : Window
{
    public QrCodeWindow(
        string title,
        string message,
        string qrData)
    {
        InitializeComponent();

        TitleText.Text = title;
        InfoText.Text = message;

        GenerateQr(qrData);
    }

    private void GenerateQr(string text)
    {
        QRCodeGenerator generator =
            new QRCodeGenerator();

        QRCodeData data =
            generator.CreateQrCode(
                text,
                QRCodeGenerator.ECCLevel.Q);

        PngByteQRCode qr =
            new PngByteQRCode(data);

        byte[] bytes =
            qr.GetGraphic(20);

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
    }

    private void Close_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }
}