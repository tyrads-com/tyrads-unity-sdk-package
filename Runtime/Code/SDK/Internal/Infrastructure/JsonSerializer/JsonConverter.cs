using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Logger;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.JsonSerializer
{
    internal static class JsonConverter
    {
        private static readonly ConcurrentDictionary<Type, IJsonConverter> _converters = new();

        public static void Register<T>(IJsonConverter<T> converter) where T : class
        {
            Type type = typeof(T);

            if (!_converters.TryAdd(type, converter))
            {
                TyrLog.Warning(
                    $"Converter for {type.Name} already registered ({converter.GetType().Name})",
                    LogTag.Core);
            }
        }

        public static T FromJson<T>(string json, bool useCustomDeserializer = false) where T : class
        {
            return FromJson<T>(json, useCustomDeserializer, out _, out _);
        }

        public static T FromJson<T>(
            string json,
            bool useCustomDeserializer,
            out string errorReason,
            out bool isParsingError) where T : class
        {
            errorReason = null;
            isParsingError = false;

            if (string.IsNullOrEmpty(json))
            {
                errorReason = "Response body is empty";
                isParsingError = true;
                TyrLog.Warning(errorReason, LogTag.Core);
                return null;
            }

            try
            {
                return useCustomDeserializer
                    ? Deserialize<T>(json, ref errorReason, ref isParsingError)
                    : DeserializeJsonWithJsonUtility<T>(json, ref errorReason, ref isParsingError);
            }
            catch (Exception ex)
            {
                errorReason = ex.Message;
                isParsingError = true;
                TyrLog.Exception($"Failed to deserialize JSON for {typeof(T).Name}: {ex.Message}", ex, LogTag.Core);
                return null;
            }
        }

        public static T Deserialize<T>(object root) where T : class
        {
            return Deserialize<T>(root, out _);
        }

        public static T Deserialize<T>(object root, out string errorReason) where T : class
        {
            errorReason = null;
            Type type = typeof(T);

            if (_converters.TryGetValue(type, out IJsonConverter converter))
            {
                T result = ((IJsonConverter<T>)converter).Deserialize(root);

                if (result == null)
                {
                    errorReason = $"Converter for {type.Name} could not map the response shape";
                }

                return result;
            }

            errorReason = $"No JSON converter registered for type '{type.FullName}'";
            TyrLog.Error(errorReason, LogTag.Core);
            return null;
        }

        public static string GetString(this Dictionary<string, object> root, string key, string defaultValue = null)
        {
            if (!root.TryGetValue(key, out object value) || value == null)
            {
                return defaultValue;
            }

            if (value is not string)
            {
                TyrLog.Warning($"Key '{key}' expected string, got {value.GetType().Name}", LogTag.Core);
            }

            return value.ToString();
        }

        public static int GetInt(this Dictionary<string, object> root, string key, int defaultValue = 0)
        {
            return root.TryGetValue(key, out object value) &&
                value is long longValue and >= int.MinValue and <= int.MaxValue
                    ? (int)longValue
                    : defaultValue;
        }

        public static long GetLong(this Dictionary<string, object> root, string key, long defaultValue = 0)
        {
            return root.TryGetValue(key, out object value) && value is long longValue
                ? longValue
                : defaultValue;
        }

        public static float GetFloat(this Dictionary<string, object> root, string key, float defaultValue = 0f)
        {
            if (!root.TryGetValue(key, out object value))
            {
                return defaultValue;
            }

            return value switch
            {
                double doubleValue => (float)doubleValue,
                long longValue => longValue,
                _ => defaultValue,
            };
        }

        public static double GetDouble(this Dictionary<string, object> root, string key, double defaultValue = 0.0)
        {
            if (!root.TryGetValue(key, out object value))
            {
                return defaultValue;
            }

            return value switch
            {
                double doubleValue => doubleValue,
                long longValue => longValue,
                _ => defaultValue,
            };
        }

        public static bool GetBool(this Dictionary<string, object> root, string key, bool defaultValue = false)
        {
            if (!root.TryGetValue(key, out object value) || value == null)
            {
                return defaultValue;
            }

            if (value is bool boolValue)
            {
                return boolValue;
            }

            string str = value.ToString().ToLowerInvariant();

            return str switch
            {
                "true" or "1" => true,
                "false" or "0" => false,
                _ => defaultValue,
            };
        }

        public static T GetEnum<T>(this Dictionary<string, object> root, string key, T defaultValue = default)
            where T : struct, Enum
        {
            if (!root.TryGetValue(key, out object value) || value == null)
            {
                return defaultValue;
            }

            if (value is long longValue)
            {
                Type enumType = typeof(T);

                return Enum.IsDefined(enumType, (int)longValue)
                    ? (T)Enum.ToObject(enumType, longValue)
                    : defaultValue;
            }

            string str = value.ToString();

            return Enum.TryParse(str, true, out T result) ? result : defaultValue;
        }

        public static T Get<T>(this Dictionary<string, object> root, string key) where T : class
        {
            return root.TryGetValue(key, out object raw) ? Deserialize<T>(raw) : null;
        }

        public static T[] GetArray<T>(this Dictionary<string, object> root, string key) where T : class
        {
            if (!root.TryGetValue(key, out object raw) ||
                raw is not IList<object> collection)
            {
                return Array.Empty<T>();
            }

            T[] result = new T[collection.Count];

            for (int i = 0; i < collection.Count; i++)
            {
                object item = collection[i];
                T element = Deserialize<T>(item);

                if (element == null)
                {
                    TyrLog.Warning($"Failed to deserialize element {i} of '{key}'", LogTag.Core);
                }

                result[i] = element;
            }

            return result;
        }

        public static Dictionary<string, T> GetDictionary<T>(this Dictionary<string, object> root, string key)
            where T : class
        {
            if (!root.TryGetValue(key, out object raw) || raw is not Dictionary<string, object> dictionary)
            {
                return new Dictionary<string, T>(0);
            }

            Dictionary<string, T> result = new(dictionary.Count);

            foreach (KeyValuePair<string, object> valuePair in dictionary)
            {
                result[valuePair.Key] = Deserialize<T>(valuePair.Value);
            }

            return result;
        }

        private static T Deserialize<T>(string json, ref string errorReason, ref bool isParsingError) where T : class
        {
            object root = Json.Deserialize(json);

            if (root == null)
            {
                errorReason = $"Malformed JSON text for {typeof(T).Name}";
                isParsingError = true;
                TyrLog.Error(errorReason, LogTag.Core);
                return null;
            }

            T result = Deserialize<T>(root, out string shapeErrorReason);

            if (result != null)
            {
                return result;
            }

            errorReason = shapeErrorReason;
            isParsingError = false;

            return null;
        }

        private static T DeserializeJsonWithJsonUtility<T>(string json, ref string errorReason, ref bool isParsingError)
            where T : class
        {
            T unityResult = JsonUtility.FromJson<T>(json);

            if (unityResult != null)
            {
                return unityResult;
            }

            errorReason = $"JsonUtility could not map JSON to {typeof(T).Name}";
            isParsingError = false;

            return null;
        }
    }
}
