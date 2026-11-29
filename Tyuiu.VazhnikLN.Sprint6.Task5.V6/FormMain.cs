using Tyuiu.VazhnikLN.Sprint6.Task5.V6.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task5.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask5V6.txt");
        private void Done_Click(object sender, EventArgs e)
        {
            dataGridView.ColumnCount = 2;
            dataGridView.Columns[0].Width = 20;
            dataGridView.Columns[1].Width = 50;
            this.chartFunc.ChartAreas[0].AxisX.Title = "Îñü X";
            this.chartFunc.ChartAreas[0].AxisY.Title = "Îñü Y";
            chartFunc.Series[0].Points.Clear();
            double[] mass = new double[ds.len];
            mass = ds.LoadFromDataFile(path);
            for (int i = 0; i < mass.Length; i++)
            {
                dataGridView.Rows.Add(Convert.ToString(i), Convert.ToString(mass[i]));
                chartFunc.Series[0].Points.AddXY(i, mass[i]);
            }
        }
        private void FileOpen_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }
    }
}
