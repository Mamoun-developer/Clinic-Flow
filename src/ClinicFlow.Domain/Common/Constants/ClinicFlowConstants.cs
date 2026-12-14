using System.Text.RegularExpressions;

namespace ClinicFlow.Domain.Common.Constants;

public static partial class ClinicFlowConstants
{
    public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    [GeneratedRegex(EmailPattern, RegexOptions.IgnoreCase)]
    public static partial Regex EmailRegex();
}