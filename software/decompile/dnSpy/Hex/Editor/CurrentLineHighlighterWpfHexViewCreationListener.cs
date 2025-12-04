using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000418 RID: 1048
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Document")]
	[TextViewRole("hex-CanHaveCurrentLineHighlighter")]
	internal sealed class CurrentLineHighlighterWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x0008FA86 File Offset: 0x0008DC86
		[ImportingConstructor]
		private CurrentLineHighlighterWpfHexViewCreationListener(HexEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x0008FA98 File Offset: 0x0008DC98
		public override void HexViewCreated(WpfHexView hexView)
		{
			hexView.Properties.GetOrCreateSingletonProperty<CurrentLineHighlighter>(() => new CurrentLineHighlighter(hexView, this.editorFormatMapService.GetEditorFormatMap(hexView)));
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0008FAD6 File Offset: 0x0008DCD6
		public static void RemoveFromProperties(WpfHexView hexView)
		{
			hexView.Properties.RemoveProperty(typeof(CurrentLineHighlighter));
		}

		// Token: 0x04000D8A RID: 3466
		private readonly HexEditorFormatMapService editorFormatMapService;
	}
}
