using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D9 RID: 217
	public sealed class ArrayMarshalType : MarshalType
	{
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0001871D File Offset: 0x0001691D
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x00018725 File Offset: 0x00016925
		public NativeType ElementType
		{
			get
			{
				return this.elementType;
			}
			set
			{
				this.elementType = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0001872E File Offset: 0x0001692E
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x00018736 File Offset: 0x00016936
		public int ParamNumber
		{
			get
			{
				return this.paramNum;
			}
			set
			{
				this.paramNum = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0001873F File Offset: 0x0001693F
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x00018747 File Offset: 0x00016947
		public int Size
		{
			get
			{
				return this.numElems;
			}
			set
			{
				this.numElems = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00018750 File Offset: 0x00016950
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x00018758 File Offset: 0x00016958
		public int Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00018761 File Offset: 0x00016961
		public bool IsElementTypeValid
		{
			get
			{
				return this.elementType != (NativeType)4294967294U;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00018770 File Offset: 0x00016970
		public bool IsParamNumberValid
		{
			get
			{
				return this.paramNum >= 0;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0001877E File Offset: 0x0001697E
		public bool IsSizeValid
		{
			get
			{
				return this.numElems >= 0;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0001878C File Offset: 0x0001698C
		public bool IsFlagsValid
		{
			get
			{
				return this.flags >= 0;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0001879A File Offset: 0x0001699A
		public bool IsSizeParamIndexSpecified
		{
			get
			{
				return this.IsFlagsValid && (this.flags & 1) != 0;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x000187B1 File Offset: 0x000169B1
		public bool IsSizeParamIndexNotSpecified
		{
			get
			{
				return this.IsFlagsValid && (this.flags & 1) == 0;
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000187C8 File Offset: 0x000169C8
		public ArrayMarshalType() : this((NativeType)4294967294U, -1, -1, -1)
		{
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000187D5 File Offset: 0x000169D5
		public ArrayMarshalType(NativeType elementType) : this(elementType, -1, -1, -1)
		{
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000187E1 File Offset: 0x000169E1
		public ArrayMarshalType(NativeType elementType, int paramNum) : this(elementType, paramNum, -1, -1)
		{
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000187ED File Offset: 0x000169ED
		public ArrayMarshalType(NativeType elementType, int paramNum, int numElems) : this(elementType, paramNum, numElems, -1)
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000187F9 File Offset: 0x000169F9
		public ArrayMarshalType(NativeType elementType, int paramNum, int numElems, int flags) : base(NativeType.Array)
		{
			this.elementType = elementType;
			this.paramNum = paramNum;
			this.numElems = numElems;
			this.flags = flags;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00018820 File Offset: 0x00016A20
		public override string ToString()
		{
			return string.Format("{0} ({1}, {2}, {3}, {4})", new object[]
			{
				this.nativeType,
				this.elementType,
				this.paramNum,
				this.numElems,
				this.flags
			});
		}

		// Token: 0x040002E1 RID: 737
		private NativeType elementType;

		// Token: 0x040002E2 RID: 738
		private int paramNum;

		// Token: 0x040002E3 RID: 739
		private int numElems;

		// Token: 0x040002E4 RID: 740
		private int flags;

		// Token: 0x040002E5 RID: 741
		private const int ntaSizeParamIndexSpecified = 1;
	}
}
