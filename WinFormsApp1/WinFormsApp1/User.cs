using System.Windows.Forms;
namespace WinFormsApp1;
class User
{
    public string fio { get; set; }
    public string name { get; set; }
    public string gender { get; set; }
    public string language { get; set; }
    public User(string Fio, string Name, string Gender, string Language)
    {
        Fio = fio;
        Name = name;
        Gender = gender;
        Language = language;
    }
    public override string ToString()
    {
        return "fio: " + fio + "\n" +
         "name: " + name + "\n" + 
         "gender: " + gender + "\n" +
         "language: " + language;
    }
}