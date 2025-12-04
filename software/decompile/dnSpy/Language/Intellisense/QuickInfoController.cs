using System;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F0 RID: 752
	internal sealed class QuickInfoController : IIntellisenseController
	{
		// Token: 0x060019E1 RID: 6625 RVA: 0x00065A94 File Offset: 0x00063C94
		public QuickInfoController(IQuickInfoBroker quickInfoBroker, ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (quickInfoBroker == null)
			{
				throw new ArgumentNullException("quickInfoBroker");
			}
			this.quickInfoBroker = quickInfoBroker;
			textView.MouseHover += this.TextView_MouseHover;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00065AE5 File Offset: 0x00063CE5
		public void ConnectSubjectBuffer(ITextBuffer subjectBuffer)
		{
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00065AE7 File Offset: 0x00063CE7
		public void DisconnectSubjectBuffer(ITextBuffer subjectBuffer)
		{
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00065AEC File Offset: 0x00063CEC
		private void TextView_MouseHover(object sender, MouseHoverEventArgs e)
		{
			SnapshotPoint? pos = e.TextPosition.GetPoint(this.textView.TextBuffer, PositionAffinity.Successor);
			if (pos == null)
			{
				return;
			}
			ReadOnlyCollection<IQuickInfoSession> sessions = this.quickInfoBroker.GetSessions(this.textView);
			foreach (IQuickInfoSession session in sessions)
			{
				if (this.Intersects(session.ApplicableToSpan, pos.Value))
				{
					return;
				}
				IQuickInfoSession2 quickInfoSession = session as IQuickInfoSession2;
				if (quickInfoSession != null && quickInfoSession.HasInteractiveContent)
				{
					foreach (object obj in session.QuickInfoContent)
					{
						IInteractiveQuickInfoContent io = obj as IInteractiveQuickInfoContent;
						if (io != null && (io.KeepQuickInfoOpen || io.IsMouseOverAggregated))
						{
							return;
						}
					}
				}
			}
			foreach (IQuickInfoSession quickInfoSession2 in sessions)
			{
				quickInfoSession2.Dismiss();
			}
			ITrackingPoint triggerPoint = pos.Value.Snapshot.CreateTrackingPoint(pos.Value.Position, PointTrackingMode.Negative);
			this.quickInfoBroker.TriggerQuickInfo(this.textView, triggerPoint, true);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00065C64 File Offset: 0x00063E64
		private bool Intersects(ITrackingSpan span, SnapshotPoint point)
		{
			return span != null && point.Snapshot.TextBuffer == span.TextBuffer && span.GetSpan(span.TextBuffer.CurrentSnapshot).IntersectsWith(new SnapshotSpan(point, 0));
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x00065CAC File Offset: 0x00063EAC
		public void Detach(ITextView textView)
		{
			textView.MouseHover -= this.TextView_MouseHover;
		}

		// Token: 0x040009AD RID: 2477
		private readonly IQuickInfoBroker quickInfoBroker;

		// Token: 0x040009AE RID: 2478
		private readonly ITextView textView;
	}
}
