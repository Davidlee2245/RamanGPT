using System;
using System.Collections.Generic;
using dnSpy.Properties;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016F RID: 367
	internal sealed class UriQuickInfoSource : IQuickInfoSource, IDisposable
	{
		// Token: 0x06000C0D RID: 3085 RVA: 0x00037ADD File Offset: 0x00035CDD
		public UriQuickInfoSource(IWpfTextView textView, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00037B14 File Offset: 0x00035D14
		public void AugmentQuickInfoSession(IQuickInfoSession session, IList<object> quickInfoContent, out ITrackingSpan applicableToSpan)
		{
			applicableToSpan = null;
			SnapshotPoint? triggerPoint = session.GetTriggerPoint(this.textView.TextSnapshot);
			if (triggerPoint == null)
			{
				return;
			}
			IMappingTagSpan<IUrlTag> tagSpan = UriHelper.GetUri(this.viewTagAggregatorFactoryService, this.textView, triggerPoint.Value);
			if (tagSpan == null)
			{
				return;
			}
			if (!tagSpan.Tag.Url.IsAbsoluteUri)
			{
				return;
			}
			NormalizedSnapshotSpanCollection spans = tagSpan.Span.GetSpans(this.textView.TextSnapshot);
			if (spans.Count != 1)
			{
				return;
			}
			SnapshotSpan span = spans[0];
			applicableToSpan = span.Snapshot.CreateTrackingSpan(span, SpanTrackingMode.EdgeInclusive);
			quickInfoContent.Add(tagSpan.Tag.Url.AbsoluteUri + "\r\n" + dnSpy_Resources.UriFollowLinkMessage);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00037BD3 File Offset: 0x00035DD3
		public void Dispose()
		{
		}

		// Token: 0x04000433 RID: 1075
		private readonly IWpfTextView textView;

		// Token: 0x04000434 RID: 1076
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
