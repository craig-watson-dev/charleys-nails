// Tests/CharleysNails.Web.Tests/Fakes/FakeWebHostEnvironment.cs

namespace CharleysNails.Web.Tests.Fakes
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.FileProviders;

    /// <summary>
    /// Web host environment pointing at a temporary web root, for controllers that touch files.
    /// </summary>
    public class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public FakeWebHostEnvironment(string webRootPath)
        {
            this.WebRootPath = webRootPath;
            this.ContentRootPath = webRootPath;
        }

        public string WebRootPath { get; set; }

        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();

        public string ApplicationName { get; set; } = "CharleysNails.Web.Tests";

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();

        public string ContentRootPath { get; set; }

        public string EnvironmentName { get; set; } = "Testing";
    }
}
