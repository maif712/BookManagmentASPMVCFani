using BookManagmentASPMVCFani.Models.Dtos;
using BookManagmentASPMVCFani.Models.Entities;

namespace BookManagmentASPMVCFani.Models.ViewModels
{
    public class BookManagmentIndexViewModel
    {
        public List<Books> Books { get; set; }
        public int BooksTotalCount { get; set; }
        public OldestBookDto OldestBook { get; set; }
        public LongestPageBookInfoDto LongestPageBookInfo { get; set; }
    }
}
