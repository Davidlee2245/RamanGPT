using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051B RID: 1307
	internal abstract class XmlSequenceWriter
	{
		// Token: 0x060033D4 RID: 13268
		public abstract XmlRawWriter StartTree(XPathNodeType rootType, IXmlNamespaceResolver nsResolver, XmlNameTable nameTable);

		// Token: 0x060033D5 RID: 13269
		public abstract void EndTree();

		// Token: 0x060033D6 RID: 13270
		public abstract void WriteItem(XPathItem item);
	}
}
