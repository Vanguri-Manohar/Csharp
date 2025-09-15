using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace WebServices_prj
{
    /// <summary>
    /// Summary description for TrailWebService1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class TrailWebService1 : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public string SayHello(string username)
        {
            return "Hello :" + username;
        }


        [WebMethod]
        public string Squareroot(string input)
        {
            if (float.TryParse(input, out float f))
            {
                float result = f * f;
                return $"Square of {f} is {result}";
            }
            else
            {
                return "Error: Input is not a valid number.";
            }
        }


        public void Message()
        {
            Console.WriteLine("This is a Test Message....");
        }
    }
}
