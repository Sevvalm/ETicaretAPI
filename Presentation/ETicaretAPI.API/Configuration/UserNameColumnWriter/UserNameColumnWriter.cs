using Serilog.Core;
using Serilog.Events;

namespace ETicaretAPI.API.Configurations.ColumnWriters
{
    public class UsernameColumnWriter : ILogEventEnricher
    {
        private readonly string _userName;
        public UsernameColumnWriter(string userName)
        {
            _userName = userName;
        }
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var userNameProperty = new LogEventProperty("user_name", new ScalarValue(_userName));
            logEvent.AddPropertyIfAbsent(userNameProperty);
        }
    }
}
