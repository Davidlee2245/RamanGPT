using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041C RID: 1052
	[Export(typeof(CurrentValueHighlighterProvider))]
	internal sealed class CurrentValueHighlighterProviderImpl : CurrentValueHighlighterProvider
	{
		// Token: 0x060022EB RID: 8939 RVA: 0x00090190 File Offset: 0x0008E390
		public override CurrentValueHighlighter Get(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<CurrentValueHighlighter>(typeof(CurrentValueHighlighter), () => new CurrentValueHighlighter(wpfHexView));
		}
	}
}
