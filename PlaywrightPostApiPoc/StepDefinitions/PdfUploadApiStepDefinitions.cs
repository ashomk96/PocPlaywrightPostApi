using Microsoft.Playwright;
using PlaywrightPostApiPoc.APIUtility;
using TechTalk.SpecFlow;

namespace PlaywrightPostApiPoc.StepDefinitions
{
    [Binding]
    public class PdfUploadApiStepDefinitions
    {
        private IAPIRequestContext requestContext;
        private IAPIResponse response;
        private ApiUtility apiUtility;
        private string mockedResponse = string.Empty;
        private string pdfPath = @"C:\Users\Ashok\Documents\sample.pdf"; // Update this path to your PDF file

        [Given(@"User prepares a PDF file")]
        public async Task GivenUserPreparesPDFFile()
        {
            var playwright = await Playwright.CreateAsync();

            requestContext = await playwright.APIRequest.NewContextAsync(
                new APIRequestNewContextOptions
                {
                    BaseURL = "https://www.googl.com"
                });
            apiUtility = new ApiUtility(requestContext);
        }

        [When(@"User sends POST API request with PDF")]
        public async Task WhenUserSendsPOSTAPIRequestWithPDF()
        {
            response = await apiUtility.UploadPdfFile(pdfPath);
            mockedResponse = apiUtility.GetMockUploadResponse();
        }

        [Then(@"Validate mocked upload response")]
        public async Task ThenValidateMockedUploadResponse()
        {
            string actualResponse = await response.TextAsync();
            Console.WriteLine("Actual Response:");
            Console.WriteLine(actualResponse);
            Console.WriteLine("Mocked Response:");
            Console.WriteLine(mockedResponse);
            Assert.That(response.Status,Is.EqualTo(200));
            Assert.That(actualResponse,Does.Contain("PDF Uploaded Successfully"));
            Assert.That(actualResponse,Does.Contain("success"));
        }
    }
}
