using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000646 RID: 1606
	internal sealed class DocumentViewerToolTipServiceQuickInfoSource : IQuickInfoSource, IDisposable
	{
		// Token: 0x060030DE RID: 12510 RVA: 0x000C613A File Offset: 0x000C433A
		public DocumentViewerToolTipServiceQuickInfoSource(DocumentViewerToolTipService documentViewerToolTipService)
		{
			if (documentViewerToolTipService == null)
			{
				throw new ArgumentNullException("documentViewerToolTipService");
			}
			this.documentViewerToolTipService = documentViewerToolTipService;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000C6158 File Offset: 0x000C4358
		public void AugmentQuickInfoSession(IQuickInfoSession session, IList<object> quickInfoContent, out ITrackingSpan applicableToSpan)
		{
			this.documentViewerToolTipService.AugmentQuickInfoSession(session, quickInfoContent, out applicableToSpan);
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000C6168 File Offset: 0x000C4368
		public void Dispose()
		{
		}

		// Token: 0x040012BE RID: 4798
		private readonly DocumentViewerToolTipService documentViewerToolTipService;
	}
}
