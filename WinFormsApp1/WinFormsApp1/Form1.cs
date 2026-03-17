using Microsoft.Office.Interop.Excel;
using System.Diagnostics;
using Npgsql;
namespace WinFormsApp1

{
    
    public partial class Form1 : Form
    {
        List<User> usersList = new List<User>();
        string fio;
        string city;
        string gender;
        string language;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connectDatabase();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string fio = textBox1.Text;
            string city = comboBox1.SelectedItem.ToString();
            string gender = "";
            if (radioButton1.Checked)
            {
                gender = radioButton1.Text;
            }
            if (radioButton2.Checked)
            {
                gender = radioButton2.Text;
            }
            string language = "";
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                language += checkedListBox1.CheckedItems[i].ToString() + "\n";
            }
            richTextBox1.AppendText(fio);
            richTextBox1.AppendText(city);
            richTextBox1.AppendText(gender);
            richTextBox1.AppendText(language);
            User newUser = new User(fio, city, gender, language);

            richTextBox1.Text = "";

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.ShowDialog();
            String filename = ofd.FileName;
            Microsoft.Office.Interop.Excel.Application ExcelObj = new
                Microsoft.Office.Interop.Excel.Application();
            ExcelObj.Visible = true;
            Workbook wb = ExcelObj.Workbooks.Open(filename, 0, false, 5, "", "", false, XlPlatform.xlWindows, "", true, false, 0, true, false, false);            
            Worksheet wsh = (Worksheet)wb.Sheets[1];
            wsh.Range["A1", "D1"].Merge();
            wsh.Range["A1"].Value = "Anketa users";
            wsh.Range["A1"].Font.Size=16;
            wsh.Range["A1"].Font.Bold=true;
            wsh.Range["A1"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
            wsh.Range["A3"].Value = "FIO:";
            wsh.Range["A4"].Value = "Gorod:";
            wsh.Range["A5"].Value = "Gender:";
            wsh.Range["A6"].Value = "Programmer Languages";
            wsh.Range["A3:A6"].Font.Bold = true;
            wsh.Range["B3", "D3"].Merge();
            wsh.Range["B3"].Value = fio;
            wsh.Range["B4", "D4"].Merge();
            wsh.Range["B4"].Value = city;
            wsh.Range["B5", "D5"].Merge();
            wsh.Range["B5"].Value = gender;
            wsh.Range["B6", "D8"].Merge();
            wsh.Range["B6"].Value = language;
            wsh.Range["B6"].WrapText = true;
            wsh.Range["A3:D8"].Borders.LineStyle = XlLineStyle.xlContinuous;
            wsh.Columns["A"].ColumnWidth = 25;
            wsh.Columns["B"].ColumnWidth = 20;
            wsh.Columns["C"].ColumnWidth = 20;
            wsh.Columns["D"].ColumnWidth = 20;
            wsh.Rows.AutoFit();
            wsh.Cells[1, 1] = fio;
            wsh.Cells[1, 2] = city;
            wsh.Cells[1, 3] = gender;
            wsh.Cells[1, 4] = language;
            wb.SaveAs(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\Ankets.xlsx");
            

        }

        private void connectDatabase()
        {

            NpgsqlConnection Connection = new NpgsqlConnection("server=localhost;port=5432;userid=postgres;password=postpass;database=0303db");

            try
            {
                Connection.Open();
                Debug.WriteLine("Connected successfully!");
                    }
            catch {
                Debug.WriteLine("cant connect to db");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
