namespace SafeKoltsegek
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            chefname = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtosszeg = new TextBox();
            txtmegjegyzes = new TextBox();
            cmdKategoria = new ComboBox();
            txtdatum = new DateTimePicker();
            btnHozzaadas = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 222);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 262);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "Séf neve";
            // 
            // chefname
            // 
            chefname.Location = new Point(151, 259);
            chefname.Name = "chefname";
            chefname.Size = new Size(100, 23);
            chefname.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 298);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 3;
            label2.Text = "Dátum";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 334);
            label3.Name = "label3";
            label3.Size = new Size(84, 15);
            label3.TabIndex = 4;
            label3.Text = "Költség Típusa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 368);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 5;
            label4.Text = "Összeg";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 403);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 6;
            label5.Text = "Megjegyzés";
            // 
            // txtosszeg
            // 
            txtosszeg.Location = new Point(151, 365);
            txtosszeg.Name = "txtosszeg";
            txtosszeg.Size = new Size(100, 23);
            txtosszeg.TabIndex = 9;
            // 
            // txtmegjegyzes
            // 
            txtmegjegyzes.Location = new Point(151, 400);
            txtmegjegyzes.Name = "txtmegjegyzes";
            txtmegjegyzes.Size = new Size(100, 23);
            txtmegjegyzes.TabIndex = 10;
            // 
            // cmdKategoria
            // 
            cmdKategoria.FormattingEnabled = true;
            cmdKategoria.Location = new Point(151, 331);
            cmdKategoria.Name = "cmdKategoria";
            cmdKategoria.Size = new Size(121, 23);
            cmdKategoria.TabIndex = 11;
            // 
            // txtdatum
            // 
            txtdatum.Location = new Point(151, 292);
            txtdatum.Name = "txtdatum";
            txtdatum.Size = new Size(200, 23);
            txtdatum.TabIndex = 12;
            // 
            // btnHozzaadas
            // 
            btnHozzaadas.BackColor = SystemColors.HotTrack;
            btnHozzaadas.ForeColor = SystemColors.ControlLight;
            btnHozzaadas.Location = new Point(337, 383);
            btnHozzaadas.Name = "btnHozzaadas";
            btnHozzaadas.Size = new Size(102, 34);
            btnHozzaadas.TabIndex = 13;
            btnHozzaadas.Text = "Hozzáadás";
            btnHozzaadas.UseVisualStyleBackColor = false;
            btnHozzaadas.Click += btnHozzaadas_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHozzaadas);
            Controls.Add(txtdatum);
            Controls.Add(cmdKategoria);
            Controls.Add(txtmegjegyzes);
            Controls.Add(txtosszeg);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(chefname);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox chefname;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtosszeg;
        private TextBox txtmegjegyzes;
        private ComboBox cmdKategoria;
        private DateTimePicker txtdatum;
        private Button btnHozzaadas;
    }
}
