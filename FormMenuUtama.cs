using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProjectKI.GlobalVariable;

namespace ProjectKI
{
    public partial class FormMenuUtama : Form
    {
        public FormMenuUtama()
        {
            InitializeComponent();
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {
            lblHalo.Text = $"Halo, {LoggedInUsername}!\nApa yang ingin Anda lakukan hari ini?";
        }

        private void btnProduk_Click(object sender, EventArgs e)
        {
            FormProdukUtama form = new FormProdukUtama();
            form.ShowDialog();
        }
        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            FormTransaksiPenjualan form = new FormTransaksiPenjualan();
            form.ShowDialog();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan form = new FormLaporan();
            form.ShowDialog();
        }
    }
}
