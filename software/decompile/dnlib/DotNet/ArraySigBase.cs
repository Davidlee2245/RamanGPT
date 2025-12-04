using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200014C RID: 332
	public abstract class ArraySigBase : NonLeafSig
	{
		// Token: 0x06001242 RID: 4674 RVA: 0x00030E31 File Offset: 0x0002F031
		protected ArraySigBase(TypeSig arrayType) : base(arrayType)
		{
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00030E3A File Offset: 0x0002F03A
		public bool IsMultiDimensional
		{
			get
			{
				return this.ElementType == ElementType.Array;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x00030E46 File Offset: 0x0002F046
		public bool IsSingleDimensional
		{
			get
			{
				return this.ElementType == ElementType.SZArray;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001245 RID: 4677
		// (set) Token: 0x06001246 RID: 4678
		public abstract uint Rank { get; set; }

		// Token: 0x06001247 RID: 4679
		public abstract IList<uint> GetSizes();

		// Token: 0x06001248 RID: 4680
		public abstract IList<int> GetLowerBounds();
	}
}
