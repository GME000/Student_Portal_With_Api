using DAL.Context;
using DAL.Interface;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    internal class clsREPO : Repo, IRepo<cls, int, cls>
    {
        public cls Create(cls obj)
        {
            db.Classes.Add(obj); 
            if (db.SaveChanges() > 0) 
                return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var existingClass = Read(id); 
            if (existingClass != null)
            {
                db.Classes.Remove(existingClass); 
                return db.SaveChanges() > 0; 
            }
            return false;
        }

        public List<cls> GetAll()
        {
            return db.Classes.ToList(); 
        }

        public cls Read(int id)
        {
            return db.Classes.Find(id); 
        }

        public cls Update(cls obj)
        {
            var existingClass = Read(obj.cid); 
            if (existingClass != null)
            {
                db.Entry(existingClass).CurrentValues.SetValues(obj); 
                if (db.SaveChanges() > 0) 
                    return obj;
            }
            return null;
        }
    }
}
