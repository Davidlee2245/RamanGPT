using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200040E RID: 1038
	[Export(typeof(ActiveColumnHighlighterServiceProvider))]
	internal sealed class ActiveColumnHighlighterServiceProviderImpl : ActiveColumnHighlighterServiceProvider
	{
		// Token: 0x06002298 RID: 8856 RVA: 0x0008E850 File Offset: 0x0008CA50
		[ImportingConstructor]
		private ActiveColumnHighlighterServiceProviderImpl(HexEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0008E860 File Offset: 0x0008CA60
		public override void InstallService(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			wpfHexView.Properties.GetOrCreateSingletonProperty<ActiveColumnHighlighterService>(typeof(ActiveColumnHighlighterService), () => new ActiveColumnHighlighterService(wpfHexView, this.editorFormatMapService));
		}

		// Token: 0x04000D6D RID: 3437
		private readonly HexEditorFormatMapService editorFormatMapService;
	}
}
