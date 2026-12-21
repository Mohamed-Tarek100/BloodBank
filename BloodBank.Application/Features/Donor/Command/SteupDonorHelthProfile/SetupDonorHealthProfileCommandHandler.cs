using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.SteupDonorHelthProfile
{
    public class SetupDonorHealthProfileCommandHandler(IAppDbContext context,IUser user) : IRequestHandler<SetupDonorHelthProfileCommand, Result<DonorHealthProfileDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<DonorHealthProfileDto>> Handle(SetupDonorHelthProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            var donor = await _context.Donors.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);


            if (donor is null)
                return ApplicationErrors.ProfileNotFound;

           
            var basic = donor.UpdateBasicDetails(request.BirthDate, request.Gender);
            if (basic.IsError)
                return basic.Errors;

            
            var details = donor.UpdateHealthDetails(
                request.BloodTypes,
                request.WeightKg,
                request.LastDonationDate,
                chronicConditions: null,
                currentMedication: null,
                emergencyContact: null);

            if (details.IsError)
                return details.Errors;

            
            var health = await _context.DonorProfileHealth
                .FirstOrDefaultAsync(h => h.DonorId == donor.Id, cancellationToken);

            if (health is null)
            {
                var created = DonorProfileHealth.Create(
                    Guid.NewGuid(),
                    donor.Id,
                    request.HasDonatedBefore,
                    request.PreviousDonationCount,
                    request.HasAnemia,
                    request.TakesMedicationRegularly,
                    request.HasChronicDisease,
                    request.ChronicDiseaseDetails,
                    request.WasPreventedFromDonating,
                    request.PreventionReason,
                    request.HasAllergy,
                    request.AllergyDetails,
                    request.HadRecentSurgery,
                    request.SurgeryDetails,
                    request.PregnancyStatus);

                if (created.IsError)
                    return created.Errors;

                health = created.Value;
                await _context.DonorProfileHealth.AddAsync(health, cancellationToken);
            }
            else
            {
                var updated = health.Update(
                    request.HasDonatedBefore,
                    request.PreviousDonationCount,
                    request.HasAnemia,
                    request.TakesMedicationRegularly,
                    request.HasChronicDisease,
                    request.ChronicDiseaseDetails,
                    request.WasPreventedFromDonating,
                    request.PreventionReason,
                    request.HasAllergy,
                    request.AllergyDetails,
                    request.HadRecentSurgery,
                    request.SurgeryDetails,
                    request.PregnancyStatus);

                if (updated.IsError)
                    return updated.Errors;
            }

           
            donor.MarkProfileCompleted();

            await _context.SaveChangesAsync(cancellationToken);


            return new DonorHealthProfileDto(
     donor.Id,
     health.HasDonatedBefore,
     health.PreviousDonationCount,
     donor.LastDonationDate,
     donor.WeightKg ?? 0,
     health.HasAnemia.ToString(),
     health.TakesMedicationRegularly.ToString(),
     health.HasChronicDisease,
     health.ChronicDiseaseDetails,
     health.WasPreventedFromDonating,
     health.PreventionReason,
     health.HasAllergy,
     health.AllergyDetails,
     health.HadRecentSurgery,
     health.SurgeryDetails,
     health.PregnancyStatus.ToString(),
     health.CreatedAtUtc);
        }
    }
}
