using System.ComponentModel.DataAnnotations;

namespace KooliProjekt.Application.Data
{
    public class TodoList
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public User User { get; set; }
        public int UserId { get; set; }
    }
}
