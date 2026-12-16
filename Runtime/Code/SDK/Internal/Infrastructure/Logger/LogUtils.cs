using System;
using System.Collections.Generic;
using System.Text;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Logger
{
    internal static class LogUtils
    {
        private const string Redacted = "[redacted]";

        private static readonly HashSet<string> _redactedQueryParams = new(StringComparer.OrdinalIgnoreCase)
        {
            "token",
        };

        public static TyrLogLevels AllLogLevels => (TyrLogLevels)(-1);

        internal static string SanitiseUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return url;
            }

            int queryStart = url.IndexOf('?');

            if (queryStart < 0 || queryStart == url.Length - 1)
            {
                return url;
            }

            int queryEnd = url.Length;
            string query = url.Substring(queryStart + 1, queryEnd - queryStart - 1);
            string[] parameters = query.Split('&');
            StringBuilder sanitisedUri = new(url[..(queryStart + 1)]);

            for (int i = 0; i < parameters.Length; i++)
            {
                if (i > 0)
                {
                    sanitisedUri.Append('&');
                }

                string parameter = parameters[i];
                int separatorIndex = parameter.IndexOf('=');

                if (separatorIndex > 0)
                {
                    string parameterName = parameter[..separatorIndex];

                    string sanitisedParam = _redactedQueryParams.Contains(parameterName)
                        ? $"{parameterName}={Redacted}"
                        : parameter;

                    sanitisedUri.Append(sanitisedParam);
                }
                else
                {
                    sanitisedUri.Append(parameter);
                }
            }

            return sanitisedUri.ToString();
        }
    }
}
