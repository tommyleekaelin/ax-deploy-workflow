using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace DeployLib
{
    // Maps sensor IDs (e.g. 6030111) to human-readable names (e.g. "Berta"), read from sensors.yaml.
    // The sensor ID stays the key everywhere (files, log); the name is only for display.
    public class SensorNames
    {
        // Structure of sensors.yaml: "sensors:" followed by "id: name" lines
        private class SensorFile
        {
            public Dictionary<int, string> Sensors { get; set; } = new Dictionary<int, string>();
        }

        private readonly Dictionary<int, string> names = new Dictionary<int, string>();

        public string FileName { get; private set; }

        public int Count { get { return names.Count; } }

        public bool Load(string fileName)
        {
            FileName = fileName;
            names.Clear();

            if (!File.Exists(fileName))
            {
                Console.WriteLine("WARNING: Sensor name file not found: " + fileName);
                return false;
            }

            try
            {
                IDeserializer deserializer = new DeserializerBuilder()
                    .WithNamingConvention(LowerCaseNamingConvention.Instance)   // "sensors" in the file -> Sensors property
                    .IgnoreUnmatchedProperties()                               // ignore any other keys
                    .Build();
                SensorFile data = deserializer.Deserialize<SensorFile>(File.ReadAllText(fileName));

                // Copy names, skip empty ones and warn about duplicates
                var usedNames = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                if (data != null && data.Sensors != null)
                {
                    foreach (var pair in data.Sensors)
                    {
                        string name = (pair.Value ?? "").Trim();
                        if (name.Length == 0) { continue; }
                        if (usedNames.TryGetValue(name, out int otherId))
                        {
                            Console.WriteLine($"WARNING: Sensor name '{name}' is used for #{otherId} and #{pair.Key}.");
                        }
                        usedNames[name] = pair.Key;
                        names[pair.Key] = name;
                    }
                }

                Console.WriteLine($"NOTE: Loaded {names.Count} sensor name(s) from {fileName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Problem reading sensor names from " + fileName + ": " + ex.Message);
                return false;
            }
        }

        // Name of a sensor, or null if it has no name
        public string GetName(int deviceId)
        {
            return names.TryGetValue(deviceId, out string name) ? name : null;
        }

        // Text for the device list: "Berta (6030111)", or only the ID if there is no name
        public string GetDisplayName(int deviceId)
        {
            string name = GetName(deviceId);
            return name != null ? $"{name} ({deviceId})" : $"{deviceId} (no name)";
        }
    }
}