using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization
{
    internal static class InitializeRequestBodyExtension
    {
        private static readonly Dictionary<Type, Func<object, string>> _customTypeWriters = new()
        {
            { typeof(DeviceData), obj => SerializeFilteredDeviceData((DeviceData)obj) },
        };
        private static readonly FieldInfo[] _initializeRequestBodyFields =
            typeof(InitializeRequestBody).GetFields(BindingFlags.Public | BindingFlags.Instance);

        public static string ToJson(this InitializeRequestBody body)
        {
            return body == null
                ? TyrConstants.Common.EmptyJson
                : SerializeInitializeRequestBody(body);
        }

        private static string SerializeInitializeRequestBody(InitializeRequestBody body)
        {
            StringBuilder stringBuilder = new(256);
            JsonObjectWriter jsonWriter = new(stringBuilder, _customTypeWriters);

            foreach (FieldInfo field in _initializeRequestBodyFields)
            {
                object value = field.GetValue(body);

                if (IsNullableValueType(field.FieldType))
                {
                    if (value == null)
                    {
                        continue;
                    }

                    object actualValue = field.FieldType.GetProperty("Value")?.GetValue(value);

                    if (field.Name is nameof(body.gender) or nameof(body.age) && actualValue is 0)
                    {
                        continue;
                    }

                    value = actualValue;
                }

                jsonWriter.WriteProperty(field.Name, value);
            }

            jsonWriter.Dispose();

            return stringBuilder.ToString();
        }

        private static bool IsNullableValueType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        private static string SerializeFilteredDeviceData(DeviceData deviceData)
        {
            DeviceDataFilterer filteredDeviceData = new(deviceData);

            switch (Application.platform)
            {
                case RuntimePlatform.Android:
                    filteredDeviceData.FilterSpecifiedFields(
                        new[]
                        {
                            nameof(deviceData.identifierForVendor),
                            nameof(deviceData.deviceName),
                            nameof(deviceData.modelName),
                        });

                    break;
                case RuntimePlatform.IPhonePlayer:
                    filteredDeviceData.FilterEmptyFields();

                    filteredDeviceData.FilterSpecifiedFields(
                        new[]
                        {
                            nameof(deviceData.isVpnActive),
                            nameof(deviceData.timeZoneOffset),
                        });

                    break;
                default:
                    filteredDeviceData.FilterEmptyFields();
                    break;
            }

            return filteredDeviceData.ToJson();
        }
    }
}
