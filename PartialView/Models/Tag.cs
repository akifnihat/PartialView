using PartialView.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace PartialView.Models
{
    public class Tag:BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public List<BookTag> BookTags { get; set; }
    }
}
