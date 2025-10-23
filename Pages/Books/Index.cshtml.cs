using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lazar_Daria_Lab2.Data;
using Lazar_Daria_Lab2.Models;

namespace Lazar_Daria_Lab2.Pages.Books
{ //punctul 19 laboratorul3
    public class IndexModel : PageModel
    {
        private readonly Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context _context;

        public IndexModel(Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; }
        public BookData BookD { get; set; } = new BookData();
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();
            
            BookD.Books = await _context.Book
                .Include(b=>b.Publisher)
                .Include(b=>b.Author)
                .Include(b=>b.BookCategories)
                    .ThenInclude(bc =>bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}
