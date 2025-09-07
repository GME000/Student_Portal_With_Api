using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class clsService
    {
        public static List<clsDto> Get()
        {
            
            var data = DataAccessFactory.ClsData().GetAll();

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<cls, clsDto>()
                    .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.Id));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<clsDto>>(data);
            return mapped;
        }

        public static clsDto Get(int id)
        {
            
            var data = DataAccessFactory.ClsData().Read(id);

            if (data == null)
            {
                throw new KeyNotFoundException("Class not found");
            }

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<cls, clsDto>()
                    .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.Id));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<clsDto>(data);
            return mapped;
        }

        public static void Create(clsDto classDto)
        {
            if (classDto == null)
            {
                throw new ArgumentNullException(nameof(classDto), "Class data cannot be null");
            }

            
            if (string.IsNullOrWhiteSpace(classDto.Cname))
            {
                throw new ArgumentException("Class name is required");
            }

            if (classDto.StudentId <= 0)
            {
                throw new ArgumentException("Valid StudentId is required");
            }

            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<clsDto, cls>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.StudentId));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<cls>(classDto);

            try
            {
                
                DataAccessFactory.ClsData().Create(mapped);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while creating the class", ex);
            }
        }

        public static void Update(clsDto classDto)
        {
            
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<clsDto, cls>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.StudentId));
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<cls>(classDto);

            try
            {
                
                DataAccessFactory.ClsData().Update(mapped);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while updating the class", ex);
            }
        }

        public static void Delete(int id)
        {
            
            var cls = DataAccessFactory.ClsData().Read(id);
            if (cls == null)
            {
                throw new KeyNotFoundException("Class not found");
            }

            try
            {
                
                DataAccessFactory.ClsData().Delete(id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while deleting the class", ex);
            }
        }
    }
}
