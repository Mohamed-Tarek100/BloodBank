using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.BackgroundJobs.Models
{
    public class HangfireQueues
    {

        public const string Emails = "emails";
        public const string Default = "default";


        public static readonly string[] All = [Emails, Default];
    }
}
