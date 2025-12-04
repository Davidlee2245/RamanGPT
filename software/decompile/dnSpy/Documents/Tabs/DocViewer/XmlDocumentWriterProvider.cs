using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000639 RID: 1593
	[Export(typeof(IDocumentWriterProvider))]
	[Name("DefaultXmlXaml")]
	[ContentType("XAML")]
	[ContentType("xml")]
	internal sealed class XmlDocumentWriterProvider : IDocumentWriterProvider
	{
		// Token: 0x0600307D RID: 12413 RVA: 0x000C3DA0 File Offset: 0x000C1FA0
		public IDocumentWriter Create(IContentType contentType)
		{
			return new XmlDocumentWriter(contentType.IsOfType("XAML"));
		}
	}
}
