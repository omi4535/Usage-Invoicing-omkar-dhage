using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UsageInvoicing.Models;

namespace UsageInvoicing.services
{
    internal class InputLoader
    {
        internal List<UsageEntry> Load(String Path)
        {
            string filePath = Path;

            Console.ReadLine();
            if (!File.Exists(filePath))
            {
                Console.WriteLine("JSON file not found");
                return null;
            }

            string json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var data = JsonSerializer.Deserialize<List<JsonElement>>(json, options);
            List<UsageEntry> validUsages = new();
            foreach (var item in data)
            {
                try
                {
                    // CustomerId
                    string customerId =
                        item.TryGetProperty("CustomerId", out JsonElement cid) &&
                        cid.ValueKind == JsonValueKind.String
                            ? cid.GetString()
                            : null;

                    // API_Calls
                    int apiCalls =
                        item.TryGetProperty("API_Calls", out JsonElement api) &&
                        api.ValueKind == JsonValueKind.Number &&
                        api.TryGetInt32(out int a)
                            ? a
                            : throw new Exception();

                    // Storage_GB
                    double storage =
                        item.TryGetProperty("Storage_GB", out JsonElement st) &&
                        st.ValueKind == JsonValueKind.Number &&
                        st.TryGetDouble(out double s)
                            ? s
                            : throw new Exception();

                    // Compute_Minutes
                    int compute =
                        item.TryGetProperty("Compute_Minutes", out JsonElement cm) &&
                        cm.ValueKind == JsonValueKind.Number &&
                        cm.TryGetInt32(out int c)
                            ? c
                            : throw new Exception();

                    validUsages.Add(new UsageEntry
                    {
                        CustomerId = customerId,
                        API_Calls = apiCalls,
                        Storage_GB = storage,
                        Compute_Minutes = compute
                    });

                }
                catch
                {
                    string id =
                        item.TryGetProperty("CustomerId", out JsonElement cid) &&
                        cid.ValueKind == JsonValueKind.String
                            ? cid.GetString()
                            : "UNKNOWN";

                    Console.WriteLine($"Skipped invalid entry: Missing or invalid fields for CustomerId: {id}");
                }
            }
            return validUsages;
        }
    }
}
