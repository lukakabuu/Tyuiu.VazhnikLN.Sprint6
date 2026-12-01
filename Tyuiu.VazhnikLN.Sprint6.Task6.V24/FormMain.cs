using Tyuiu.VazhnikLN.Sprint6.Task6.V24.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task6.V24
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string OpenFilePath;
        DataService ds = new DataService();

        private void Done_Click(object sender, EventArgs e)
        {
            OutputData_TextBox.Text = ds.CollectTextFromFile(OpenFilePath);
        }

        private void FileSearch_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();
            OpenFilePath = openFileDialog.FileName;
            InputDataTextBox.Text = File.ReadAllText(openFileDialog.FileName);
            GroupBox_LeftPanel.Text = GroupBox_LeftPanel.Text + " " + openFileDialog.FileName;
            Done.Enabled = true;
        }
    }
}
