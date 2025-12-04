using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200063A RID: 1594
	internal sealed class XmlDocumentWriter : IDocumentWriter
	{
		// Token: 0x0600307F RID: 12415 RVA: 0x000C3DBA File Offset: 0x000C1FBA
		public XmlDocumentWriter(bool isXaml)
		{
			this.isXaml = isXaml;
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x000C3DC9 File Offset: 0x000C1FC9
		public void Write(IDecompilerOutput output, string text)
		{
			XmlParser xmlParser = new XmlParser(text, this.isXaml);
			xmlParser.Parse();
			xmlParser.WriteTo(output);
		}

		// Token: 0x04001290 RID: 4752
		private readonly bool isXaml;
	}
}
