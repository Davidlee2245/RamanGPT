using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200061B RID: 1563
	[ExportDocumentTabUIContextProvider(Order = 1.7976931348623157E+308, UseStrongReference = true)]
	internal sealed class DocumentViewerProvider : IDocumentTabUIContextProvider
	{
		// Token: 0x0600301C RID: 12316 RVA: 0x000C2BE0 File Offset: 0x000C0DE0
		[ImportingConstructor]
		private DocumentViewerProvider(IWpfCommandService wpfCommandService, IMenuService menuService, IDocumentViewerServiceImpl documentViewerServiceImpl, ITextBufferFactoryService textBufferFactoryService, IDsTextEditorFactoryService dsTextEditorFactoryService)
		{
			this.wpfCommandService = wpfCommandService;
			this.menuService = menuService;
			this.documentViewerServiceImpl = documentViewerServiceImpl;
			this.textBufferFactoryService = textBufferFactoryService;
			this.dsTextEditorFactoryService = dsTextEditorFactoryService;
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000C2C10 File Offset: 0x000C0E10
		public DocumentTabUIContext Create<T>() where T : class
		{
			if (typeof(T) == typeof(IDocumentViewer))
			{
				DocumentViewerProvider.DocumentViewerHelper helper = new DocumentViewerProvider.DocumentViewerHelper();
				DocumentViewerControl uiCtxCtrl = new DocumentViewerControl(this.textBufferFactoryService, this.dsTextEditorFactoryService, helper);
				DocumentViewer uiContext = new DocumentViewer(this.wpfCommandService, this.documentViewerServiceImpl, this.menuService, uiCtxCtrl);
				helper.RealInstance = uiContext;
				this.documentViewerServiceImpl.RaiseAddedEvent(uiContext);
				return uiContext;
			}
			return null;
		}

		// Token: 0x04001261 RID: 4705
		private readonly IWpfCommandService wpfCommandService;

		// Token: 0x04001262 RID: 4706
		private readonly IMenuService menuService;

		// Token: 0x04001263 RID: 4707
		private readonly IDocumentViewerServiceImpl documentViewerServiceImpl;

		// Token: 0x04001264 RID: 4708
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x04001265 RID: 4709
		private readonly IDsTextEditorFactoryService dsTextEditorFactoryService;

		// Token: 0x02000BBD RID: 3005
		private sealed class DocumentViewerHelper : IDocumentViewerHelper
		{
			// Token: 0x170012B7 RID: 4791
			// (get) Token: 0x06004997 RID: 18839 RVA: 0x0010D863 File Offset: 0x0010BA63
			// (set) Token: 0x06004998 RID: 18840 RVA: 0x0010D86B File Offset: 0x0010BA6B
			public IDocumentViewerHelper RealInstance { get; set; }

			// Token: 0x06004999 RID: 18841 RVA: 0x0010D874 File Offset: 0x0010BA74
			public void FollowReference(TextReference textRef, bool newTab)
			{
				IDocumentViewerHelper realInstance = this.RealInstance;
				if (realInstance == null)
				{
					return;
				}
				realInstance.FollowReference(textRef, newTab);
			}

			// Token: 0x0600499A RID: 18842 RVA: 0x0010D888 File Offset: 0x0010BA88
			public void SetActive()
			{
				IDocumentViewerHelper realInstance = this.RealInstance;
				if (realInstance == null)
				{
					return;
				}
				realInstance.SetActive();
			}

			// Token: 0x0600499B RID: 18843 RVA: 0x0010D89A File Offset: 0x0010BA9A
			public void SetFocus()
			{
				IDocumentViewerHelper realInstance = this.RealInstance;
				if (realInstance == null)
				{
					return;
				}
				realInstance.SetFocus();
			}
		}
	}
}
