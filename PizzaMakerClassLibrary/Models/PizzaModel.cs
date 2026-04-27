// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 4 – Pizza Maker
// Date: 04/26/2026

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace PizzaMakerClassLibrary.Models
{
    public class PizzaModel
    {
        public string Name { get; set; } = "";
        public List<string> Ingredients { get; set; } = new List<string>();
        public List<string> StrangeAddOns { get; set; } = new List<string>();
        public string Crust { get; set; } = "";
        public int SauceAmount { get; set; }
        public int CheeseAmount { get; set; }
        public DateTime DeliveryTime { get; set; } = DateTime.Now;
        public Color BoxColor { get; set; } = Color.White;
        public decimal Price { get; set; } = 15.00m;
    }
}