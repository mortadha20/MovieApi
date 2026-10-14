using AutoMapper;
using MoviesApi.Dtos;
using MoviesApi.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MoviesApi.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Movie, MovieDetailsDto>();

            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.Poster, opt => opt.Ignore());
        }
    }
}