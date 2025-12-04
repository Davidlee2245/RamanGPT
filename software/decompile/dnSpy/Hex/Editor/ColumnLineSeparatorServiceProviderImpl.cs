using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000415 RID: 1045
	[Export(typeof(ColumnLineSeparatorServiceProvider))]
	internal sealed class ColumnLineSeparatorServiceProviderImpl : ColumnLineSeparatorServiceProvider
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x0008F0F1 File Offset: 0x0008D2F1
		[ImportingConstructor]
		private ColumnLineSeparatorServiceProviderImpl(HexEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x0008F100 File Offset: 0x0008D300
		public override void InstallLineSeparatorService(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			wpfHexView.Properties.GetOrCreateSingletonProperty<ColumnLineSeparatorService>(typeof(ColumnLineSeparatorService), () => new ColumnLineSeparatorService(wpfHexView, this.editorFormatMapService));
		}

		// Token: 0x04000D7B RID: 3451
		private readonly HexEditorFormatMapService editorFormatMapService;
	}
}
