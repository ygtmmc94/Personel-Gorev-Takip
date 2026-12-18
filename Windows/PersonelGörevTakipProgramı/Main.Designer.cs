
namespace PersonelGörevTakipProgramı
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dutyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.personelGörevTakipDBDataSet = new PersonelGörevTakipProgramı.PersonelGörevTakipDBDataSet();
            this.dutyTableAdapter = new PersonelGörevTakipProgramı.PersonelGörevTakipDBDataSetTableAdapters.DutyTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.personelGörevTakipDBDataSet1 = new PersonelGörevTakipProgramı.PersonelGörevTakipDBDataSet1();
            this.dutyBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dutyTableAdapter1 = new PersonelGörevTakipProgramı.PersonelGörevTakipDBDataSet1TableAdapters.DutyTableAdapter();
            this.ıdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.topicDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bodyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startingDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ısConfirmedDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.feedBackDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dutyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelGörevTakipDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelGörevTakipDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dutyBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ıdDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.topicDataGridViewTextBoxColumn,
            this.bodyDataGridViewTextBoxColumn,
            this.startingDateDataGridViewTextBoxColumn,
            this.endDateDataGridViewTextBoxColumn,
            this.ısConfirmedDataGridViewCheckBoxColumn,
            this.feedBackDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.dutyBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(23, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(844, 440);
            this.dataGridView1.TabIndex = 0;
            // 
            // dutyBindingSource
            // 
            this.dutyBindingSource.DataMember = "Duty";
            this.dutyBindingSource.DataSource = this.personelGörevTakipDBDataSet;
            // 
            // personelGörevTakipDBDataSet
            // 
            this.personelGörevTakipDBDataSet.DataSetName = "PersonelGörevTakipDBDataSet";
            this.personelGörevTakipDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dutyTableAdapter
            // 
            this.dutyTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(23, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(199, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Yeni Görev Hazırla";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(832, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(712, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Hoşgeldiniz Sayın;";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(640, 522);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(227, 23);
            this.button2.TabIndex = 4;
            this.button2.Text = "Görevin Hakkında Geri Bildirim Yap";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // personelGörevTakipDBDataSet1
            // 
            this.personelGörevTakipDBDataSet1.DataSetName = "PersonelGörevTakipDBDataSet1";
            this.personelGörevTakipDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dutyBindingSource1
            // 
            this.dutyBindingSource1.DataMember = "Duty";
            this.dutyBindingSource1.DataSource = this.personelGörevTakipDBDataSet1;
            // 
            // dutyTableAdapter1
            // 
            this.dutyTableAdapter1.ClearBeforeFill = true;
            // 
            // ıdDataGridViewTextBoxColumn
            // 
            this.ıdDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.ıdDataGridViewTextBoxColumn.HeaderText = "Id";
            this.ıdDataGridViewTextBoxColumn.Name = "ıdDataGridViewTextBoxColumn";
            this.ıdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // topicDataGridViewTextBoxColumn
            // 
            this.topicDataGridViewTextBoxColumn.DataPropertyName = "topic";
            this.topicDataGridViewTextBoxColumn.HeaderText = "topic";
            this.topicDataGridViewTextBoxColumn.Name = "topicDataGridViewTextBoxColumn";
            // 
            // bodyDataGridViewTextBoxColumn
            // 
            this.bodyDataGridViewTextBoxColumn.DataPropertyName = "body";
            this.bodyDataGridViewTextBoxColumn.HeaderText = "body";
            this.bodyDataGridViewTextBoxColumn.Name = "bodyDataGridViewTextBoxColumn";
            // 
            // startingDateDataGridViewTextBoxColumn
            // 
            this.startingDateDataGridViewTextBoxColumn.DataPropertyName = "startingDate";
            this.startingDateDataGridViewTextBoxColumn.HeaderText = "startingDate";
            this.startingDateDataGridViewTextBoxColumn.Name = "startingDateDataGridViewTextBoxColumn";
            // 
            // endDateDataGridViewTextBoxColumn
            // 
            this.endDateDataGridViewTextBoxColumn.DataPropertyName = "endDate";
            this.endDateDataGridViewTextBoxColumn.HeaderText = "endDate";
            this.endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
            // 
            // ısConfirmedDataGridViewCheckBoxColumn
            // 
            this.ısConfirmedDataGridViewCheckBoxColumn.DataPropertyName = "ısConfirmed";
            this.ısConfirmedDataGridViewCheckBoxColumn.HeaderText = "ısConfirmed";
            this.ısConfirmedDataGridViewCheckBoxColumn.Name = "ısConfirmedDataGridViewCheckBoxColumn";
            // 
            // feedBackDataGridViewTextBoxColumn
            // 
            this.feedBackDataGridViewTextBoxColumn.DataPropertyName = "FeedBack";
            this.feedBackDataGridViewTextBoxColumn.HeaderText = "FeedBack";
            this.feedBackDataGridViewTextBoxColumn.Name = "feedBackDataGridViewTextBoxColumn";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(909, 557);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dutyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelGörevTakipDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelGörevTakipDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dutyBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private PersonelGörevTakipDBDataSet personelGörevTakipDBDataSet;
        private System.Windows.Forms.BindingSource dutyBindingSource;
        private PersonelGörevTakipDBDataSetTableAdapters.DutyTableAdapter dutyTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private PersonelGörevTakipDBDataSet1 personelGörevTakipDBDataSet1;
        private System.Windows.Forms.BindingSource dutyBindingSource1;
        private PersonelGörevTakipDBDataSet1TableAdapters.DutyTableAdapter dutyTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ıdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn topicDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bodyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startingDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ısConfirmedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedBackDataGridViewTextBoxColumn;
    }
}