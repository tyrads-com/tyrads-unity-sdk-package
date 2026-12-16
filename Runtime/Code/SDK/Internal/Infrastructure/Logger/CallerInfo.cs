namespace TyrAds.Internal.Infrastructure.Logger
{
    internal readonly struct CallerInfo
    {
        private static readonly char[] _pathSeparators = { '/', '\\', };

        private readonly string _memberName;
        private readonly string _filePath;
        private readonly int _lineNumber;

        public bool IsEmpty => string.IsNullOrEmpty(_memberName);

        private string FileName
        {
            get
            {
                if (string.IsNullOrEmpty(_filePath))
                {
                    return _filePath;
                }

                int i = _filePath.LastIndexOfAny(_pathSeparators);

                return i >= 0 ? _filePath[(i + 1)..] : _filePath;
            }
        }

        public CallerInfo(string memberName, string filePath, int lineNumber)
        {
            _memberName = memberName;
            _filePath = filePath;
            _lineNumber = lineNumber;
        }

        public string Build(bool richText = true)
        {
            string location = $"({FileName}:{_lineNumber} in {_memberName})";

            return richText ? $"<color=#9CA3AF><i>{location}</i></color>" : location;
        }
    }
}
