using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;


namespace EndToEnd
{
   

    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests : PageTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public async Task MyTest()
        {
            Microsoft.Playwright.Program.Main(new string[] { "install" });

            // Create a new browser context with the option to ignore HTTPS errors
            var contextOptions = new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            };
            var context = await Browser.NewContextAsync(contextOptions);

            // Use the context to create a new page
            var page = await context.NewPageAsync();

            await Page.GotoAsync("http://localhost:7250");
            await Page.GetByRole(AriaRole.List).GetByRole(AriaRole.Link, new() { Name = "Create post" }).ClickAsync();
            await Page.GetByLabel("PostContent").ClickAsync();
            await Page.GetByLabel("PostContent").FillAsync("Test Content ");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Create post" }).ClickAsync();
        }
    }
}