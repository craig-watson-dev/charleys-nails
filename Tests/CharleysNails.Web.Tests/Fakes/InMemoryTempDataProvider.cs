// Tests/CharleysNails.Web.Tests/Fakes/InMemoryTempDataProvider.cs

namespace CharleysNails.Web.Tests.Fakes
{
    using System.Collections.Generic;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;

    /// <summary>
    /// Minimal TempData provider for controller unit tests.
    /// </summary>
    public class InMemoryTempDataProvider : ITempDataProvider
    {
        private IDictionary<string, object> values = new Dictionary<string, object>();

        public IDictionary<string, object> LoadTempData(HttpContext context)
            => this.values;

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
            => this.values = values;
    }
}
