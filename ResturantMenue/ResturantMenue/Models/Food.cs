namespace ResturantMenue.Models
{
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string? ImagePath { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
