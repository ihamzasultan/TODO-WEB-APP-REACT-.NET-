using System.ComponentModel.DataAnnotations;

namespace TodoBackend.Models
{
    public class Todo
    {
        [Key]
        public int TodoId { get; set; }

        public required string Description { get; set; }
    }
}
