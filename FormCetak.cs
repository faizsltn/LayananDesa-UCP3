using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine; // Pastikan menggunakan library ini

namespace ProjectUCP1_LayananDesa
{
    public partial class FormCetak : Form
    {
        private DataTable dataCetak;
        private int totalData;

        // Constructor disesuaikan menerima 2 argumen
        public FormCetak(DataTable data, int total)
        {
            InitializeComponent();
            this.dataCetak = data;
            this.totalData = total;
        }

        private void FormCetak_Load(object sender, EventArgs e)
        {
            if (dataCetak != null)
            {
                LayananDesaMySurat report = new LayananDesaMySurat();
                report.SetDataSource(dataCetak);

                // KIRIM NILAI KE PARAMETER LAPORAN
                // Cara ini jauh lebih stabil dan tidak akan error IndexOutOfRange
                report.SetParameterValue("TotalParameter", totalData);

                crystalReportViewer2.ReportSource = report;
                crystalReportViewer2.Refresh();
            }
        }

        private void crystalReportViewer2_Load(object sender, EventArgs e)
        {

        }

        // Hapus event 'crystalReportViewer2_Load' dari sini 
        // DAN hapus juga baris 'this.crystalReportViewer2.Load += ...' di FormCetak.Designer.cs
    }
}