using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002EA RID: 746
	internal static class IntellisenseSessionHelper
	{
		// Token: 0x06001986 RID: 6534 RVA: 0x00064A6C File Offset: 0x00062C6C
		public static ITrackingPoint GetTriggerPoint(ITextView textView, ITrackingPoint triggerPoint, ITextBuffer textBuffer)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			SnapshotPoint? point = IntellisenseSessionHelper.GetTriggerPoint(textView, triggerPoint, textBuffer.CurrentSnapshot);
			if (point == null)
			{
				return null;
			}
			return point.Value.Snapshot.CreateTrackingPoint(point.Value.Position, PointTrackingMode.Negative);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00064AE0 File Offset: 0x00062CE0
		public static SnapshotPoint? GetTriggerPoint(ITextView textView, ITrackingPoint triggerPoint, ITextSnapshot textSnapshot)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			if (textSnapshot == null)
			{
				throw new ArgumentNullException("textSnapshot");
			}
			return new SnapshotPoint?(triggerPoint.GetPoint(textView.TextSnapshot));
		}
	}
}
