using System.Text.Json.Serialization;

namespace Notatnik_API_WO.Models 
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Note> Notes { get; set; } = new();
    }
}