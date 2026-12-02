using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HelloLocal.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        public ICollection<TourExperience> Experiences { get; set; } = new List<TourExperience>();
    }
}