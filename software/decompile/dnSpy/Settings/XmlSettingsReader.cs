using System;
using System.IO;
using System.Xml.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E7 RID: 487
	internal readonly struct XmlSettingsReader
	{
		// Token: 0x060010B5 RID: 4277 RVA: 0x0004A2A1 File Offset: 0x000484A1
		public XmlSettingsReader(ISettingsService mgr, string filename = null)
		{
			this.mgr = mgr;
			this.filename = (filename ?? AppDirectories.SettingsFilename);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0004A2BC File Offset: 0x000484BC
		public void Read()
		{
			if (!File.Exists(this.filename))
			{
				return;
			}
			XElement root = XDocument.Load(this.filename, LoadOptions.None).Root;
			if (((root != null) ? root.Name : null) == "settings")
			{
				this.Read(root);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0004A310 File Offset: 0x00048510
		private void Read(XElement root)
		{
			foreach (XElement xmlSect in root.Elements("section"))
			{
				string name = XmlUtils.UnescapeAttributeValue((string)xmlSect.Attribute("_"));
				Guid guid;
				if (name != null && Guid.TryParse(name, out guid))
				{
					ISettingsSection section = this.mgr.GetOrCreateSection(guid);
					this.ReadSection(xmlSect, section, 0);
				}
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0004A3A0 File Offset: 0x000485A0
		private void ReadSection(XElement xml, ISettingsSection section, int recursionCounter)
		{
			if (recursionCounter >= 100)
			{
				return;
			}
			foreach (XAttribute xmlAttr in xml.Attributes())
			{
				string attrName = xmlAttr.Name.LocalName;
				if (!(attrName == "_"))
				{
					section.Attribute<string>(attrName, XmlUtils.UnescapeAttributeValue(xmlAttr.Value));
				}
			}
			foreach (XElement xmlSect in xml.Elements("section"))
			{
				string name = XmlUtils.UnescapeAttributeValue((string)xmlSect.Attribute("_"));
				if (name != null)
				{
					ISettingsSection childSection = section.CreateSection(name);
					this.ReadSection(xmlSect, childSection, recursionCounter + 1);
				}
			}
		}

		// Token: 0x040006F9 RID: 1785
		private readonly ISettingsService mgr;

		// Token: 0x040006FA RID: 1786
		private readonly string filename;
	}
}
