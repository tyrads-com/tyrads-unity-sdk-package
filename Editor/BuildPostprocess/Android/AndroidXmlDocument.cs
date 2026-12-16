using System.Text;
using System.Xml;

namespace TyrAds.Editor.BuildPostprocess.Android
{
    public class AndroidXmlDocument : XmlDocument
    {
        private const string AndroidXmlNamespace = "http://schemas.android.com/apk/res/android";
        private const string AndroidPrefix = "android";

        protected readonly XmlNamespaceManager NamespaceManager;

        private readonly string _mPath;

        protected AndroidXmlDocument(string path)
        {
            _mPath = path;

            using (XmlTextReader reader = new(_mPath))
            {
                reader.Read();
                Load(reader);
            }

            NamespaceManager = new XmlNamespaceManager(NameTable);
            NamespaceManager.AddNamespace(AndroidPrefix, AndroidXmlNamespace);
        }

        public string Save()
        {
            return SaveAs(_mPath);
        }

        protected XmlElement GetApplicationElement()
        {
            const string xpath = "/manifest/application";
            return SelectSingleNode(xpath, NamespaceManager) as XmlElement;
        }

        private string SaveAs(string path)
        {
            using XmlTextWriter writer = new(path, new UTF8Encoding(false));
            writer.Formatting = Formatting.Indented;
            Save(writer);

            return path;
        }
    }
}
