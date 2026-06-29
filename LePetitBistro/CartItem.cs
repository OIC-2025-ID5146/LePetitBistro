public class CartItem
{
    public Product Product { get; set; }

    public int Quantity { get; set; }

    public int TotalPrice
    {
        get
        {
            return Product.Price * Quantity;
        }
    }

    public override string ToString()
    {
        return $"{Product.Name} x{Quantity}  ¥{TotalPrice}";
    }
}