using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BLL.Services;

namespace StudentPortal.Controllers
{
    public class AttendanceController : ApiController
    {
        [HttpGet]
        [Route("api/attendance/present")]
        public HttpResponseMessage GetPresentStudents([FromUri] int classId, [FromUri] DateTime date)
        {
            try
            {
                
                var presentStudents = AttendanceService.GetPresentStudents(classId, date);

                if (presentStudents == null || presentStudents.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "No students were present on this date for the given class." });
                }

                return Request.CreateResponse(HttpStatusCode.OK, presentStudents);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }
    }
}
