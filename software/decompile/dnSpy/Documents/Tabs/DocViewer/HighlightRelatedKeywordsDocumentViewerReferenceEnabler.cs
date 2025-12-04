using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062D RID: 1581
	internal sealed class HighlightRelatedKeywordsDocumentViewerReferenceEnabler : IDocumentViewerReferenceEnabler, IDisposable
	{
		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x000C3466 File Offset: 0x000C1666
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x000C346E File Offset: 0x000C166E
		public bool IsEnabled { get; private set; }

		// Token: 0x140000DB RID: 219
		// (add) Token: 0x06003053 RID: 12371 RVA: 0x000C3478 File Offset: 0x000C1678
		// (remove) Token: 0x06003054 RID: 12372 RVA: 0x000C34B0 File Offset: 0x000C16B0
		public event EventHandler IsEnabledChanged;

		// Token: 0x06003055 RID: 12373 RVA: 0x000C34E8 File Offset: 0x000C16E8
		public HighlightRelatedKeywordsDocumentViewerReferenceEnabler(IDocumentViewer documentViewer)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			this.documentViewer = documentViewer;
			this.IsEnabled = documentViewer.TextView.Options.IsHighlightRelatedKeywordsEnabled();
			documentViewer.TextView.Options.OptionChanged += this.Options_OptionChanged;
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x000C3544 File Offset: 0x000C1744
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "ITextView/HighlightRelatedKeywords")
			{
				this.IsEnabled = this.documentViewer.TextView.Options.IsHighlightRelatedKeywordsEnabled();
				EventHandler isEnabledChanged = this.IsEnabledChanged;
				if (isEnabledChanged == null)
				{
					return;
				}
				isEnabledChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000C3594 File Offset: 0x000C1794
		public void Dispose()
		{
			this.documentViewer.TextView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x0400127F RID: 4735
		private readonly IDocumentViewer documentViewer;
	}
}
