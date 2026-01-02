using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notatnik_API_WO.Data;  
using Notatnik_API_WO.DTOs;   
using Notatnik_API_WO.Models; 
using System.Security.Claims;

namespace Notatnik_API_WO.Controllers 
{
    [Route("notes")]
    [ApiController]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var notes = await _context.Notes
                .Where(n => n.UserId == userId)
                .Select(n => new { n.Id, n.Content })
                .ToListAsync();
            return Ok(notes);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateNoteDto dto)
        {
            var note = new Note { Content = dto.Content, UserId = GetUserId() };
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = note.Id }, new { id = note.Id, content = note.Content });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateNoteDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            if (note.UserId != GetUserId()) return Forbid();

            note.Content = dto.Content;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            if (note.UserId != GetUserId()) return Forbid();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}