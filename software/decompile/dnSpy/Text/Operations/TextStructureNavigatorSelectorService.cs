using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000084 RID: 132
	[Export(typeof(ITextStructureNavigatorSelectorService))]
	internal sealed class TextStructureNavigatorSelectorService : ITextStructureNavigatorSelectorService
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00019DF3 File Offset: 0x00017FF3
		[ImportingConstructor]
		private TextStructureNavigatorSelectorService(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ITextStructureNavigatorProvider, IContentTypeMetadata>> textStructureNavigatorProviders)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textStructureNavigatorProviders = textStructureNavigatorProviders.ToArray<Lazy<ITextStructureNavigatorProvider, IContentTypeMetadata>>();
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00019E10 File Offset: 0x00018010
		public ITextStructureNavigator GetTextStructureNavigator(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return textBuffer.Properties.GetOrCreateSingletonProperty<ITextStructureNavigator>(typeof(ITextStructureNavigator), delegate()
			{
				ITextStructureNavigator result = this.CreateTextStructureNavigator(textBuffer, textBuffer.ContentType);
				textBuffer.ContentTypeChanged += TextStructureNavigatorSelectorService.TextBuffer_ContentTypeChanged;
				return result;
			});
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00019E6A File Offset: 0x0001806A
		private static void TextBuffer_ContentTypeChanged(object sender, ContentTypeChangedEventArgs e)
		{
			ITextBuffer textBuffer = (ITextBuffer)sender;
			textBuffer.ContentTypeChanged -= TextStructureNavigatorSelectorService.TextBuffer_ContentTypeChanged;
			textBuffer.Properties.RemoveProperty(typeof(ITextStructureNavigator));
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00019E9C File Offset: 0x0001809C
		public ITextStructureNavigator CreateTextStructureNavigator(ITextBuffer textBuffer, IContentType contentType)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (this.providerSelector == null)
			{
				this.providerSelector = new ProviderSelector<ITextStructureNavigatorProvider, IContentTypeMetadata>(this.contentTypeRegistryService, this.textStructureNavigatorProviders);
			}
			foreach (Lazy<ITextStructureNavigatorProvider, IContentTypeMetadata> lazy in this.providerSelector.GetProviders(contentType))
			{
				ITextStructureNavigator nav = lazy.Value.CreateTextStructureNavigator(textBuffer);
				if (nav != null)
				{
					return nav;
				}
			}
			return new TextStructureNavigator(textBuffer, this.contentTypeRegistryService.UnknownContentType);
		}

		// Token: 0x0400019E RID: 414
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400019F RID: 415
		private readonly Lazy<ITextStructureNavigatorProvider, IContentTypeMetadata>[] textStructureNavigatorProviders;

		// Token: 0x040001A0 RID: 416
		private ProviderSelector<ITextStructureNavigatorProvider, IContentTypeMetadata> providerSelector;
	}
}
