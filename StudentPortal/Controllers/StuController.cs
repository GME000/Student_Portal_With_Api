using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace StudentPortal.Controllers
{
    public class StuController : ApiController
    {
       
        [HttpGet]
        [Route("api/students")]
        public HttpResponseMessage GetStudents()
        {
            try
            {
                var data = StuService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpGet]
        [Route("api/students/{id}")]
        public HttpResponseMessage GetStudent(int id)
        {
            try
            {
                var data = StuService.Get(id);
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Student not found" });
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("api/students")]
        public HttpResponseMessage CreateStudent([FromBody] StuDto studentDto)
        {
            try
            {
                if (studentDto == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Student data cannot be null" });
                }

                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid data", errors = ModelState });
                }

                
                StuService.Create(studentDto);

                return Request.CreateResponse(HttpStatusCode.Created, new { message = "Student created successfully" });
            }
            catch (ArgumentException ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = "An unexpected error occurred", detail = ex.Message });
            }
        }


       
        [HttpPut]
        [Route("api/students/{id}")]
        public HttpResponseMessage UpdateStudent(int id, [FromBody] StuDto studentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid data" });
                }

                var existingStudent = StuService.Get(id);
                if (existingStudent == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Student not found" });
                }

                studentDto.Id = id;
                StuService.Update(studentDto);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Student updated successfully" });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpDelete]
        [Route("api/students/{id}")]
        public HttpResponseMessage DeleteStudent(int id)
        {
            try
            {
                var existingStudent = StuService.Get(id);
                if (existingStudent == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Student not found" });
                }

                StuService.Delete(id);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Student and related data deleted successfully" });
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
