using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class StuService
    {
        public static List<StuDto> Get()
        {
            
            var data = DataAccessFactory.StuData().GetAll();

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Stu, StuDto>()
                    .ForMember(dest => dest.Atten, opt => opt.MapFrom(src => src.atten))
                    .ForMember(dest => dest.Classes, opt => opt.MapFrom(src => src.classes));
                c.CreateMap<att, attDto>();
                c.CreateMap<cls, clsDto>();
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<StuDto>>(data);
            return mapped;
        }

        public static StuDto Get(int id)
        {
            
            var data = DataAccessFactory.StuData().Read(id);

          
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Stu, StuDto>()
                    .ForMember(dest => dest.Atten, opt => opt.MapFrom(src => src.atten))
                    .ForMember(dest => dest.Classes, opt => opt.MapFrom(src => src.classes));
                c.CreateMap<att, attDto>();
                c.CreateMap<cls, clsDto>();
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<StuDto>(data);
            return mapped;
        }

        public static void Create(StuDto studentDto)
        {
            if (studentDto == null)
            {
                throw new ArgumentNullException(nameof(studentDto), "Student data cannot be null");
            }

            
            if (string.IsNullOrWhiteSpace(studentDto.Name))
            {
                throw new ArgumentException("Name is required");
            }

            if (studentDto.Age <= 0)
            {
                throw new ArgumentException("Age must be a positive number");
            }

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<StuDto, Stu>()
                    .ForMember(dest => dest.atten, opt => opt.MapFrom(src => src.Atten))
                    .ForMember(dest => dest.classes, opt => opt.MapFrom(src => src.Classes));
                c.CreateMap<attDto, att>();
                c.CreateMap<clsDto, cls>();
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Stu>(studentDto);

            try
            {
               
                DataAccessFactory.StuData().Create(mapped);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while creating the student", ex);
            }
        }


        public static void Update(StuDto studentDto)
        {
            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<StuDto, Stu>()
                    .ForMember(dest => dest.atten, opt => opt.MapFrom(src => src.Atten))
                    .ForMember(dest => dest.classes, opt => opt.MapFrom(src => src.Classes));
                c.CreateMap<attDto, att>();
                c.CreateMap<clsDto, cls>();
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Stu>(studentDto);

            
            DataAccessFactory.StuData().Update(mapped);
        }

        public static void Delete(int id)
        {
            
            var student = DataAccessFactory.StuData().Read(id);
            if (student == null)
            {
                throw new KeyNotFoundException("Student not found");
            }

            try
            {
               
                foreach (var attendance in student.atten.ToList())
                {
                    DataAccessFactory.AttData().Delete(attendance.Id);
                }

                foreach (var cls in student.classes.ToList())
                {
                    DataAccessFactory.ClsData().Delete(cls.Id);
                }

               
                DataAccessFactory.StuData().Delete(id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while deleting the student and related data", ex);
            }
        }

    }
}
