using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200040C RID: 1036
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-CanHighlightActiveColumn")]
	internal sealed class ActiveColumnHighlighterWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x06002294 RID: 8852 RVA: 0x0008E82B File Offset: 0x0008CA2B
		[ImportingConstructor]
		private ActiveColumnHighlighterWpfHexViewCreationListener(ActiveColumnHighlighterServiceProvider activeColumnHighlighterServiceProvider)
		{
			this.activeColumnHighlighterServiceProvider = activeColumnHighlighterServiceProvider;
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0008E83A File Offset: 0x0008CA3A
		public override void HexViewCreated(WpfHexView wpfHexView)
		{
			this.activeColumnHighlighterServiceProvider.InstallService(wpfHexView);
		}

		// Token: 0x04000D6C RID: 3436
		private readonly ActiveColumnHighlighterServiceProvider activeColumnHighlighterServiceProvider;
	}
}
