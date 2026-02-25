using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace AplikasiKeluhanPelanggan
{
    public partial class FrmKategori : Form
    {
        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );

        int idKategori;

        void TampilData()
        {
            try
            {
                conn.Open();
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM m_kategori_keluhan", conn);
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

        public FrmKategori()
        {
            InitializeComponent();
        }

        private void FrmKategori_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNamaKategori.Text == "" || txtDeskripsi.Text == "")
            {
                MessageBox.Show("Semua field wajib diisi!");
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO m_kategori_keluhan (nama_kategori, deskripsi) VALUES (?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNamaKategori.Text);
                cmd.Parameters.AddWithValue("@desk", txtDeskripsi.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil disimpan");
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

                idKategori = Convert.ToInt32(row.Cells["id_kategori"].Value);

                txtNamaKategori.Text = row.Cells["nama_kategori"].Value.ToString();
                txtDeskripsi.Text = row.Cells["deskripsi"].Value.ToString();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "UPDATE m_kategori_keluhan SET nama_kategori=?, deskripsi=? WHERE id_kategori=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNamaKategori.Text);
                cmd.Parameters.AddWithValue("@desk", txtDeskripsi.Text);
                cmd.Parameters.AddWithValue("@id", idKategori);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil diubah");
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
                DialogResult result = MessageBox.Show(
                    "Yakin ingin menghapus data ini?",
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    conn.Open();

                    string query = "DELETE FROM m_kategori_keluhan WHERE id_kategori=?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idKategori);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Data berhasil dihapus");
                    TampilData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNamaKategori.Clear();
            txtDeskripsi.Clear();
            idKategori = 0;
        }
    }
}
