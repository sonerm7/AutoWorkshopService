using AutoMapper;
using AutoWorkshopService.Application.DTOs.Appointments;
using AutoWorkshopService.Application.DTOs.Cars;
using AutoWorkshopService.Domain.Entities;

namespace AutoWorkshopService.Application.Mapping;

public class WorkshopMappingProfile : Profile
{
    public WorkshopMappingProfile()
    {
        CreateMap<CreateCarRequest, Car>();
        CreateMap<UpdateCarRequest, Car>();
        CreateMap<Car, CarResponse>();

        CreateMap<CreateAppointmentRequest, Appointment>();
        CreateMap<Appointment, AppointmentResponse>();
    }
}
