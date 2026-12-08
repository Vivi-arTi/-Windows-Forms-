using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _23._11.MyForms
{
    public partial class FormVizit : Form
    {
        public static string klientID;
        public FormVizit()
        {
            InitializeComponent();
        }

        private void FormVizit_Load(object sender, EventArgs e)
        {
            if (klientID == "")
            {
                MessageBox.Show("Не передан ID клиента!");
                return;
            }
            else
                label1.Text = klientID;

                DataTable dt = MyClassKlient.GetVizit(klientID);
            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns.Count > 0 )
            {
                dataGridView1.Columns[0].HeaderText = "Фамилия";
                dataGridView1.Columns[1].HeaderText = "Услуга";
                dataGridView1.Columns[2].HeaderText = "Дата и время";
            }
        }
    }
}
