using BookManagmentASPMVCFani.Data;
using BookManagmentASPMVCFani.Models.Dtos;
using BookManagmentASPMVCFani.Models.Entities;
using BookManagmentASPMVCFani.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookManagmentASPMVCFani.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var books = _context.Books.ToList();

            var totalCount = books.Count;
            var oldestBook = books.MinBy(x => x.PublishYear);
            var longestPageBook = books.MaxBy(b => b.PageNumber);

            BookManagmentIndexViewModel model = new BookManagmentIndexViewModel()
            {
                Books = books,
                BooksTotalCount = totalCount,
                OldestBook = new OldestBookDto()
                {
                    Title = oldestBook.Title,
                    PublishYear = oldestBook.PublishYear
                },
                LongestPageBookInfo = new LongestPageBookInfoDto()
                {
                    Title = longestPageBook.Title,
                    PagesNubmer = longestPageBook.PageNumber
                }
            };
            return View(model);
        }


        // GET: Book/Details/id
        public IActionResult Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // GET: Book/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Book/Create
        [HttpPost]
        public IActionResult Create(CreateBookDto createBookDto)
        {
            if(!ModelState.IsValid) return View(createBookDto);


            Books newBook = new Books()
            {
                Id = Guid.NewGuid().ToString(),
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Category = createBookDto.Category,
                PageNumber = createBookDto.PageNumber,
                Price = createBookDto.Price,
                Rating = createBookDto.Rating,
                PublishYear= createBookDto.PublishYear
            };


            _context.Books.Add(newBook);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        

        // GET: Book/Delete/id
        public IActionResult Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if(book == null) return NotFound();

            BookDeleteConfirmationViewModel model = new BookDeleteConfirmationViewModel()
            {
                Id= book.Id,
                Title = book.Title, 
            };

            return View(model);
        }


        // POST: Book/Delete/id
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmation(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var book = _context.Books.FirstOrDefault(b => b.Id==id);
            if(book == null) return NotFound();

            _context.Books.Remove(book);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Book/Edit/id
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if(book == null) return NotFound();

            return View(book);
        }

        // POST: Book/Edit/id
        [HttpPost]
        public IActionResult Edit(string id, Books editBookDto)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var book = _context.Books.FirstOrDefault(book => book.Id == id);
            if(book == null) return NotFound();

            book.Title = editBookDto.Title;
            book.Author = editBookDto.Author;
            book.Price = editBookDto.Price;
            book.PageNumber = editBookDto.PageNumber;
            book.Rating = editBookDto.Rating;
            book.Category = editBookDto.Category;
            book.PublishYear = editBookDto.PublishYear;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
