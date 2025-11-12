using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // Определение коллекции List<Student>
        List<Student> studGroup = new List<Student>();

        // Конструктор
        public Form1()
        {
            InitializeComponent();
            LoadStudentData();
        }

        // Метод загрузки данных
        private void LoadStudentData()
        {
            // Заполнение данных в коллекцию
            studGroup.Add(new Student(111, "Иванов Саша"));
            studGroup.Add(new Student(222, "Петров Витя"));
            studGroup.Add(new Student(333, "Васильева Юля"));
            studGroup.Add(new Student(444, "Гришин Костя"));

            // Привязка ListBox к коллекции
            listBox1.DisplayMember = "Name";
            listBox1.ValueMember = "ID";
            listBox1.DataSource = studGroup;

            // Выбор первой строки
            if (studGroup.Count > 0)
            {
                listBox1.SelectedIndex = 0;
            }
        }

        // Обработчик события выбора элемента в listBox1
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Student selectedStudent = (Student)listBox1.SelectedItem;
            if (selectedStudent != null)
            {
                // Вывод ID студента в labelID
                label1.Text = $"ID студента: {selectedStudent.ID}";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

    // Класс Student
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public Student(int id, string name)
        {
            ID = id;
            Name = name;
        }
    }
}
        
    

