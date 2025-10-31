using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ThePetHouse.Startup))]
namespace ThePetHouse
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
