using EmailSenderService.Models;

namespace EmailSenderService;

public class EmailFactory
{
    public Email ProcessEmail(Email email)
    {
        var recipients = new HashSet<string>(
            email.To.Concat(email.Copy),
            StringComparer.OrdinalIgnoreCase);

        var correctedCopy = new HashSet<string>(
            email.Copy,
            StringComparer.OrdinalIgnoreCase);

        var excludedDomains = Rules.GetExcludedDomains(recipients);
        var matchedDomains = Rules.GetSubstitutionDomains(recipients);

        foreach (var domain in matchedDomains)
        {
            var substitutions =
                Domains.GetAdressesByKey(domain, Domains.adressList);

            if (excludedDomains.Contains(domain))
            {
                correctedCopy.ExceptWith(substitutions);
                continue;
            }

            foreach (var address in substitutions)
            {
                if (!recipients.Contains(address))
                {
                    correctedCopy.Add(address);
                }
            }
        }

        return new Email
        {
            From = email.From,
            To = new HashSet<string>(
                email.To, StringComparer.OrdinalIgnoreCase),
            Copy = correctedCopy,
            BlindCopy = new HashSet<string>(
                email.BlindCopy, StringComparer.OrdinalIgnoreCase),
            Title = email.Title,
            Body = email.Body
        };
    }
}

