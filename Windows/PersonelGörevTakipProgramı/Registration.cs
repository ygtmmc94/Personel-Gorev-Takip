using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelGörevTakipProgramı
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        PTSDBConnect db = new PTSDBConnect();

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox3.Text != string.Empty || textBox2.Text != string.Empty || textBox1.Text != string.Empty)
            {
                if (textBox2.Text == textBox3.Text)
                {

                    var userExist = db.Users.ToList();
                    var userExistResult = false;
                    foreach (var item in userExist)
                    {
                        if (item.username==textBox1.Text)
                        {
                            userExistResult = true;
                        }
                    }
                    if (userExistResult==true)
                    {
                        
                        MessageBox.Show("Bu kullanıcı ismi zaten kullanılmış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        User user = new User();
                        user.username = textBox1.Text;
                        user.password = textBox2.Text;
                        user.phone = textBox4.Text;
                        user.email = textBox5.Text;
                        user.RoleId = 1;
                        db.Users.Add(user);
                        db.SaveChanges();
                        
                        MessageBox.Show("Hesap Oluşturuldu.Giriş Yapabilirsiniz", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Login login = new Login();
                        login.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("girilen şifreler farklıdır. ", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Lütfen tüm verileri doğru giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
