// Roll No 742 - TYIT A
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prac3b
{
    public partial class calender : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // nothing needed here for this feature
        }

        // DayRender: add holiday text + image for Diwali and other holidays
        protected void dayrender(object sender, DayRenderEventArgs e)
        {
            DateTime gandhi = new DateTime(2025, 10, 2);
            DateTime diwali = new DateTime(2025, 10, 21);

            // Optional: give holiday cells a CSS class
            if (e.Day.Date == gandhi)
            {
                // add label under the date number
                Label l1 = new Label();
                l1.Text = "<br/>Gandhi Jayanti";
                e.Cell.Controls.Add(l1);
                e.Cell.CssClass = "holiday-cell";
            }

            if (e.Day.Date == diwali)
            {
                // add text label
                Label l2 = new Label();
                l2.Text = "<br/>Diwali";
                e.Cell.Controls.Add(l2);

                // add image (make sure ~/images/diwali.png exists in your project)
                Image img = new Image();
                img.ImageUrl = ResolveUrl("~/images/diwali.jpg");
                img.AlternateText = "Diwali";
                img.CssClass = "holiday-img";
                // set size (pixels) — adjust as needed
                img.Width = Unit.Pixel(28);
                img.Height = Unit.Pixel(28);
                e.Cell.Controls.Add(img);

                // optional highlight for the cell
                e.Cell.BackColor = System.Drawing.Color.FromArgb(255, 240, 200); // soft gold
                e.Cell.ToolTip = "Diwali - 21 Oct 2025";
                e.Cell.CssClass = "holiday-cell";
            }
        }

        // OnSelectionChanged: compute difference between selected date and Diwali
        protected void onselect(object sender, EventArgs e)
        {
            DateTime selected = Calendar1.SelectedDate;
            if (selected == DateTime.MinValue)
            {
                Label1.Text = "Please select a date.";
                return;
            }

            DateTime diwali = new DateTime(2025, 10, 21);
            int diff = (diwali - selected).Days; // positive => diwali in future

            if (diff == 0)
            {
                Label1.Text = "Selected date is Diwali! 🎉";
            }
            else if (diff > 0)
            {
                Label1.Text = "Diwali is in " + diff + (diff == 1 ? " day." : " days.");
            }
            else // diff < 0
            {
                int ago = Math.Abs(diff);
                Label1.Text = "Diwali was " + ago + (ago == 1 ? " day ago." : " days ago.");
            }

            // optional: change selection appearance
            Calendar1.SelectedDayStyle.BackColor = System.Drawing.Color.Green;
            Calendar1.SelectedDayStyle.ForeColor = System.Drawing.Color.Yellow;
        }
    }
}
