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
    public partial class FrmPelanggan : Form
    {
        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );
        int idPelanggan;

        void ResetForm()
        {
            txtNama.Clear();
            txtAlamat.Clear();
            txtTelp.Clear();
            txtEmail.Clear();
            idPelanggan = 0;
        }
        void TampilData()
        {
            try
            {
                conn.Open();
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM m_pelanggan", conn);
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

        public FrmPelanggan()
        {
            InitializeComponent();
        }

        private void FrmPelanggan_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtNama.Text == "" || txtAlamat.Text == "" || txtTelp.Text == "" || txtEmail.Text == "")
                {
                    MessageBox.Show("Semua field wajib diisi!");
                    return;
                }

                conn.Open();

                string query = "INSERT INTO m_pelanggan (nama_pelanggan, alamat, no_telp, email) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);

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

                idPelanggan = Convert.ToInt32(row.Cells["id_pelanggan"].Value);

                txtNama.Text = row.Cells["nama_pelanggan"].Value.ToString();
                txtAlamat.Text = row.Cells["alamat"].Value.ToString();
                txtTelp.Text = row.Cells["no_telp"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "UPDATE m_pelanggan SET nama_pelanggan=?, alamat=?, no_telp=?, email=? WHERE id_pelanggan=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@id", idPelanggan);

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

                    string query = "DELETE FROM m_pelanggan WHERE id_pelanggan=?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPelanggan);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Data berhasil dihapus");

                    TampilData();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
