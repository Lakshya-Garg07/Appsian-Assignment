using System;
using System.Collections.Generic;
using TaskManager.Data;  // ✅ Add this line

namespace TaskManager.Models
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }

        public User User { get; set; } = null!;  // ✅ Now this will be recognized
        public List<TaskItem> Tasks { get; set; } = new();
    }
}
