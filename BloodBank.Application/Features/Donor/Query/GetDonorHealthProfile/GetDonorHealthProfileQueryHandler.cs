using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Query.GetDonorProfile
{
    public class GetDonorHealthProfileQueryHandler(IAppDbContext context) : IRequestHandler<GetDonorHealthProfileQuery, Result<DonorHealthProfileDto>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result<DonorHealthProfileDto>> Handle(GetDonorHealthProfileQuery request, CancellationToken cancellationToken)
        {
            var donorUser = await _context.Donors.AsNoTracking().FirstOrDefaultAsync(x => x.UserId==request.userId, cancellationToken);

            if(donorUser is null)
            {
                return ApplicationErrors.DonorNotFound;
            }

            var donor = await _context.DonorProfileHealth.AsNoTracking().FirstOrDefaultAsync(x => x.DonorId == donorUser!.Id, cancellationToken);

            if( donor is null )
            {
                return ApplicationErrors.ProfileNotFound;
            }

            

            var result = new DonorHealthProfileDto(donor.DonorId,
                donor.HasDonatedBefore,
                donor.PreviousDonationCount,
                donorUser!.LastDonationDate,
                donorUser.WeightKg ?? 0,
                donor.HasAnemia.ToString(),
                donor.TakesMedicationRegularly.ToString(),
                donor.HasChronicDisease,
                donor.ChronicDiseaseDetails,
                donor.WasPreventedFromDonating,
                donor.PreventionReason,
                donor.HasAllergy,
                donor.AllergyDetails,
                donor.HadRecentSurgery,
                donor.SurgeryDetails,
                donor.PregnancyStatus.ToString(),
                donor.CreatedAtUtc);

            return result;

        }
    }
}
