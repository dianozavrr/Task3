using System.Drawing;
using System.Windows.Forms;

namespace DiscountedOrdersApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox listBoxOrders;
        private CheckBox checkBoxDiscount;
        private Label labelTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxOrders = new ListBox();
            this.checkBoxDiscount = new CheckBox();
            this.labelTotal = new Label();
            this.SuspendLayout();

            this.listBoxOrders.FormattingEnabled = true;
            this.listBoxOrders.ItemHeight = 20;
            this.listBoxOrders.Location = new Point(24, 24);
            this.listBoxOrders.Name = "listBoxOrders";
            this.listBoxOrders.Size = new Size(320, 124);
            this.listBoxOrders.TabIndex = 0;

            this.checkBoxDiscount.AutoSize = true;
            this.checkBoxDiscount.Location = new Point(24, 166);
            this.checkBoxDiscount.Name = "checkBoxDiscount";
            this.checkBoxDiscount.Size = new Size(125, 24);
            this.checkBoxDiscount.TabIndex = 1;
            this.checkBoxDiscount.Text = "Знижка 10%";
            this.checkBoxDiscount.UseVisualStyleBackColor = true;
            this.checkBoxDiscount.CheckedChanged += new System.EventHandler(this.checkBoxDiscount_CheckedChanged);

            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.labelTotal.Location = new Point(24, 206);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new Size(150, 25);
            this.labelTotal.TabIndex = 2;
            this.labelTotal.Text = "Разом: 0,00 грн";

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(370, 260);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.checkBoxDiscount);
            this.Controls.Add(this.listBoxOrders);
            this.Name = "Form1";
            this.Text = "Замовлення зі знижкою";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
