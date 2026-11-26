using BloodBank.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BloodBank.Infrastructure.Helper
{
    public class EmailbodyBuilder : IEmailBodyBuilder
    {
        public string GenerateEmailBody(string template, Dictionary<string, string> templateModel)
        {
            var assembely = Assembly.GetExecutingAssembly();

            var resourceName = $"BloodBank.Infrastructure.Templetes.{template}.html";

            using var stream = assembely.GetManifestResourceStream(resourceName);

            if (stream is null)
                throw new FileNotFoundException(
                    $"Email template '{template}' was not found.");

            using var reader = new StreamReader(stream);

            var body = reader.ReadToEnd();

            foreach (var item in templateModel)
                body = body.Replace(item.Key, item.Value);

            return body;

        }
    }
}
