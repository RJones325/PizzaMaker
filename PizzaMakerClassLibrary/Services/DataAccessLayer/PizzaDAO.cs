// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 4 – Pizza Maker
// Date: 04/26/2026


using PizzaMakerClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaMakerClassLibrary.Services.DataAccessLayer
{
    public class PizzaDAO
    {
        private List<PizzaModel> pizzaOrder = new List<PizzaModel>();

        public int AddPizzaToOrder(PizzaModel pizza)
        {
            pizzaOrder.Add(pizza);
            return pizzaOrder.Count;
        }

        public List<PizzaModel> GetPizzaOrder()
        {
            return pizzaOrder;
        }
    }
}