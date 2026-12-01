using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VazhnikLN.Sprint6.Task6.V24.Lib
{
    public class DataService : ISprint6Task6V24
    {
        public string CollectTextFromFile(string path)
        {
            string line;
            string res = "";
            using (StreamReader sr = new StreamReader(path))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (line[i] == ' ' && i != line.Length)
                        {
                            res = res + " ";
                            break;
                        }
                        res = res + line[i];

                    }
                }
            }
            string resnew = res.TrimEnd(' '); 
            return resnew;
        }
    }
}
