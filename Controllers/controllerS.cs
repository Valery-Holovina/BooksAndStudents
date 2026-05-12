using di_app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : Controller
{
  
  private readonly IStudentService _studentService;
  public StudentsController(IStudentService studentServcie)
    {
        _studentService = studentServcie;
    }

    [HttpGet]
    public JsonResult GetAllS()
    {
        var students = _studentService.GetStudents();
        return Json(students);
    }

    [HttpGet("{id}")]

    public JsonResult GetStudentById(int id)
    {
        var students = _studentService.GetStudentById(id);
        return Json(students);
    }

    [HttpPost]
    public IActionResult Add([FromBody] Student student)
    {
        var result = _studentService.AddStudent(student);
        if(result != null)
        {
            return Ok(result);
        }
        return BadRequest();
    }
    [HttpPut("{id}")]
    public IActionResult Edit(int id, [FromBody] Student student)
    {
        var result = _studentService.EditStudent(id,student);
        if(result != null)
        {
            return Ok(result);
        }
        return BadRequest();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var result = _studentService.DeleteStudent(id);
         if(result != null)
        {
            return Ok(result);
        }
        return BadRequest();
    }

}