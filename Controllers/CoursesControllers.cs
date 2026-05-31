using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace SchollApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesControllers : ControllerBase
{
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return new List<string>() { "C#", "Sql" };
    }
}
