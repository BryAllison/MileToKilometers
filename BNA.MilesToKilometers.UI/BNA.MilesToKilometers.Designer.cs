namespace BNA.MilesToKilometers.UI
{
    partial class Form1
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
            btnExit = new Button();
            btnClear = new Button();
            btnConvert = new Button();
            lblMiles = new Label();
            lblKilometers = new Label();
            txtMiles = new TextBox();
            lblKm = new Label();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(283, 238);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(108, 30);
            btnExit.TabIndex = 0;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(169, 238);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(108, 30);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(55, 238);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(108, 30);
            btnConvert.TabIndex = 2;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // lblMiles
            // 
            lblMiles.AutoSize = true;
            lblMiles.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMiles.Location = new Point(124, 75);
            lblMiles.Name = "lblMiles";
            lblMiles.Size = new Size(51, 21);
            lblMiles.TabIndex = 3;
            lblMiles.Text = "Miles";
            // 
            // lblKilometers
            // 
            lblKilometers.AutoSize = true;
            lblKilometers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKilometers.Location = new Point(103, 144);
            lblKilometers.Name = "lblKilometers";
            lblKilometers.Size = new Size(92, 21);
            lblKilometers.TabIndex = 4;
            lblKilometers.Text = "Kilometers";
            // 
            // txtMiles
            // 
            txtMiles.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiles.Location = new Point(232, 72);
            txtMiles.Name = "txtMiles";
            txtMiles.Size = new Size(100, 29);
            txtMiles.TabIndex = 5;
            txtMiles.TextAlign = HorizontalAlignment.Right;
            txtMiles.TextChanged += txtMiles_TextChanged;
            // 
            // lblKm
            // 
            lblKm.BackColor = Color.Gainsboro;
            lblKm.Location = new Point(232, 141);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(100, 31);
            lblKm.TabIndex = 6;
            lblKm.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(447, 336);
            Controls.Add(lblKm);
            Controls.Add(txtMiles);
            Controls.Add(lblKilometers);
            Controls.Add(lblMiles);
            Controls.Add(btnConvert);
            Controls.Add(btnClear);
            Controls.Add(btnExit);
            Name = "Form1";
            Text = "Convert Miles to Kilometers";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Button btnClear;
        private Button btnConvert;
        private Label lblMiles;
        private Label lblKilometers;
        private TextBox txtMiles;
        private Label lblKm;
    }
}
