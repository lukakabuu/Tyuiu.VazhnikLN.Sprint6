using System.Net.WebSockets;
using Tyuiu.VazhnikLN.Sprint6.Task4.V28.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task4.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void Done_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int startstep = Convert.ToInt16(StartInputTextBox.Text);
                int stopstep = Convert.ToInt16(StopInputTextBox.Text);
                int len = stopstep - startstep + 1;
                double[] mass = ds.GetMassFunction(startstep, stopstep);
                this.chartFunc.Titles.Add("График функции");
                this.chartFunc.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunc.ChartAreas[0].AxisY.Title = "Ось Y";
                OutputTextBox.Text = "";
                chartFunc.Series[0].Points.Clear();
                for (int i = 0; i < len; i++)
                {
                    this.chartFunc.Series[0].Points.AddXY(startstep, mass[i]);
                    OutputTextBox.AppendText(mass[i] + Environment.NewLine);
                    startstep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                string pass = Path.Combine(Path.GetTempPath(), "OutPutFileTask4.txt");
                File.WriteAllText(pass, OutputTextBox.Text);
                DialogResult dialogresult = MessageBox.Show($"Файл успешно сохранен по пути: {pass} !\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogresult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = pass;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Произошла ошибка при сохранении файла!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
