using PartialView.Models;

namespace PartialView.ViewModels
{
    public class BookDetailVm
    {
        public List<Book> RelatedBooks { get; set; }
        public Book Book { get; set; }
    }
}
