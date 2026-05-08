using Microsoft.Playwright;

namespace PlaywrightPostApiPoc.APIUtility
{
    public class ApiUtility
    {
        private readonly IAPIRequestContext requestContext;

        public ApiUtility(IAPIRequestContext requestContext)
        {
            this.requestContext = requestContext;
        }

        public async Task<IAPIResponse> UploadPdfFile(string pdfPath)
        {
            var formData = requestContext.CreateFormData();
            formData.Set("file",
                new FilePayload
                {
                    Name = "sample.pdf",
                    MimeType = "application/pdf",
                    Buffer = File.ReadAllBytes(pdfPath)
                });
            var response = await requestContext.PostAsync("/upload",
                new APIRequestContextOptions
                {
                    Multipart = formData
                });
            return response;
        }

        public string GetMockUploadResponse()
        {
            return
            @"{
                ""message"": ""PDF Uploaded Successfully"",
                ""status"": ""success""
              }";
        }
    }
}
