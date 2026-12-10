//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using PustokMvcApp.ViewModels;
//using PustokMvcApp.Data;

//namespace PustokMvcApp.Controllers;

//public class BooksController(AppDbContext dbContext) : Controller
//{
//    public IActionResult Details(Guid id)
//    {
//        var book = dbContext.Books
//            .Include(x => x.Author)
//            .Include(x => x.BookImages)
//            .Include(x => x.BookTags)
//            .ThenInclude(x => x.Tag)
//            .FirstOrDefault(b => b.Id == id);
//    }
//}
