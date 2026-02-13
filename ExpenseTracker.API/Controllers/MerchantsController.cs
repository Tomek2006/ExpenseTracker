using ExpenseTracker.Core.DTOs.Merchant;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantsController : ControllerBase
{
    private readonly IMerchantRepository _merchantRepo;
    private const int UserId = 1;

    public MerchantsController(IMerchantRepository merchantRepo)
    {
        _merchantRepo = merchantRepo;
    }

    private static MerchantDto MapToDto(Merchant merchant)
    {
        return new MerchantDto
        {
            MerchantId = merchant.MerchantId,
            Name = merchant.Name
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetMerchants()
    {
        var merchants = await _merchantRepo.GetUserMerchantsAsync(UserId);
        return Ok(merchants.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMerchant(int id)
    {
        var merchant = await _merchantRepo.GetByIdAsync(id, UserId);
        if (merchant == null) return NotFound();
        return Ok(MapToDto(merchant));
    }

    [HttpPost]
    public async Task<IActionResult> CreateMerchant([FromBody] CreateMerchantDto dto)
    {
        var merchant = new Merchant
        {
            UserId = UserId,
            Name = dto.Name
        };

        var created = await _merchantRepo.CreateAsync(merchant);
        return CreatedAtAction(nameof(GetMerchant), new { id = created.MerchantId }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMerchant(int id, [FromBody] UpdateMerchantDto dto)
    {
        var merchant = await _merchantRepo.GetByIdAsync(id, UserId);
        if (merchant == null) return NotFound();

        merchant.Name = dto.Name;
        await _merchantRepo.UpdateAsync(merchant);

        return Ok(MapToDto(merchant));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMerchant(int id)
    {
        var success = await _merchantRepo.DeleteAsync(id, UserId);
        if (!success) return NotFound();
        return NoContent();
    }
}
