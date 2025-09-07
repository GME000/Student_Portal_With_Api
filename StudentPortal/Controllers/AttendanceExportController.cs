using BLL.Services;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace StudentPortal.Controllers
{
    public class AttendanceExportController : ApiController
    {
        private readonly AttendanceExportService _attendanceExportService;

        public AttendanceExportController()
        {
            
            _attendanceExportService = new AttendanceExportService();
        }

        
        [HttpGet]
        [Route("api/attendance/export/csv")]
        public HttpResponseMessage ExportAttendanceCsv()
        {
            try
            {
                
                var csvData = _attendanceExportService.ExportToCsv();

                if (csvData == null || csvData.Length == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NoContent, "No attendance data available to export.");
                }

                
                var directoryPath = @"F:\CSV";

               
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var filePath = Path.Combine(directoryPath, "AttendanceExport.csv");

                
                File.WriteAllBytes(filePath, csvData);

                
                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    message = "File generated successfully.",
                    filePath = filePath
                });
            }
            catch (Exception ex)
            {
                
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    message = "Error exporting CSV.",
                    details = ex.Message
                });
            }
        }

        
        
       
        [HttpGet]
        [Route("api/attendance/export/csv/{studentId}")]
        public HttpResponseMessage ExportStudentDetailsCsv(int studentId)
        {
            try
            {
                
                var csvData = _attendanceExportService.ExportStudentDetailsToCsv(studentId);

                if (csvData == null || csvData.Length == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the specified student ID.");
                }

               
                var directoryPath = @"F:\CSV";

              
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                
                var filePath = Path.Combine(directoryPath, $"Student_{studentId}_Details.csv");

                
                File.WriteAllBytes(filePath, csvData);

                
                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    message = "File generated successfully.",
                    filePath = filePath
                });
            }
            catch (Exception ex)
            {
                
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    message = "Error exporting CSV.",
                    details = ex.Message
                });
            }
        }
    }
}
