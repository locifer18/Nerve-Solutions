using Shared.Models;

namespace Server.Services
{
    public interface IDataLookupService
    {
        int? Lookup(string query);
    }

    public class DataLookupService : IDataLookupService
    {
        // query format: "SetA-One"
        public int? Lookup(string query)
        {
            var parts = query.Split(Shared.Constants.Delimiter, 2);
            if (parts.Length != 2) return null;

            var setKey   = parts[0].Trim();
            var valueKey = parts[1].Trim();

            if (!DataCollection.Store.TryGetValue(setKey, out var subset)) return null;
            if (!subset.TryGetValue(valueKey, out var value)) return null;

            return value;
        }
    }
}
