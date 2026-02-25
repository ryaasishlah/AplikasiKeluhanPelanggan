using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace AplikasiKeluhanPelanggan
{
    public partial class FrmTicket : Form
    {
        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );

        int idTicket;

        public FrmTicket()
        {
            InitializeComponent();
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            LoadCombo();

            cmbStatus.Items.Add("Open");
            cmbStatus.Items.Add("Proses");
            cmbStatus.Items.Add("Selesai");

            TampilData();
        }

        void LoadCombo()
        {
            try
            {
                conn.Open();

                // Pelanggan
                OleDbDataAdapter daPelanggan = new OleDbDataAdapter(
                    "SELECT id_pelanggan, nama_pelanggan FROM m_pelanggan", conn);
                DataTable dtPelanggan = new DataTable();
                daPelanggan.Fill(dtPelanggan);
                cmbPelanggan1.DataSource = dtPelanggan;
                cmbPelanggan1.DisplayMember = "nama_pelanggan";
                cmbPelanggan1.ValueMember = "id_pelanggan";

                // Kategori
                OleDbDataAdapter daKategori = new OleDbDataAdapter(
                    "SELECT id_kategori, nama_kategori FROM m_kategori_keluhan", conn);
                DataTable dtKategori = new DataTable();
                daKategori.Fill(dtKategori);
                cmbKategori.DataSource = dtKategori;
                cmbKategori.DisplayMember = "nama_kategori";
                cmbKategori.ValueMember = "id_kategori";

                // Petugas
                OleDbDataAdapter daPetugas = new OleDbDataAdapter(
                    "SELECT id_petugas, nama_petugas FROM m_petugas", conn);
                DataTable dtPetugas = new DataTable();
                daPetugas.Fill(dtPetugas);
                cmbPetugas.DataSource = dtPetugas;
                cmbPetugas.DisplayMember = "nama_petugas";
                cmbPetugas.ValueMember = "id_petugas";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        void TampilData()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT t.id_ticket, t.tanggal, p.nama_pelanggan, k.nama_kategori, pt.nama_petugas, t.keluhan, t.status " +
                    "FROM ((t_ticket_keluhan t " +
                    "INNER JOIN m_pelanggan p ON t.id_pelanggan = p.id_pelanggan) " +
                    "INNER JOIN m_kategori_keluhan k ON t.id_kategori = k.id_kategori) " +
                    "INNER JOIN m_petugas pt ON t.id_petugas = pt.id_petugas",
                    conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtKeluhan.Text == "" || cmbStatus.Text == "")
                {
                    MessageBox.Show("Data belum lengkap!");
                    return;
                }

                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "INSERT INTO t_ticket_keluhan (tanggal, id_pelanggan, id_kategori, id_petugas, keluhan, status) " +
                    "VALUES (?, ?, ?, ?, ?, ?)", conn);

                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpTanggal.Value;
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbPelanggan1.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbKategori.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbPetugas.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.LongVarChar).Value = txtKeluhan.Text;
                cmd.Parameters.Add("?", OleDbType.VarChar).Value = cmbStatus.Text;

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Ticket berhasil disimpan!");
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                idTicket = Convert.ToInt32(row.Cells[0].Value);
                dtpTanggal.Value = Convert.ToDateTime(row.Cells[1].Value);
                cmbPelanggan1.Text = row.Cells[2].Value.ToString();
                cmbKategori.Text = row.Cells[3].Value.ToString();
                cmbPetugas.Text = row.Cells[4].Value.ToString();
                txtKeluhan.Text = row.Cells[5].Value.ToString();
                cmbStatus.Text = row.Cells[6].Value.ToString();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "UPDATE t_ticket_keluhan SET tanggal=?, id_pelanggan=?, id_kategori=?, id_petugas=?, keluhan=?, status=? WHERE id_ticket=?",
                    conn);

                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpTanggal.Value;
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbPelanggan1.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbKategori.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbPetugas.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.LongVarChar).Value = txtKeluhan.Text;
                cmd.Parameters.Add("?", OleDbType.VarChar).Value = cmbStatus.Text;
                cmd.Parameters.Add("?", OleDbType.Integer).Value = idTicket;

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil diubah!");
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "DELETE FROM t_ticket_keluhan WHERE id_ticket=?",
                    conn);

                cmd.Parameters.Add("?", OleDbType.Integer).Value = idTicket;

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil dihapus!");
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dtpTanggal.Value = DateTime.Now;
            cmbPelanggan1.SelectedIndex = 0;
            cmbKategori.SelectedIndex = 0;
            cmbPetugas.SelectedIndex = 0;
            txtKeluhan.Clear();
            cmbStatus.SelectedIndex = -1;
        }
    }
}