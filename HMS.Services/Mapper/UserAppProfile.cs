using AutoMapper;
using Microsoft.AspNetCore.Http;
using HMS.Entities.Entities;
using HMS.Models.Models;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Responses;
using HMS.Models.Responses.User_Responses;
namespace HMS.Services.Mapper;

public class UserAppProfile : Profile
{
    public UserAppProfile()
    {

        CreateMap<Room, RoomResponse>();
        CreateMap<AppBooking, BookingResponse>();


    }
}
