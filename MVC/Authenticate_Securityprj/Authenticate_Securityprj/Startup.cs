using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Authenticate_Securityprj.Startup))]
namespace Authenticate_Securityprj
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
