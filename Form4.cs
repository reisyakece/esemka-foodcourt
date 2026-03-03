using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belajar_winform
{
    public partial class Form4 : Form
    {
        EsemkaFoodcourtEntities esemka = new EsemkaFoodcourtEntities();

        public Form4()
        { 
            InitializeComponent();
        }

        private void DisableState()
        {
            textBox2.Enabled=false;
            textBox3.Enabled=false;
            textBox4.Enabled=false;
            textBox5.Enabled=false;
            textBox6.Enabled=false;
            button1.Enabled=true;
            button2.Enabled=true;
            button3.Enabled=true;
            button4.Enabled=false;
            button5.Enabled=false;
            textBox2.Text="";
            textBox3.Text="";
            textBox4.Text="";
            textBox5.Text="";
            textBox6.Text="";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Enabled=true;
            textBox3.Enabled=true;
            textBox4.Enabled=true;
            textBox5.Enabled=true;
            textBox6.Enabled=true;
            button1.Enabled=false;
            button2.Enabled=false;
            button3.Enabled=false;
            button4.Enabled=true;
            button5.Enabled=true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DisableState();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            usersBindingSource.DataSource = esemka.Users.ToList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var fistName = textBox2.Text;
            var lastName = textBox3.Text;
            var email = textBox4.Text;
            var password = textBox5.Text;
            var phone = textBox6.Text;
            var datejoin = DateTime.Now;
            var rolemember = 2;
            
            if (fistName == ""  || lastName == "" || email == "" || password == "" || phone == "")
            {
                MessageBox.Show("seluruh data harus di isi");return;
            }
            //MessageBox.Show($"{fistName},{lastName},{Email},{password},{phone}");

            var user = new Users()
            {
                FirstName = fistName,
                LastName = lastName,
                Email = email,
                Password = password,
                PhoneNumber = phone,
                DateJoined = datejoin,
                RoleID  = rolemember,
            };
            esemka.Users.Add(user);
            esemka.SaveChanges();
            MessageBox.Show("data berhasil di simpan");
            usersBindingSource.DataSource = esemka.Users.ToList();
            DisableState();




        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            usersBindingSource.DataSource = esemka.Users.ToList();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Users user)
            {
                if(e.ColumnIndex == memberSince.Index)
                {
                    var dateJoin = user.DateJoined.Year;
                    var tahunH = DateTime.Now.Year;
                    var lamawaktu = tahunH - dateJoin;
                    e.Value =  $"{user.DateJoined:dd/MM/yyyy} ({lamawaktu} year(S))";
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Users user)
            {
                textBox2.Text = user.FirstName;
                textBox3.Text = user.LastName;
                textBox4.Text = user.Email;
                textBox5.Text = user.Password;
                textBox6.Text = user.PhoneNumber;
            }
        }
    }
}
  