using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000219 RID: 537
	[FriendAccessAllowed]
	internal abstract class TextBreakpoint : ITextMetrics, IDisposable
	{
		// Token: 0x06001A6C RID: 6764 RVA: 0x000D68CE File Offset: 0x000D4ECE
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001A6E RID: 6766
		public abstract TextLineBreak GetTextLineBreak();

		// Token: 0x06001A6F RID: 6767
		internal abstract SecurityCriticalDataForSet<IntPtr> GetTextPenaltyResource();

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001A70 RID: 6768
		public abstract bool IsTruncated { get; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001A71 RID: 6769
		public abstract int Length { get; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001A72 RID: 6770
		public abstract int DependentLength { get; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001A73 RID: 6771
		public abstract int NewlineLength { get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001A74 RID: 6772
		public abstract double Start { get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001A75 RID: 6773
		public abstract double Width { get; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001A76 RID: 6774
		public abstract double WidthIncludingTrailingWhitespace { get; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001A77 RID: 6775
		public abstract double Height { get; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001A78 RID: 6776
		public abstract double TextHeight { get; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001A79 RID: 6777
		public abstract double Baseline { get; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001A7A RID: 6778
		public abstract double TextBaseline { get; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001A7B RID: 6779
		public abstract double MarkerBaseline { get; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001A7C RID: 6780
		public abstract double MarkerHeight { get; }
	}
}
