using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ProjectUCP1_LayananDesa.Controller;

namespace ProjectUCP1_LayananDesa
{
    public partial class FormRekap : Form
    {
        public FormRekap()
        {
            InitializeComponent();
        }

        private void FormRekap_Load(object sender, EventArgs e)
        {
            txtTahun.Value = DateTime.Now.Year;
            btnCetak.Enabled = false;

            // Sesuaikan item ini dengan apa yang tertulis di kolom 'jenis_surat' pada tabelmu
            cbJenisSurat.Items.Clear();
            cbJenisSurat.Items.AddRange(new string[] {
        "Surat Keterangan Tidak Mampu",
        "Surat Keterangan Usaha",
        "Surat Pengantar Pembuatan KTP",
        "Surat Keterangan Domisili"
    });
            cbJenisSurat.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbJenisSurat.Text))
            {
                MessageBox.Show("Silakan pilih jenis surat terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Koneksi kon = new Koneksi();
            using (SqlConnection conn = kon.GetKoneksi())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_RekapSurat", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inJenisSurat", cbJenisSurat.Text);
                    cmd.Parameters.AddWithValue("@inTahun", txtTahun.Value.ToString());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRekap.DataSource = dt;
                    btnCetak.Enabled = (dt.Rows.Count > 0);

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Data tidak ditemukan.", "Informasi");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            if (dgvRekap.DataSource is DataTable dtData)
            {
                int total = dtData.Rows.Count; // Hitung dari sini
                FormCetak frm = new FormCetak(dtData, total);
                frm.Show();
            }
        }
    }
}