namespace LakieryDoPaznokci
{
    public partial class MainPage : ContentPage
    {
        class Product
        {
            public string img;
            public string name;
            public double price;
            public string decription;
            public string ad;
        }

        List<Product> products = new List<Product> { 
            new Product
            {
                img="f1.jpg",
                name="No Risk No Story",
                price=27.99,
                decription="Oszczedzasz 33%",
                ad=""
            } ,
            new Product
            {
                img="f2.jpg",
                name="Moony Whispers",
                price=38.99,
                decription="Mój wybór Kasia Kot",
                ad="NOWOŚĆ"
            },
            new Product
            {
                img="f3.jpg",
                name="Midnight Love",
                price=27.99,
                decription="XMAS Trend",
                ad=""
            },
            new Product
            {
                img="f4.jpg",
                name="New Bridge",
                price=32.99,
                decription="EfektFlash",
                ad="NOWOŚĆ"
            },
            new Product
            {
                img="f5.jpg",
                name="Top Glow Violet",
                price=29.99,
                decription="oszczedzasz 26%",
                ad=""
            }
        };

        int currentlyDisplayedProduct = 0;
        double totalAmount = 0;
        int cartCount = 0;

        public MainPage()
        {
            InitializeComponent();

            DisplayNewProduct();
        }

        private void PreviousButton_Clicked(object sender, EventArgs e)
        {
            /***********************
            nazwa funkcji: PreviousButton_Clicked
            parametry wejściowe: sender, e
            wartość zwracana: brak
            autor: E.P.
            ***********************/

            currentlyDisplayedProduct--;
            if (currentlyDisplayedProduct<0)
            {
                currentlyDisplayedProduct = products.Count-1;
            }
            DisplayNewProduct();
        }

        private void NextButton_Clicked(object sender, EventArgs e)
        {
            /***********************
            nazwa funkcji: NextButton_Clicked
            parametry wejściowe: sender, e
            wartość zwracana: brak
            autor: E.P.
            ***********************/

            currentlyDisplayedProduct++;
            if (currentlyDisplayedProduct == products.Count)
            {
                currentlyDisplayedProduct = 0;
            }
            DisplayNewProduct();
        }

        private void AddButton_Clicked(object sender, EventArgs e)
        {
            /***********************
            nazwa funkcji: AddButton_Clicked
            parametry wejściowe: sender, e
            wartość zwracana: brak
            autor: E.P.
            ***********************/

            cartCount++;
            CartLabel.Text ="w koszyku: "+cartCount.ToString()+" szt.";

            totalAmount += products[currentlyDisplayedProduct].price;
            TotalAmountLabel.Text = Math.Round(totalAmount,2).ToString()+" PLN";
            TotalAmountLabel.IsVisible = true;
        }

        public void DisplayNewProduct()
        {
            /***********************
            nazwa funkcji: DisplayNewProduct
            parametry wejściowe: brak
            wartość zwracana: brak
            autor: E.P.
            ***********************/

            ProductImage.Source = products[currentlyDisplayedProduct].img;
            ProductNameLabel.Text = products[currentlyDisplayedProduct].name;
            PriceLabel.Text = products[currentlyDisplayedProduct].price.ToString()+" PLN";
            DecriptionLabel.Text = products[currentlyDisplayedProduct].decription;

            if(products[currentlyDisplayedProduct].ad !="")
            {
                AdLabel.IsVisible = true;
                AdLabel.Text = products[currentlyDisplayedProduct].ad;
            }
            else
            {
                AdLabel.Text = "";
                AdLabel.IsVisible = false;
            }
        }
    }
}
