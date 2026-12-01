namespace Tyuiu.VazhnikLN.Sprint6.Task6.V24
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            PanelTop = new Panel();
            Help = new Button();
            Done = new Button();
            FileSearch = new Button();
            GroupBox_TopPanel = new GroupBox();
            ConditionTextBox = new TextBox();
            PanelLeft = new Panel();
            GroupBox_LeftPanel = new GroupBox();
            InputDataTextBox = new TextBox();
            PanelCenter = new Panel();
            GroupBox_RightPanel = new GroupBox();
            OutputData_TextBox = new TextBox();
            splitter1 = new Splitter();
            openFileDialog = new OpenFileDialog();
            toolTipTask = new ToolTip(components);
            PanelTop.SuspendLayout();
            GroupBox_TopPanel.SuspendLayout();
            PanelLeft.SuspendLayout();
            GroupBox_LeftPanel.SuspendLayout();
            PanelCenter.SuspendLayout();
            GroupBox_RightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // PanelTop
            // 
            PanelTop.Controls.Add(Help);
            PanelTop.Controls.Add(Done);
            PanelTop.Controls.Add(FileSearch);
            PanelTop.Controls.Add(GroupBox_TopPanel);
            PanelTop.Dock = DockStyle.Top;
            PanelTop.Location = new Point(0, 0);
            PanelTop.Name = "PanelTop";
            PanelTop.Size = new Size(800, 189);
            PanelTop.TabIndex = 0;
            // 
            // Help
            // 
            Help.Location = new Point(709, 12);
            Help.Name = "Help";
            Help.Size = new Size(79, 46);
            Help.TabIndex = 4;
            Help.Text = "Справка";
            Help.UseVisualStyleBackColor = true;
            // 
            // Done
            // 
            Done.Location = new Point(124, 12);
            Done.Name = "Done";
            Done.Size = new Size(79, 46);
            Done.TabIndex = 3;
            Done.Text = "Выполнить";
            toolTipTask.SetToolTip(Done, "Выполняет действия из условия\r\n");
            Done.UseVisualStyleBackColor = true;
            Done.Click += Done_Click;
            // 
            // FileSearch
            // 
            FileSearch.Location = new Point(21, 12);
            FileSearch.Name = "FileSearch";
            FileSearch.Size = new Size(75, 46);
            FileSearch.TabIndex = 2;
            FileSearch.Text = "Выбрать файл";
            toolTipTask.SetToolTip(FileSearch, "Открыть файл\r\nВыберите нужный файл для обработки\r\n");
            FileSearch.UseVisualStyleBackColor = true;
            FileSearch.Click += FileSearch_Click;
            // 
            // GroupBox_TopPanel
            // 
            GroupBox_TopPanel.Controls.Add(ConditionTextBox);
            GroupBox_TopPanel.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GroupBox_TopPanel.Location = new Point(12, 64);
            GroupBox_TopPanel.Name = "GroupBox_TopPanel";
            GroupBox_TopPanel.Size = new Size(476, 119);
            GroupBox_TopPanel.TabIndex = 0;
            GroupBox_TopPanel.TabStop = false;
            GroupBox_TopPanel.Text = "Условие";
            // 
            // ConditionTextBox
            // 
            ConditionTextBox.BackColor = SystemColors.Control;
            ConditionTextBox.BorderStyle = BorderStyle.None;
            ConditionTextBox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ConditionTextBox.Location = new Point(9, 22);
            ConditionTextBox.Multiline = true;
            ConditionTextBox.Name = "ConditionTextBox";
            ConditionTextBox.ReadOnly = true;
            ConditionTextBox.Size = new Size(467, 91);
            ConditionTextBox.TabIndex = 0;
            ConditionTextBox.Text = resources.GetString("ConditionTextBox.Text");
            // 
            // PanelLeft
            // 
            PanelLeft.Controls.Add(GroupBox_LeftPanel);
            PanelLeft.Dock = DockStyle.Left;
            PanelLeft.Location = new Point(0, 189);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Size = new Size(390, 261);
            PanelLeft.TabIndex = 0;
            // 
            // GroupBox_LeftPanel
            // 
            GroupBox_LeftPanel.Controls.Add(InputDataTextBox);
            GroupBox_LeftPanel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GroupBox_LeftPanel.Location = new Point(12, 6);
            GroupBox_LeftPanel.Name = "GroupBox_LeftPanel";
            GroupBox_LeftPanel.Size = new Size(359, 252);
            GroupBox_LeftPanel.TabIndex = 1;
            GroupBox_LeftPanel.TabStop = false;
            GroupBox_LeftPanel.Text = "Ввод данных:";
            // 
            // InputDataTextBox
            // 
            InputDataTextBox.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            InputDataTextBox.Location = new Point(3, 25);
            InputDataTextBox.Multiline = true;
            InputDataTextBox.Name = "InputDataTextBox";
            InputDataTextBox.ReadOnly = true;
            InputDataTextBox.ScrollBars = ScrollBars.Vertical;
            InputDataTextBox.Size = new Size(356, 221);
            InputDataTextBox.TabIndex = 0;
            // 
            // PanelCenter
            // 
            PanelCenter.Controls.Add(GroupBox_RightPanel);
            PanelCenter.Dock = DockStyle.Fill;
            PanelCenter.Location = new Point(390, 189);
            PanelCenter.Name = "PanelCenter";
            PanelCenter.Size = new Size(410, 261);
            PanelCenter.TabIndex = 0;
            // 
            // GroupBox_RightPanel
            // 
            GroupBox_RightPanel.Controls.Add(OutputData_TextBox);
            GroupBox_RightPanel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GroupBox_RightPanel.Location = new Point(21, 6);
            GroupBox_RightPanel.Name = "GroupBox_RightPanel";
            GroupBox_RightPanel.Size = new Size(377, 246);
            GroupBox_RightPanel.TabIndex = 1;
            GroupBox_RightPanel.TabStop = false;
            GroupBox_RightPanel.Text = "Вывод  данных:";
            // 
            // OutputData_TextBox
            // 
            OutputData_TextBox.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            OutputData_TextBox.Location = new Point(3, 25);
            OutputData_TextBox.Multiline = true;
            OutputData_TextBox.Name = "OutputData_TextBox";
            OutputData_TextBox.ReadOnly = true;
            OutputData_TextBox.ScrollBars = ScrollBars.Vertical;
            OutputData_TextBox.Size = new Size(374, 221);
            OutputData_TextBox.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(390, 189);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 261);
            splitter1.TabIndex = 1;
            splitter1.TabStop = false;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            // 
            // toolTipTask
            // 
            toolTipTask.ToolTipIcon = ToolTipIcon.Info;
            toolTipTask.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitter1);
            Controls.Add(PanelCenter);
            Controls.Add(PanelLeft);
            Controls.Add(PanelTop);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 24 | Важник Лука Николаевич";
            PanelTop.ResumeLayout(false);
            GroupBox_TopPanel.ResumeLayout(false);
            GroupBox_TopPanel.PerformLayout();
            PanelLeft.ResumeLayout(false);
            GroupBox_LeftPanel.ResumeLayout(false);
            GroupBox_LeftPanel.PerformLayout();
            PanelCenter.ResumeLayout(false);
            GroupBox_RightPanel.ResumeLayout(false);
            GroupBox_RightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelTop;
        private Panel PanelLeft;
        private Panel PanelCenter;
        private GroupBox GroupBox_TopPanel;
        private Splitter splitter1;
        private TextBox ConditionTextBox;
        private GroupBox GroupBox_LeftPanel;
        private TextBox InputDataTextBox;
        private GroupBox GroupBox_RightPanel;
        private TextBox OutputData_TextBox;
        private Button FileSearch;
        private OpenFileDialog openFileDialog;
        private Button Help;
        private Button Done;
        private ToolTip toolTipTask;
    }
}
