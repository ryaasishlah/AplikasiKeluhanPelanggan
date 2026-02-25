using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplikasiKeluhanPelanggan
{
    public partial class FrmLaporan : Form
    {
        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );

        public FrmLaporan()
        {
            InitializeComponent();
        }

        private void FrmLaporan_Load(object sender, EventArgs e)
        {
            cmbFilterStatus.Items.Add("Open");
            cmbFilterStatus.Items.Add("Proses");
            cmbFilterStatus.Items.Add("Selesai");
        }

        private void btnTampilkan_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilterStatus.Text == "")
                {
                    MessageBox.Show("Pilih status dulu!");
                    return;
                }

                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT t.id_ticket, t.tanggal, p.nama_pelanggan, k.nama_kategori, pt.nama_petugas, t.keluhan, t.status " +
                    "FROM ((t_ticket_keluhan t " +
                    "INNER JOIN m_pelanggan p ON t.id_pelanggan = p.id_pelanggan) " +
                    "INNER JOIN m_kategori_keluhan k ON t.id_kategori = k.id_kategori) " +
                    "INNER JOIN m_petugas pt ON t.id_petugas = pt.id_petugas " +
                    "WHERE t.status = ?",
                    conn);

                da.SelectCommand.Parameters.Add("?", OleDbType.VarChar)
                    .Value = cmbFilterStatus.Text;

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
    }
}
