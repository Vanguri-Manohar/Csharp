using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LoginPageDemo1
{
    public partial class Form2 : Form
    {
        private string _str1;

        public Form2(string str1)
        {
            InitializeComponent();
            _str1 = str1;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = $"welcome {_str1}";

            label1.Visible = true;

        }
    }
}
