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
    public partial class NewDuty : Form
    {
        public NewDuty()
        {
            InitializeComponent();
        }

        PTSDBConnect db = new PTSDBConnect();


        private void NewDuty_Load(object sender, EventArgs e)
        {
            var userlist = db.Users.Select(q => q.username).ToArray();


            comboBox1.Items.AddRange(userlist);
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var duty = new Duty();
            duty.topic = textBox1.Text;
            duty.body = richTextBox1.Text;
            duty.startingDate = dateTimePicker1.Value;
            duty.endDate = dateTimePicker2.Value;
            duty.name = comboBox1.SelectedItem.ToString();
            duty.ısConfirmed = false;
            db.Duties.Add(duty);
            db.SaveChanges();
            this.Hide();
            Main m = new Main();
            m.Show();
        }
    }
}
