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
    public partial class UpdateDuty : Form
    {
        public UpdateDuty()
        {
            InitializeComponent();
        }
        PTSDBConnect db = new PTSDBConnect();

        public int UpdatedDutyId { get; set; }

        private void UpdateDuty_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var duty = db.Duties.Find(UpdatedDutyId);
            if (checkBox1.Checked)
                duty.ısConfirmed = true;
            if (richTextBox1.Text==null)
            {
                duty.FeedBack = DateTime.Now.ToString();
            }
            else
            {
                duty.FeedBack = richTextBox1.Text+DateTime.Now.ToString();
            }
            db.Entry(duty).State =System.Data.Entity.EntityState.Modified;
            db.SaveChanges();
            
            var openForm = Application.OpenForms.Cast<Form>().FirstOrDefault(x => x.Name == "Main");
            if (openForm != null)
                openForm.Dispose();
            var m = new Main();
            m.Focus();
            m.Show();
            this.Dispose();
        }
    }
}
