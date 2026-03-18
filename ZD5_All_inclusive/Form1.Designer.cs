using System;
using System.Windows.Forms;

namespace ZD5_All_inclusive
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnTask1;
        private Button btnTask2;
        private Button btnTask3;
        private Button btnTask4;
        private Button btnTask5;
        private TextBox txtOutput;
        private Label lblTitle;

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
            this.btnTask1 = new Button();
            this.btnTask2 = new Button();
            this.btnTask3 = new Button();
            this.btnTask4 = new Button();
            this.btnTask5 = new Button();
            this.txtOutput = new TextBox();
            this.lblTitle = new Label();
            this.SuspendLayout();

            // btnTask1
            this.btnTask1.Location = new System.Drawing.Point(50, 70);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(150, 40);
            this.btnTask1.TabIndex = 0;
            this.btnTask1.Text = "Задача 1: Книга";
            this.btnTask1.UseVisualStyleBackColor = true;
            this.btnTask1.Click += new EventHandler(this.btnTask1_Click);

            // btnTask2
            this.btnTask2.Location = new System.Drawing.Point(50, 120);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(150, 40);
            this.btnTask2.TabIndex = 1;
            this.btnTask2.Text = "Задача 2: Студент";
            this.btnTask2.UseVisualStyleBackColor = true;
            this.btnTask2.Click += new EventHandler(this.btnTask2_Click);

            // btnTask3
            this.btnTask3.Location = new System.Drawing.Point(50, 170);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(150, 40);
            this.btnTask3.TabIndex = 2;
            this.btnTask3.Text = "Задача 3: Автомобиль";
            this.btnTask3.UseVisualStyleBackColor = true;
            this.btnTask3.Click += new EventHandler(this.btnTask3_Click);

            // btnTask4
            this.btnTask4.Location = new System.Drawing.Point(50, 220);
            this.btnTask4.Name = "btnTask4";
            this.btnTask4.Size = new System.Drawing.Size(150, 40);
            this.btnTask4.TabIndex = 3;
            this.btnTask4.Text = "Задача 4: Треугольник";
            this.btnTask4.UseVisualStyleBackColor = true;
            this.btnTask4.Click += new EventHandler(this.btnTask4_Click);

            // btnTask5
            this.btnTask5.Location = new System.Drawing.Point(50, 270);
            this.btnTask5.Name = "btnTask5";
            this.btnTask5.Size = new System.Drawing.Size(150, 40);
            this.btnTask5.TabIndex = 4;
            this.btnTask5.Text = "Задача 5: Точка";
            this.btnTask5.UseVisualStyleBackColor = true;
            this.btnTask5.Click += new EventHandler(this.btnTask5_Click);

            // txtOutput
            this.txtOutput.Location = new System.Drawing.Point(220, 70);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(400, 280);
            this.txtOutput.TabIndex = 5;
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(200, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(269, 24);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Решение задач по ООП в C#";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 370);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnTask1);
            this.Controls.Add(this.btnTask2);
            this.Controls.Add(this.btnTask3);
            this.Controls.Add(this.btnTask4);
            this.Controls.Add(this.btnTask5);
            this.Controls.Add(this.txtOutput);
            this.Name = "Form1";
            this.Text = "Решение задач по ООП";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}