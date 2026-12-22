using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace BTLERP.Web.Report.Scale
{
    public partial class rptScaleInfoSub_PDL : DevExpress.XtraReports.UI.XtraReport
    {
        public rptScaleInfoSub_PDL()
        {
            InitializeComponent();

            this.PaperKind = System.Drawing.Printing.PaperKind.Letter;
            this.Landscape = false;
            this.Margins = new System.Drawing.Printing.Margins(30, 30, 30, 30);
            this.ShowPrintMarginsWarning = false;
        }
    }
}
