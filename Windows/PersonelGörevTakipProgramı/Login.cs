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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        PTSDBConnect db = new PTSDBConnect();

        private void button2_Click(object sender, EventArgs e)
        {

            if (textBox1.Text != string.Empty || textBox2.Text != string.Empty)
            {
                var userExist = db.Users.ToList();
                var userExistResult = false;
                foreach (var item in userExist)
                {
                    if (item.username == textBox1.Text)
                    {
                        userExistResult = true;
                    }
                    if (userExistResult)
                    {
                        if (item.password == textBox2.Text)
                        {
                            
                            Main m = new Main();
                            m.userInfo = item.username;
                            m.ShowDialog();
                            this.Dispose();
                        }
                        else
                        {
                            MessageBox.Show("Parola Yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
                if (userExistResult == false)
                {

                    MessageBox.Show("Kullanıcı İsmi Yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registration r = new Registration();
            r.ShowDialog();
        }
    }
}
