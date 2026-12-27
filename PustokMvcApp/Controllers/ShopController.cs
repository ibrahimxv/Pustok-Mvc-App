using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Controllers;

public class ShopController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(
        string? search,
        Guid? authorId,
        Guid? tagId,
        decimal? minPrice,
        decimal? maxPrice,
        string? sort,
        int page = 1)
    {
        if (page < 1) page = 1;
        const int pageSize = 9;

        var query = context.Books
            .Include(b => b.Author)
            .Include(b => b.BookTags!)
                .ThenInclude(bt => bt.Tag)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.Name.ToLower().Contains(term) ||
                b.Description.ToLower().Contains(term) ||
                (b.Author != null && b.Author.FullName.ToLower().Contains(term)));
        }

        if (authorId.HasValue)
            query = query.Where(b => b.AuthorId == authorId.Value);

        if (tagId.HasValue)
            query = query.Where(b => b.BookTags != null && b.BookTags.Any(bt => bt.TagId == tagId.Value));

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        query = sort switch
        {
            "name_asc" => query.OrderBy(b => b.Name),
            "name_desc" => query.OrderByDescending(b => b.Name),
            "price_asc" => query.OrderBy(b => b.Price),
            "price_desc" => query.OrderByDescending(b => b.Price),
            _ => query.OrderByDescending(b => b.IsFeatured).ThenBy(b => b.Name)
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var books = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var vm = new ShopVm
        {
            Books = books,
            Authors = await context.Authors.Include(a => a.Books).OrderBy(a => a.FullName).ToListAsync(),
            Tags = await context.Tags.OrderBy(t => t.Name).ToListAsync(),
            Search = search,
            AuthorId = authorId,
            TagId = tagId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };

        return View(vm);
    }
}

