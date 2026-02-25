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
    public partial class Form1 : Form
    {
        OleDbConnection conn = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=db_keluhan.accdb;"
        );

        public Form1()
        {
            InitializeComponent();
        }

        private void dataPelangganToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPelanggan f = new FrmPelanggan();
            f.ShowDialog();
        }

        private void dataKategoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmKategori f = new FrmKategori();
            f.ShowDialog();
        }

        private void dataPetugasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPetugas f = new FrmPetugas();
            f.ShowDialog();
        }

        private void ticketKeluhanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTicket f = new FrmTicket();
            f.ShowDialog();
        }

        private void statusTicketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLaporan f = new FrmLaporan();
            f.ShowDialog();
        }
    }
}