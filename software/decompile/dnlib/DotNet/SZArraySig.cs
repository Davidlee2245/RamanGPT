using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200014E RID: 334
	public sealed class SZArraySig : ArraySigBase
	{
		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x00030F2B File Offset: 0x0002F12B
		public override ElementType ElementType
		{
			get
			{
				return ElementType.SZArray;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00030F2F File Offset: 0x0002F12F
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x00030F32 File Offset: 0x0002F132
		public override uint Rank
		{
			get
			{
				return 1U;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00030F39 File Offset: 0x0002F139
		public SZArraySig(TypeSig nextSig) : base(nextSig)
		{
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00030F42 File Offset: 0x0002F142
		public override IList<uint> GetSizes()
		{
			return Array2.Empty<uint>();
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00030F49 File Offset: 0x0002F149
		public override IList<int> GetLowerBounds()
		{
			return Array2.Empty<int>();
		}
	}
}
