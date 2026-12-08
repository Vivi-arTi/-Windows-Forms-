using _23._11.MyForms;
using Google.Protobuf.Collections;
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

namespace _23._11
{
    public partial class Klient : Form
    {
        public static string iid = "";

        public Klient()
        {
            InitializeComponent();
        }

        private void Klient_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Все");
            comboBox1.Items.Add(" м");
            comboBox1.Items.Add(" ж");

            comboBox2.Items.Add("По количеству посещений");
            comboBox2.Items.Add("Дате последнего посещения");
            comboBox2.Items.Add("По фамилии");
            comboBox2.Items.Add("Сброс");

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;


            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 3;


            MyClassKlient.ViewAll();
            label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string gender = "Все";
            if (comboBox1.SelectedItem != null)
                gender = comboBox1.SelectedItem.ToString();
            string poisk = textBox3.Text;

            string sort = "Сброс";
            if (comboBox2.SelectedItem != null)
                sort = comboBox2.SelectedItem.ToString();

            //  
            MyClassKlient.ViewStudent(gender, poisk, sort);
            dataGridView1.DataSource = MyClassKlient.dtKlient;
            MyClassKlient.ViewAll();
            label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";



            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "идентификатор";
                dataGridView1.Columns[1].HeaderText = "пол";
                dataGridView1.Columns[2].HeaderText = "имя";
                dataGridView1.Columns[3].HeaderText = "фамилия";
                dataGridView1.Columns[4].HeaderText = "отчество";
                dataGridView1.Columns[5].HeaderText = "дата рождения";
                dataGridView1.Columns[6].HeaderText = "телефон";
                dataGridView1.Columns[7].HeaderText = "электронная почта";
                dataGridView1.Columns[8].HeaderText = "дата добавления";
                dataGridView1.Columns[9].HeaderText = "дата последнего посещения";
                dataGridView1.Columns[10].HeaderText = "количество посещений";




                MyClassKlient.ViewAll();
                label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string gender = comboBox1.SelectedItem.ToString();
            string poisk = textBox3.Text;

            string sort = comboBox2.SelectedItem.ToString();

            //  
            MyClassKlient.ViewStudent(gender, poisk, sort);
            dataGridView1.DataSource = MyClassKlient.dtKlient;
            MyClassKlient.ViewAll();
            label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
        }





        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

            string gender = comboBox1.SelectedItem.ToString();
            string poisk = textBox3.Text;

            string sort = comboBox2.SelectedItem.ToString();

            //  
            MyClassKlient.ViewStudent(gender, poisk, sort);
            dataGridView1.DataSource = MyClassKlient.dtKlient;
            MyClassKlient.ViewAll();
            label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //
            MyClassKlient.ViewBirdesdser();
            //
            dataGridView1.DataSource = MyClassKlient.dtKlient;
            //
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "идентификатор";
                dataGridView1.Columns[1].HeaderText = "пол";
                dataGridView1.Columns[2].HeaderText = "имя";
                dataGridView1.Columns[3].HeaderText = "фамилия";
                dataGridView1.Columns[4].HeaderText = "отчество";
                dataGridView1.Columns[5].HeaderText = "дата рождения";
                dataGridView1.Columns[6].HeaderText = "телефон";
                dataGridView1.Columns[7].HeaderText = "электронная почта";
                dataGridView1.Columns[8].HeaderText = "дата добавления";
                dataGridView1.Columns[9].HeaderText = "дата последнего посещения";
                dataGridView1.Columns[10].HeaderText = "количество посещений";



