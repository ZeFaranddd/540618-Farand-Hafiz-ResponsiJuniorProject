namespace Responsi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            comboBox2 = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            LK = new Label();
            label6 = new Label();
            groupBox2 = new GroupBox();
            label10 = new Label();
            label9 = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(157, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(143, 25);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(157, 58);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(143, 25);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.FlatStyle = FlatStyle.System;
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Location = new Point(33, 117);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(730, 141);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(157, 96);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(143, 25);
            comboBox2.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 101);
            label3.Name = "label3";
            label3.Size = new Size(129, 15);
            label3.TabIndex = 4;
            label3.Text = "Status Proyek                :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 63);
            label2.Name = "label2";
            label2.Size = new Size(129, 15);
            label2.TabIndex = 3;
            label2.Text = "Pilih Proyek                   :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 2;
            label1.Text = "Nama Developer           :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Script MT Bold", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(263, 19);
            label4.Name = "label4";
            label4.Size = new Size(98, 38);
            label4.TabIndex = 6;
            label4.Text = "Lacak";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Script MT Bold", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 192, 0);
            label5.Location = new Point(356, 31);
            label5.Name = "label5";
            label5.Size = new Size(140, 38);
            label5.TabIndex = 7;
            label5.Text = "Kembang";
            // 
            // LK
            // 
            LK.AutoSize = true;
            LK.Font = new Font("Snap ITC", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LK.ForeColor = Color.Lime;
            LK.Location = new Point(39, 31);
            LK.Name = "LK";
            LK.Size = new Size(102, 63);
            LK.TabIndex = 9;
            LK.Text = "LK";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(263, 75);
            label6.Name = "label6";
            label6.Size = new Size(234, 19);
            label6.TabIndex = 6;
            label6.Text = "Developer Team Performance Tracker";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox2.Location = new Point(33, 274);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(730, 115);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(239, 71);
            label10.Name = "label10";
            label10.Size = new Size(164, 15);
            label10.TabIndex = 10;
            label10.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(239, 33);
            label9.Name = "label9";
            label9.Size = new Size(164, 15);
            label9.TabIndex = 9;
            label9.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(157, 66);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(76, 25);
            textBox3.TabIndex = 8;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(157, 28);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(76, 25);
            textBox2.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(8, 71);
            label7.Name = "label7";
            label7.Size = new Size(123, 15);
            label7.TabIndex = 7;
            label7.Text = "Jumlah Bug                 :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(8, 33);
            label8.Name = "label8";
            label8.Size = new Size(123, 15);
            label8.TabIndex = 6;
            label8.Text = "Fitur Selesai                 :";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(33, 407);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(130, 32);
            btnInsert.TabIndex = 11;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(231, 407);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 32);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(442, 407);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 32);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(633, 407);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 32);
            btnLoad.TabIndex = 14;
            btnLoad.Text = "LOAD";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox3.Location = new Point(33, 445);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(730, 234);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "DATA PERFORMA TEAM";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(8, 24);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(716, 192);
            dataGridView1.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 704);
            Controls.Add(groupBox3);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(groupBox2);
            Controls.Add(label6);
            Controls.Add(LK);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private Label label1;
        private ComboBox comboBox2;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label LK;
        private Label label6;
        private GroupBox groupBox2;
        private Label label9;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label7;
        private Label label8;
        private Label label10;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
    }
}
