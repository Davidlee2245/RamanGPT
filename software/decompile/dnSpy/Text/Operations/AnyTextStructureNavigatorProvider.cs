using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000078 RID: 120
	[Export(typeof(ITextStructureNavigatorProvider))]
	[ContentType("any")]
	internal sealed class AnyTextStructureNavigatorProvider : ITextStructureNavigatorProvider
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x00013526 File Offset: 0x00011726
		[ImportingConstructor]
		private AnyTextStructureNavigatorProvider(IContentTypeRegistryService contentTypeRegistryService)
		{
			this.contentType = contentTypeRegistryService.GetContentType("any");
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001353F File Offset: 0x0001173F
		public ITextStructureNavigator CreateTextStructureNavigator(ITextBuffer textBuffer)
		{
			return new AnyTextStructureNavigator(textBuffer, this.contentType);
		}

		// Token: 0x04000177 RID: 375
		private readonly IContentType contentType;
	}
}
