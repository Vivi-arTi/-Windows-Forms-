using _23._11;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.IO;

namespace _23._11
{
    public partial class InsertFormKlient : Form
    {
        static public string edidId = "";
        private string _photo = "";
        public InsertFormKlient()
        {
            InitializeComponent();
            textBox1.KeyPress += OnlyDigitis;
            textBox2.KeyPress += OnlyDigitis;
            textBox3.KeyPress += OnlyDigitis;
            textBox5.KeyPress += OnlyDigit;

           // radioButton1.Checked = true;
        }

        private void OnlyDigitis(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ' ' && e.KeyChar != '-' ) 
            e.Handled = true;
        }
        private void OnlyDigit(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != '(' && e.KeyChar != ')' && e.KeyChar != '-'&& e.KeyChar != '+' ) 
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == ""|| textBox3.Text == ""|| textBox4.Text == ""|| textBox5.Text == "" ) 
            {
                MessageBox.Show("Поле не может быть пустым");
                return;
            }
            if ( radioButton1.Checked == false && radioButton2.Checked == false)
            {
                MessageBox.Show("Поле пол не может быть пустым");
                return;
            }
            string fam = textBox1.Text;
            string name = textBox2.Text;
            string otch = textBox3.Text;
            string email = textBox4.Text;
            string tel = textBox5.Text;
            string pol = radioButton1.Checked ? " м" : " ж";
            DateTime dr = dateTimePicker1.Value;
            string photo = _photo;
           
            if (!email.Contains("@"))
            {
                MessageBox.Show("НЕкорректная почта , нужна @!");
                return;
            }
           // MessageBox.Show("Режим: " + (edidId == "" ? "ДОБАВЛЕНИЕ" : "РЕДАКТИРОВАНИЕ. ID = " + edidId));
           
            

                if (edidId == "")
                {
                    // ДОБАВЛЕНИЕ (база сама даст ID)
                    int res = MyClassKlient.AddClient(fam, name, otch, email, tel, dr, pol, photo);
                    if (res > 0) { MessageBox.Show("Добавлено!"); this.Close(); }
                }
                else
                {
                    // РЕДАКТИРОВАНИЕ (используем editId)
                    int res = MyClassKlient.UpdateClient(edidId, fam, name, otch, email, tel, dr, pol, photo);
                    if (res > 0) { MessageBox.Show("Обновлено!"); edidId = ""; this.Close(); }
                }
            
        }

        private void InsertFormKlient_Load(object sender, EventArgs e)
        {

            MessageBox.Show("В форму пришел ID: '" + edidId + "'");
            if (edidId == "")
            {
                MessageBox.Show("Добаление клиента");
                label1.Text = "Режим: Добавление (ID будет присвоен автоматически)";

            }
            else
            {
                label1.Text = edidId;
            }
            LoadClientData();
        }

        private void LoadClientData()
        {

            DataTable dt = MyClassKlient.GetClient(edidId);
            if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    textBox1.Text = row["familiy"].ToString();
                    textBox2.Text = row["name"].ToString();
                    textBox3.Text = row["otchectvo"].ToString();
                    textBox4.Text = row["email"].ToString();
                    dateTimePicker1.Value = Convert.ToDateTime(row["dRogdenie"]);
                    textBox5.Text = row["tel"].ToString();
                    string pol = row["pol"].ToString();
                    {
                       if (pol == " м")
                        {
                            radioButton1.Checked = true;
                        }
                        else if (pol == " ж")
                        { radioButton2.Checked = true; }
                    }
                string putKfoto = row["foto"].ToString();
                if (putKfoto != "")
                {
                    //ЗДЕСЬ ПУТЬ
                    string pyt = Path.Combine(Application.StartupPath, "foto", putKfoto);

                    if (File.Exists(pyt))
                    {
                        using (Image img = Image.FromFile(pyt))
                        {
                            pictureBox1.Image = new Bitmap(img);
                        }
                            
                    }
                    else
                    {
                        string zactavka = Path.Combine(Application.StartupPath, "foto", "picture.png");

                        if (File.Exists(zactavka))
                        {
                            using (Image img = Image.FromFile(pyt))
                            {
                                pictureBox1.Image = new Bitmap(img);
                            }
                        }
                    }
                }
            }
            
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.png;*.bmp"; 

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _photo = ofd.SafeFileName;

                    // 2. Показываем картинку в PictureBox (используем полный путь)
                    using (Image img = Image.FromFile(ofd.FileName))
                    {
                        pictureBox1.Image = new Bitmap(img);
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

           
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
