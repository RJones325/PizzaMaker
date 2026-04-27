namespace PizzaMaker
{
    partial class FrmPizzaMaker
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            grpIngredients = new GroupBox();
            chbTomatoes = new CheckBox();
            chbPeppers = new CheckBox();
            chbSausage = new CheckBox();
            chbPineapple = new CheckBox();
            chbMushrooms = new CheckBox();
            chbOlives = new CheckBox();
            chbBacon = new CheckBox();
            chbPepperoni = new CheckBox();
            label1 = new Label();
            lsbStrangeAddOns = new ListBox();
            grpCrust = new GroupBox();
            rdoGlutenFree = new RadioButton();
            rdoStuffedCrust = new RadioButton();
            rdoDeepDish = new RadioButton();
            rdoThinCrust = new RadioButton();
            label2 = new Label();
            hsbSauce = new HScrollBar();
            lblSauce = new Label();
            label3 = new Label();
            hsbCheese = new HScrollBar();
            lblCheese = new Label();
            label4 = new Label();
            dtpDeliveryTime = new DateTimePicker();
            label5 = new Label();
            picPizzaBoxColor = new PictureBox();
            btnCreatePizza = new Button();
            btnResetForm = new Button();
            label = new Label();
            lblPizzaPrice = new Label();
            btnSeeOrder = new Button();
            grpIngredients.SuspendLayout();
            grpCrust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPizzaBoxColor).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(2, 9);
            lblName.Name = "lblName";
            lblName.Size = new Size(46, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(50, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 21);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // grpIngredients
            // 
            grpIngredients.Controls.Add(chbTomatoes);
            grpIngredients.Controls.Add(chbPeppers);
            grpIngredients.Controls.Add(chbSausage);
            grpIngredients.Controls.Add(chbPineapple);
            grpIngredients.Controls.Add(chbMushrooms);
            grpIngredients.Controls.Add(chbOlives);
            grpIngredients.Controls.Add(chbBacon);
            grpIngredients.Controls.Add(chbPepperoni);
            grpIngredients.Font = new Font("Georgia", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpIngredients.Location = new Point(243, 75);
            grpIngredients.Name = "grpIngredients";
            grpIngredients.Size = new Size(228, 136);
            grpIngredients.TabIndex = 2;
            grpIngredients.TabStop = false;
            grpIngredients.Text = "Ingredients";
            // 
            // chbTomatoes
            // 
            chbTomatoes.AutoSize = true;
            chbTomatoes.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbTomatoes.Location = new Point(128, 94);
            chbTomatoes.Name = "chbTomatoes";
            chbTomatoes.Size = new Size(81, 19);
            chbTomatoes.TabIndex = 7;
            chbTomatoes.Text = "Tomatoes";
            chbTomatoes.UseVisualStyleBackColor = true;
            chbTomatoes.CheckedChanged += UpdateIngredients;
            // 
            // chbPeppers
            // 
            chbPeppers.AutoSize = true;
            chbPeppers.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbPeppers.Location = new Point(128, 69);
            chbPeppers.Name = "chbPeppers";
            chbPeppers.Size = new Size(70, 19);
            chbPeppers.TabIndex = 6;
            chbPeppers.Text = "Peppers";
            chbPeppers.UseVisualStyleBackColor = true;
            chbPeppers.CheckedChanged += UpdateIngredients;
            // 
            // chbSausage
            // 
            chbSausage.AutoSize = true;
            chbSausage.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbSausage.Location = new Point(128, 46);
            chbSausage.Name = "chbSausage";
            chbSausage.Size = new Size(73, 19);
            chbSausage.TabIndex = 5;
            chbSausage.Text = "Sausage";
            chbSausage.UseVisualStyleBackColor = true;
            chbSausage.CheckedChanged += UpdateIngredients;
            // 
            // chbPineapple
            // 
            chbPineapple.AutoSize = true;
            chbPineapple.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbPineapple.Location = new Point(128, 21);
            chbPineapple.Name = "chbPineapple";
            chbPineapple.Size = new Size(82, 19);
            chbPineapple.TabIndex = 4;
            chbPineapple.Text = "Pineapple";
            chbPineapple.UseVisualStyleBackColor = true;
            chbPineapple.CheckedChanged += UpdateIngredients;
            // 
            // chbMushrooms
            // 
            chbMushrooms.AutoSize = true;
            chbMushrooms.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbMushrooms.Location = new Point(10, 96);
            chbMushrooms.Name = "chbMushrooms";
            chbMushrooms.Size = new Size(93, 19);
            chbMushrooms.TabIndex = 3;
            chbMushrooms.Text = "Mushrooms";
            chbMushrooms.UseVisualStyleBackColor = true;
            chbMushrooms.CheckedChanged += UpdateIngredients;
            // 
            // chbOlives
            // 
            chbOlives.AutoSize = true;
            chbOlives.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbOlives.Location = new Point(10, 69);
            chbOlives.Name = "chbOlives";
            chbOlives.Size = new Size(62, 19);
            chbOlives.TabIndex = 2;
            chbOlives.Text = "Olives";
            chbOlives.UseVisualStyleBackColor = true;
            chbOlives.CheckedChanged += UpdateIngredients;
            // 
            // chbBacon
            // 
            chbBacon.AutoSize = true;
            chbBacon.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbBacon.Location = new Point(10, 44);
            chbBacon.Name = "chbBacon";
            chbBacon.Size = new Size(61, 19);
            chbBacon.TabIndex = 1;
            chbBacon.Text = "Bacon";
            chbBacon.UseVisualStyleBackColor = true;
            chbBacon.CheckedChanged += UpdateIngredients;
            // 
            // chbPepperoni
            // 
            chbPepperoni.AutoSize = true;
            chbPepperoni.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chbPepperoni.Location = new Point(10, 21);
            chbPepperoni.Name = "chbPepperoni";
            chbPepperoni.Size = new Size(83, 19);
            chbPepperoni.TabIndex = 0;
            chbPepperoni.Text = "Pepperoni";
            chbPepperoni.UseVisualStyleBackColor = true;
            chbPepperoni.CheckedChanged += UpdateIngredients;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(415, 214);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 3;
            label1.Text = "Strange Add Ons";
            // 
            // lsbStrangeAddOns
            // 
            lsbStrangeAddOns.FormattingEnabled = true;
            lsbStrangeAddOns.ItemHeight = 15;
            lsbStrangeAddOns.Items.AddRange(new object[] { "Hotdogs", "Eggplant", "Anchovies", "Peanut Butter", "Oreos", "Chicken", "BBQ Sauce" });
            lsbStrangeAddOns.Location = new Point(382, 232);
            lsbStrangeAddOns.Name = "lsbStrangeAddOns";
            lsbStrangeAddOns.SelectionMode = SelectionMode.MultiSimple;
            lsbStrangeAddOns.Size = new Size(196, 94);
            lsbStrangeAddOns.TabIndex = 4;
            lsbStrangeAddOns.SelectedIndexChanged += UpdateStrangeAddOns;
            // 
            // grpCrust
            // 
            grpCrust.Controls.Add(rdoGlutenFree);
            grpCrust.Controls.Add(rdoStuffedCrust);
            grpCrust.Controls.Add(rdoDeepDish);
            grpCrust.Controls.Add(rdoThinCrust);
            grpCrust.Font = new Font("Georgia", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCrust.Location = new Point(483, 75);
            grpCrust.Name = "grpCrust";
            grpCrust.Size = new Size(218, 136);
            grpCrust.TabIndex = 5;
            grpCrust.TabStop = false;
            grpCrust.Text = "Crust";
            // 
            // rdoGlutenFree
            // 
            rdoGlutenFree.AutoSize = true;
            rdoGlutenFree.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoGlutenFree.Location = new Point(13, 98);
            rdoGlutenFree.Name = "rdoGlutenFree";
            rdoGlutenFree.Size = new Size(93, 19);
            rdoGlutenFree.TabIndex = 3;
            rdoGlutenFree.TabStop = true;
            rdoGlutenFree.Text = "Gluten Free";
            rdoGlutenFree.UseVisualStyleBackColor = true;
            rdoGlutenFree.CheckedChanged += UpdateCrust;
            // 
            // rdoStuffedCrust
            // 
            rdoStuffedCrust.AutoSize = true;
            rdoStuffedCrust.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoStuffedCrust.Location = new Point(13, 76);
            rdoStuffedCrust.Name = "rdoStuffedCrust";
            rdoStuffedCrust.Size = new Size(88, 19);
            rdoStuffedCrust.TabIndex = 2;
            rdoStuffedCrust.TabStop = true;
            rdoStuffedCrust.Text = "Stuff Crust";
            rdoStuffedCrust.UseVisualStyleBackColor = true;
            rdoStuffedCrust.CheckedChanged += UpdateCrust;
            // 
            // rdoDeepDish
            // 
            rdoDeepDish.AutoSize = true;
            rdoDeepDish.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoDeepDish.Location = new Point(13, 51);
            rdoDeepDish.Name = "rdoDeepDish";
            rdoDeepDish.Size = new Size(82, 19);
            rdoDeepDish.TabIndex = 1;
            rdoDeepDish.TabStop = true;
            rdoDeepDish.Text = "Deep Dish";
            rdoDeepDish.UseVisualStyleBackColor = true;
            rdoDeepDish.CheckedChanged += UpdateCrust;
            // 
            // rdoThinCrust
            // 
            rdoThinCrust.AutoSize = true;
            rdoThinCrust.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoThinCrust.Location = new Point(13, 26);
            rdoThinCrust.Name = "rdoThinCrust";
            rdoThinCrust.Size = new Size(88, 19);
            rdoThinCrust.TabIndex = 0;
            rdoThinCrust.TabStop = true;
            rdoThinCrust.Text = "Thin Crust";
            rdoThinCrust.UseVisualStyleBackColor = true;
            rdoThinCrust.CheckedChanged += UpdateCrust;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(360, 341);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 6;
            label2.Text = "Sauce Amount";
            // 
            // hsbSauce
            // 
            hsbSauce.Location = new Point(455, 341);
            hsbSauce.Name = "hsbSauce";
            hsbSauce.Size = new Size(200, 17);
            hsbSauce.TabIndex = 7;
            hsbSauce.ValueChanged += UpdateExtras;
            // 
            // lblSauce
            // 
            lblSauce.AutoSize = true;
            lblSauce.Location = new Point(676, 343);
            lblSauce.Name = "lblSauce";
            lblSauce.Size = new Size(15, 15);
            lblSauce.TabIndex = 8;
            lblSauce.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(355, 367);
            label3.Name = "label3";
            label3.Size = new Size(97, 15);
            label3.TabIndex = 9;
            label3.Text = "Cheese Amount";
            // 
            // hsbCheese
            // 
            hsbCheese.Location = new Point(455, 367);
            hsbCheese.Name = "hsbCheese";
            hsbCheese.Size = new Size(200, 17);
            hsbCheese.TabIndex = 10;
            hsbCheese.ValueChanged += UpdateExtras;
            // 
            // lblCheese
            // 
            lblCheese.AutoSize = true;
            lblCheese.Location = new Point(676, 369);
            lblCheese.Name = "lblCheese";
            lblCheese.Size = new Size(15, 15);
            lblCheese.TabIndex = 11;
            lblCheese.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(355, 396);
            label4.Name = "label4";
            label4.Size = new Size(91, 15);
            label4.TabIndex = 12;
            label4.Text = "Delivery Time";
            // 
            // dtpDeliveryTime
            // 
            dtpDeliveryTime.CustomFormat = "MM/dd/yyyy hh:mm";
            dtpDeliveryTime.Format = DateTimePickerFormat.Custom;
            dtpDeliveryTime.Location = new Point(455, 396);
            dtpDeliveryTime.Name = "dtpDeliveryTime";
            dtpDeliveryTime.Size = new Size(200, 21);
            dtpDeliveryTime.TabIndex = 13;
            dtpDeliveryTime.ValueChanged += UpdateDeliveryTime;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(352, 433);
            label5.Name = "label5";
            label5.Size = new Size(92, 15);
            label5.TabIndex = 14;
            label5.Text = "Pizza Box Color";
            // 
            // picPizzaBoxColor
            // 
            picPizzaBoxColor.BorderStyle = BorderStyle.FixedSingle;
            picPizzaBoxColor.Location = new Point(455, 433);
            picPizzaBoxColor.Name = "picPizzaBoxColor";
            picPizzaBoxColor.Size = new Size(200, 80);
            picPizzaBoxColor.TabIndex = 15;
            picPizzaBoxColor.TabStop = false;
            picPizzaBoxColor.Click += PickPizzaBoxColor;
            // 
            // btnCreatePizza
            // 
            btnCreatePizza.Location = new Point(348, 560);
            btnCreatePizza.Name = "btnCreatePizza";
            btnCreatePizza.Size = new Size(93, 23);
            btnCreatePizza.TabIndex = 16;
            btnCreatePizza.Text = "Create Pizza";
            btnCreatePizza.UseVisualStyleBackColor = true;
            btnCreatePizza.Click += CreatePizza;
            // 
            // btnResetForm
            // 
            btnResetForm.Location = new Point(466, 560);
            btnResetForm.Name = "btnResetForm";
            btnResetForm.Size = new Size(96, 23);
            btnResetForm.TabIndex = 17;
            btnResetForm.Text = "Reset Form";
            btnResetForm.UseVisualStyleBackColor = true;
            btnResetForm.Click += ResetForm;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(360, 519);
            label.Name = "label";
            label.Size = new Size(71, 15);
            label.TabIndex = 18;
            label.Text = "Pizza Price:";
            // 
            // lblPizzaPrice
            // 
            lblPizzaPrice.AutoSize = true;
            lblPizzaPrice.ForeColor = Color.Red;
            lblPizzaPrice.Location = new Point(452, 519);
            lblPizzaPrice.Name = "lblPizzaPrice";
            lblPizzaPrice.Size = new Size(42, 15);
            lblPizzaPrice.TabIndex = 19;
            lblPizzaPrice.Text = "$0.00";
            // 
            // btnSeeOrder
            // 
            btnSeeOrder.Location = new Point(580, 560);
            btnSeeOrder.Name = "btnSeeOrder";
            btnSeeOrder.Size = new Size(121, 23);
            btnSeeOrder.TabIndex = 20;
            btnSeeOrder.Text = "See Full Order";
            btnSeeOrder.UseVisualStyleBackColor = true;
            btnSeeOrder.Click += btnSeeOrder_Click;
            // 
            // FrmPizzaMaker
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 584);
            Controls.Add(btnSeeOrder);
            Controls.Add(lblPizzaPrice);
            Controls.Add(label);
            Controls.Add(btnResetForm);
            Controls.Add(btnCreatePizza);
            Controls.Add(picPizzaBoxColor);
            Controls.Add(label5);
            Controls.Add(dtpDeliveryTime);
            Controls.Add(label4);
            Controls.Add(lblCheese);
            Controls.Add(hsbCheese);
            Controls.Add(label3);
            Controls.Add(lblSauce);
            Controls.Add(hsbSauce);
            Controls.Add(label2);
            Controls.Add(grpCrust);
            Controls.Add(lsbStrangeAddOns);
            Controls.Add(label1);
            Controls.Add(grpIngredients);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FrmPizzaMaker";
            Text = "Pizza Maker";
            grpIngredients.ResumeLayout(false);
            grpIngredients.PerformLayout();
            grpCrust.ResumeLayout(false);
            grpCrust.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPizzaBoxColor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private GroupBox grpIngredients;
        private CheckBox chbPepperoni;
        private CheckBox chbTomatoes;
        private CheckBox chbPeppers;
        private CheckBox chbSausage;
        private CheckBox chbPineapple;
        private CheckBox chbMushrooms;
        private CheckBox chbOlives;
        private CheckBox chbBacon;
        private Label label1;
        private ListBox lsbStrangeAddOns;
        private GroupBox grpCrust;
        private RadioButton rdoGlutenFree;
        private RadioButton rdoStuffedCrust;
        private RadioButton rdoDeepDish;
        private RadioButton rdoThinCrust;
        private Label label2;
        private HScrollBar hsbSauce;
        private Label lblSauce;
        private Label label3;
        private HScrollBar hsbCheese;
        private Label lblCheese;
        private Label label4;
        private DateTimePicker dtpDeliveryTime;
        private Label label5;
        private PictureBox picPizzaBoxColor;
        private Button btnCreatePizza;
        private Button btnResetForm;
        private Label label;
        private Label lblPizzaPrice;
        private Button btnSeeOrder;
    }
}
