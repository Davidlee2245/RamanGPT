using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200014D RID: 333
	public sealed class ArraySig : ArraySigBase
	{
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00030E52 File Offset: 0x0002F052
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Array;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00030E56 File Offset: 0x0002F056
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00030E5E File Offset: 0x0002F05E
		public override uint Rank
		{
			get
			{
				return this.rank;
			}
			set
			{
				this.rank = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00030E67 File Offset: 0x0002F067
		public IList<uint> Sizes
		{
			get
			{
				return this.sizes;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x00030E6F File Offset: 0x0002F06F
		public IList<int> LowerBounds
		{
			get
			{
				return this.lowerBounds;
			}
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00030E77 File Offset: 0x0002F077
		public ArraySig(TypeSig arrayType) : base(arrayType)
		{
			this.sizes = new List<uint>();
			this.lowerBounds = new List<int>();
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00030E96 File Offset: 0x0002F096
		public ArraySig(TypeSig arrayType, uint rank) : base(arrayType)
		{
			this.rank = rank;
			this.sizes = new List<uint>();
			this.lowerBounds = new List<int>();
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00030EBC File Offset: 0x0002F0BC
		public ArraySig(TypeSig arrayType, int rank) : this(arrayType, (uint)rank)
		{
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x00030EC6 File Offset: 0x0002F0C6
		public ArraySig(TypeSig arrayType, uint rank, IEnumerable<uint> sizes, IEnumerable<int> lowerBounds) : base(arrayType)
		{
			this.rank = rank;
			this.sizes = new List<uint>(sizes);
			this.lowerBounds = new List<int>(lowerBounds);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00030EEF File Offset: 0x0002F0EF
		public ArraySig(TypeSig arrayType, int rank, IEnumerable<uint> sizes, IEnumerable<int> lowerBounds) : this(arrayType, (uint)rank, sizes, lowerBounds)
		{
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00030EFC File Offset: 0x0002F0FC
		internal ArraySig(TypeSig arrayType, uint rank, IList<uint> sizes, IList<int> lowerBounds) : base(arrayType)
		{
			this.rank = rank;
			this.sizes = sizes;
			this.lowerBounds = lowerBounds;
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00030F1B File Offset: 0x0002F11B
		public override IList<uint> GetSizes()
		{
			return this.sizes;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00030F23 File Offset: 0x0002F123
		public override IList<int> GetLowerBounds()
		{
			return this.lowerBounds;
		}

		// Token: 0x0400056C RID: 1388
		private uint rank;

		// Token: 0x0400056D RID: 1389
		private readonly IList<uint> sizes;

		// Token: 0x0400056E RID: 1390
		private readonly IList<int> lowerBounds;
	}
}
