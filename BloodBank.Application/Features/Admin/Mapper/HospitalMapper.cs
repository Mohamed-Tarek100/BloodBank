using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Hospital;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Mapper
{
    public static class HospitalMapper
    {
        public static HospitalDto ToDto(this Domain.Features.Hospital.Hospital entity,HospitalAspUserDto aspUserDto)
        {
            ArgumentNullException.ThrowIfNull(entity);

            return new HospitalDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Governorate = entity.Area.Governorate,
                City = entity.Area.City,
                Address = entity.Location.Address!,
                Phone =aspUserDto.phone,
                Email = aspUserDto.email,
                License = entity.License,
                Beds = entity.Beds,
                Status = entity.Status.ToString().ToLowerInvariant(),
                Verified = entity.Verified,
                Latitude = entity.Location.Latitude,
                Longitude = entity.Location.Longitude,
                CreatedAt = entity.CreatedAtUtc
            };
        }

        //public static List<HospitalDto> ToDtos(this IEnumerable<Hospital> entities)
        //{
        //    return [.. entities.Select(e => e.ToDto())];
        //}
    }
}
