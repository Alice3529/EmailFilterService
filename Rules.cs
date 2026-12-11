namespace EmailSenderService;

public static class Rules
{
    public static HashSet<string> GetSubstitutionDomains(IEnumerable<string> emailList)
    {
        var addresses = new HashSet<string>(emailList, StringComparer.OrdinalIgnoreCase);

        var substitutionsDomain = new HashSet<string>();

        foreach (var adress in addresses)
        {
            foreach (string domain in Domains.domainList)
            {
                if (adress.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase))
                {
                    substitutionsDomain.Add(domain);
                }
            }
        }

        return substitutionsDomain;
    }


    public static HashSet<string> GetExcludedDomains(IEnumerable<string> emailList)
    {
        var addresses = new HashSet<string>(emailList, StringComparer.OrdinalIgnoreCase);

        var expectedDomains = new HashSet<string>();

        foreach (var adress in addresses)
        {
            foreach (string exceptAdresses in Domains.exceptionsList)
            {
                if (string.Equals(adress, exceptAdresses, StringComparison.OrdinalIgnoreCase))
                {
                    expectedDomains.Add(Domains.GetKeyByAdress(exceptAdresses));
                }
            }
        }

        return expectedDomains;
    }
}

