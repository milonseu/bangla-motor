using System;
using System.Data;
using System.Text;
using System.Web.UI.WebControls;

namespace ERP.App_Code
{
    public class BaseClass
    {
        public void PopulateGrid(DataSet ds, GridView gridview)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                gridview.DataSource = ds;
                gridview.DataBind();
            }
            ds.Tables.Clear();
        }
        public void PopulateListbox(DataSet ds, ListBox listBox, string listBoxDisplay, string listBoxValue)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                listBox.DataSource = ds;
                listBox.DataTextField = listBoxDisplay.ToString();
                listBox.DataValueField = listBoxValue.ToString();
                listBox.DataBind();
            }
            ds.Tables.Clear();
        }
        public void PopulateDropDownList(DataSet ds, DropDownList dropDownList, string dropDownListDisplay, string dropDownListValue)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                dropDownList.DataSource = ds;
                dropDownList.DataTextField = dropDownListDisplay.ToString();
                dropDownList.DataValueField = dropDownListValue.ToString();
                dropDownList.DataBind();
                dropDownList.Items.Insert(0, new ListItem("--Select--", ""));
                if (dropDownList.Items.Count == 2)
                {
                    dropDownList.SelectedIndex = 1;
                }
            }
            ds.Tables.Clear();
        }
        public void PopulateDropDownList11(DataSet ds, DropDownList dropDownList, string dropDownListDisplay, string dropDownListValue)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                dropDownList.DataSource = ds;
                dropDownList.DataTextField = dropDownListDisplay.ToString();
                dropDownList.DataValueField = dropDownListValue.ToString();
                dropDownList.DataBind();
                dropDownList.Items.Insert(0, new ListItem("--Select--", ""));
            }
            ds.Tables.Clear();
        }
        public void PopulateCheckBoxList(DataSet ds, CheckBoxList checkBoxList, string checkBoxListDisplay, string checkBoxListValue)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                checkBoxList.DataSource = ds;
                checkBoxList.DataTextField = checkBoxListDisplay.ToString();
                checkBoxList.DataValueField = checkBoxListValue.ToString();
                checkBoxList.DataBind();
                checkBoxList.Items.Insert(0, new ListItem("--Select--", ""));
            }
            ds.Tables.Clear();
        }
        public string getdate(string x)
        {
            string date = "";
            if (x != "")
            {
                string[] arr;
                arr = x.Split(new[] { "/" }, StringSplitOptions.None);
                if (arr[1].Length < 2)
                {
                    arr[1] = "0" + arr[1];
                }
                if (arr[0].Length < 2)
                {
                    arr[0] = "0" + arr[0];
                }
                date = arr[2] + "/" + arr[1] + "/" + arr[0];
            }
            return date;
        }
        public string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_' || c == ' ')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        public string CalculateAge(DateTime Dob)
        {
            DateTime Now = DateTime.Now;
            int Years = new DateTime(DateTime.Now.Subtract(Dob).Ticks).Year - 1;
            DateTime PastYearDate = Dob.AddYears(Years);
            int Months = 0;
            for (int i = 1; i <= 12; i++)
            {
                if (PastYearDate.AddMonths(i) == Now)
                {
                    Months = i;
                    break;
                }
                else if (PastYearDate.AddMonths(i) >= Now)
                {
                    Months = i - 1;
                    break;
                }
            }
            int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
            int Hours = Now.Subtract(PastYearDate).Hours;
            int Minutes = Now.Subtract(PastYearDate).Minutes;
            int Seconds = Now.Subtract(PastYearDate).Seconds;
            return String.Format("{0} Year(s) {1} Month(s) {2} Day(s)",
            Years, Months, Days);
        }
        public static class NumericHelper
        {
            public static double Val(string expression)
            {
                if (expression == null)
                    return 0;

                //try the entire string, then progressively smaller substrings to replicate the behavior of VB's 'Val', which ignores trailing characters after a recognizable value:
                for (int size = expression.Length; size > 0; size--)
                {
                    double testDouble;
                    if (double.TryParse(expression.Substring(0, size), out testDouble))
                        return testDouble;
                }

                //no value is recognized, so return 0:
                return 0;
            }

            public static double Val(object expression)
            {
                if (expression == null)
                    return 0;

                double testDouble;
                if (double.TryParse(expression.ToString(), out testDouble))
                    return testDouble;

                //VB's 'Val' function returns -1 for 'true':
                bool testBool;
                if (bool.TryParse(expression.ToString(), out testBool))
                    return testBool ? -1 : 0;

                //VB's 'Val' function returns the day of the month for dates:
                DateTime testDate;
                if (DateTime.TryParse(expression.ToString(), out testDate))
                    return testDate.Day;

                //no value is recognized, so return 0:
                return 0;
            }

            public static int Val(char expression)
            {
                int testInt;
                if (int.TryParse(expression.ToString(), out testInt))
                    return testInt;
                else
                    return 0;
            }
        }
    }
}