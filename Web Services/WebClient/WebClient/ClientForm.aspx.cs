using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using WebServices_prj;
namespace WebClient
{
    public partial class ClientForm : System.Web.UI.Page
    {
        TrailServiceReference1.TrailWebService1SoapClient client = 
            new TrailServiceReference1.TrailWebService1SoapClient();
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnHelloWorld_Click(object sender, EventArgs e)
        {
            Lblstatus.Text = client.HelloWorld();
        }

        protected void BtnSayHelo_Click(object sender, EventArgs e)
        {
            Lblstatus.Text = client.SayHello(txtuname.Text);
        }

        protected void BtnSwuare_Click(object sender, EventArgs e)
        {
            Lblstatus.Text = client.Squareroot(txtfnum.Text);
        }
    }
}