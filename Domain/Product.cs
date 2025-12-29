namespace cqrs_and_mediatr.Domain
{
    public class Product
    {
        public Guid Id { get; set; }

        public string Name { get; set; }= default!;
        public string  Description { get; set; }

        public decimal Price { get; set; }

        //Paramterless constructor for EF
         public Product()
        { }
        public Product( string name, string description, decimal price)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
        }

        internal void Update(string name, string description, decimal price)
        {
           Name = name;
            Description = description;
            Price = price;
        }
    }
}
