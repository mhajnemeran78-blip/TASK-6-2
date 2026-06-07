using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        Store s = new Store();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvItems.DataSource = s.ReadItemsTable();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Item item = new Item(txtName.Text,txtDescription.Text,int.Parse(txtPrice.Text));
            dgvItems.DataSource = s.AddItem(item);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            dgvItems.DataSource = s.DeleteItem(int.Parse(txtCode.Text));

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
