using System;

namespace MS.Internal.Generic
{
	// Token: 0x020001EE RID: 494
	internal struct Span<T>
	{
		// Token: 0x0600182A RID: 6186 RVA: 0x000CB5D4 File Offset: 0x000C9BD4
		internal Span(T value, int length)
		{
			this.Value = value;
			this.Length = length;
		}

		// Token: 0x04000EF7 RID: 3831
		internal T Value;

		// Token: 0x04000EF8 RID: 3832
		internal int Length;
	}
}
