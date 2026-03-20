using ASP_PractTest_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_PractTest_1.Controllers
{
    public class OrdersController : Controller
    {
        public IOrder _orderRepository;

        public OrdersController(IOrder orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public IActionResult Index()
        {
            return View(_orderRepository.GetAll());
        }
        public IActionResult GetById(int id)
        {
            var order = _orderRepository.GetById(id);

            if(order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {
                _orderRepository.Add(order);
                return RedirectToAction(nameof(Index));
            }

            return View();
        }
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }

            var order = _orderRepository.GetById(id.Value);

            if (order == null)
                return NotFound();

            _orderRepository.Delete(order);

            return RedirectToAction(nameof(Index));
        }
    }
}
