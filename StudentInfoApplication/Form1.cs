using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentInfo s = new StudentInfo();

            s.ID = textBox1.Text;
            s.LastName = textBox2.Text;
            s.FirstName = textBox3.Text;

            listBox1.Items.Add(s.ID);
            listBox2.Items.Add(s.FirstName);
            listBox3.Items.Add(s.LastName);

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}
