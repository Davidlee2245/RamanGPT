using System;
using MS.Internal.Ink.InkSerializedFormat;

namespace System.Windows.Ink
{
	// Token: 0x020005B1 RID: 1457
	public static class DrawingAttributeIds
	{
		// Token: 0x04002659 RID: 9817
		public static readonly Guid Color = KnownIdCache.OriginalISFIdTable[18];

		// Token: 0x0400265A RID: 9818
		public static readonly Guid StylusTip = new Guid(891733809U, 61049, 18824, 185, 62, 112, 217, 47, 137, 7, 237);

		// Token: 0x0400265B RID: 9819
		public static readonly Guid StylusTipTransform = new Guid(1264827414, 31684, 20434, 149, 218, 172, byte.MaxValue, 71, 117, 115, 45);

		// Token: 0x0400265C RID: 9820
		public static readonly Guid StylusHeight = KnownIdCache.OriginalISFIdTable[20];

		// Token: 0x0400265D RID: 9821
		public static readonly Guid StylusWidth = KnownIdCache.OriginalISFIdTable[19];

		// Token: 0x0400265E RID: 9822
		public static readonly Guid DrawingFlags = KnownIdCache.OriginalISFIdTable[22];

		// Token: 0x0400265F RID: 9823
		public static readonly Guid IsHighlighter = new Guid(3459276314U, 3592, 17891, 140, 220, 228, 11, 180, 80, 111, 33);
	}
}
