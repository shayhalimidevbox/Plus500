using IVS.BLL.Common;
using Microsoft.Extensions.Logging;
using IVS.CommonLib;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace IVS.BonusServices.IvsMediator.Controllers
{
    [RoutePrefix("")]
    public class MaintenanceController : ApiController
    {
        private readonly ILogger<MaintenanceController> _logger;

        public MaintenanceController(ILogger<MaintenanceController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        [Route("checklivestatus")]
        public HttpResponseMessage GetStatus()
        {
            var statusFilePath = HttpContext.Current.Server.MapPath("~/status.html");
            bool isStatusMemberIsOk = false;
            if (!statusFilePath.IsNullOrEmpty() && System.IO.File.Exists(statusFilePath))
            {
                var statusFileContent = System.IO.File.ReadAllLines(statusFilePath);
                isStatusMemberIsOk = statusFileContent.Any(l => l.Contains("MEMBER_OK"));
            }
            var response = new HttpResponseMessage();
            response.Content = new StringContent(
                $"{(isStatusMemberIsOk ? "MEMBER_OK" : "MEMBER_NOT_OK")}\n" +
                $"CommitID = {BLLConfig.GetConfig().CommitID}\n" +
                $"IdentityName = {BLLConfig.GetConfig().IdentityName}\n" +
                $"IdentityNamespace = {BLLConfig.GetConfig().IdentityNamespace}\n" +
                $"bll version = {BLLConfig.GetConfig().Version}\n");
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/html");
            return response;
        }
       
    }
}