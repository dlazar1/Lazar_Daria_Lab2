using Lazar_Daria_Lab2.Data;
using Lazar_Daria_Lab2.Models;
using Lazar_Daria_Lab2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lazar_Daria_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context _context;

        public IndexModel(Lazar_Daria_Lab2.Data.Lazar_Daria_Lab2Context context)
        {
            _context = context;
            CategoryData = new CategoryIndexData();
        }

        public List<Category> Categories { get; set; }
        public CategoryIndexData CategoryData { get; set; } = new CategoryIndexData();
        public int CategoryID { get; set; }
        public IEnumerable<Book>? Books { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
              .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                var selectedCategory = CategoryData.Categories
                    
                    .SingleOrDefault(c => c.ID == id.Value);

                if (selectedCategory != null)
                {
                    Books = selectedCategory.BookCategories
                        .Select(bc => bc.Book)
                        .ToList();
                }
            }
        }
    }
}
