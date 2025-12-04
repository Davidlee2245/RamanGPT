using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000647 RID: 1607
	internal sealed class DocumentViewerToolTipService
	{
		// Token: 0x060030E1 RID: 12513 RVA: 0x000C616C File Offset: 0x000C436C
		public DocumentViewerToolTipService(IDotNetImageService dotNetImageService, ICodeToolTipSettings codeToolTipSettings, Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>[] documentViewerToolTipProviders, IDocumentViewer documentViewer, IQuickInfoBroker quickInfoBroker, IClassificationFormatMap classificationFormatMap, IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService, IDecompilerService decompilerService)
		{
			if (dotNetImageService == null)
			{
				throw new ArgumentNullException("dotNetImageService");
			}
			this.dotNetImageService = dotNetImageService;
			if (codeToolTipSettings == null)
			{
				throw new ArgumentNullException("codeToolTipSettings");
			}
			this.codeToolTipSettings = codeToolTipSettings;
			if (documentViewerToolTipProviders == null)
			{
				throw new ArgumentNullException("documentViewerToolTipProviders");
			}
			this.documentViewerToolTipProviders = documentViewerToolTipProviders;
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			this.documentViewer = documentViewer;
			if (quickInfoBroker == null)
			{
				throw new ArgumentNullException("quickInfoBroker");
			}
			this.quickInfoBroker = quickInfoBroker;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.themeClassificationTypeService = themeClassificationTypeService;
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			if (decompilerService == null)
			{
				throw new ArgumentNullException("decompilerService");
			}
			this.decompilerService = decompilerService;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000C624C File Offset: 0x000C444C
		public void AugmentQuickInfoSession(IQuickInfoSession session, IList<object> quickInfoContent, out ITrackingSpan applicableToSpan)
		{
			applicableToSpan = null;
			if (session.TextView != this.documentViewer.TextView)
			{
				return;
			}
			ITextSnapshot snapshot = session.TextView.TextSnapshot;
			SnapshotPoint? point = session.GetTriggerPoint(snapshot);
			if (point == null)
			{
				return;
			}
			SpanData<ReferenceInfo>? spanData = this.GetReference(point.Value.Position, false);
			if (spanData == null)
			{
				return;
			}
			SpanData<ReferenceInfo> info = spanData.Value;
			if (info.Span.End > snapshot.Length)
			{
				return;
			}
			object toolTipContent = this.CreateToolTipContent(this.GetDecompiler(), info.Data.Reference);
			if (toolTipContent == null)
			{
				return;
			}
			quickInfoContent.Add(toolTipContent);
			applicableToSpan = snapshot.CreateTrackingSpan(info.Span, SpanTrackingMode.EdgeInclusive);
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000C630C File Offset: 0x000C450C
		public bool TryTriggerQuickInfo()
		{
			if (this.documentViewer.TextView.IsClosed)
			{
				return false;
			}
			CaretPosition caretPos = this.documentViewer.TextView.Caret.Position;
			if (caretPos.VirtualSpaces > 0)
			{
				return false;
			}
			SnapshotPoint pos = caretPos.BufferPosition;
			SpanData<ReferenceInfo>? spanData = this.GetReference(pos.Position, true);
			if (spanData == null)
			{
				return false;
			}
			SpanData<ReferenceInfo> info = spanData.Value;
			ITextSnapshot snapshot = pos.Snapshot;
			if (info.Span.End > snapshot.Length)
			{
				return false;
			}
			ITrackingPoint triggerPoint = snapshot.CreateTrackingPoint(info.Span.Start, PointTrackingMode.Negative);
			IQuickInfoSession quickInfoSession = this.quickInfoBroker.TriggerQuickInfo(this.documentViewer.TextView, triggerPoint, false);
			return quickInfoSession != null && !quickInfoSession.IsDismissed;
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000C63DE File Offset: 0x000C45DE
		private SpanData<ReferenceInfo>? GetReference(int position, bool allowIntersection)
		{
			return this.documentViewer.Content.ReferenceCollection.Find(position, allowIntersection);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000C63F7 File Offset: 0x000C45F7
		private IDecompiler GetDecompiler()
		{
			IDocumentTab documentTab = this.documentViewer.DocumentTab;
			IDecompilerTabContent decompilerTabContent = ((documentTab != null) ? documentTab.Content : null) as IDecompilerTabContent;
			return ((decompilerTabContent != null) ? decompilerTabContent.Decompiler : null) ?? this.decompilerService.Decompiler;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000C6430 File Offset: 0x000C4630
		private object CreateToolTipContent(IDecompiler decompiler, object @ref)
		{
			if (decompiler == null)
			{
				return null;
			}
			if (@ref == null)
			{
				return null;
			}
			ToolTipProviderContext ctx = new ToolTipProviderContext(this.dotNetImageService, decompiler, this.codeToolTipSettings, this.documentViewer, this.classificationFormatMap, this.themeClassificationTypeService, this.classificationTypeRegistryService);
			Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>[] array = this.documentViewerToolTipProviders;
			for (int i = 0; i < array.Length; i++)
			{
				object toolTipContent = array[i].Value.Create(ctx, @ref);
				if (toolTipContent != null)
				{
					return toolTipContent;
				}
			}
			return null;
		}

		// Token: 0x040012BF RID: 4799
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x040012C0 RID: 4800
		private readonly ICodeToolTipSettings codeToolTipSettings;

		// Token: 0x040012C1 RID: 4801
		private readonly Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>[] documentViewerToolTipProviders;

		// Token: 0x040012C2 RID: 4802
		private readonly IDocumentViewer documentViewer;

		// Token: 0x040012C3 RID: 4803
		private readonly IQuickInfoBroker quickInfoBroker;

		// Token: 0x040012C4 RID: 4804
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040012C5 RID: 4805
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040012C6 RID: 4806
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x040012C7 RID: 4807
		private readonly IDecompilerService decompilerService;
	}
}
