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
    public partial class FrmPetugas : Form
    {

        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );

        int idPetugas;

        void TampilData()
        {
            try
            {
                conn.Open();
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM m_petugas", conn);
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

        public FrmPetugas()
        {
            InitializeComponent();
        }

        private void FrmPetugas_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNamaPetugas.Text == "" || txtJabatan.Text == "" || txtTelp.Text == "")
            {
                MessageBox.Show("Semua field wajib diisi!");
                return;
            }

            try
            {
                conn.Open();

                string query = "INSERT INTO m_petugas (nama_petugas, jabatan, no_telp) VALUES (?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNamaPetugas.Text);
                cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text);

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

                idPetugas = Convert.ToInt32(row.Cells["id_petugas"].Value);

                txtNamaPetugas.Text = row.Cells["nama_petugas"].Value.ToString();
                txtJabatan.Text = row.Cells["jabatan"].Value.ToString();
                txtTelp.Text = row.Cells["no_telp"].Value.ToString();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "UPDATE m_petugas SET nama_petugas=?, jabatan=?, no_telp=? WHERE id_petugas=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNamaPetugas.Text);
                cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text);
                cmd.Parameters.AddWithValue("@id", idPetugas);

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

                    string query = "DELETE FROM m_petugas WHERE id_petugas=?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPetugas);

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
            txtNamaPetugas.Clear();
            txtJabatan.Clear();
            txtTelp.Clear();
            idPetugas = 0;
        }
    }
}
