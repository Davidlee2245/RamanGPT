using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Extension;
using dnSpy.Documents.Tabs.DocViewer.Settings;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F9 RID: 1529
	[ExportAutoLoaded]
	internal sealed class WordWrapInit : IAutoLoaded
	{
		// Token: 0x06002F1B RID: 12059 RVA: 0x000BEA9B File Offset: 0x000BCC9B
		[ImportingConstructor]
		private WordWrapInit(IAppWindow appWindow, Lazy<IDocumentViewerOptionsService> documentViewerOptionsService)
		{
			this.documentViewerOptionsService = documentViewerOptionsService;
			appWindow.MainWindow.KeyDown += this.MainWindow_KeyDown;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x000BEAC4 File Offset: 0x000BCCC4
		private void MainWindow_KeyDown(object sender, KeyEventArgs e)
		{
			if (!this.waitingForSecondKey && e.KeyboardDevice.Modifiers == ModifierKeys.Control && e.Key == Key.E)
			{
				this.waitingForSecondKey = true;
				e.Handled = true;
				return;
			}
			if (this.waitingForSecondKey && (e.KeyboardDevice.Modifiers == ModifierKeys.Control || e.KeyboardDevice.Modifiers == ModifierKeys.None) && e.Key == Key.W)
			{
				this.waitingForSecondKey = false;
				e.Handled = true;
				this.documentViewerOptionsService.Value.Default.WordWrapStyle ^= WordWrapStyles.WordWrap;
				return;
			}
			this.waitingForSecondKey = false;
		}

		// Token: 0x04001205 RID: 4613
		private readonly Lazy<IDocumentViewerOptionsService> documentViewerOptionsService;

		// Token: 0x04001206 RID: 4614
		private bool waitingForSecondKey;
	}
}
