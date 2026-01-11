using System.Globalization;
using System.Text.RegularExpressions;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;
using StockAlertBot.Application.WhatsappAlertsParsing;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.Notifications.WhatsappAlertsParser
{
    public class AlertTextParser : IAlertTextParser
    {
        private static readonly Regex _regex =
            new Regex(
                @"^\s*(?<symbol>[A-Za-z]+)\s*(?<op>>=|<=|>|<)\s*(?<price>\d+(\.\d+)?)\s*$",
                RegexOptions.Compiled);

        public ParsedAlertRequest? Parse(string message)
        {
            var match = _regex.Match(message);

            if (!match.Success)
                return null;

            var op = match.Groups["op"].Value;

            return new ParsedAlertRequest
            {
                StockSymbol = match.Groups["symbol"].Value.ToUpperInvariant(),
                Condition = MapOperatorToEnum(op),   // ✅ ENUM, NOT STRING
                TargetPrice = decimal.Parse(
                    match.Groups["price"].Value,
                    CultureInfo.InvariantCulture)
            };
        }

        private static AlertCondition MapOperatorToEnum(string op)
        {
            return op switch
            {
                ">"  => AlertCondition.GreaterThan,
                "<"  => AlertCondition.LessThan,
                ">=" => AlertCondition.GreaterThanOrEqual,
                "<=" => AlertCondition.LessThanOrEqual,
                _ => throw new InvalidOperationException($"Unsupported operator: {op}")
            };
        }
    }
}
