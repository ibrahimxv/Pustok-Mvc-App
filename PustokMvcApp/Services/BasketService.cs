using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Services;

public class BasketService(
    AppDbContext context,
    IHttpContextAccessor httpContextAccessor,
    UserManager<AppUser> userManager)
{
    private const string BasketCookieKey = "pustok_basket";

    public async Task<BasketVm> GetBasketAsync()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return new BasketVm();

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        var basketVm = new BasketVm();

        if (user != null)
        {
            var dbItems = await context.BasketItems
                .Include(b => b.Book)
                .Where(b => b.AppUserId == user.Id && b.Book != null)
                .ToListAsync();

            foreach (var item in dbItems)
            {
                var book = item.Book!;
                var price = book.DiscountPercent > 0
                    ? book.Price - (book.Price * book.DiscountPercent / 100m)
                    : book.Price;

                basketVm.Items.Add(new BasketItemVm
                {
                    BookId = book.Id,
                    Name = book.Name,
                    ImageUrl = book.MainImageUrl,
                    Price = price,
                    Count = item.Count
                });
            }
        }
        else
        {
            var cookieItems = GetCookieItems(httpContext);
            if (cookieItems.Any())
            {
                var bookIds = cookieItems.Select(c => c.BookId).ToList();
                var books = await context.Books
                    .Where(b => bookIds.Contains(b.Id))
                    .ToDictionaryAsync(b => b.Id);

                foreach (var ci in cookieItems)
                {
                    if (!books.TryGetValue(ci.BookId, out var book)) continue;

                    var price = book.DiscountPercent > 0
                        ? book.Price - (book.Price * book.DiscountPercent / 100m)
                        : book.Price;

                    basketVm.Items.Add(new BasketItemVm
                    {
                        BookId = book.Id,
                        Name = book.Name,
                        ImageUrl = book.MainImageUrl,
                        Price = price,
                        Count = ci.Count
                    });
                }
            }
        }

        return basketVm;
    }

    public async Task AddAsync(Guid bookId, int count = 1)
    {
        if (count < 1) count = 1;
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        if (user != null)
        {
            var existing = await context.BasketItems
                .FirstOrDefaultAsync(b => b.AppUserId == user.Id && b.BookId == bookId);

            if (existing != null)
                existing.Count += count;
            else
                await context.BasketItems.AddAsync(new BasketItem
                {
                    AppUserId = user.Id,
                    BookId = bookId,
                    Count = count
                });

            await context.SaveChangesAsync();
        }
        else
        {
            var items = GetCookieItems(httpContext);
            var existing = items.FirstOrDefault(i => i.BookId == bookId);
            if (existing != null)
                existing.Count += count;
            else
                items.Add(new BasketCookieItemVm { BookId = bookId, Count = count });

            SaveCookieItems(httpContext, items);
        }
    }

    public async Task UpdateCountAsync(Guid bookId, int count)
    {
        if (count <= 0)
        {
            await RemoveAsync(bookId);
            return;
        }

        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        var user = httpContext.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(httpContext.User)
            : null;

        if (user != null)
        {
            var existing = await context.BasketItems
                .FirstOrDefaultAsync(b => b.AppUserId == user.Id && b.BookId == bookId);

            if (existing != null)
            {
                existing.Count = count;
                await context.SaveChangesAsync();
            }
        }
        else
        {
            var items = GetCookieItems(httpContext);
            var existing = items.FirstOrDefault(i => i.BookId == bookId);
            if (existing != null)
            {
                existing.Count = count;
                SaveCookieItems(httpContext, items);
            }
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
            var existing = await context.BasketItems
                .FirstOrDefaultAsync(b => b.AppUserId == user.Id && b.BookId == bookId);

            if (existing != null)
            {
                context.BasketItems.Remove(existing);
                await context.SaveChangesAsync();
            }
        }
        else
        {
            var items = GetCookieItems(httpContext);
            items.RemoveAll(i => i.BookId == bookId);
            SaveCookieItems(httpContext, items);
        }
    }

    private static List<BasketCookieItemVm> GetCookieItems(HttpContext httpContext)
    {
        if (!httpContext.Request.Cookies.TryGetValue(BasketCookieKey, out var json) || string.IsNullOrWhiteSpace(json))
            return new List<BasketCookieItemVm>();

        try
        {
            return JsonSerializer.Deserialize<List<BasketCookieItemVm>>(json) ?? new List<BasketCookieItemVm>();
        }
        catch
        {
            return new List<BasketCookieItemVm>();
        }
    }

    private static void SaveCookieItems(HttpContext httpContext, List<BasketCookieItemVm> items)
    {
        var json = JsonSerializer.Serialize(items);
        httpContext.Response.Cookies.Append(BasketCookieKey, json, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            IsEssential = true
        });
    }
}

