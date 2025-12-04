using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x02000301 RID: 769
	internal static class TrackingSpanHelpers
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x00068608 File Offset: 0x00066808
		public static bool IsSameTrackingSpan(ITrackingSpan a, ITrackingSpan b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.TextBuffer != b.TextBuffer)
			{
				return false;
			}
			SnapshotSpan span = a.GetSpan(a.TextBuffer.CurrentSnapshot);
			SnapshotSpan sb = b.GetSpan(b.TextBuffer.CurrentSnapshot);
			return span == sb;
		}
	}
}
