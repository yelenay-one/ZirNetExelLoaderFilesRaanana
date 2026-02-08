using Import.ImportCommon;
using System;
using System.Configuration;
using System.Web.UI;

namespace ZirNetExelLoader
{
    public partial class ErrorPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            InvoiceClass invoice = Session["invoice"] as InvoiceClass;
            string selectedValue = Session["SelectedValue"].ToString();
            if(!Page.IsPostBack)
            {
                GridView1.DataSource = invoice.InvoiceContent;
                GridView1.DataBind();
                //GridView1.Caption = "Please check report below for load proccess disadvantages";
                if (selectedValue == "טעינת נהגים")
                {
                    GridView1.Caption = String.Format(" הקליטה הסתיימה בהצלחה - נקלטו {0}  נהגים מתוך {1} (במידה ולא כל הרשומות נקלטו ראה דוח שגיאות )", invoice.InvoicesLoaded, invoice.InvoicesLoaded + invoice.InvoicesUnloaded);
                    GridView1.HeaderRow.Cells[0].Text = "ID number";
                    GridView1.HeaderRow.Cells[1].Text = "Proccessing";
                }
                else if (String.IsNullOrEmpty(invoice.FailReason))
                {
                    GridView1.Caption = " הקליטה הסתיימה בהצלחה - נקלטו " + invoice.InvoicesLoaded + "  חשבוניות מתוך " + (invoice.InvoicesUnloaded + invoice.InvoicesLoaded) + " (במידה ולא כל הרשומות נקלטו ראה דוח שגיאות )";
                    GridView1.HeaderRow.Cells[0].Text = "Car Number";
                    GridView1.HeaderRow.Cells[1].Text = "Proccessing";
                }
                else
                {
                    GridView1.Caption = invoice.FailReason;
                    GridView1.HeaderRow.Cells[0].Text = "Car Number";
                    GridView1.HeaderRow.Cells[1].Text = "Proccessing";
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //string path = (string)ViewState["keepPath"];
            AppSettingsReader appr = new AppSettingsReader();

            //get file name
            string filePath = appr.GetValue("logFilePath", typeof(string)).ToString();
            //point out place on server
            string fileName = appr.GetValue("fileName", typeof(string)).ToString();
            byte[] downloadBytes = new byte[1024];

            //EnablLogCreatControls(false);

            System.Web.HttpResponse response = System.Web.HttpContext.Current.Response;
            response.Clear();
            response.AddHeader("Content-Type", "binary/octet-stream");
            response.AddHeader("Content-Disposition", @"attachment; filename=" + fileName + "; size=" + downloadBytes.Length.ToString());
            response.Flush();
            //take the saved file from this place on server
            Response.WriteFile(filePath);
            Response.End();
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }
    }
}
