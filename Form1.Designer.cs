namespace WinFormsApp1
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
            l1 = new Label();
            button1 = new Button();
            lb2 = new Label();
            iloscL = new NumericUpDown();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)iloscL).BeginInit();
            SuspendLayout();
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Location = new Point(178, 151);
            l1.Name = "l1";
            l1.Size = new Size(13, 15);
            l1.TabIndex = 0;
            l1.Text = "0";
            // 
            // button1
            // 
            button1.Location = new Point(684, 376);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "sortuj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += sortuj;
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Location = new Point(178, 292);
            lb2.Name = "lb2";
            lb2.Size = new Size(38, 15);
            lb2.TabIndex = 2;
            lb2.Text = "label1";
            // 
            // iloscL
            // 
            iloscL.Location = new Point(179, 38);
            iloscL.Name = "iloscL";
            iloscL.Size = new Size(120, 23);
            iloscL.TabIndex = 3;
            iloscL.Value = new decimal(new int[] { 100, 0, 0, 196608 });
            // 
            // button2
            // 
            button2.Location = new Point(684, 347);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "generuj";
            button2.UseVisualStyleBackColor = true;
            button2.Click += generuj;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(iloscL);
            Controls.Add(lb2);
            Controls.Add(button1);
            Controls.Add(l1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)iloscL).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label l1;
        private Button button1;
        private Label lb2;
        private NumericUpDown iloscL;
        private Button button2;
    }
}
