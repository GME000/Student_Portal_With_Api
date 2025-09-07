using BLL.DTOs;
using DAL;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BLL.Services
{
    public class AttendanceExportService
    {
        
        public byte[] ExportToCsv()
        {
            var students = DataAccessFactory.StuData().GetAll(); 
            var attendances = DataAccessFactory.AttData().GetAll(); 
            var classes = DataAccessFactory.ClsData().GetAll(); 

       
            var combinedData = from st in students
                               join att in attendances on st.Id equals att.Id
                               join cls in classes on att.Id equals cls.cid
                               select new
                               {
                                   StudentId = st.Id,
                                   StudentName = st.Name,
                                   ParentName = st.PName,
                                   Age = st.Age,
                                   Grade = st.Grade,
                                   Address = st.Address,
                                   ClassId = cls.cid,
                                   ClassName = cls.cname,
                                   AttendanceDate = att.adate,
                                   AttendanceStatus = att.astatus
                               };

            
            var csvContent = new StringBuilder();
            csvContent.AppendLine("StudentId,StudentName,ParentName,Age,Grade,Address,ClassId,ClassName,AttendanceDate,AttendanceStatus");

            foreach (var record in combinedData)
            {
                csvContent.AppendLine($"{record.StudentId},{record.StudentName},{record.ParentName},{record.Age},{record.Grade},{record.Address},{record.ClassId},{record.ClassName},{record.AttendanceDate},{record.AttendanceStatus}");
            }

            
            return Encoding.UTF8.GetBytes(csvContent.ToString());
        }

       
        public byte[] ExportStudentDetailsToCsv(int studentId)
        {
            var students = DataAccessFactory.StuData().GetAll(); 
            var attendances = DataAccessFactory.AttData().GetAll(); 
            var classes = DataAccessFactory.ClsData().GetAll(); 

            
            var result = from st in students
                         join att in attendances on st.Id equals att.Id
                         join cls in classes on att.Id equals cls.cid
                         where st.Id == studentId
                         select new
                         {
                             StudentName = st.Name,
                             Grade = st.Grade,
                             AttendanceId = att.Id,
                             AttendanceStatus = att.astatus,
                             ClassId = cls.cid
                         };

            if (!result.Any())
            {
                return null; 
            }

            
            var csvContent = new StringBuilder();
            csvContent.AppendLine("StudentName,Grade,AttendanceId,AttendanceStatus,ClassId");

            foreach (var record in result)
            {
                csvContent.AppendLine($"{record.StudentName},{record.Grade},{record.AttendanceId},{record.AttendanceStatus},{record.ClassId}");
            }

           
            return Encoding.UTF8.GetBytes(csvContent.ToString());
        }
    }
}
