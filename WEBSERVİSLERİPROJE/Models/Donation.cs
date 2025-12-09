namespace WEBSERVİSLERİPROJE.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public string Title { get; set; } // Örn: 5 Kilo Domates
        public string Description { get; set; } // AI analizi için açıklama
        public string FoodType { get; set; } // Sebze, Tahıl (AI dolduracak)
        public int Amount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int PriorityScore { get; set; } // 1-10 arası (AI dolduracak)
        public bool IsClaimed { get; set; } = false; // Sahiplenildi mi?
    }
}
