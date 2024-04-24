using System;
using System.Text;
using System.Web.UI;

namespace ERP.App_Code
{
    public class JQueryUtils
    {
        public void RegisterTextBoxForDatePicker(Page page)
        {
            RegisterTextBoxForDatePicker(page, "dd/mm/yy");
        }

        public void RegisterTextBoxForDatePicker(Page page, string format)
        {
            page.ClientScript.RegisterClientScriptInclude(page.GetType(), "jquery", "/Scripts/jquery-ui.js");
            page.ClientScript.RegisterClientScriptBlock(page.GetType(), "datepickerCss", "<link  rel=\"stylesheet\" href=\"Content/jquery-ui.css\" />");
            page.ClientScript.RegisterClientScriptInclude(page.GetType(), "jquery1", "Scripts/jquery.topzindex.min.js");
            StringBuilder sb = new StringBuilder();
            sb.Append("$(document).ready(function() {");
            sb.Append((Convert.ToString("$('.dtpicker').datepicker({dateFormat: \"") + format) + "\",changeMonth:true,changeYear:true,showButtonPanel: true});");
            sb.Append("});");
            ScriptManager.RegisterStartupScript(page, page.GetType(), "jQueryScript", sb.ToString(), true);
        }
    }
}