namespace Tyuiu.VazhnikLN.Sprint6.Task7.V14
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
            PanelTop = new Panel();
            Help = new Button();
            ButtoneSave = new Button();
            ButtonSelestFile = new Button();
            ButtonDone = new Button();
            GroupBoxTopPanel = new GroupBox();
            TextBoxCondition = new TextBox();
            PanelCenter = new Panel();
            GroupBoxRightPanel = new GroupBox();
            dataGridViewOutput = new DataGridView();
            PanelLeft = new Panel();
            groupBox1 = new GroupBox();
            dataGridViewInput = new DataGridView();
            splitterTask = new Splitter();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogTask = new SaveFileDialog();
            PanelTop.SuspendLayout();
            GroupBoxTopPanel.SuspendLayout();
            PanelCenter.SuspendLayout();
            GroupBoxRightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput).BeginInit();
            PanelLeft.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).BeginInit();
            SuspendLayout();
            // 
            // PanelTop
            // 
            PanelTop.Controls.Add(Help);
            PanelTop.Controls.Add(ButtoneSave);
            PanelTop.Controls.Add(ButtonSelestFile);
            PanelTop.Controls.Add(ButtonDone);
            PanelTop.Controls.Add(GroupBoxTopPanel);
            PanelTop.Dock = DockStyle.Top;
            PanelTop.Location = new Point(0, 0);
            PanelTop.Name = "PanelTop";
            PanelTop.Size = new Size(893, 203);
            PanelTop.TabIndex = 1;
            // 
            // Help
            // 
            Help.Location = new Point(791, 22);
            Help.Name = "Help";
            Help.Size = new Size(89, 39);
            Help.TabIndex = 6;
            Help.Text = "Справка";
            Help.UseVisualStyleBackColor = true;
            Help.Click += ButtonHelp_Click;
            // 
            // ButtoneSave
            // 
            ButtoneSave.Enabled = false;
            ButtoneSave.Location = new Point(252, 22);
            ButtoneSave.Name = "ButtoneSave";
            ButtoneSave.Size = new Size(89, 39);
            ButtoneSave.TabIndex = 5;
            ButtoneSave.Text = "Сохранить";
            ButtoneSave.UseVisualStyleBackColor = true;
            ButtoneSave.Click += ButtoneSave_Click;
            // 
            // ButtonSelestFile
            // 
            ButtonSelestFile.Location = new Point(18, 22);
            ButtonSelestFile.Name = "ButtonSelestFile";
            ButtonSelestFile.Size = new Size(89, 39);
            ButtonSelestFile.TabIndex = 4;
            ButtonSelestFile.Text = "Выбрать файл";
            ButtonSelestFile.UseVisualStyleBackColor = true;
            ButtonSelestFile.Click += ButtonSelestFile_Click;
            // 
            // ButtonDone
            // 
            ButtonDone.Enabled = false;
            ButtonDone.Location = new Point(133, 22);
            ButtonDone.Name = "ButtonDone";
            ButtonDone.Size = new Size(89, 39);
            ButtonDone.TabIndex = 2;
            ButtonDone.Text = "Выполнить";
            ButtonDone.UseVisualStyleBackColor = true;
            ButtonDone.Click += ButtonDone_Click;
            // 
            // GroupBoxTopPanel
            // 
            GroupBoxTopPanel.Controls.Add(TextBoxCondition);
            GroupBoxTopPanel.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GroupBoxTopPanel.Location = new Point(12, 77);
            GroupBoxTopPanel.Name = "GroupBoxTopPanel";
            GroupBoxTopPanel.Size = new Size(763, 120);
            GroupBoxTopPanel.TabIndex = 3;
            GroupBoxTopPanel.TabStop = false;
            GroupBoxTopPanel.Text = "Условие";
            // 
            // TextBoxCondition
            // 
            TextBoxCondition.BackColor = SystemColors.Control;
            TextBoxCondition.BorderStyle = BorderStyle.None;
            TextBoxCondition.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TextBoxCondition.Location = new Point(6, 32);
            TextBoxCondition.Multiline = true;
            TextBoxCondition.Name = "TextBoxCondition";
            TextBoxCondition.ReadOnly = true;
            TextBoxCondition.Size = new Size(751, 91);
            TextBoxCondition.TabIndex = 0;
            TextBoxCondition.Text = resources.GetString("TextBoxCondition.Text");
            // 
            // PanelCenter
            // 
            PanelCenter.BackColor = SystemColors.Control;
            PanelCenter.Controls.Add(GroupBoxRightPanel);
            PanelCenter.Dock = DockStyle.Fill;
            PanelCenter.Location = new Point(0, 203);
            PanelCenter.Name = "PanelCenter";
            PanelCenter.Padding = new Padding(10);
            PanelCenter.Size = new Size(893, 264);
            PanelCenter.TabIndex = 1;
            // 
            // GroupBoxRightPanel
            // 
            GroupBoxRightPanel.Controls.Add(dataGridViewOutput);
            GroupBoxRightPanel.Dock = DockStyle.Right;
            GroupBoxRightPanel.Location = new Point(433, 10);
            GroupBoxRightPanel.Name = "GroupBoxRightPanel";
            GroupBoxRightPanel.Size = new Size(450, 244);
            GroupBoxRightPanel.TabIndex = 0;
            GroupBoxRightPanel.TabStop = false;
            GroupBoxRightPanel.Text = "Вывод:";
            // 
            // dataGridViewOutput
            // 
            dataGridViewOutput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput.Dock = DockStyle.Fill;
            dataGridViewOutput.Location = new Point(3, 19);
            dataGridViewOutput.Name = "dataGridViewOutput";
            dataGridViewOutput.Size = new Size(444, 222);
            dataGridViewOutput.TabIndex = 1;
            // 
            // PanelLeft
            // 
            PanelLeft.Controls.Add(groupBox1);
            PanelLeft.Dock = DockStyle.Left;
            PanelLeft.Location = new Point(0, 203);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Padding = new Padding(10);
            PanelLeft.Size = new Size(423, 264);
            PanelLeft.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridViewInput);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(403, 244);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод:";
            // 
            // dataGridViewInput
            // 
            dataGridViewInput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput.Dock = DockStyle.Fill;
            dataGridViewInput.Location = new Point(3, 19);
            dataGridViewInput.Name = "dataGridViewInput";
            dataGridViewInput.Size = new Size(397, 222);
            dataGridViewInput.TabIndex = 0;
            // 
            // splitterTask
            // 
            splitterTask.Location = new Point(423, 203);
            splitterTask.Name = "splitterTask";
            splitterTask.Size = new Size(3, 264);
            splitterTask.TabIndex = 2;
            splitterTask.TabStop = false;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 467);
            Controls.Add(splitterTask);
            Controls.Add(PanelLeft);
            Controls.Add(PanelCenter);
            Controls.Add(PanelTop);
            MinimumSize = new Size(909, 506);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 14 | Важник Лука Николаевич";
            PanelTop.ResumeLayout(false);
            GroupBoxTopPanel.ResumeLayout(false);
            GroupBoxTopPanel.PerformLayout();
            PanelCenter.ResumeLayout(false);
            GroupBoxRightPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput).EndInit();
            PanelLeft.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelTop;
        private Panel PanelCenter;
        private Panel PanelLeft;
        private Splitter splitterTask;
        private GroupBox GroupBoxTopPanel;
        private TextBox TextBoxCondition;
        private GroupBox GroupBoxRightPanel;
        private GroupBox groupBox1;
        private DataGridView dataGridViewOutput;
        private DataGridView dataGridViewInput;
        private Button ButtoneSave;
        private Button ButtonSelestFile;
        private Button ButtonDone;
        private Button Help;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogTask;
    }
}
