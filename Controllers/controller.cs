using di_app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;

[ApiController]
[Route("api/[controller]")]
public class BooksController : Controller
{
  
  private readonly IBookService _bookService;
  public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public JsonResult GetAll()
    {
        var books = _bookService.GetBooks();
        return Json(books);
    }
    [HttpGet("{id}")]
    public JsonResult Get(int id)
    {
        return Json(_bookService.GetBookById(id));
    }

    [HttpPost]
    public IActionResult Add([FromBody] Book book)
    {
        var result = _bookService.AddBook(book);
        if(result != null)
        {
            return Ok(result);
        }
         return BadRequest();
    }
    [HttpPut("{id}")]
    public IActionResult Edit(int id, [FromBody] Book book)
    {
        var result = _bookService.EditBook(id, book);
        if(result != null)
        {
            return Ok(result);
        }
         return BadRequest();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
         var result = _bookService.DeleteBook(id);
        if(result != null)
        {
            return Ok(result);
        }
         return BadRequest();
    }
    
}