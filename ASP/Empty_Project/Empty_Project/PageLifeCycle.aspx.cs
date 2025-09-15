using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empty_Project
{
    public partial class PageLifeCycle : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Write("Page Load Event" + "<br>");
        }

        protected void Page_InitComplete(object sender, EventArgs e)
        {
            Response.Write("Page Load Complete Event" + "<br>");
        }
        protected void Page_preload(object sender, EventArgs e)
        {
            Response.Write("Page pre Load Event" + "<br>");
        }
    }
}