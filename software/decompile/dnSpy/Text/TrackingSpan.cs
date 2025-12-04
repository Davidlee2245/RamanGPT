using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x0200004A RID: 74
	internal sealed class TrackingSpan : ITrackingSpan
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000FC2C File Offset: 0x0000DE2C
		public ITextBuffer TextBuffer { get; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000FC34 File Offset: 0x0000DE34
		public TrackingFidelityMode TrackingFidelity { get; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		public SpanTrackingMode TrackingMode { get; }

		// Token: 0x060002AD RID: 685 RVA: 0x0000FC44 File Offset: 0x0000DE44
		public TrackingSpan(ITextVersion textVersion, Span span, SpanTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			if (textVersion == null)
			{
				throw new ArgumentNullException("textVersion");
			}
			if (span.End > textVersion.Length)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			this.TextBuffer = textVersion.TextBuffer;
			this.TrackingFidelity = trackingFidelity;
			this.TrackingMode = trackingMode;
			this.textVersion = textVersion;
			this.span = span;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000FCA8 File Offset: 0x0000DEA8
		public string GetText(ITextSnapshot snapshot)
		{
			return this.GetSpan(snapshot).GetText();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
		public SnapshotSpan GetSpan(ITextSnapshot snapshot)
		{
			return new SnapshotSpan(snapshot, this.GetSpan(snapshot.Version));
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000FCD8 File Offset: 0x0000DED8
		public SnapshotPoint GetStartPoint(ITextSnapshot snapshot)
		{
			return new SnapshotPoint(snapshot, this.GetSpan(snapshot.Version).Start);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000FD00 File Offset: 0x0000DF00
		public SnapshotPoint GetEndPoint(ITextSnapshot snapshot)
		{
			return new SnapshotPoint(snapshot, this.GetSpan(snapshot.Version).End);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000FD28 File Offset: 0x0000DF28
		public Span GetSpan(ITextVersion version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (version == this.textVersion)
			{
				return this.span;
			}
			if (version.TextBuffer != this.textVersion.TextBuffer)
			{
				throw new ArgumentException();
			}
			this.span = ((version.VersionNumber > this.textVersion.VersionNumber) ? Tracking.TrackSpanForwardInTime(this.TrackingMode, this.span, this.textVersion, version) : Tracking.TrackSpanBackwardInTime(this.TrackingMode, this.span, this.textVersion, version));
			this.textVersion = version;
			return this.span;
		}

		// Token: 0x040000EF RID: 239
		private ITextVersion textVersion;

		// Token: 0x040000F0 RID: 240
		private Span span;
	}
}
