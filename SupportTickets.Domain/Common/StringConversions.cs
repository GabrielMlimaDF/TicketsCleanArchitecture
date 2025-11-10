using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SupportTickets.Domain.Common
{
    public static class StringConversions
    {
        public static readonly ValueConverter<string, string> ToUpper =
            new(v => v.ToUpperInvariant(), v => v);
    }
}