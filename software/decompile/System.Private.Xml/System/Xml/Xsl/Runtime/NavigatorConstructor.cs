using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004DB RID: 1243
	internal sealed class NavigatorConstructor
	{
		// Token: 0x060031A9 RID: 12713 RVA: 0x0016E17C File Offset: 0x0016CD7C
		public XPathNavigator GetNavigator(XmlEventCache events, XmlNameTable nameTable)
		{
			if (this._cache == null)
			{
				XPathDocument xpathDocument = new XPathDocument(nameTable);
				XmlRawWriter xmlRawWriter = xpathDocument.LoadFromWriter(XPathDocument.LoadFlags.AtomizeNames | (events.HasRootNode ? XPathDocument.LoadFlags.None : XPathDocument.LoadFlags.Fragment), events.BaseUri);
				events.EventsToWriter(xmlRawWriter);
				xmlRawWriter.Close();
				this._cache = xpathDocument;
			}
			return ((XPathDocument)this._cache).CreateNavigator();
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x0016E1D8 File Offset: 0x0016CDD8
		public XPathNavigator GetNavigator(string text, string baseUri, XmlNameTable nameTable)
		{
			if (this._cache == null)
			{
				XPathDocument xpathDocument = new XPathDocument(nameTable);
				XmlRawWriter xmlRawWriter = xpathDocument.LoadFromWriter(XPathDocument.LoadFlags.AtomizeNames, baseUri);
				xmlRawWriter.WriteString(text);
				xmlRawWriter.Close();
				this._cache = xpathDocument;
			}
			return ((XPathDocument)this._cache).CreateNavigator();
		}

		// Token: 0x04001C11 RID: 7185
		private object _cache;
	}
}
