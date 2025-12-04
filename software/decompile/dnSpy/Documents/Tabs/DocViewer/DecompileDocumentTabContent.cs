using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Threading;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Properties;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000604 RID: 1540
	internal sealed class DecompileDocumentTabContent : AsyncDocumentTabContent, IDecompilerTabContent
	{
		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06002F41 RID: 12097 RVA: 0x000BEF15 File Offset: 0x000BD115
		// (set) Token: 0x06002F42 RID: 12098 RVA: 0x000BEF1D File Offset: 0x000BD11D
		public IDecompiler Decompiler { get; set; }

		// Token: 0x06002F43 RID: 12099 RVA: 0x000BEF26 File Offset: 0x000BD126
		public DecompileDocumentTabContent(DecompileDocumentTabContentFactory decompileDocumentTabContentFactory, DocumentTreeNodeData[] nodes, IDecompiler decompiler, DecompilerTabContentContext context)
		{
			this.decompileDocumentTabContentFactory = decompileDocumentTabContentFactory;
			this.nodes = nodes;
			this.Decompiler = decompiler;
			this.context = context;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000BEF4B File Offset: 0x000BD14B
		public override DocumentTabContent Clone()
		{
			return new DecompileDocumentTabContent(this.decompileDocumentTabContentFactory, this.nodes, this.Decompiler, this.context);
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000BEF6A File Offset: 0x000BD16A
		public override DocumentTabUIContext CreateUIContext(IDocumentTabUIContextLocator locator)
		{
			return (DocumentTabUIContext)locator.Get<IDocumentViewer>();
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x000BEF78 File Offset: 0x000BD178
		public override string Title
		{
			get
			{
				TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
				this.WriteTo(writer, false);
				return writer.ToString();
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000BEF9C File Offset: 0x000BD19C
		private void WriteTo(ITextColorWriter writer, bool isToolTip)
		{
			if (this.nodes.Length == 0)
			{
				writer.Write(dnSpy_Resources.EmptyTabTitle);
				return;
			}
			DocumentNodeWriteOptions options = DocumentNodeWriteOptions.Title;
			if (isToolTip)
			{
				options |= DocumentNodeWriteOptions.ToolTip;
			}
			bool needSep = false;
			foreach (DocumentTreeNodeData documentTreeNodeData in this.nodes)
			{
				if (needSep)
				{
					if (isToolTip)
					{
						writer.WriteLine<ITextColorWriter>();
						writer.WriteLine<ITextColorWriter>();
					}
					else
					{
						writer.Write(", ");
					}
				}
				documentTreeNodeData.Write(writer, this.Decompiler, options);
				needSep = true;
			}
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x000BF014 File Offset: 0x000BD214
		public override object ToolTip
		{
			get
			{
				if (this.nodes.Length == 0)
				{
					return null;
				}
				TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
				this.WriteTo(writer, true);
				DecompilerTabContentClassifierContext classifierContext = new DecompilerTabContentClassifierContext(writer.Text, false, this.context.DocumentTreeViewSettings.SyntaxHighlight, writer.Colors);
				return this.context.DecompilerTabContentTextElementProvider.CreateTextElement(classifierContext, "DecompilerTabContentToolTip", TextElementFlags.None);
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x000BF074 File Offset: 0x000BD274
		public override IEnumerable<DocumentTreeNodeData> Nodes
		{
			get
			{
				return this.nodes;
			}
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002F4A RID: 12106 RVA: 0x000BF07C File Offset: 0x000BD27C
		// (set) Token: 0x06002F4B RID: 12107 RVA: 0x000BF084 File Offset: 0x000BD284
		internal bool WasNewContent { get; private set; }

		// Token: 0x06002F4C RID: 12108 RVA: 0x000BF090 File Offset: 0x000BD290
		private DecompileDocumentTabContent.DecompileContext CreateDecompileContext(IShowContext ctx)
		{
			DecompileDocumentTabContent.DecompileContext decompileContext = new DecompileDocumentTabContent.DecompileContext();
			DecompilationContext decompilationContext = new DecompilationContext();
			decompilationContext.CalculateILSpans = true;
			decompilationContext.GetDisableAssemblyLoad = (() => this.decompileDocumentTabContentFactory.DocumentService.DisableAssemblyLoad());
			decompilationContext.IsBodyModified = ((MethodDef m) => this.decompileDocumentTabContentFactory.MethodAnnotations.IsBodyModified(m));
			Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
			decompileContext.DocumentViewerContentFactory = this.decompileDocumentTabContentFactory.DocumentViewerContentFactoryProvider.Create();
			decompileContext.DecompileNodeContext = new DecompileNodeContext(decompilationContext, this.Decompiler, decompileContext.DocumentViewerContentFactory.Output, this.decompileDocumentTabContentFactory.DocumentWriterService, dispatcher);
			if (ctx.IsRefresh)
			{
				decompileContext.SavedRefPos = ((IDocumentViewer)ctx.UIContext).SaveReferencePosition();
				if (decompileContext.SavedRefPos != null)
				{
					ctx.OnShown = delegate(ShowTabContentEventArgs e)
					{
						if (e.Success && !e.HasMovedCaret)
						{
							e.HasMovedCaret = ((IDocumentViewer)ctx.UIContext).RestoreReferencePosition(decompileContext.SavedRefPos);
							if (!e.HasMovedCaret)
							{
								((IDocumentViewer)ctx.UIContext).MoveCaretToPosition(0, MoveCaretOptions.Focus);
								e.HasMovedCaret = true;
							}
						}
					};
				}
			}
			return decompileContext;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000BF198 File Offset: 0x000BD398
		private void UpdateLanguage()
		{
			IDocumentTab documentTab = base.DocumentTab;
			if (documentTab != null && documentTab.IsActiveTab)
			{
				this.decompileDocumentTabContentFactory.DecompilerService.Decompiler = this.Decompiler;
			}
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000BF1C4 File Offset: 0x000BD3C4
		public override void OnSelected()
		{
			this.UpdateLanguage();
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000BF1CC File Offset: 0x000BD3CC
		public override void OnShow(IShowContext ctx)
		{
			this.UpdateLanguage();
			DecompileDocumentTabContent.DecompileContext decompileContext = this.CreateDecompileContext(ctx);
			IContentType contentType;
			decompileContext.CachedContent = this.decompileDocumentTabContentFactory.DecompilationCache.Lookup(decompileContext.DecompileNodeContext.Decompiler, this.nodes, out contentType);
			decompileContext.DecompileNodeContext.ContentType = contentType;
			ctx.Tag = decompileContext;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000BF224 File Offset: 0x000BD424
		public override Task CreateContentAsync(IAsyncShowContext ctx)
		{
			DecompileDocumentTabContent.DecompileContext decompileContext = (DecompileDocumentTabContent.DecompileContext)ctx.Tag;
			decompileContext.AsyncShowContext = ctx;
			decompileContext.DecompileNodeContext.DecompilationContext.CancellationToken = ctx.CancellationToken;
			this.decompileDocumentTabContentFactory.DocumentTreeNodeDecompiler.Decompile(decompileContext.DecompileNodeContext, this.nodes);
			return Task.CompletedTask;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000BF27C File Offset: 0x000BD47C
		public override void OnShowAsync(IShowContext ctx, IAsyncShowResult result)
		{
			DecompileDocumentTabContent.DecompileContext decompileContext = (DecompileDocumentTabContent.DecompileContext)ctx.Tag;
			IDocumentViewer documentViewer = (IDocumentViewer)ctx.UIContext;
			IContentType contentType = decompileContext.DecompileNodeContext.ContentType;
			if (contentType == null)
			{
				string contentTypeString = decompileContext.DecompileNodeContext.ContentTypeString;
				if (contentTypeString == null)
				{
					contentTypeString = (ContentTypesHelper.TryGetContentTypeStringByExtension(decompileContext.DecompileNodeContext.Decompiler.FileExtension) ?? "plaintext");
				}
				IContentType contentType2;
				if ((contentType2 = this.decompileDocumentTabContentFactory.ContentTypeRegistryService.GetContentType(contentTypeString)) == null)
				{
					contentType2 = (this.decompileDocumentTabContentFactory.ContentTypeRegistryService.GetContentType("text") ?? this.decompileDocumentTabContentFactory.ContentTypeRegistryService.UnknownContentType);
				}
				contentType = contentType2;
			}
			DocumentViewerContent content;
			if (result.IsCanceled)
			{
				IDocumentViewerContentFactory documentViewerContentFactory = this.decompileDocumentTabContentFactory.DocumentViewerContentFactoryProvider.Create();
				documentViewerContentFactory.Output.Write(dnSpy_Resources.DecompilationCanceled, BoxedTextColor.Error);
				content = documentViewerContentFactory.CreateContent(documentViewer, contentType);
			}
			else if (result.Exception != null)
			{
				IDocumentViewerContentFactory documentViewerContentFactory2 = this.decompileDocumentTabContentFactory.DocumentViewerContentFactoryProvider.Create();
				documentViewerContentFactory2.Output.Write(dnSpy_Resources.DecompilationException, BoxedTextColor.Error);
				documentViewerContentFactory2.Output.WriteLine();
				documentViewerContentFactory2.Output.Write(result.Exception.ToString(), BoxedTextColor.Text);
				content = documentViewerContentFactory2.CreateContent(documentViewer, contentType);
			}
			else
			{
				content = decompileContext.CachedContent;
				if (content == null)
				{
					bool canBeCached = decompileContext.DocumentViewerContentFactory.Output.CanBeCached;
					content = decompileContext.DocumentViewerContentFactory.CreateContent(documentViewer, contentType);
					if (canBeCached)
					{
						this.decompileDocumentTabContentFactory.DecompilationCache.Cache(decompileContext.DecompileNodeContext.Decompiler, this.nodes, content, contentType);
					}
				}
			}
			if (result.CanShowOutput)
			{
				this.WasNewContent = documentViewer.SetContent(content, contentType);
				return;
			}
			this.WasNewContent = false;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000BF424 File Offset: 0x000BD624
		public override bool NeedAsyncWork(IShowContext ctx)
		{
			DecompileDocumentTabContent.DecompileContext decompileContext = (DecompileDocumentTabContent.DecompileContext)ctx.Tag;
			if (decompileContext.CachedContent != null)
			{
				return false;
			}
			((IDocumentViewer)ctx.UIContext).ShowCancelButton(dnSpy_Resources.Decompiling, delegate
			{
				decompileContext.AsyncShowContext.Cancel();
			});
			return true;
		}

		// Token: 0x04001216 RID: 4630
		private readonly DecompileDocumentTabContentFactory decompileDocumentTabContentFactory;

		// Token: 0x04001217 RID: 4631
		private readonly DocumentTreeNodeData[] nodes;

		// Token: 0x04001218 RID: 4632
		private readonly DecompilerTabContentContext context;

		// Token: 0x02000BA6 RID: 2982
		private sealed class DecompileContext
		{
			// Token: 0x040021C9 RID: 8649
			public IDocumentViewerContentFactory DocumentViewerContentFactory;

			// Token: 0x040021CA RID: 8650
			public DecompileNodeContext DecompileNodeContext;

			// Token: 0x040021CB RID: 8651
			public DocumentViewerContent CachedContent;

			// Token: 0x040021CC RID: 8652
			public IAsyncShowContext AsyncShowContext;

			// Token: 0x040021CD RID: 8653
			public object SavedRefPos;
		}
	}
}
