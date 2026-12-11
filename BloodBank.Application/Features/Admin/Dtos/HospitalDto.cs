using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Dtos
{
    public sealed class HospitalDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public string Governorate { get; init; } = default!;
        public string City { get; init; } = default!;
        public string Address { get; init; } = default!;
        public string Phone { get; init; } = default!;
        public string Email { get; init; } = default!;
        public string License { get; init; } = default!;
        public int Beds { get; init; }
        public string Status { get; init; } = default!;
        public bool Verified { get; init; }
        public double Latitude { get; init; }
        public double Longitude { get; init; }
        public DateTimeOffset CreatedAt { get; init; }


        public HospitalDto() { }

        
        public HospitalDto(
            Guid id,
            string name,
            string governorate,
            string city,
            string address,
            string phone,
            string email,
            string license,
            int beds,
            string status,
            bool verified,
            double latitude,
            double longitude,
            DateTimeOffset createdAt)
        {
            Id = id;
            Name = name;
            Governorate = governorate;
            City = city;
            Address = address;
            Phone = phone;
            Email = email;
            License = license;
            Beds = beds;
            Status = status;
            Verified = verified;
            Latitude = latitude;
            Longitude = longitude;
            CreatedAt = createdAt;
        }
    }
}
