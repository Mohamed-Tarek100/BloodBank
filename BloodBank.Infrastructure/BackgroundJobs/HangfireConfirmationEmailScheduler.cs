using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Application.Features.Identity.Jobs;
using BloodBank.Infrastructure.BackgroundJobs.Models;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace BloodBank.Infrastructure.BackgroundJobs
{
    public class HangfireConfirmationEmailScheduler(IBackgroundJobClient jobClient) :IEmailConfirmationEmailScheduler 
    {
        private readonly IBackgroundJobClient _jobClient = jobClient;

       
        public void Enqueue(AppUserConfimationEmailDto user, string code)
        {
            var job = Job.FromExpression<EmailConfirmationJob>(
                j => j.ExecuteAsync(user, code, CancellationToken.None));

            _jobClient.Create(job, new EnqueuedState(HangfireQueues.Emails));
        }
    }
}
