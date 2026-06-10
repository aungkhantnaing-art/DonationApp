using System.ComponentModel.DataAnnotations;

namespace DonationApp.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public string DonorName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string WishMessage { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
        public string ReceiptPath { get; set; } = string.Empty;
        public string QrCodeBase64 { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}