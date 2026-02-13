using ExpenseTracker.Core.DTOs.Tag;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ITagRepository _tagRepo;
    private const int UserId = 1;

    public TagsController(ITagRepository tagRepo)
    {
        _tagRepo = tagRepo;
    }

    private static TagDto MapToDto(Tag tag)
    {
        return new TagDto
        {
            TagId = tag.TagId,
            Name = tag.Name
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetTags()
    {
        var tags = await _tagRepo.GetUserTagsAsync(UserId);
        return Ok(tags.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTag(int id)
    {
        var tag = await _tagRepo.GetByIdAsync(id, UserId);
        if (tag == null) return NotFound();
        return Ok(MapToDto(tag));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTag([FromBody] CreateTagDto dto)
    {
        var tag = new Tag
        {
            UserId = UserId,
            Name = dto.Name
        };

        var created = await _tagRepo.CreateAsync(tag);
        return CreatedAtAction(nameof(GetTag), new { id = created.TagId }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTag(int id, [FromBody] CreateTagDto dto)
    {
        var tag = await _tagRepo.GetByIdAsync(id, UserId);
        if (tag == null) return NotFound();

        tag.Name = dto.Name;
        await _tagRepo.UpdateAsync(tag);

        return Ok(MapToDto(tag));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var success = await _tagRepo.DeleteAsync(id, UserId);
        if (!success) return NotFound();
        return NoContent();
    }
}
