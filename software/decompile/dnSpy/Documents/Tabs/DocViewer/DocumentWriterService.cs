using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using dnSpy.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062A RID: 1578
	[Export(typeof(IDocumentWriterService))]
	internal sealed class DocumentWriterService : IDocumentWriterService
	{
		// Token: 0x0600304A RID: 12362 RVA: 0x000C3308 File Offset: 0x000C1508
		[ImportingConstructor]
		private DocumentWriterService(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<IDocumentWriterProvider, IOrderableContentTypeMetadata>> documentWriterProviders)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.documentWriterProviders = Orderer.Order<IDocumentWriterProvider, IOrderableContentTypeMetadata>(documentWriterProviders).ToArray<Lazy<IDocumentWriterProvider, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x000C3328 File Offset: 0x000C1528
		public void Write(IDecompilerOutput output, string text, string contentType)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			IContentType ct = this.contentTypeRegistryService.GetContentType(contentType);
			if (ct == null)
			{
				throw new ArgumentException("Invalid content type: " + contentType);
			}
			IDocumentWriter writer = this.GetDocumentWriter(ct);
			if (writer != null)
			{
				writer.Write(output, text);
				return;
			}
			output.Write(text, BoxedTextColor.Text);
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x000C33A0 File Offset: 0x000C15A0
		private IDocumentWriter GetDocumentWriter(IContentType contentType)
		{
			foreach (Lazy<IDocumentWriterProvider, IOrderableContentTypeMetadata> lz in this.documentWriterProviders)
			{
				if (contentType.IsOfAnyType(lz.Metadata.ContentTypes))
				{
					IDocumentWriter writer = lz.Value.Create(contentType);
					if (writer != null)
					{
						return writer;
					}
				}
			}
			return null;
		}

		// Token: 0x04001279 RID: 4729
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400127A RID: 4730
		private readonly Lazy<IDocumentWriterProvider, IOrderableContentTypeMetadata>[] documentWriterProviders;
	}
}
