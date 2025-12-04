using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000413 RID: 1043
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-CanHaveColumnLineSeparator")]
	internal sealed class ColumnLineSeparatorWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x060022B7 RID: 8887 RVA: 0x0008F0CC File Offset: 0x0008D2CC
		[ImportingConstructor]
		private ColumnLineSeparatorWpfHexViewCreationListener(ColumnLineSeparatorServiceProvider columnLineSeparatorServiceProvider)
		{
			this.columnLineSeparatorServiceProvider = columnLineSeparatorServiceProvider;
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0008F0DB File Offset: 0x0008D2DB
		public override void HexViewCreated(WpfHexView wpfHexView)
		{
			this.columnLineSeparatorServiceProvider.InstallLineSeparatorService(wpfHexView);
		}

		// Token: 0x04000D7A RID: 3450
		private readonly ColumnLineSeparatorServiceProvider columnLineSeparatorServiceProvider;
	}
}
