using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200033E RID: 830
	internal static class NormalizedHexBufferSpanCollectionExtensions
	{
		// Token: 0x06001C96 RID: 7318 RVA: 0x00070230 File Offset: 0x0006E430
		public static bool IntersectsWithButDoesNotStartAtItsEnd(this NormalizedHexBufferSpanCollection coll, HexBufferSpan bufferSpan)
		{
			foreach (HexBufferSpan span in coll)
			{
				if (bufferSpan.End != span.Start && span.IntersectsWith(bufferSpan))
				{
					return true;
				}
			}
			return false;
		}
	}
}
