using System;
using System.ComponentModel.Composition;
using System.Threading;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Formatting;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A8 RID: 168
	[Export(typeof(IHtmlBuilderService))]
	internal sealed class HtmlBuilderService : IHtmlBuilderService
	{
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001C8E9 File Offset: 0x0001AAE9
		public string DefaultDelimiter
		{
			get
			{
				return "<br/>";
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001C8F0 File Offset: 0x0001AAF0
		[ImportingConstructor]
		private HtmlBuilderService(IClassificationFormatMapService classificationFormatMapService, ISynchronousClassifierAggregatorService synchronousClassifierAggregatorService, ISynchronousViewClassifierAggregatorService synchronousViewClassifierAggregatorService)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.synchronousClassifierAggregatorService = synchronousClassifierAggregatorService;
			this.synchronousViewClassifierAggregatorService = synchronousViewClassifierAggregatorService;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001C90D File Offset: 0x0001AB0D
		public string GenerateHtmlFragment(NormalizedSnapshotSpanCollection spans, CancellationToken cancellationToken)
		{
			return this.GenerateHtmlFragment(spans, this.DefaultDelimiter, cancellationToken);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001C91D File Offset: 0x0001AB1D
		public string GenerateHtmlFragment(NormalizedSnapshotSpanCollection spans, string delimiter, CancellationToken cancellationToken)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (delimiter == null)
			{
				throw new ArgumentNullException("delimiter");
			}
			return this.GenerateHtmlFragmentCore(spans, null, delimiter, cancellationToken);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001C945 File Offset: 0x0001AB45
		public string GenerateHtmlFragment(NormalizedSnapshotSpanCollection spans, ITextView textView, CancellationToken cancellationToken)
		{
			return this.GenerateHtmlFragment(spans, textView, this.DefaultDelimiter, cancellationToken);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001C956 File Offset: 0x0001AB56
		public string GenerateHtmlFragment(NormalizedSnapshotSpanCollection spans, ITextView textView, string delimiter, CancellationToken cancellationToken)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (delimiter == null)
			{
				throw new ArgumentNullException("delimiter");
			}
			return this.GenerateHtmlFragmentCore(spans, textView, delimiter, cancellationToken);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001C990 File Offset: 0x0001AB90
		private string GenerateHtmlFragmentCore(NormalizedSnapshotSpanCollection spans, ITextView textView, string delimiter, CancellationToken cancellationToken)
		{
			ISynchronousClassifier classifier = null;
			string result;
			try
			{
				IClassificationFormatMap classificationFormatMap;
				int tabSize;
				if (textView != null)
				{
					classifier = this.synchronousViewClassifierAggregatorService.GetSynchronousClassifier(textView);
					classificationFormatMap = this.classificationFormatMapService.GetClassificationFormatMap(textView);
					tabSize = textView.Options.GetTabSize();
				}
				else
				{
					classifier = ((spans.Count == 0) ? null : this.synchronousClassifierAggregatorService.GetSynchronousClassifier(spans[0].Snapshot.TextBuffer));
					classificationFormatMap = this.classificationFormatMapService.GetClassificationFormatMap("text");
					tabSize = 4;
				}
				tabSize = OptionsHelpers.FilterTabSize(tabSize);
				HtmlBuilder builder = new HtmlBuilder(classificationFormatMap, delimiter, tabSize);
				if (spans.Count != 0)
				{
					builder.Add(classifier, spans, cancellationToken);
				}
				result = builder.Create();
			}
			finally
			{
				IDisposable disposable = classifier as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return result;
		}

		// Token: 0x040001F6 RID: 502
		private const int defaultTabSize = 4;

		// Token: 0x040001F7 RID: 503
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x040001F8 RID: 504
		private readonly ISynchronousClassifierAggregatorService synchronousClassifierAggregatorService;

		// Token: 0x040001F9 RID: 505
		private readonly ISynchronousViewClassifierAggregatorService synchronousViewClassifierAggregatorService;
	}
}
