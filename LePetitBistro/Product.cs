    public class Product
    {
        public string Name { get; set; }

        public int Price { get; set; }

        public string ImagePath { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }