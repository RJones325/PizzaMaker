// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 4 – Pizza Maker
// Date: 04/26/2026

using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.BusinessLogicLayer;

namespace PizzaMaker
{
    public partial class FrmPizzaMaker : Form
    {
        private PizzaModel pizza = new PizzaModel();
        private PizzaLogic pizzaLogic = new PizzaLogic();
        public FrmPizzaMaker()
        {
            InitializeComponent();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            pizza.Name = txtName.Text;
        }
        private void UpdateIngredients(object sender, EventArgs e)
        {
            {
                pizza.Ingredients.Clear();

                if (chbPepperoni.Checked) pizza.Ingredients.Add("Pepperoni");
                if (chbBacon.Checked) pizza.Ingredients.Add("Bacon");
                if (chbOlives.Checked) pizza.Ingredients.Add("Olives");
                if (chbMushrooms.Checked) pizza.Ingredients.Add("Mushrooms");
                if (chbPineapple.Checked) pizza.Ingredients.Add("Pineapple");
                if (chbSausage.Checked) pizza.Ingredients.Add("Sausage");
                if (chbPeppers.Checked) pizza.Ingredients.Add("Peppers");
                if (chbTomatoes.Checked) pizza.Ingredients.Add("Tomatoes");

                UpdatePrice();
            }
        }
        private void UpdatePrice()
        {
            decimal price = 15.00m;

            // Ingredients
            price += pizza.Ingredients.Count * 0.50m;

            // Strange add ons
            price += pizza.StrangeAddOns.Count * 0.50m;

            // Gluten free extra
            if (pizza.Crust == "Gluten Free")
            {
                price += 1.00m;
            }

            pizza.Price = price;
            lblPizzaPrice.Text = price.ToString("C");
        }
        private void UpdateStrangeAddOns(object sender, EventArgs e)
        {
            pizza.StrangeAddOns.Clear();

            foreach (string item in lsbStrangeAddOns.SelectedItems)
            {
                pizza.StrangeAddOns.Add(item);
            }

            UpdatePrice();
        }
        private void UpdateExtras(object sender, EventArgs e)
        {
            pizza.SauceAmount = hsbSauce.Value;
            pizza.CheeseAmount = hsbCheese.Value;

            lblSauce.Text = hsbSauce.Value.ToString();
            lblCheese.Text = hsbCheese.Value.ToString();

            UpdatePrice();
        }
        private void UpdateCrust(object sender, EventArgs e)
        {
            if (rdoThinCrust.Checked) pizza.Crust = "Thin Crust";
            else if (rdoDeepDish.Checked) pizza.Crust = "Deep Dish";
            else if (rdoStuffedCrust.Checked) pizza.Crust = "Stuffed Crust";
            else if (rdoGlutenFree.Checked) pizza.Crust = "Gluten Free";

            UpdatePrice();
        }
        private void UpdateDeliveryTime(object sender, EventArgs e)
        {
            pizza.DeliveryTime = dtpDeliveryTime.Value;
        }
        private void PickPizzaBoxColor(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                pizza.BoxColor = colorDialog.Color;
                picPizzaBoxColor.BackColor = colorDialog.Color;
            }
        }
        private void ResetForm(object sender, EventArgs e)
        {
            pizza = new PizzaModel();

            txtName.Text = "";

            // Uncheck all ingredients
            chbPepperoni.Checked = false;
            chbBacon.Checked = false;
            chbOlives.Checked = false;
            chbMushrooms.Checked = false;
            chbPineapple.Checked = false;
            chbSausage.Checked = false;
            chbPeppers.Checked = false;
            chbTomatoes.Checked = false;

            // Clear listbox
            lsbStrangeAddOns.ClearSelected();

            // Reset crust
            rdoThinCrust.Checked = false;
            rdoDeepDish.Checked = false;
            rdoStuffedCrust.Checked = false;
            rdoGlutenFree.Checked = false;

            // Reset sliders
            hsbSauce.Value = 0;
            hsbCheese.Value = 0;
            lblSauce.Text = "0";
            lblCheese.Text = "0";

            // Reset delivery time
            dtpDeliveryTime.Value = DateTime.Now;

            // Reset color
            picPizzaBoxColor.BackColor = Color.White;

            // Reset price
            lblPizzaPrice.Text = "$0.00";
        }
        private void CreatePizza(object sender, EventArgs e)
        {
            var result = pizzaLogic.AddPizzaToOrder(pizza);

            if (result.isValidPizza)
            {
                MessageBox.Show($"Pizza added! Total pizzas: {result.pizzaCount}");
            }
            else
            {
                MessageBox.Show("Pizza is missing required information. Make sure you enter a name, choose a crust, pick at least one ingredient, and set sauce and cheese above 0.");
            }
        }

        private void btnSeeOrder_Click(object sender, EventArgs e)
        {
            var order = pizzaLogic.GetPizzaOrder();
            FrmOrderDetails orderForm = new FrmOrderDetails(order);
            orderForm.ShowDialog();
        }
    }
}
