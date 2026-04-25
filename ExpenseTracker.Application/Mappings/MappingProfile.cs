using AutoMapper;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Mappings
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<TranscationDTO, tblTransaction>();
            CreateMap<RegisterDTO, tblUser>();
            CreateMap<tblTransaction, TranscationDTO>();
        }
    }
}
