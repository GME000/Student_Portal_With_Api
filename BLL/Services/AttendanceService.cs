using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DAL.Models;

namespace BLL.Services
{
    public class AttendanceService
    {
        public static List<int> GetPresentStudents(int classId, DateTime date)
        {
            
            var studentsInClass = DataAccessFactory.ClsData().GetAll()
                                .Where(cls => cls.cid == classId)
                                .Select(cls => cls.Id) 
                                .ToList();

          
            var presentStudents = DataAccessFactory.AttData().GetAll()
                                .Where(att => att.adate.Date == date.Date && att.astatus == true && studentsInClass.Contains(att.Id))
                                .Select(att => att.Id) 
                                .ToList();

            return presentStudents;
        }
    }
}
