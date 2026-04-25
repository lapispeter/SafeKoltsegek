using System.Data;
using System.IO;
using System.Windows.Forms;


namespace SafeKoltsegek
{
    public partial class Form1 : Form
    {
        private DataTable LoadcsvToTable(string path)
        {
            DataTable table = new DataTable();
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                return table;
            }

            var headers = lines[0].Split(';');
            foreach (var header in headers)
            {
                table.Columns.Add(header);
            }
            for (int i = 1; i < lines.Length; i++)
            {

                var values = lines[i].Split(';');

                table.Rows.Add(values);
            }
            return table;
        }


        private void SaveTableToCsv(DataTable table, string path)
        {
            List<string> lines = new List<string>();

            string header = "";

            for (int i = 0; i < table.Columns.Count; i++)
            {
                header += table.Columns[i].ColumnName;

                if (i < table.Columns.Count - 1)
                {
                    header += ";";
                }
            }

            lines.Add(header);

            foreach (DataRow row in table.Rows)
            {
                string line = "";

                for (int i = 0; i < table.Columns.Count; i++)
                {
                    line += row[i].ToString();

                    if (i < table.Columns.Count - 1)
                    {
                        line += ";";
                    }
                }

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string csvPath = "chef_koltsegek_2024.csv";
            DataTable dataTable = LoadcsvToTable(csvPath);
            dataGridView1.DataSource = dataTable;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.Columns[0].HeaderText = "Azonosító";
            dataGridView1.Columns[1].HeaderText = "Séf neve";
            dataGridView1.Columns[2].HeaderText = "Költség Dátuma";
            dataGridView1.Columns[3].HeaderText = "Költség Típusa";
            dataGridView1.Columns[4].HeaderText = "Költségsszege";
            dataGridView1.Columns[5].HeaderText = "Megjegyzés";

            cmdKategoria.Items.Add("Accomodation");
            cmdKategoria.Items.Add("Equipment");
            cmdKategoria.Items.Add("Travel");
            cmdKategoria.Items.Add("Ingrediens");
            cmdKategoria.Items.Add("Other");

            cmdKategoria.SelectedIndex = 0;

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnHozzaadas_Click_1(object sender, EventArgs e)
        {
            if (chefname.Text == "")
            {
                MessageBox.Show("A séf neve nem lehet üres!");
                return;
            }

            int osszegSzam;

            if (!int.TryParse(txtosszeg.Text, out osszegSzam))
            {
                MessageBox.Show("Az összeg csak szám lehet!");
                return;
            }

            string sefNev = chefname.Text;
            DateTime datum = txtdatum.Value;
            string kategoria = cmdKategoria.Text;
            string osszeg = txtosszeg.Text;
            string megjegyzes = txtmegjegyzes.Text;

            DataTable table = (DataTable)dataGridView1.DataSource;
            int ujId = table.Rows.Count + 1;
            table.Rows.Add(ujId, sefNev, datum.ToString("yyyy-MM-dd"), kategoria, osszeg, megjegyzes);

            SaveTableToCsv(table, "chef_koltsegek_2024.csv");

            chefname.Text = "";
            txtdatum.Value = DateTime.Now;
            cmdKategoria.SelectedIndex = 0;
            txtosszeg.Text = "";
            txtmegjegyzes.Text = "";

            chefname.Focus();
        }


        private void Form1_Shown(object sender, EventArgs e)
        {
            chefname.Focus();
        }

        private void cmdKategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

 
    
    }
}

    
