using DAL.Interface;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    internal class attREPO : Repo, IRepo<att, int, att>
    {


        public att Create(att obj)
        {
            db.Atts.Add(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            if (ex != null)
            {
                db.Atts.Remove(ex);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public List<att> GetAll()
        {
            return db.Atts.ToList();
        }

        public att Read(int id)
        {
            return db.Atts.Find(id);
        }

        public att Update(att obj)
        {
            var ex = Read(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }
    }
}
