using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IEmailBodyBuilder
    {

        public string GenerateEmailBody(string template, Dictionary<string, string> templateModel);

    }
}
