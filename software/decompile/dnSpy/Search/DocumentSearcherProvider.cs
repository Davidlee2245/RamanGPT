using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Search
{
	// Token: 0x02000221 RID: 545
	[Export(typeof(IDocumentSearcherProvider))]
	internal sealed class DocumentSearcherProvider : IDocumentSearcherProvider
	{
		// Token: 0x060011DE RID: 4574 RVA: 0x0004EA77 File Offset: 0x0004CC77
		[ImportingConstructor]
		private DocumentSearcherProvider(IDotNetImageService dotNetImageService, IDecompilerService decompilerService, ITextElementProvider textElementProvider, IClassificationFormatMapService classificationFormatMapService)
		{
			this.dotNetImageService = dotNetImageService;
			this.decompilerService = decompilerService;
			this.textElementProvider = textElementProvider;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x0004EAA8 File Offset: 0x0004CCA8
		public IDocumentSearcher Create(DocumentSearcherOptions options, IDocumentTreeView documentTreeView)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (documentTreeView == null)
			{
				throw new ArgumentNullException("documentTreeView");
			}
			SearchResultContext searchResultContext = new SearchResultContext(this.classificationFormatMap, this.textElementProvider, this.decompilerService.Decompiler)
			{
				SyntaxHighlight = true
			};
			return new DocumentSearcher(options, documentTreeView, this.dotNetImageService, searchResultContext);
		}

		// Token: 0x0400078F RID: 1935
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x04000790 RID: 1936
		private readonly IDecompilerService decompilerService;

		// Token: 0x04000791 RID: 1937
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04000792 RID: 1938
		private readonly IClassificationFormatMap classificationFormatMap;
	}
}
