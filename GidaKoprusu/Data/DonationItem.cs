namespace GidaKoprusu.Data
{
    public class DonationItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FoodType { get; set; }
        public int Amount { get; set; }
        public DateTime ExpiryDate { get; set; } = DateTime.Now;
        public int PriorityScore { get; set; }
        public bool IsClaimed { get; set; }
    }
}
