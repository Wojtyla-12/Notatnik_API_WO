namespace Notatnik_API_WO.DTOs 
{
    public record CreateNoteDto(string Content);
    public record UpdateNoteDto(int Id, string Content);
}