                //
                MyClassKlient.ViewAll();
                label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
            }
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                iid = dataGridView1.CurrentRow.Cells["id_client"].Value.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (iid == "")
            {
                MessageBox.Show("Сначала выберите клиента в таблице!");
                return;
            }

            int vizit = MyClassKlient.ChekVizit(iid);
            if (vizit > 0)
            {
                MessageBox.Show("Удаление запрещено! У клиента есть " + vizit + " посещений");
                return;
            }

            // Была ошибка базы, выходим
            if (vizit == -1)
            {
                return;
            }

            DialogResult rez = MessageBox.Show("Удалить клиента с номером " + iid + "?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rez == DialogResult.Yes)
            {
                int r = MyClassKlient.DeleteClient(iid);

                if (r > 0)
                {
                    MessageBox.Show("Клиент удален!");
                    iid = "";
                }


                string gender = "Все";
                if (comboBox1.SelectedItem != null)
                    gender = comboBox1.SelectedItem.ToString();
                string poisk = textBox3.Text;

                string sort = "Сброс";
                if (comboBox2.SelectedItem != null)
                    sort = comboBox2.SelectedItem.ToString();

                //  
                MyClassKlient.ViewStudent(gender, poisk, sort);
                dataGridView1.DataSource = MyClassKlient.dtKlient;
                MyClassKlient.ViewAll();
                label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";



                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns[0].HeaderText = "идентификатор";
                    dataGridView1.Columns[1].HeaderText = "пол";
                    dataGridView1.Columns[2].HeaderText = "имя";
                    dataGridView1.Columns[3].HeaderText = "фамилия";
                    dataGridView1.Columns[4].HeaderText = "отчество";
                    dataGridView1.Columns[5].HeaderText = "дата рождения";
                    dataGridView1.Columns[6].HeaderText = "телефон";
                    dataGridView1.Columns[7].HeaderText = "электронная почта";
                    dataGridView1.Columns[8].HeaderText = "дата добавления";
                    dataGridView1.Columns[9].HeaderText = "дата последнего посещения";
                    dataGridView1.Columns[10].HeaderText = "количество посещений";




                    MyClassKlient.ViewAll();
                    label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
                }

            }

        }





        private void buttonEDIT_Click(object sender, EventArgs e)
        {
            if (iid == "") 
            {
                MessageBox.Show("Выберите клиента!"); 
                return; 
            }

            InsertFormKlient.edidId = iid; // Передаем ID = режим редактирования
            InsertFormKlient f = new InsertFormKlient();
            f.ShowDialog();

            obch();
        }

        private void button5ADD_Click(object sender, EventArgs e)
        {
            InsertFormKlient.edidId = "";
            InsertFormKlient fr = new InsertFormKlient();
            fr.ShowDialog();
            obch();
        }

        public void obch()
        {



            string gender = "Все";
            if (comboBox1.SelectedItem != null)
                gender = comboBox1.SelectedItem.ToString();
            string poisk = textBox3.Text;

            string sort = "Сброс";
            if (comboBox2.SelectedItem != null)
                sort = comboBox2.SelectedItem.ToString();

            //  
            MyClassKlient.ViewStudent(gender, poisk, sort);
            dataGridView1.DataSource = MyClassKlient.dtKlient;
            MyClassKlient.ViewAll();
            label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";



            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "идентификатор";
                dataGridView1.Columns[1].HeaderText = "пол";
                dataGridView1.Columns[2].HeaderText = "имя";
                dataGridView1.Columns[3].HeaderText = "фамилия";
                dataGridView1.Columns[4].HeaderText = "отчество";
                dataGridView1.Columns[5].HeaderText = "дата рождения";
                dataGridView1.Columns[6].HeaderText = "телефон";
                dataGridView1.Columns[7].HeaderText = "электронная почта";
                dataGridView1.Columns[8].HeaderText = "дата добавления";
                dataGridView1.Columns[9].HeaderText = "дата последнего посещения";
                dataGridView1.Columns[10].HeaderText = "количество посещений";




                MyClassKlient.ViewAll();
                label1.Text = $"Показано: {MyClassKlient.dtKlient.Rows.Count} из {MyClassKlient.ViewAll()}";
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (iid == "")
            {
                MessageBox.Show("Выберите клиента в таблице!");
                return;
            }

            
            FormVizit.klientID = iid;

            // 3. Открываем модально (по заданию)
            FormVizit f = new FormVizit();
            f.ShowDialog();
        }
    }
}
