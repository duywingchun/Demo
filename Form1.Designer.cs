namespace Lab01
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
            btn_bai1 = new Button();
            btn_bai2 = new Button();
            btn_bai3 = new Button();
            btn_bai4 = new Button();
            btn_bai5 = new Button();
            btn_bai6 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // btn_bai1
            // 
            btn_bai1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai1.Location = new Point(100, 92);
            btn_bai1.Name = "btn_bai1";
            btn_bai1.Size = new Size(151, 53);
            btn_bai1.TabIndex = 0;
            btn_bai1.Text = "Bài 1 ";
            btn_bai1.UseVisualStyleBackColor = true;
            btn_bai1.Click += btn_bai1_Click;
            // 
            // btn_bai2
            // 
            btn_bai2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai2.Location = new Point(359, 92);
            btn_bai2.Name = "btn_bai2";
            btn_bai2.Size = new Size(151, 53);
            btn_bai2.TabIndex = 1;
            btn_bai2.Text = "Bài 2";
            btn_bai2.UseVisualStyleBackColor = true;
            btn_bai2.Click += btn_bai2_Click;
            // 
            // btn_bai3
            // 
            btn_bai3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai3.Location = new Point(618, 92);
            btn_bai3.Name = "btn_bai3";
            btn_bai3.Size = new Size(151, 53);
            btn_bai3.TabIndex = 2;
            btn_bai3.Text = "Bài 3";
            btn_bai3.UseVisualStyleBackColor = true;
            btn_bai3.Click += btn_bai3_Click;
            // 
            // btn_bai4
            // 
            btn_bai4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai4.Location = new Point(100, 197);
            btn_bai4.Name = "btn_bai4";
            btn_bai4.Size = new Size(151, 53);
            btn_bai4.TabIndex = 3;
            btn_bai4.Text = "Bài 3.1";
            btn_bai4.UseVisualStyleBackColor = true;
            btn_bai4.Click += btn_bai4_Click;
            // 
            // btn_bai5
            // 
            btn_bai5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai5.Location = new Point(359, 197);
            btn_bai5.Name = "btn_bai5";
            btn_bai5.Size = new Size(151, 53);
            btn_bai5.TabIndex = 4;
            btn_bai5.Text = "Bài 4";
            btn_bai5.UseVisualStyleBackColor = true;
            btn_bai5.Click += btn_bai5_Click;
            // 
            // btn_bai6
            // 
            btn_bai6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btn_bai6.Location = new Point(618, 197);
            btn_bai6.Name = "btn_bai6";
            btn_bai6.Size = new Size(151, 53);
            btn_bai6.TabIndex = 5;
            btn_bai6.Text = "Bài 5";
            btn_bai6.UseVisualStyleBackColor = true;
            btn_bai6.Click += btn_bai6_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            button1.Location = new Point(100, 300);
            button1.Name = "button1";
            button1.Size = new Size(151, 53);
            button1.TabIndex = 6;
            button1.Text = "Bài 6";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            button2.Location = new Point(359, 300);
            button2.Name = "button2";
            button2.Size = new Size(151, 53);
            button2.TabIndex = 7;
            button2.Text = "Bài 7";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            button3.Location = new Point(618, 300);
            button3.Name = "button3";
            button3.Size = new Size(151, 53);
            button3.TabIndex = 8;
            button3.Text = "Bài 8";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(857, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btn_bai6);
            Controls.Add(btn_bai5);
            Controls.Add(btn_bai4);
            Controls.Add(btn_bai3);
            Controls.Add(btn_bai2);
            Controls.Add(btn_bai1);
            Name = "Form1";
            Text = "Lab1";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_bai1;
        private Button btn_bai2;
        private Button btn_bai3;
        private Button btn_bai4;
        private Button btn_bai5;
        private Button btn_bai6;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}
