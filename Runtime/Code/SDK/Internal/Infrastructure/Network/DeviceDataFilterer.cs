using System.Collections.Generic;
using System.Reflection;
using System.Text;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.Network
{
    internal class DeviceDataFilterer
    {
        private readonly FieldInfo[] _deviceDataFields =
            typeof(DeviceData).GetFields(BindingFlags.Public | BindingFlags.Instance);
        private readonly Dictionary<string, object> _data;
        private readonly DeviceData _deviceData;

        public DeviceDataFilterer(DeviceData deviceData)
        {
            _deviceData = deviceData;
            _data = new Dictionary<string, object>();

            if (deviceData == null)
            {
                return;
            }

            foreach (FieldInfo field in _deviceDataFields)
            {
                object value = field.GetValue(_deviceData);
                _data[field.Name] = value;
            }
        }

        public void FilterEmptyFields()
        {
            if (_deviceData == null)
            {
                return;
            }

            foreach (FieldInfo field in _deviceDataFields)
            {
                object value = field.GetValue(_deviceData);

                if (field.FieldType != typeof(string))
                {
                    continue;
                }

                string stringValue = (string)value;

                if (string.IsNullOrEmpty(stringValue))
                {
                    _data.Remove(field.Name);
                }
            }
        }

        public void FilterSpecifiedFields(string[] fieldNameToIgnore)
        {
            if (_deviceData == null)
            {
                return;
            }

            foreach (string fieldName in fieldNameToIgnore)
            {
                _data.Remove(fieldName);
            }
        }

        public string ToJson()
        {
            if (_data.Count == 0)
            {
                return TyrConstants.Common.EmptyJson;
            }

            StringBuilder stringBuilder = new(_data.Count * 16);
            JsonObjectWriter jsonWriter = new(stringBuilder);

            foreach (KeyValuePair<string, object> kvp in _data)
            {
                jsonWriter.WriteProperty(kvp.Key, kvp.Value);
            }

            jsonWriter.Dispose();

            return stringBuilder.ToString();
        }
    }
}
