namespace Tyuiu.VazhnikLN.Sprint6.Task5.V6
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            Condition = new TextBox();
            ConditionText = new TextBox();
            chartFunc = new System.Windows.Forms.DataVisualization.Charting.Chart();
            Done = new Button();
            FileOpen = new Button();
            Help = new Button();
            XZZZZ = new TextBox();
            dataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)chartFunc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // Condition
            // 
            Condition.BackColor = SystemColors.Control;
            Condition.BorderStyle = BorderStyle.None;
            Condition.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Condition.ForeColor = SystemColors.WindowText;
            Condition.Location = new Point(12, 12);
            Condition.Name = "Condition";
            Condition.ReadOnly = true;
            Condition.Size = new Size(100, 26);
            Condition.TabIndex = 0;
            Condition.Text = "Условие";
            // 
            // ConditionText
            // 
            ConditionText.BackColor = SystemColors.Control;
            ConditionText.BorderStyle = BorderStyle.None;
            ConditionText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ConditionText.ForeColor = SystemColors.WindowText;
            ConditionText.Location = new Point(12, 44);
            ConditionText.Multiline = true;
            ConditionText.Name = "ConditionText";
            ConditionText.ReadOnly = true;
            ConditionText.Size = new Size(541, 110);
            ConditionText.TabIndex = 1;
            ConditionText.Text = resources.GetString("ConditionText.Text");
            // 
            // chartFunc
            // 
            chartArea1.Name = "ChartArea1";
            chartFunc.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunc.Legends.Add(legend1);
            chartFunc.Location = new Point(598, 168);
            chartFunc.Name = "chartFunc";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunc.Series.Add(series1);
            chartFunc.Size = new Size(382, 255);
            chartFunc.TabIndex = 2;
            chartFunc.Text = "chart1";
            // 
            // Done
            // 
            Done.BackColor = SystemColors.MenuHighlight;
            Done.Location = new Point(635, 44);
            Done.Name = "Done";
            Done.Size = new Size(104, 56);
            Done.TabIndex = 3;
            Done.Text = "Выполнить";
            Done.UseVisualStyleBackColor = false;
            Done.Click += Done_Click;
            // 
            // FileOpen
            // 
            FileOpen.BackColor = Color.Lime;
            FileOpen.Location = new Point(745, 44);
            FileOpen.Name = "FileOpen";
            FileOpen.Size = new Size(104, 56);
            FileOpen.TabIndex = 4;
            FileOpen.Text = "Открыть файл";
            FileOpen.UseVisualStyleBackColor = false;
            FileOpen.Click += FileOpen_Click;
            // 
            // Help
            // 
            Help.BackColor = Color.IndianRed;
            Help.Location = new Point(855, 44);
            Help.Name = "Help";
            Help.Size = new Size(104, 56);
            Help.TabIndex = 5;
            Help.Text = "Справка";
            Help.UseVisualStyleBackColor = false;
            // 
            // XZZZZ
            // 
            XZZZZ.BackColor = SystemColors.Control;
            XZZZZ.BorderStyle = BorderStyle.None;
            XZZZZ.Font = new Font("Segoe UI", 12F);
            XZZZZ.Location = new Point(12, 160);
            XZZZZ.Name = "XZZZZ";
            XZZZZ.Size = new Size(115, 22);
            XZZZZ.TabIndex = 7;
            XZZZZ.Text = "Вывод данных:";
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 160);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(276, 280);
            dataGridView.TabIndex = 8;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 450);
            Controls.Add(dataGridView);
            Controls.Add(XZZZZ);
            Controls.Add(Help);
            Controls.Add(FileOpen);
            Controls.Add(Done);
            Controls.Add(chartFunc);
            Controls.Add(ConditionText);
            Controls.Add(Condition);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 6";
            ((System.ComponentModel.ISupportInitialize)chartFunc).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Condition;
        private TextBox ConditionText;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunc;
        private Button Done;
        private Button FileOpen;
        private Button Help;
        private TextBox XZZZZ;
        private DataGridView dataGridView;
    }
}
