using DAL.Interface;
using DAL.Models;
using DAL.Repos;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<att, int, att> AttData()
        {
            return new attREPO();
        }

        public static IRepo<cls, int, cls> ClsData()
        {
            return new clsREPO();
        }

        public static IRepo<Stu, int, Stu> StuData()
        {
            return new stREPO();
        }
    }
}
