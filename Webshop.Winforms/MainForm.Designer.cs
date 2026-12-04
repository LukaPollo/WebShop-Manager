namespace Webshop.Winforms
{
    partial class MainForm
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
            this.MainDvg = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.inputBox = new System.Windows.Forms.TextBox();
            this.MainBtn = new System.Windows.Forms.Button();
            this.CatBtn = new System.Windows.Forms.Button();
            this.ProductBtn = new System.Windows.Forms.Button();
            this.CustomerBtn = new System.Windows.Forms.Button();
            this.OrderBtn = new System.Windows.Forms.Button();
            this.ItemBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.MainDvg)).BeginInit();
            this.SuspendLayout();
            // 
            // MainDvg
            // 
            this.MainDvg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.MainDvg.Location = new System.Drawing.Point(42, 84);
            this.MainDvg.Name = "MainDvg";
            this.MainDvg.Size = new System.Drawing.Size(675, 325);
            this.MainDvg.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kereses: ";
            // 
            // inputBox
            // 
            this.inputBox.Location = new System.Drawing.Point(126, 30);
            this.inputBox.Name = "inputBox";
            this.inputBox.Size = new System.Drawing.Size(591, 20);
            this.inputBox.TabIndex = 2;
            // 
            // MainBtn
            // 
            this.MainBtn.Location = new System.Drawing.Point(614, 415);
            this.MainBtn.Name = "MainBtn";
            this.MainBtn.Size = new System.Drawing.Size(75, 23);
            this.MainBtn.TabIndex = 3;
            this.MainBtn.Text = "Kilepes";
            this.MainBtn.UseVisualStyleBackColor = true;
            this.MainBtn.Click += new System.EventHandler(this.MainBtn_Click);
            // 
            // CatBtn
            // 
            this.CatBtn.Location = new System.Drawing.Point(42, 3);
            this.CatBtn.Name = "CatBtn";
            this.CatBtn.Size = new System.Drawing.Size(75, 23);
            this.CatBtn.TabIndex = 4;
            this.CatBtn.Text = "Categories";
            this.CatBtn.UseVisualStyleBackColor = true;
            // 
            // ProductBtn
            // 
            this.ProductBtn.Location = new System.Drawing.Point(175, 3);
            this.ProductBtn.Name = "ProductBtn";
            this.ProductBtn.Size = new System.Drawing.Size(75, 23);
            this.ProductBtn.TabIndex = 5;
            this.ProductBtn.Text = "Products";
            this.ProductBtn.UseVisualStyleBackColor = true;
            // 
            // CustomerBtn
            // 
            this.CustomerBtn.Location = new System.Drawing.Point(358, 1);
            this.CustomerBtn.Name = "CustomerBtn";
            this.CustomerBtn.Size = new System.Drawing.Size(75, 23);
            this.CustomerBtn.TabIndex = 6;
            this.CustomerBtn.Text = "Customers";
            this.CustomerBtn.UseVisualStyleBackColor = true;
            // 
            // OrderBtn
            // 
            this.OrderBtn.Location = new System.Drawing.Point(521, 3);
            this.OrderBtn.Name = "OrderBtn";
            this.OrderBtn.Size = new System.Drawing.Size(75, 23);
            this.OrderBtn.TabIndex = 7;
            this.OrderBtn.Text = "Orders";
            this.OrderBtn.UseVisualStyleBackColor = true;
            // 
            // ItemBtn
            // 
            this.ItemBtn.Location = new System.Drawing.Point(656, 3);
            this.ItemBtn.Name = "ItemBtn";
            this.ItemBtn.Size = new System.Drawing.Size(75, 23);
            this.ItemBtn.TabIndex = 8;
            this.ItemBtn.Text = "Items";
            this.ItemBtn.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ItemBtn);
            this.Controls.Add(this.OrderBtn);
            this.Controls.Add(this.CustomerBtn);
            this.Controls.Add(this.ProductBtn);
            this.Controls.Add(this.CatBtn);
            this.Controls.Add(this.MainBtn);
            this.Controls.Add(this.inputBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MainDvg);
            this.Name = "MainForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.MainDvg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView MainDvg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox inputBox;
        private System.Windows.Forms.Button MainBtn;
        private System.Windows.Forms.Button CatBtn;
        private System.Windows.Forms.Button ProductBtn;
        private System.Windows.Forms.Button CustomerBtn;
        private System.Windows.Forms.Button OrderBtn;
        private System.Windows.Forms.Button ItemBtn;
    }
}

