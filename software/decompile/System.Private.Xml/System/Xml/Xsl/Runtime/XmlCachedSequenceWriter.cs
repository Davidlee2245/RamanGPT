using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051C RID: 1308
	internal class XmlCachedSequenceWriter : XmlSequenceWriter
	{
		// Token: 0x060033D8 RID: 13272 RVA: 0x0017446F File Offset: 0x0017306F
		public XmlCachedSequenceWriter()
		{
			this._seqTyped = new XmlQueryItemSequence();
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x00174482 File Offset: 0x00173082
		public XmlQueryItemSequence ResultSequence
		{
			get
			{
				return this._seqTyped;
			}
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x0017448A File Offset: 0x0017308A
		public override XmlRawWriter StartTree(XPathNodeType rootType, IXmlNamespaceResolver nsResolver, XmlNameTable nameTable)
		{
			this._doc = new XPathDocument(nameTable);
			this._writer = this._doc.LoadFromWriter(XPathDocument.LoadFlags.AtomizeNames | ((rootType == XPathNodeType.Root) ? XPathDocument.LoadFlags.None : XPathDocument.LoadFlags.Fragment), string.Empty);
			this._writer.NamespaceResolver = nsResolver;
			return this._writer;
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x001744C9 File Offset: 0x001730C9
		public override void EndTree()
		{
			this._writer.Close();
			this._seqTyped.Add(this._doc.CreateNavigator());
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x001744EC File Offset: 0x001730EC
		public override void WriteItem(XPathItem item)
		{
			this._seqTyped.AddClone(item);
		}

		// Token: 0x04001D06 RID: 7430
		private readonly XmlQueryItemSequence _seqTyped;

		// Token: 0x04001D07 RID: 7431
		private XPathDocument _doc;

		// Token: 0x04001D08 RID: 7432
		private XmlRawWriter _writer;
	}
}
