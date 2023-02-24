using System;
using AutoMapper;
using SaciGov.Application.Dtos;
using SaciGov.Domain;
using SaciGov.Domain.Identity;
using SaciGov.Persistence.Models;


// Objeto que recebe os mapeamentos
namespace SaciGov.API.Helpers
{
    public class SaciGovProfile : Profile
    {
        public SaciGovProfile()
        {
            CreateMap<Evento, EventoDto>().ReverseMap();
            CreateMap<Lote, LoteDto>().ReverseMap();
            CreateMap<RedeSocial, RedeSocialDto>().ReverseMap();
            CreateMap<Palestrante, PalestranteDto>().ReverseMap();
            CreateMap<Palestrante, PalestranteAddDto>().ReverseMap();
            CreateMap<Palestrante, PalestranteUpdateDto>().ReverseMap();


            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserLoginDto>().ReverseMap();
            CreateMap<User, UserUpdateDto>().ReverseMap();
        }
    }
}