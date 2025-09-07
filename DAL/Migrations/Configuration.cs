namespace DAL.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;
    using DAL.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<DAL.Context.StDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DAL.Context.StDbContext context)
        {
            var random = new Random();

            
            var students = new List<Stu>();
            for (int i = 1; i <= 10; i++)
            {
                var student = new Stu
                {
                    Name = $"Student{i}",
                    PName = $"Parent{i}",
                    Age = random.Next(18, 25),
                    Grade = (float)Math.Round(random.NextDouble() * 3.5 + 0.5, 2),
                    Address = $"Address {i}",
                    atten = new List<att> 
            {
                new att
                {
                    adate = DateTime.Now.AddDays(-random.Next(1, 100)),
                    astatus = random.Next(0, 2) == 1
                }
            },
                    classes = new List<cls>() 
                };

                
                for (int j = 1; j <= 2; j++)
                {
                    student.classes.Add(new cls
                    {
                        cname = $"Class{j} for Student{i}"
                    });
                }

                students.Add(student);
            }

            
            context.Students.AddOrUpdate(s => s.Name, students.ToArray());
        }

    }
}
