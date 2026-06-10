using Microsoft.AspNetCore.Mvc;
using RestZea.Models;

namespace RestZeaProduct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZeaProductsController : ControllerBase
    {
        private readonly IZeaProductsRepository _repo;

        public ZeaProductsController(IZeaProductsRepository repo)
        {
            _repo = repo;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet]
        public ActionResult<IEnumerable<ZeaProduct>> Get()
        {
            if (_repo != null)
            {
                var products = _repo.GetAll();
                return Ok(products);
            }

            return NotFound();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public ActionResult<ZeaProduct> Get(int id)
        {
            ZeaProduct? product = _repo.GetById(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public ActionResult<ZeaProduct> Post([FromBody] ZeaProduct newProduct)
        {
            try
            {
                _repo.Add(newProduct);

                return Created(
                    $"api/zeaproducts/{newProduct.Id}",
                    newProduct);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public ActionResult<ZeaProduct> Put(
            int id,
            [FromBody] ZeaProduct updatedProduct)
        {
            var test = _repo.Update(id, updatedProduct);

            if (test == null)
                return NotFound("No product with this ID " + id);

            return Ok(test);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var deleted = _repo.Delete(id);

            if (deleted == null)
                return NotFound("No product with this ID " + id);

            return Ok("Product with ID " + id + " has been deleted");
        }
    }
}