namespace DoorablesItems
{
    public class Ownership
    {
        public People Name { get; set; }
        public int Quantity { get; set; }
        public bool CurrentlyOwned { get; set; }

        public Ownership()
        {
        }

        public Ownership(People name, int quantity, bool currentlyOwned)
        {
            Name = name;
            Quantity = quantity;
            CurrentlyOwned = currentlyOwned;
        }
    }
}