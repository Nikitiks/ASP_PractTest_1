using ASP_PractTest_1.Controllers;
using ASP_PractTest_1.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace ASP_PractTest_1.Tests
{
    public class OrdersControllerTests
    {
        [Fact]
        public void IndexReturnsViewWithListOfOrder()
        {
            var mock = new Mock<IOrder>();
            mock.Setup(ord => ord.GetAll()).Returns(GetTestOrders());
            var controller = new OrdersController(mock.Object);

            var result = controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Order>>(result);
            Assert.Equal(GetTestOrders(), model);
        }

        [Fact]
        public void GetByIdReturnsViewWithOrder()
        {
            int testOrderId = 1;
            var mock = new Mock<IOrder>();
            mock.Setup(ord => ord.GetById(testOrderId)).Returns(GetTestOrders().FirstOrDefault(ord => ord.Id == testOrderId));
            var controller = new OrdersController(mock.Object);

            var result = controller.GetById(testOrderId);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<Order>(result);
            Assert.Equal(testOrderId, model.Id);

        }


        private IEnumerable<Order> GetTestOrders()
        {
            return new List<Order>
            {
                new Order
                {
                    Id = 1,
                    TotalAmount = 1500.50m,
                    Status = "Completed",
                    Customer = "Иван Петров"
                },
                new Order
                {
                    Id = 2,
                    TotalAmount = 3200.00m,
                    Status = "Pending",
                    Customer = "Мария Сидорова"
                },
                new Order
                {
                    Id = 3,
                    TotalAmount = 750.25m,
                    Status = "Shipped",
                    Customer = "Алексей Иванов"
                },
                new Order
                {
                    Id = 4,
                    TotalAmount = 5000.00m,
                    Status = "Cancelled",
                    Customer = "Ольга Смирнова"
                },
                new Order
                {
                    Id = 5,
                    TotalAmount = 1200.75m,
                    Status = "Pending",
                    Customer = "Дмитрий Козлов"
                }
            };
        }

        [Fact]
        public void CreateResultsRedirectToIndexAndAddOrder()
        {
            var order = new Order
            {
                Id = 6,
                TotalAmount = 289.12m,
                Status = "Completed",
                Customer = "Екатерина Павлова"
            };

            var mock = new Mock<IOrder>();
            var controller = new OrdersController(mock.Object);

            var result = controller.Create(order);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            mock.Verify(ord => ord.Add(order));
        }
    }
}
