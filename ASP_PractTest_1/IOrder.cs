using ASP_PractTest_1.Models;

namespace ASP_PractTest_1
{
    public interface IOrder
    {
        IEnumerable<Order> GetAll();
        Order GetById(int id);
        void Add(Order order);
        void Delete(Order order);
    }
}
