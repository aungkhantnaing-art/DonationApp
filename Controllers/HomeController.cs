using Microsoft.AspNetCore.Mvc;
using DonationApp.Data;
using DonationApp.Models;
using System;
using System.IO;
using System.Threading.Tasks;
using QRCoder;

namespace DonationApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitDonation(Donation donation, IFormFile ReceiptFile)
        {
            if (string.IsNullOrWhiteSpace(donation.DonorName) || string.IsNullOrWhiteSpace(donation.Amount))
            {
                TempData["Error"] = "အမည်နှင့် ငွေပမာဏ ဖြည့်စွက်ပေးပါ။";
                return RedirectToAction("Index");
            }

            if (ReceiptFile == null || ReceiptFile.Length == 0)
            {
                TempData["Error"] = "ငွေလွှဲပြေစာပုံ တင်ပေးရန် လိုအပ်ပါသည်။";
                return RedirectToAction("Index");
            }

            // ပုံကို wwwroot/receipts ထဲသိမ်းမည် (Docker/Linux တွင် အလုပ်လုပ်ဖို့ Directory.CreateDirectory သုံးထားသည်)
            string wwwroot = Directory.GetCurrentDirectory() + "/wwwroot";
            if (!Directory.Exists(wwwroot)) Directory.CreateDirectory(wwwroot);
            
            string receiptFolder = Path.Combine(wwwroot, "receipts");
            if (!Directory.Exists(receiptFolder)) Directory.CreateDirectory(receiptFolder);

            string fileName = $"receipt_{Guid.NewGuid()}{Path.GetExtension(ReceiptFile.FileName)}";
            string filePath = Path.Combine(receiptFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ReceiptFile.CopyToAsync(stream);
            }

            // QR Code ထုတ်မည် (Base64 Format)
            string qrPayload = $"DON|{donation.DonorName}|{donation.Amount}|{DateTime.UtcNow:yyyyMMddHHmmss}";
            donation.QrCodeBase64 = GenerateQrCode(qrPayload);
            donation.ReceiptPath = fileName;
            donation.CreatedAt = DateTime.UtcNow;

            // Database ထဲသိမ်းမည်
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            // ThankYouPage သို့ ဒေတာပို့မည်
            ViewBag.DonorName = donation.DonorName;
            ViewBag.ProjectName = donation.ProjectName ?? "အထွေထွေ";
            ViewBag.Amount = donation.Amount;
            ViewBag.WishMessage = donation.WishMessage ?? "-";
            ViewBag.QrCodeBase64 = donation.QrCodeBase64;

            return View("ThankYouPage");
        }

        private string GenerateQrCode(string text)
        {
            using (var qrGen = new QRCodeGenerator())
            {
                var qrData = qrGen.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using (var png = new PngByteQRCode(qrData))
                {
                    byte[] imgBytes = png.GetGraphic(10);
                    return $"data:image/png;base64,{Convert.ToBase64String(imgBytes)}";
                }
            }
        }
    }
}