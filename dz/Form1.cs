using dz.classes;

namespace dz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Student student = new Student("Rozhenko Oleksandr", 16, "0994525252", "Computer Science", "Tech University123");
            student.ShowInfo();
        }

    }
}
