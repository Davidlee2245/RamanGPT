using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000049 RID: 73
	internal sealed class TrackingPoint : ITrackingPoint
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000FAD5 File Offset: 0x0000DCD5
		public ITextBuffer TextBuffer { get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000FADD File Offset: 0x0000DCDD
		public TrackingFidelityMode TrackingFidelity { get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000FAE5 File Offset: 0x0000DCE5
		public PointTrackingMode TrackingMode { get; }

		// Token: 0x060002A5 RID: 677 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		public TrackingPoint(ITextVersion textVersion, int position, PointTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			if (textVersion == null)
			{
				throw new ArgumentNullException("textVersion");
			}
			if (position > textVersion.Length)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			this.TextBuffer = textVersion.TextBuffer;
			this.TrackingMode = trackingMode;
			this.TrackingFidelity = trackingFidelity;
			this.textVersion = textVersion;
			this.position = position;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000FB50 File Offset: 0x0000DD50
		public char GetCharacter(ITextSnapshot snapshot)
		{
			return this.GetPoint(snapshot).GetChar();
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000FB6C File Offset: 0x0000DD6C
		public SnapshotPoint GetPoint(ITextSnapshot snapshot)
		{
			return new SnapshotPoint(snapshot, this.GetPosition(snapshot.Version));
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000FB80 File Offset: 0x0000DD80
		public int GetPosition(ITextSnapshot snapshot)
		{
			return this.GetPosition(snapshot.Version);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000FB90 File Offset: 0x0000DD90
		public int GetPosition(ITextVersion version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (version == this.textVersion)
			{
				return this.position;
			}
			if (version.TextBuffer != this.textVersion.TextBuffer)
			{
				throw new ArgumentException();
			}
			this.position = ((version.VersionNumber > this.textVersion.VersionNumber) ? Tracking.TrackPositionForwardInTime(this.TrackingMode, this.position, this.textVersion, version) : Tracking.TrackPositionBackwardInTime(this.TrackingMode, this.position, this.textVersion, version));
			this.textVersion = version;
			return this.position;
		}

		// Token: 0x040000EA RID: 234
		private ITextVersion textVersion;

		// Token: 0x040000EB RID: 235
		private int position;
	}
}
