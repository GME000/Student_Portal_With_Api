using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace StudentPortal.Controllers
{
    public class clsController : ApiController
    {
        
        [HttpGet]
        [Route("api/classes")]
        public HttpResponseMessage GetClasses()
        {
            try
            {
                var data = clsService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpGet]
        [Route("api/classes/{id}")]
        public HttpResponseMessage GetClass(int id)
        {
            try
            {
                var data = clsService.Get(id);
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Class not found" });
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpPost]
        [Route("api/classes")]
        public HttpResponseMessage CreateClass([FromBody] clsDto classDto)
        {
            try
            {
                if (classDto == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Class data cannot be null" });
                }

                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid data", errors = ModelState });
                }

                
                clsService.Create(classDto);

                return Request.CreateResponse(HttpStatusCode.Created, new { message = "Class created successfully" });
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
        [Route("api/classes/{id}")]
        public HttpResponseMessage UpdateClass(int id, [FromBody] clsDto classDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid data" });
                }

                var existingClass = clsService.Get(id);
                if (existingClass == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Class not found" });
                }

                classDto.Cid = id;
                clsService.Update(classDto);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Class updated successfully" });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpDelete]
        [Route("api/classes/{id}")]
        public HttpResponseMessage DeleteClass(int id)
        {
            try
            {
                var existingClass = clsService.Get(id);
                if (existingClass == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Class not found" });
                }

                clsService.Delete(id);
                return Request.CreateResponse(HttpStatusCode.OK, new { message = "Class and related data deleted successfully" });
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
