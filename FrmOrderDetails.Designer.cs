namespace PizzaMaker
{
    partial class FrmOrderDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lsbPizzaOrder = new ListBox();
            btnSaveOrder = new Button();
            btnBack = new Button();
            btnSeeOrder = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(263, 43);
            label1.Name = "label1";
            label1.Size = new Size(180, 32);
            label1.TabIndex = 0;
            label1.Text = "Full Pizza Order";
            // 
            // lsbPizzaOrder
            // 
            lsbPizzaOrder.FormattingEnabled = true;
            lsbPizzaOrder.ItemHeight = 15;
            lsbPizzaOrder.Location = new Point(51, 89);
            lsbPizzaOrder.Name = "lsbPizzaOrder";
            lsbPizzaOrder.Size = new Size(591, 304);
            lsbPizzaOrder.TabIndex = 1;
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.Location = new Point(241, 415);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(75, 23);
            btnSaveOrder.TabIndex = 2;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = true;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(357, 415);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSeeOrder
            // 
            btnSeeOrder.Location = new Point(0, 0);
            btnSeeOrder.Name = "btnSeeOrder";
            btnSeeOrder.Size = new Size(75, 23);
            btnSeeOrder.TabIndex = 0;
            // 
            // FrmOrderDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSeeOrder);
            Controls.Add(btnBack);
            Controls.Add(btnSaveOrder);
            Controls.Add(lsbPizzaOrder);
            Controls.Add(label1);
            Name = "FrmOrderDetails";
            Text = "FrmOrderDetails";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lsbPizzaOrder;
        private Button btnSaveOrder;
        private Button btnBack;
        private Button btnSeeOrder;
    }
}