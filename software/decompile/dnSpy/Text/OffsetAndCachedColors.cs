using System;
using dnSpy.Contracts.Text;

namespace dnSpy.Text
{
	// Token: 0x0200003A RID: 58
	internal readonly struct OffsetAndCachedColors
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000DB58 File Offset: 0x0000BD58
		public int Offset { get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000DB60 File Offset: 0x0000BD60
		public CachedTextColorsCollection CachedColors { get; }

		// Token: 0x060001CA RID: 458 RVA: 0x0000DB68 File Offset: 0x0000BD68
		public OffsetAndCachedColors(int offset, CachedTextColorsCollection cachedColors)
		{
			this.Offset = offset;
			this.CachedColors = cachedColors;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000DB78 File Offset: 0x0000BD78
		public int DocOffsetToRelativeOffset(int docOffset)
		{
			return docOffset - this.Offset;
		}

		// Token: 0x040000A8 RID: 168
		public static readonly OffsetAndCachedColors Default = new OffsetAndCachedColors(0, CachedTextColorsCollection.Empty);
	}
}
