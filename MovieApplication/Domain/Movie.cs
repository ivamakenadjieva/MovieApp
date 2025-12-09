using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Domain
{
    public class Movie : BaseEntity
    {
        [Required]
        public string Title { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Review> Reviews { get; set; }
    }
}
