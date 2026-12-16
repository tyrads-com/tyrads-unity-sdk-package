using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TyrAds.Internal.Infrastructure.JsonSerializer
{
    internal sealed class JsonObjectWriter : IDisposable
    {
        private const string NullValue = "null";
        private const char QuarterMarkChar = '"';

        private readonly Dictionary<Type, Func<object, string>> _customWriters;
        private readonly StringBuilder _stringBuilder;

        private bool _first = true;

        public JsonObjectWriter(
            StringBuilder stringBuilder,
            Dictionary<Type, Func<object, string>> customWriters = null)
        {
            _stringBuilder = stringBuilder;
            _customWriters = customWriters ?? new Dictionary<Type, Func<object, string>>();
            _stringBuilder.Append('{');
        }

        public void Dispose()
        {
            _stringBuilder.Append('}');
        }

        public void WriteProperty(string name, object value)
        {
            if (!_first)
            {
                _stringBuilder.Append(',');
            }

            _first = false;

            _stringBuilder
                .Append(QuarterMarkChar)
                .Append(name)
                .Append(QuarterMarkChar)
                .Append(':');

            WriteValue(value);
        }

        private void WriteValue(object value)
        {
            if (value == null)
            {
                _stringBuilder.Append(NullValue);
                return;
            }

            Type t = value.GetType();

            if (_customWriters.TryGetValue(t, out Func<object, string> customWriter))
            {
                string writerResult = customWriter(value);
                _stringBuilder.Append(writerResult);
                return;
            }

            switch (value)
            {
                case string stringValue:
                    AppendString(_stringBuilder, stringValue);
                    return;

                case bool boolValue:
                    _stringBuilder.Append(boolValue ? "true" : "false");
                    return;

                case sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal:
                    _stringBuilder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                    return;

                default:
                    AppendString(_stringBuilder, value.ToString());
                    return;
            }
        }

        private static void AppendString(StringBuilder stringBuilder, string s)
        {
            stringBuilder
                .Append(QuarterMarkChar)
                .Append(EscapeJsonString(s))
                .Append(QuarterMarkChar);
        }

        private static string EscapeJsonString(string stringValue)
        {
            if (string.IsNullOrEmpty(stringValue))
            {
                return stringValue;
            }

            return stringValue.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}
