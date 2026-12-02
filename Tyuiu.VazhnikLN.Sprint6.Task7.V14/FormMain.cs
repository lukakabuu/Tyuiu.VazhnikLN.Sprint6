using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using Tyuiu.VazhnikLN.Sprint6.Task7.V14.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task7.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        public static DataService ds = new DataService();
        
        public static int[,] LoadDataFromFile(string path)
        {
            int rows = 0 + 0;
            int cols = 0;
            string[] lines = File.ReadAllLines(path);
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    rows++;
                }
            }
            string[] mass = lines[0].Replace(";", " ").Split(" ");
            cols = mass.Length;
            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Replace(";", " ").Split(" ");
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt16(parts[j]);
                }
            }
            return matrix;
        }
        public static string openfilepath;
        private void ButtonSelestFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();
            openfilepath = openFileDialogTask.FileName;
            int[,] matrix = FormMain.LoadDataFromFile(openfilepath);
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;
            dataGridViewInput.ColumnCount = columns;
            dataGridViewOutput.ColumnCount = columns;
            dataGridViewInput.RowCount = rows;
            dataGridViewOutput.RowCount = rows;
            for (int i = 0; i < columns; i++)
            {
                dataGridViewInput.Columns[i].Width = 25;
                dataGridViewOutput.Columns[i].Width = 25;

            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewInput.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
            ButtonDone.Enabled = true;
        }
        private void ButtonDone_Click(object sender, EventArgs e)
        {
            int[,] newmatrix = ds.GetMatrix(openfilepath);
            int rows = newmatrix.GetUpperBound(0) + 1;
            int col = newmatrix.Length / rows;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    dataGridViewOutput.Rows[i].Cells[j].Value = newmatrix[i, j];
                }
            }
            ButtoneSave.Enabled = true;
        }
        private void ButtoneSave_Click(object sender, EventArgs e)
        {
            saveFileDialogTask.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogTask.ShowDialog();
            FileInfo fileinfo = new FileInfo(saveFileDialogTask.FileName);
            bool fileExit = fileinfo.Exists;
            if (fileExit)
            {
                File.Delete(saveFileDialogTask.FileName);
            }
            int rows = dataGridViewOutput.RowCount;
            int columns = dataGridViewOutput.ColumnCount;
            string str = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewOutput.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOutput.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(saveFileDialogTask.FileName, str + Environment.NewLine);
                str = "";
            }
        }   
        private void ButtonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
