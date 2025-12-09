namespace WEBSERVİSLERİPROJE.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int DonationId { get; set; }
        public int BeneficiaryId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // İlişkiler (Navigation Properties)
        public Donation Donation { get; set; }
        public Beneficiary Beneficiary { get; set; }
    }
}
