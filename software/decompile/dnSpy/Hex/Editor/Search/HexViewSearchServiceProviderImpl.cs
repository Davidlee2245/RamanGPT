using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200048B RID: 1163
	[Export(typeof(HexViewSearchServiceProvider))]
	internal sealed class HexViewSearchServiceProviderImpl : HexViewSearchServiceProvider
	{
		// Token: 0x0600275F RID: 10079 RVA: 0x000A5A98 File Offset: 0x000A3C98
		[ImportingConstructor]
		private HexViewSearchServiceProviderImpl(HexSearchServiceFactory hexSearchServiceFactory, SearchSettings searchSettings, IMessageBoxService messageBoxService, HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.hexSearchServiceFactory = hexSearchServiceFactory;
			this.searchSettings = searchSettings;
			this.messageBoxService = messageBoxService;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000A5AC0 File Offset: 0x000A3CC0
		public override HexViewSearchService Get(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<HexViewSearchServiceImpl>(typeof(HexViewSearchService), () => new HexViewSearchServiceImpl(wpfHexView, this.hexSearchServiceFactory, this.searchSettings, this.messageBoxService, this.editorOperationsFactoryService));
		}

		// Token: 0x04000F31 RID: 3889
		private readonly HexSearchServiceFactory hexSearchServiceFactory;

		// Token: 0x04000F32 RID: 3890
		private readonly SearchSettings searchSettings;

		// Token: 0x04000F33 RID: 3891
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x04000F34 RID: 3892
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
