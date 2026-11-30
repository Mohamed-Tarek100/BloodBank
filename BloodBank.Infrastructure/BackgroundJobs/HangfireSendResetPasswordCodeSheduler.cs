using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Application.Features.Identity.Jobs;
using BloodBank.Infrastructure.BackgroundJobs.Models;
using Hangfire;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.BackgroundJobs
{
    internal class HangfireSendResetPasswordCodeSheduler(IBackgroundJobClient backgroundJobClient):ISendResetPasswordCodeScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;

       

        public void Enqueue(AppUserConfimationEmailDto user, string code)
        {
            var job = Job.FromExpression<SendResetPasswordCodeJob>(
                j => j.ExecuteAsync(user, code, CancellationToken.None));

            _backgroundJobClient.Create(job, new EnqueuedState(HangfireQueues.Emails));
        }
    }
}
