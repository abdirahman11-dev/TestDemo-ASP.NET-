using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.modal;
using WebApplication1.Data;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult getTests()
        {
            TestData testData = new TestData();
            return Ok(testData.getData() );
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            TestData testData = new TestData();

            var result = testData.getById(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        //insert 
        [HttpPost]
        public IActionResult insertData(Test test)
        {
            TestData testData = new TestData();
            var result = testData.insertData(test);
            return Ok(result);
        }
    }

}
