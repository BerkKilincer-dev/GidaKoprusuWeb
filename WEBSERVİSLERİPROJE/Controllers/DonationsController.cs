using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBSERVİSLERİPROJE.Data;
using WEBSERVİSLERİPROJE.Models;
using WEBSERVİSLERİPROJE.Services;
using Microsoft.EntityFrameworkCore;

namespace WEBSERVİSLERİPROJE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AiService _aiService;

        public DonationsController(AppDbContext context, AiService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        // 1. GET: Tüm Müsait Bağışları Listele
     
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Donation>>> GetDonations()
        {
            // Hepsini getirsin ki Dashboard sayabilsin
            return await _context.Donations.ToListAsync();
        }

        // Yeni: 1b. GET: Sahiplendirilen Bağışları Listele
        [HttpGet("claimed")]
        public async Task<ActionResult<IEnumerable<Donation>>> GetClaimedDonations()
        {
            return await _context.Donations
                                 .Where(d => d.IsClaimed == true)
                                 .ToListAsync();
        }

        // 2. POST: Yeni Bağış Ekle (AI Burada Devreye Giriyor)
        [HttpPost]
        public async Task<ActionResult<Donation>> PostDonation(Donation donation)
        {
            // AI ile analiz et
            var aiResult = _aiService.AnalyzeDescription(donation.Description);

            // Sonuçları otomatik doldur
            donation.FoodType = aiResult.Category;
            donation.PriorityScore = aiResult.Priority;
            donation.IsClaimed = false;

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDonations), new { id = donation.Id }, donation);
        }

        // 3. PUT: Bağışı Sahiplen (Claim)
        [HttpPut("claim/{id}")]
        public async Task<IActionResult> ClaimDonation(int id, [FromQuery] int beneficiaryId)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null) 
                return NotFound("Bağış bulunamadı.");

            if (donation.IsClaimed) 
                return BadRequest("Bu bağış zaten sahiplenilmiş.");

            // Beneficiary kontrolü eklendi
            var beneficiary = await _context.Beneficiaries.FindAsync(beneficiaryId);
            if (beneficiary == null)
                return BadRequest($"Beneficiary bulunamadı (id={beneficiaryId}).");

            // Durumu güncelle
            donation.IsClaimed = true;

            // Log kaydı oluştur (Transaction)
            var transaction = new Transaction
            {
                DonationId = id,
                BeneficiaryId = beneficiaryId,
                TransactionDate = DateTime.Now
            };
            _context.Transactions.Add(transaction);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Veritabanı hatası: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }

            return Ok(new { message = "Bağış başarıyla sahiplenildi." });
        }

        // 4. DELETE: Bağışı Sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonation(int id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null) return NotFound();

            _context.Donations.Remove(donation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
