using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200015A RID: 346
	internal sealed class ByteArrayEqualityComparer : IEqualityComparer<byte[]>
	{
		// Token: 0x060012F6 RID: 4854 RVA: 0x000319FE File Offset: 0x0002FBFE
		public bool Equals(byte[] x, byte[] y)
		{
			return Utils.Equals(x, y);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00031A07 File Offset: 0x0002FC07
		public int GetHashCode(byte[] obj)
		{
			return Utils.GetHashCode(obj);
		}

		// Token: 0x04000581 RID: 1409
		public static readonly ByteArrayEqualityComparer Instance = new ByteArrayEqualityComparer();
	}
}
