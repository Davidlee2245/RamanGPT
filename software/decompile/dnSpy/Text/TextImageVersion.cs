using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000045 RID: 69
	internal sealed class TextImageVersion : ITextImageVersion
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000F42A File Offset: 0x0000D62A
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000F432 File Offset: 0x0000D632
		public ITextImageVersion Next { get; private set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000F43B File Offset: 0x0000D63B
		public int Length { get; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000F443 File Offset: 0x0000D643
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000F44B File Offset: 0x0000D64B
		public INormalizedTextChangeCollection Changes { get; private set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000F454 File Offset: 0x0000D654
		public int VersionNumber { get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000F45C File Offset: 0x0000D65C
		public int ReiteratedVersionNumber { get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000F464 File Offset: 0x0000D664
		public object Identifier { get; }

		// Token: 0x06000262 RID: 610 RVA: 0x0000F46C File Offset: 0x0000D66C
		public TextImageVersion(int length, int versionNumber, int reiteratedVersionNumber, object identifier)
		{
			this.VersionNumber = versionNumber;
			this.ReiteratedVersionNumber = reiteratedVersionNumber;
			this.Length = length;
			this.Identifier = identifier;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000F491 File Offset: 0x0000D691
		internal void SetChanges(INormalizedTextChangeCollection changes, ITextImageVersion next)
		{
			this.Next = next;
			this.Changes = changes;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000F4A4 File Offset: 0x0000D6A4
		public int TrackTo(VersionedPosition other, PointTrackingMode mode)
		{
			if (other.Version == null)
			{
				throw new ArgumentException("other");
			}
			if (other.Version.VersionNumber == this.VersionNumber)
			{
				return other.Position;
			}
			if (other.Version.VersionNumber > this.VersionNumber)
			{
				return Tracking.TrackPositionForwardInTime(mode, other.Position, this, other.Version);
			}
			return Tracking.TrackPositionBackwardInTime(mode, other.Position, this, other.Version);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000F518 File Offset: 0x0000D718
		public Span TrackTo(VersionedSpan span, SpanTrackingMode mode)
		{
			if (span.Version == null)
			{
				throw new ArgumentException("span");
			}
			if (span.Version.VersionNumber == this.VersionNumber)
			{
				return span.Span;
			}
			if (span.Version.VersionNumber > this.VersionNumber)
			{
				return Tracking.TrackSpanForwardInTime(mode, span.Span, this, span.Version);
			}
			return Tracking.TrackSpanBackwardInTime(mode, span.Span, this, span.Version);
		}
	}
}
