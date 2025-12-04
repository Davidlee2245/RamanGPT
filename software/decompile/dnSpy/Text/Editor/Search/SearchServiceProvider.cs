using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000190 RID: 400
	[Export(typeof(ISearchServiceProvider))]
	internal sealed class SearchServiceProvider : ISearchServiceProvider
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x0003F612 File Offset: 0x0003D812
		[ImportingConstructor]
		private SearchServiceProvider(ITextSearchService2 textSearchService2, ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService, ISearchSettings searchSettings, IMessageBoxService messageBoxService, [ImportMany] IEnumerable<Lazy<IReplaceListenerProvider>> replaceListenerProviders, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.textSearchService2 = textSearchService2;
			this.textStructureNavigatorSelectorService = textStructureNavigatorSelectorService;
			this.searchSettings = searchSettings;
			this.messageBoxService = messageBoxService;
			this.replaceListenerProviders = replaceListenerProviders.ToArray<Lazy<IReplaceListenerProvider>>();
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003F64C File Offset: 0x0003D84C
		public ISearchService Get(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<SearchService>(typeof(SearchService), () => new SearchService(wpfTextView, this.textSearchService2, this.searchSettings, this.messageBoxService, this.textStructureNavigatorSelectorService.GetTextStructureNavigator(wpfTextView.TextBuffer), this.replaceListenerProviders, this.editorOperationsFactoryService));
		}

		// Token: 0x040004C5 RID: 1221
		private readonly ITextSearchService2 textSearchService2;

		// Token: 0x040004C6 RID: 1222
		private readonly ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService;

		// Token: 0x040004C7 RID: 1223
		private readonly ISearchSettings searchSettings;

		// Token: 0x040004C8 RID: 1224
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x040004C9 RID: 1225
		private readonly Lazy<IReplaceListenerProvider>[] replaceListenerProviders;

		// Token: 0x040004CA RID: 1226
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
