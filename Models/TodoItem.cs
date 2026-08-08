using System;
using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class TodoItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Deadline")]
        public DateTime Deadline { get; set; }

        // Stored file name on disk (wwwroot/uploads). Null if no file was attached.
        public string FilePath { get; set; }

        // The original file name shown / used for download.
        public string FileName { get; set; }

        // Not mapped to the DB - used only to receive the uploaded file from the form.
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public Microsoft.AspNetCore.Http.IFormFile UploadFile { get; set; }
    }
}
