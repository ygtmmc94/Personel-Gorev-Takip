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
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        PTSDBConnect db = new PTSDBConnect();

        public string userInfo
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }

        private User FindCurrentUser()
        {
            var list = db.Users.ToList();
            User user = new User();
            foreach (var item in list)
            {
                if (item.username == label1.Text)
                {
                    user = item;
                }
            }
            return user;
        }


        private void Main_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'personelGörevTakipDBDataSet1.Duty' table. You can move, or remove it, as needed.
            this.dutyTableAdapter1.Fill(this.personelGörevTakipDBDataSet1.Duty);
            // TODO: This line of code loads data into the 'personelGörevTakipDBDataSet.Duty' table. You can move, or remove it, as needed.
            this.dutyTableAdapter.Fill(this.personelGörevTakipDBDataSet.Duty);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var user = FindCurrentUser();

            if (user.RoleId == 1)
            {
                NewDuty n = new NewDuty();

                n.Focus();
                n.ShowDialog();
            }
            else
            {
                MessageBox.Show("Bu İşlemi yapmaya yetkili değilsiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var user = FindCurrentUser();

            if (dataGridView1.SelectedRows == null)
            {
                MessageBox.Show("Lütfen görev tablasundan geri bildirim yapmak istediğiniz görevi seçiniz!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (dataGridView1.CurrentRow.Cells[1].Value.ToString() == user.username)
                {
                    var u = new UpdateDuty();
                    var k = dataGridView1.CurrentRow.Cells[0].Value;
                    u.UpdatedDutyId = Convert.ToInt32(k);
                    u.Focus();
                    u.ShowDialog();
                    
                }
                else
                {
                    MessageBox.Show("Bu görevde geri bildirim için yetkili değilsiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}
