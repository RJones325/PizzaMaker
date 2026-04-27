
// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 4 – Pizza Maker
// Date: 04/26/2026

using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.BusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace PizzaMaker
{
    public partial class FrmOrderDetails : Form
    {
        private List<PizzaModel> pizzaOrder;
        private PizzaLogic pizzaLogic = new PizzaLogic();

        public FrmOrderDetails(List<PizzaModel> pizzaOrder)
        {
            InitializeComponent();
            this.pizzaOrder = pizzaOrder;
            LoadPizzaOrder();
        }

        private void LoadPizzaOrder()
        {
            lsbPizzaOrder.Items.Clear();

            foreach (var pizza in pizzaOrder)
            {
                string pizzaInfo = $"Name: {pizza.Name}, Crust: {pizza.Crust}, Price: {pizza.Price:C}";
                lsbPizzaOrder.Items.Add(pizzaInfo);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter("PizzaOrder.txt"))
            {
                foreach (var pizza in pizzaOrder)
                {
                    writer.WriteLine($"Name: {pizza.Name}, Crust: {pizza.Crust}, Price: {pizza.Price:C}");
                }
            }

            MessageBox.Show("Order saved!");
        }

    }
}