/*
 * Copyright (c) 2013 Calvin Rien
 *
 * Permission is hereby granted, free of charge, to any person obtaining
 * a copy of this software and associated documentation files (the
 * "Software"), to deal in the Software without restriction, including
 * without limitation the rights to use, copy, modify, merge, publish,
 * distribute, sublicense, and/or sell copies of the Software, and to
 * permit persons to whom the Software is furnished to do so, subject to
 * the following conditions:
 *
 * The above copyright notice and this permission notice shall be
 * included in all copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
 * EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
 * MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
 * IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
 * CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT,
 * TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
 * SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TyrAds.Internal.Infrastructure.JsonSerializer
{
    /// <summary>
    ///     This class encodes and decodes JSON strings.
    ///     Spec. details, see http://www.json.org/
    ///     JSON uses Arrays and Objects. These correspond here to the datatypes IList and IDictionary.
    ///     All numbers are parsed to doubles.
    /// </summary>
    internal static class Json
    {
        private sealed class Parser : IDisposable
        {
            private enum Token
            {
                None,
                CurlyOpen,
                CurlyClose,
                SquaredOpen,
                SquaredClose,
                Colon,
                Comma,
                String,
                Number,
                True,
                False,
                Null,
            }

            private const string WordBreak = "{}[],:\"";

            private StringReader _json;

            private char PeekChar => Convert.ToChar(_json.Peek());

            private char NextChar => Convert.ToChar(_json.Read());

            private string NextWord
            {
                get
                {
                    StringBuilder word = new();

                    while (!IsWordBreak(PeekChar))
                    {
                        word.Append(NextChar);

                        if (_json.Peek() == -1)
                        {
                            break;
                        }
                    }

                    return word.ToString();
                }
            }

            private Token NextToken
            {
                get
                {
                    EatWhitespace();

                    if (_json.Peek() == -1)
                    {
                        return Token.None;
                    }

                    switch (PeekChar)
                    {
                        case '{':
                            return Token.CurlyOpen;
                        case '}':
                            _json.Read();

                            return Token.CurlyClose;
                        case '[':
                            return Token.SquaredOpen;
                        case ']':
                            _json.Read();

                            return Token.SquaredClose;
                        case ',':
                            _json.Read();

                            return Token.Comma;
                        case '"':
                            return Token.String;
                        case ':':
                            return Token.Colon;
                        case '0':
                        case '1':
                        case '2':
                        case '3':
                        case '4':
                        case '5':
                        case '6':
                        case '7':
                        case '8':
                        case '9':
                        case '-':
                            return Token.Number;
                    }

                    return NextWord switch
                    {
                        "false" => Token.False,
                        "true" => Token.True,
                        "null" => Token.Null,
                        _ => Token.None,
                    };
                }
            }

            private Parser(string jsonString)
            {
                _json = new StringReader(jsonString);
            }

            public void Dispose()
            {
                _json.Dispose();
                _json = null;
            }

            private Dictionary<string, object> ParseObject()
            {
                Dictionary<string, object> table = new();

                _json.Read();

                while (true)
                {
                    switch (NextToken)
                    {
                        case Token.None:
                            return null;
                        case Token.Comma:
                            continue;
                        case Token.CurlyClose:
                            return table;
                        default:
                            string name = ParseString();

                            if (name == null)
                            {
                                return null;
                            }

                            if (NextToken != Token.Colon)
                            {
                                return null;
                            }

                            _json.Read();

                            table[name] = ParseValue();

                            break;
                    }
                }
            }

            private List<object> ParseArray()
            {
                List<object> array = new();

                _json.Read();

                bool parsing = true;

                while (parsing)
                {
                    Token nextToken = NextToken;

                    switch (nextToken)
                    {
                        case Token.None:
                            return null;
                        case Token.Comma:
                            continue;
                        case Token.SquaredClose:
                            parsing = false;

                            break;
                        default:
                            object value = ParseByToken(nextToken);

                            array.Add(value);

                            break;
                    }
                }

                return array;
            }

            private object ParseValue()
            {
                Token nextToken = NextToken;

                return ParseByToken(nextToken);
            }

            private object ParseByToken(Token token)
            {
                return token switch
                {
                    Token.String => ParseString(),
                    Token.Number => ParseNumber(),
                    Token.CurlyOpen => ParseObject(),
                    Token.SquaredOpen => ParseArray(),
                    Token.True => true,
                    Token.False => false,
                    _ => null,
                };
            }

            private string ParseString()
            {
                StringBuilder s = new();
                char c;

                _json.Read();

                bool parsing = true;

                while (parsing)
                {
                    if (_json.Peek() == -1)
                    {
                        parsing = false;

                        break;
                    }

                    c = NextChar;

                    switch (c)
                    {
                        case '"':
                            parsing = false;

                            break;
                        case '\\':
                            if (_json.Peek() == -1)
                            {
                                parsing = false;

                                break;
                            }

                            c = NextChar;

                            switch (c)
                            {
                                case '"':
                                case '\\':
                                case '/':
                                    s.Append(c);

                                    break;
                                case 'b':
                                    s.Append('\b');

                                    break;
                                case 'f':
                                    s.Append('\f');

                                    break;
                                case 'n':
                                    s.Append('\n');

                                    break;
                                case 'r':
                                    s.Append('\r');

                                    break;
                                case 't':
                                    s.Append('\t');

                                    break;
                                case 'u':
                                    char[] hex = new char[4];

                                    for (int i = 0; i < 4; i++)
                                    {
                                        hex[i] = NextChar;
                                    }

                                    s.Append((char)Convert.ToInt32(new string(hex), 16));

                                    break;
                            }

                            break;
                        default:
                            s.Append(c);

                            break;
                    }
                }

                return s.ToString();
            }

            private object ParseNumber()
            {
                string number = NextWord;

                if (number.IndexOf('.') == -1 && number.IndexOf('e') == -1 && number.IndexOf('E') == -1)
                {
                    long.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out long parsedInt);

                    return parsedInt;
                }

                double.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedDouble);

                return parsedDouble;
            }

            private void EatWhitespace()
            {
                while (char.IsWhiteSpace(PeekChar))
                {
                    _json.Read();

                    if (_json.Peek() == -1)
                    {
                        break;
                    }
                }
            }

            public static object Parse(string jsonString)
            {
                using Parser instance = new(jsonString);
                return instance.ParseValue();
            }

            private static bool IsWordBreak(char c)
            {
                return char.IsWhiteSpace(c) || WordBreak.IndexOf(c) != -1;
            }
        }

        private sealed class Serializer
        {
            private readonly StringBuilder _builder;

            private Serializer()
            {
                _builder = new StringBuilder();
            }

            private void SerializeValue(object value)
            {
                IList asList;
                IDictionary asDict;
                string asStr;

                if (value == null)
                {
                    _builder.Append("null");
                }
                else if ((asStr = value as string) != null)
                {
                    SerializeString(asStr);
                }
                else if (value is bool)
                {
                    _builder.Append(value.ToString().ToLower());
                }
                else if ((asList = value as IList) != null)
                {
                    SerializeArray(asList);
                }
                else if ((asDict = value as IDictionary) != null)
                {
                    SerializeObject(asDict);
                }
                else if (value is char)
                {
                    SerializeString(new string((char)value, 1));
                }
                else
                {
                    SerializeOther(value);
                }
            }

            private void SerializeObject(IDictionary obj)
            {
                bool first = true;

                _builder.Append('{');

                foreach (object e in obj.Keys)
                {
                    if (!first)
                    {
                        _builder.Append(',');
                    }

                    SerializeString(e.ToString());
                    _builder.Append(':');

                    SerializeValue(obj[e]);

                    first = false;
                }

                _builder.Append('}');
            }

            private void SerializeArray(IList anArray)
            {
                _builder.Append('[');

                bool first = true;

                foreach (object obj in anArray)
                {
                    if (!first)
                    {
                        _builder.Append(',');
                    }

                    SerializeValue(obj);

                    first = false;
                }

                _builder.Append(']');
            }

            private void SerializeString(string str)
            {
                _builder.Append('\"');

                char[] charArray = str.ToCharArray();

                foreach (char c in charArray)
                {
                    switch (c)
                    {
                        case '"':
                            _builder.Append("\\\"");

                            break;
                        case '\\':
                            _builder.Append("\\\\");

                            break;
                        case '\b':
                            _builder.Append("\\b");

                            break;
                        case '\f':
                            _builder.Append("\\f");

                            break;
                        case '\n':
                            _builder.Append("\\n");

                            break;
                        case '\r':
                            _builder.Append("\\r");

                            break;
                        case '\t':
                            _builder.Append("\\t");

                            break;
                        default:
                            int codepoint = Convert.ToInt32(c);

                            if (codepoint is >= 32 and <= 126)
                            {
                                _builder.Append(c);
                            }
                            else
                            {
                                _builder.Append("\\u");
                                _builder.Append(codepoint.ToString("x4"));
                            }

                            break;
                    }
                }

                _builder.Append('\"');
            }

            private void SerializeOther(object value)
            {
                switch (value)
                {
                    // Ensure we serialize Numbers using decimal (.) characters; avoid using comma (,) for
                    // decimal separator. Use CultureInfo.InvariantCulture.
                    // NOTE: decimals lose precision during serialization.
                    // They always have, I'm just letting you know.
                    // Previously floats and doubles lost precision too.
                    case float floatValue:
                        _builder.Append(floatValue.ToString("R", CultureInfo.InvariantCulture));
                        break;
                    case int or uint or long or sbyte or byte or short or ushort or ulong:
                        _builder.Append(value);
                        break;
                    case double or decimal:
                        _builder.Append(Convert.ToDouble(value).ToString("R", CultureInfo.InvariantCulture));
                        break;
                    default:
                        SerializeString(value.ToString());
                        break;
                }
            }

            public static string SerializeToJson(object obj)
            {
                Serializer instance = new();

                instance.SerializeValue(obj);

                return instance._builder.ToString();
            }
        }

        /// <summary>
        ///     Parses the string json into a value
        /// </summary>
        /// <param name="json">A JSON string.</param>
        /// <returns>A List&lt;object&gt;, a Dictionary&lt;string, object&gt;, a double, an integer, a string, null, true, or false</returns>
        public static object Deserialize(string json)
        {
            return string.IsNullOrEmpty(json) ? null : Parser.Parse(json);
        }

        /// <summary>
        /// Converts a IDictionary / IList object or a simple type (string, int, etc.) into a JSON string
        /// </summary>
        /// <param name="obj">A Dictionary&lt;string, object&gt; / List&lt;object&gt;</param>
        /// <returns>A JSON encoded string, or null if object 'json' is not serializable</returns>
        public static string Serialize(object obj)
        {
            return Serializer.SerializeToJson(obj);
        }
    }
}
