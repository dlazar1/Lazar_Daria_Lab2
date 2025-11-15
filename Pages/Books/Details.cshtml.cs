using Lazar_Daria_Lab2.Data;
using Lazar_Daria_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lazar_Daria_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context _context;

        public DetailsModel(Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Author)                        
                .Include(b => b.Publisher)                     
                .Include(b => b.BookCategories)                
                    .ThenInclude(bc => bc.Category)            
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
