using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Services;

public class WishlistService(
    AppDbContext context,
    IHttpContextAccessor httpContextAccessor,
    UserManager<AppUser> userManager)
{
    private const string WishlistCookieKey = "pustok_wishlist";

    public async Task<WishlistVm> GetWishlistAsync()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return new WishlistVm();

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        var vm = new WishlistVm();

        if (user != null)
        {
            var dbItems = await context.WishlistItems
                .Include(w => w.Book)
                .Where(w => w.AppUserId == user.Id && w.Book != null)
                .ToListAsync();

            foreach (var item in dbItems)
            {
                var book = item.Book!;
                var price = book.DiscountPercent > 0
                    ? book.Price - (book.Price * book.DiscountPercent / 100m)
                    : book.Price;

                vm.Items.Add(new WishlistItemVm
                {
                    BookId = book.Id,
                    Name = book.Name,
                    ImageUrl = book.MainImageUrl,
                    Price = price,
                    InStock = book.InStock
                });
            }
        }
        else
        {
            var ids = GetCookieIds(httpContext);
            if (ids.Any())
            {
                var books = await context.Books
                    .Where(b => ids.Contains(b.Id))
                    .ToListAsync();

                foreach (var book in books)
                {
                    var price = book.DiscountPercent > 0
                        ? book.Price - (book.Price * book.DiscountPercent / 100m)
                        : book.Price;

                    vm.Items.Add(new WishlistItemVm
                    {
                        BookId = book.Id,
                        Name = book.Name,
                        ImageUrl = book.MainImageUrl,
                        Price = price,
                        InStock = book.InStock
                    });
                }
            }
        }

        return vm;
    }

    public async Task<bool> ToggleAsync(Guid bookId)
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return false;

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        if (user != null)
        {
            var existing = await context.WishlistItems
                .FirstOrDefaultAsync(w => w.AppUserId == user.Id && w.BookId == bookId);

            if (existing != null)
            {
                context.WishlistItems.Remove(existing);
                await context.SaveChangesAsync();
                return false;
            }

            await context.WishlistItems.AddAsync(new WishlistItem
            {
                AppUserId = user.Id,
                BookId = bookId
            });
            await context.SaveChangesAsync();
            return true;
        }
        else
        {
            var ids = GetCookieIds(httpContext);
            bool added;
            if (ids.Contains(bookId))
            {
                ids.Remove(bookId);
                added = false;
            }
            else
            {
                ids.Add(bookId);
                added = true;
            }

            SaveCookieIds(httpContext, ids);
            return added;
        }
    }

    public async Task RemoveAsync(Guid bookId)
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        if (user != null)
        {
            var existing = await context.WishlistItems
                .FirstOrDefaultAsync(w => w.AppUserId == user.Id && w.BookId == bookId);

            if (existing != null)
            {
                context.WishlistItems.Remove(existing);
                await context.SaveChangesAsync();
            }
        }
        else
        {
            var ids = GetCookieIds(httpContext);
            ids.Remove(bookId);
            SaveCookieIds(httpContext, ids);
        }
    }

    private static List<Guid> GetCookieIds(HttpContext httpContext)
    {
        if (!httpContext.Request.Cookies.TryGetValue(WishlistCookieKey, out var json) || string.IsNullOrWhiteSpace(json))
            return new List<Guid>();

        try
        {
            return JsonSerializer.Deserialize<List<Guid>>(json) ?? new List<Guid>();
        }
        catch
        {
            return new List<Guid>();
        }
    }

    private static void SaveCookieIds(HttpContext httpContext, List<Guid> ids)
    {
        var json = JsonSerializer.Serialize(ids);
        httpContext.Response.Cookies.Append(WishlistCookieKey, json, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            IsEssential = true
        });
    }
}

