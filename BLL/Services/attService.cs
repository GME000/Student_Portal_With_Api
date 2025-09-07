using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class attService
    {
        public static List<attDto> Get()
        {
            
            var data = DataAccessFactory.AttData().GetAll();

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<att, attDto>()
                    .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.Id));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<attDto>>(data);
            return mapped;
        }

        public static attDto Get(int aid)
        {
            
            var data = DataAccessFactory.AttData().Read(aid);

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<att, attDto>()
                    .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.Id));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<attDto>(data);
            return mapped;
        }



        public static void Update(attDto attDto)
        {
            if (attDto == null)
            {
                throw new ArgumentNullException(nameof(attDto), "Attendance data cannot be null");
            }

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<attDto, att>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.StudentId));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<att>(attDto);

            try
            {
                
                DataAccessFactory.AttData().Update(mapped);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while updating the attendance record", ex);
            }
        }

        public static void Delete(int aid)
        {
            
            var attendance = DataAccessFactory.AttData().Read(aid);
            if (attendance == null)
            {
                throw new KeyNotFoundException("Attendance record not found");
            }

            try
            {
               
                DataAccessFactory.AttData().Delete(aid);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while deleting the attendance record", ex);
            }
        }
    }
}