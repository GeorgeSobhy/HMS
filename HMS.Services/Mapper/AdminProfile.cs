using AutoMapper;
using Microsoft.AspNetCore.Http;
using HMS.Entities.Entities;


using HMS.Models.Models;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;
namespace HMS.Services.Mapper;

public class AdminProfile : Profile
{
    public AdminProfile()
    {
        CreateMap<CreateCityRequest, City>();
        CreateMap<City, AdminCityResponse>();       

    }
}
