using Microsoft.AspNetCore.Mvc;
using TaskManager.Data;

namespace TaskManager.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected readonly AppDbContext _context;
        protected readonly IConfiguration _config;
         public BaseController (AppDbContext context ,IConfiguration config ) 
        {
            _config = config;
            _context = context;
        }
    }
}
