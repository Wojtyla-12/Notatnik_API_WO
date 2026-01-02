using System.Text.Json.Serialization;

namespace Notatnik_API_WO.Models 
{
    public class Note
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;

        [JsonIgnore]
        public int UserId { get; set; }

        [JsonIgnore]
        public User? User { get; set; }
    }
}