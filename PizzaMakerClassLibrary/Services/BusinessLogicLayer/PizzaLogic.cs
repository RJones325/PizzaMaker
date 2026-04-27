// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 4 – Pizza Maker
// Date: 04/26/2026


using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaMakerClassLibrary.Services.BusinessLogicLayer
{
    public class PizzaLogic
    {
        private PizzaDAO pizzaDAO = new PizzaDAO();

        public (bool isValidPizza, int pizzaCount) AddPizzaToOrder(PizzaModel pizza)
        {
            bool isValidPizza = ValidatePizza(pizza);
            int pizzaCount = 0;

            if (isValidPizza)
            {
                pizzaCount = pizzaDAO.AddPizzaToOrder(pizza);
            }

            return (isValidPizza, pizzaCount);
        }

        public List<PizzaModel> GetPizzaOrder()
        {
            return pizzaDAO.GetPizzaOrder();
        }

        private bool ValidatePizza(PizzaModel pizza)
        {
            return !string.IsNullOrWhiteSpace(pizza.Name)
                && !string.IsNullOrWhiteSpace(pizza.Crust)
                && pizza.Ingredients.Count > 0
                && pizza.SauceAmount > 0
                && pizza.CheeseAmount > 0;
        }
    }
}
