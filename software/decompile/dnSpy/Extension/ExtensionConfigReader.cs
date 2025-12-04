using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace dnSpy.Extension
{
	// Token: 0x020004F9 RID: 1273
	internal sealed class ExtensionConfigReader
	{
		// Token: 0x0600292E RID: 10542 RVA: 0x000AA4A0 File Offset: 0x000A86A0
		public static ExtensionConfig Read(string filename)
		{
			ExtensionConfig config = new ExtensionConfig();
			if (!File.Exists(filename))
			{
				return config;
			}
			XElement root = XDocument.Load(filename, LoadOptions.None).Root;
			if (((root != null) ? root.Name : null) == "extension")
			{
				ExtensionConfigReader.Read(root, config);
			}
			return config;
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000AA4EF File Offset: 0x000A86EF
		private static void Read(XElement root, ExtensionConfig config)
		{
			config.OSVersion = ExtensionConfigReader.ReadVersion(root, "os-version");
			config.FrameworkVersion = ExtensionConfigReader.ReadVersion(root, "framework-version");
			config.AppVersion = ExtensionConfigReader.ReadVersion(root, "version");
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000AA524 File Offset: 0x000A8724
		private static Version ReadVersion(XElement elem, string name)
		{
			XElement xelement = elem.Element(name);
			XNode fn = (xelement != null) ? xelement.FirstNode : null;
			if (fn == null || fn.NodeType != XmlNodeType.Text)
			{
				return null;
			}
			Version version;
			if (Version.TryParse(((XText)fn).Value, out version))
			{
				return version;
			}
			return null;
		}

		// Token: 0x04000FDB RID: 4059
		private const string XML_ROOT_NAME = "extension";

		// Token: 0x04000FDC RID: 4060
		private const string OS_VERSION_SECT = "os-version";

		// Token: 0x04000FDD RID: 4061
		private const string FRAMEWORK_VERSION_SECT = "framework-version";

		// Token: 0x04000FDE RID: 4062
		private const string APP_VERSION_SECT = "version";
	}
}
