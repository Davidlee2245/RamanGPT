using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E8 RID: 488
	internal readonly struct XmlSettingsWriter
	{
		// Token: 0x060010B9 RID: 4281 RVA: 0x0004A490 File Offset: 0x00048690
		public XmlSettingsWriter(ISettingsService mgr, string filename = null)
		{
			this.mgr = mgr;
			this.filename = (filename ?? AppDirectories.SettingsFilename);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0004A4AC File Offset: 0x000486AC
		public void Write()
		{
			Directory.CreateDirectory(Path.GetDirectoryName(this.filename));
			XDocument doc = new XDocument(new object[]
			{
				new XElement("settings")
			});
			this.Write(doc.Root);
			doc.Save(this.filename);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0004A500 File Offset: 0x00048700
		private static ISettingsSection[] Sort(ISettingsSection[] sections)
		{
			return (from a in sections
			orderby a.Name.ToUpperInvariant()
			select a).ToArray<ISettingsSection>();
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0004A52C File Offset: 0x0004872C
		private void Write(XElement root)
		{
			foreach (ISettingsSection section in XmlSettingsWriter.Sort(this.mgr.Sections))
			{
				root.Add(this.Write(section, 0));
			}
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0004A56C File Offset: 0x0004876C
		private XElement Write(ISettingsSection section, int recursionCounter)
		{
			XElement xmlSect = new XElement("section");
			if (recursionCounter >= 100)
			{
				return xmlSect;
			}
			xmlSect.SetAttributeValue("_", XmlUtils.EscapeAttributeValue(section.Name));
			foreach (ValueTuple<string, string> attr in from a in section.Attributes
			orderby a.Item1.ToUpperInvariant()
			select a)
			{
				string i = XmlUtils.FilterAttributeName(attr.Item1);
				if (i != null && !(i == "_"))
				{
					xmlSect.SetAttributeValue(i, XmlUtils.EscapeAttributeValue(attr.Item2));
				}
			}
			foreach (ISettingsSection childSection in XmlSettingsWriter.Sort(section.Sections))
			{
				xmlSect.Add(this.Write(childSection, recursionCounter + 1));
			}
			return xmlSect;
		}

		// Token: 0x040006FB RID: 1787
		private readonly ISettingsService mgr;

		// Token: 0x040006FC RID: 1788
		private readonly string filename;
	}
}
