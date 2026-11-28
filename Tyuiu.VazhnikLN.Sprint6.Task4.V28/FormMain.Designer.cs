namespace Tyuiu.VazhnikLN.Sprint6.Task4.V28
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            ConditionTextBox = new TextBox();
            ConditionText = new TextBox();
            OutputTextBox = new TextBox();
            chartFunc = new System.Windows.Forms.DataVisualization.Charting.Chart();
            StartInputTextBox = new TextBox();
            StopInputTextBox = new TextBox();
            DataEntryTextBox = new TextBox();
            StartStepText = new TextBox();
            StopStepText = new TextBox();
            Done = new Button();
            Save = new Button();
            Help = new Button();
            ((System.ComponentModel.ISupportInitialize)chartFunc).BeginInit();
            SuspendLayout();
            // 
            // ConditionTextBox
            // 
            ConditionTextBox.BackColor = SystemColors.Control;
            ConditionTextBox.BorderStyle = BorderStyle.None;
            ConditionTextBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ConditionTextBox.Location = new Point(12, 12);
            ConditionTextBox.Name = "ConditionTextBox";
            ConditionTextBox.ReadOnly = true;
            ConditionTextBox.Size = new Size(100, 26);
            ConditionTextBox.TabIndex = 0;
            ConditionTextBox.Text = "Условие";
            // 
            // ConditionText
            // 
            ConditionText.BackColor = SystemColors.Control;
            ConditionText.BorderStyle = BorderStyle.None;
            ConditionText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ConditionText.Location = new Point(12, 44);
            ConditionText.Multiline = true;
            ConditionText.Name = "ConditionText";
            ConditionText.ReadOnly = true;
            ConditionText.Size = new Size(511, 48);
            ConditionText.TabIndex = 1;
            ConditionText.Text = "Написать программу, которая выводит табллицу значений функции.\r\nПостроить график функции и сохранить значения в файл\r\n";
            // 
            // OutputTextBox
            // 
            OutputTextBox.Location = new Point(43, 125);
            OutputTextBox.Multiline = true;
            OutputTextBox.Name = "OutputTextBox";
            OutputTextBox.ReadOnly = true;
            OutputTextBox.ScrollBars = ScrollBars.Vertical;
            OutputTextBox.Size = new Size(352, 254);
            OutputTextBox.TabIndex = 2;
            // 
            // chartFunc
            // 
            chartFunc.BackImageAlignment = System.Windows.Forms.DataVisualization.Charting.ChartImageAlignmentStyle.Center;
            chartArea1.Name = "ChartArea1";
            chartFunc.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunc.Legends.Add(legend1);
            chartFunc.Location = new Point(598, 125);
            chartFunc.Name = "chartFunc";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunc.Series.Add(series1);
            chartFunc.Size = new Size(452, 254);
            chartFunc.TabIndex = 3;
            chartFunc.Text = "chartFunc";
            // 
            // StartInputTextBox
            // 
            StartInputTextBox.Location = new Point(611, 69);
            StartInputTextBox.Name = "StartInputTextBox";
            StartInputTextBox.Size = new Size(100, 23);
            StartInputTextBox.TabIndex = 4;
            // 
            // StopInputTextBox
            // 
            StopInputTextBox.Location = new Point(758, 69);
            StopInputTextBox.Name = "StopInputTextBox";
            StopInputTextBox.Size = new Size(100, 23);
            StopInputTextBox.TabIndex = 5;
            // 
            // DataEntryTextBox
            // 
            DataEntryTextBox.BackColor = SystemColors.Control;
            DataEntryTextBox.BorderStyle = BorderStyle.None;
            DataEntryTextBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DataEntryTextBox.Location = new Point(611, 17);
            DataEntryTextBox.Name = "DataEntryTextBox";
            DataEntryTextBox.ReadOnly = true;
            DataEntryTextBox.Size = new Size(164, 26);
            DataEntryTextBox.TabIndex = 6;
            DataEntryTextBox.Text = "Введите данные:";
            // 
            // StartStepText
            // 
            StartStepText.BackColor = SystemColors.Control;
            StartStepText.BorderStyle = BorderStyle.None;
            StartStepText.Location = new Point(611, 49);
            StartStepText.Name = "StartStepText";
            StartStepText.ReadOnly = true;
            StartStepText.Size = new Size(100, 16);
            StartStepText.TabIndex = 7;
            StartStepText.Text = "Начало шага:";
            // 
            // StopStepText
            // 
            StopStepText.BackColor = SystemColors.Control;
            StopStepText.BorderStyle = BorderStyle.None;
            StopStepText.Location = new Point(758, 49);
            StopStepText.Name = "StopStepText";
            StopStepText.ReadOnly = true;
            StopStepText.Size = new Size(100, 16);
            StopStepText.TabIndex = 8;
            StopStepText.Text = "Конец шага:";
            // 
            // Done
            // 
            Done.BackColor = Color.Lime;
            Done.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Done.Location = new Point(611, 385);
            Done.Name = "Done";
            Done.Size = new Size(106, 50);
            Done.TabIndex = 9;
            Done.Text = "Выполнить";
            Done.UseVisualStyleBackColor = false;
            Done.Click += Done_Click;
            // 
            // Save
            // 
            Save.BackColor = Color.Cyan;
            Save.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Save.Location = new Point(737, 385);
            Save.Name = "Save";
            Save.Size = new Size(102, 50);
            Save.TabIndex = 10;
            Save.Text = "Сохранить";
            Save.UseVisualStyleBackColor = false;
            Save.Click += Save_Click;
            // 
            // Help
            // 
            Help.BackColor = Color.LightGray;
            Help.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Help.Location = new Point(865, 385);
            Help.Name = "Help";
            Help.Size = new Size(102, 50);
            Help.TabIndex = 11;
            Help.Text = "Справка";
            Help.UseVisualStyleBackColor = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1101, 461);
            Controls.Add(Help);
            Controls.Add(Save);
            Controls.Add(Done);
            Controls.Add(StopStepText);
            Controls.Add(StartStepText);
            Controls.Add(DataEntryTextBox);
            Controls.Add(StopInputTextBox);
            Controls.Add(StartInputTextBox);
            Controls.Add(chartFunc);
            Controls.Add(OutputTextBox);
            Controls.Add(ConditionText);
            Controls.Add(ConditionTextBox);
            MinimumSize = new Size(900, 500);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Важник Л.Н";
            ((System.ComponentModel.ISupportInitialize)chartFunc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ConditionTextBox;
        private TextBox ConditionText;
        private TextBox OutputTextBox;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunc;
        private TextBox StartInputTextBox;
        private TextBox StopInputTextBox;
        private TextBox DataEntryTextBox;
        private TextBox StartStepText;
        private TextBox StopStepText;
        private Button Done;
        private Button Save;
        private Button Help;
    }
}
