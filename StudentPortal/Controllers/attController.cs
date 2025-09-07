using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace StudentPortal.Controllers
{
    public class attController : ApiController
    {
       
        [HttpGet]
        [Route("api/attendances")]
        public HttpResponseMessage GetAttendances()
        {
            try
            {
                var data = attService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

       
        [HttpGet]
        [Route("api/attendances/{id}")]
        public HttpResponseMessage GetAttendance(int id)
        {
            try
            {
                var data = attService.Get(id);
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Attendance record not found" });
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }




        
        [HttpPut]
        [Route("api/attendances/{id}")]
        public HttpResponseMessage UpdateAttendance(int id, [FromBody] attDto attendanceDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid data" });
                }

                var existingAttendance = attService.Get(id);
                if (existingAttendance == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Attendance record not found" });
                }

                attendanceDto.Aid = id;
                attService.Update(attendanceDto);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Attendance record updated successfully" });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpDelete]
        [Route("api/attendances/{id}")]
        public HttpResponseMessage DeleteAttendance(int id)
        {
            try
            {
                var existingAttendance = attService.Get(id);
                if (existingAttendance == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Attendance record not found" });
                }

                attService.Delete(id);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Attendance record deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }
    }
}