using DAL.Context;
using DAL.Interface;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    internal class stREPO : Repo, IRepo<Stu, int, Stu>
    {
        public Stu Create(Stu obj)
        {
            db.Students.Add(obj); 
            if (db.SaveChanges() > 0) 
                return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var existingStudent = Read(id); 
            if (existingStudent != null)
            {
                db.Students.Remove(existingStudent); 
                return db.SaveChanges() > 0; 
            }
            return false;
        }

        public List<Stu> GetAll()
        {
            return db.Students.ToList(); 
        }

        public Stu Read(int id)
        {
            return db.Students.Find(id); 
        }

        public Stu Update(Stu obj)
        {
            var existingStudent = Read(obj.Id); 
            if (existingStudent != null)
            {
                db.Entry(existingStudent).CurrentValues.SetValues(obj); 
                if (db.SaveChanges() > 0) 
                    return obj;
            }
            return null;
        }
    }
}
