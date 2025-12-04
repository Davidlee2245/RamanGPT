using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000048 RID: 72
	internal sealed class TextVersion : ITextVersion2, ITextVersion
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000F8F2 File Offset: 0x0000DAF2
		public ITextBuffer TextBuffer { get; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000F8FA File Offset: 0x0000DAFA
		public int VersionNumber
		{
			get
			{
				return this.textImageVersion.VersionNumber;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000F907 File Offset: 0x0000DB07
		public int ReiteratedVersionNumber
		{
			get
			{
				return this.textImageVersion.ReiteratedVersionNumber;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000F914 File Offset: 0x0000DB14
		public int Length
		{
			get
			{
				return this.textImageVersion.Length;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000F921 File Offset: 0x0000DB21
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000F929 File Offset: 0x0000DB29
		public ITextVersion Next { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000F932 File Offset: 0x0000DB32
		public INormalizedTextChangeCollection Changes
		{
			get
			{
				return this.textImageVersion.Changes;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000F93F File Offset: 0x0000DB3F
		public ITextImageVersion ImageVersion
		{
			get
			{
				return this.textImageVersion;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000F947 File Offset: 0x0000DB47
		public TextVersion(ITextBuffer textBuffer, int length, int versionNumber, int reiteratedVersionNumber, object identifier)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this.TextBuffer = textBuffer;
			this.textImageVersion = new TextImageVersion(length, versionNumber, reiteratedVersionNumber, identifier);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000F978 File Offset: 0x0000DB78
		public TextVersion SetChanges(IList<ITextChange> changes, int? reiteratedVersionNumber = null)
		{
			INormalizedTextChangeCollection normalizedChanges = NormalizedTextChangeCollection.Create(changes);
			int reiterVerNum = reiteratedVersionNumber ?? ((changes.Count == 0) ? this.ReiteratedVersionNumber : (this.VersionNumber + 1));
			int newLength = this.Length;
			foreach (ITextChange c in normalizedChanges)
			{
				newLength += c.Delta;
			}
			TextVersion newVersion = new TextVersion(this.TextBuffer, newLength, this.VersionNumber + 1, reiterVerNum, this.textImageVersion.Identifier);
			this.textImageVersion.SetChanges(normalizedChanges, newVersion.textImageVersion);
			this.Next = newVersion;
			return newVersion;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000FA40 File Offset: 0x0000DC40
		public ITrackingPoint CreateTrackingPoint(int position, PointTrackingMode trackingMode)
		{
			return this.CreateTrackingPoint(position, trackingMode, TrackingFidelityMode.Forward);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000FA4B File Offset: 0x0000DC4B
		public ITrackingPoint CreateTrackingPoint(int position, PointTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			if (trackingFidelity == TrackingFidelityMode.UndoRedo)
			{
				throw new NotSupportedException();
			}
			return new TrackingPoint(this, position, trackingMode, trackingFidelity);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000FA60 File Offset: 0x0000DC60
		public ITrackingSpan CreateTrackingSpan(int start, int length, SpanTrackingMode trackingMode)
		{
			return this.CreateTrackingSpan(new Span(start, length), trackingMode);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000FA70 File Offset: 0x0000DC70
		public ITrackingSpan CreateTrackingSpan(Span span, SpanTrackingMode trackingMode)
		{
			return this.CreateTrackingSpan(span, trackingMode, TrackingFidelityMode.Forward);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000FA7B File Offset: 0x0000DC7B
		public ITrackingSpan CreateTrackingSpan(int start, int length, SpanTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			return this.CreateTrackingSpan(new Span(start, length), trackingMode, trackingFidelity);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000FA8D File Offset: 0x0000DC8D
		public ITrackingSpan CreateTrackingSpan(Span span, SpanTrackingMode trackingMode, TrackingFidelityMode trackingFidelity)
		{
			if (trackingMode == SpanTrackingMode.Custom)
			{
				throw new NotSupportedException();
			}
			if (trackingFidelity == TrackingFidelityMode.UndoRedo)
			{
				throw new NotSupportedException();
			}
			return new TrackingSpan(this, span, trackingMode, trackingFidelity);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		public ITrackingSpan CreateCustomTrackingSpan(Span span, TrackingFidelityMode trackingFidelity, object customState, CustomTrackToVersion behavior)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000FAB3 File Offset: 0x0000DCB3
		public override string ToString()
		{
			return string.Format("V{0} (r{1})", this.VersionNumber, this.ReiteratedVersionNumber);
		}

		// Token: 0x040000E6 RID: 230
		private readonly TextImageVersion textImageVersion;
	}
}
