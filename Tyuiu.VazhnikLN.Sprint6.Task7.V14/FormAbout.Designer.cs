namespace Tyuiu.VazhnikLN.Sprint6.Task7.V14
{
    partial class FormAbout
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
            TextBoxHepl = new TextBox();
            textBox1 = new TextBox();
            buttonOk = new Button();
            SuspendLayout();
            // 
            // TextBoxHepl
            // 
            TextBoxHepl.BackColor = SystemColors.Control;
            TextBoxHepl.BorderStyle = BorderStyle.None;
            TextBoxHepl.Font = new Font("Minecraft Rus", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            TextBoxHepl.Location = new Point(12, 12);
            TextBoxHepl.Name = "TextBoxHepl";
            TextBoxHepl.ReadOnly = true;
            TextBoxHepl.Size = new Size(147, 24);
            TextBoxHepl.TabIndex = 0;
            TextBoxHepl.Text = "Справка\r\n";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Control;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Minecraft Rus", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(12, 53);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(791, 53);
            textBox1.TabIndex = 1;
            textBox1.Text = "Спринт 6 Таск 7 Вариант 14 выполнил студент группы ПКТб-26-1 Важник Лука Николаевич\r\n";
            // 
            // buttonOk
            // 
            buttonOk.Font = new Font("Minecraft Rus", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonOk.Location = new Point(638, 126);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(95, 23);
            buttonOk.TabIndex = 2;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += ButtonOk_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 161);
            Controls.Add(buttonOk);
            Controls.Add(textBox1);
            Controls.Add(TextBoxHepl);
            MaximumSize = new Size(800, 200);
            MinimumSize = new Size(800, 200);
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Справка";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBoxHepl;
        private TextBox textBox1;
        private Button buttonOk;
    }
}