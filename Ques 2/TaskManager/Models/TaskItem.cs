using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Title { get; set; } = string.Empty;

        public bool Completed { get; set; } = false;

        public DateTime? DueDate { get; set; }

        public Guid ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
