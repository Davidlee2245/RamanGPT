using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D8 RID: 216
	public sealed class FixedArrayMarshalType : MarshalType
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00018685 File Offset: 0x00016885
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0001868D File Offset: 0x0001688D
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

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00018696 File Offset: 0x00016896
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0001869E File Offset: 0x0001689E
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x000186A7 File Offset: 0x000168A7
		public bool IsElementTypeValid
		{
			get
			{
				return this.elementType != (NativeType)4294967294U;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x000186B6 File Offset: 0x000168B6
		public bool IsSizeValid
		{
			get
			{
				return this.size >= 0;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x000186C4 File Offset: 0x000168C4
		public FixedArrayMarshalType() : this(0)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x000186CD File Offset: 0x000168CD
		public FixedArrayMarshalType(int size) : this(size, (NativeType)4294967294U)
		{
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000186D8 File Offset: 0x000168D8
		public FixedArrayMarshalType(int size, NativeType elementType) : base(NativeType.FixedArray)
		{
			this.size = size;
			this.elementType = elementType;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000186F0 File Offset: 0x000168F0
		public override string ToString()
		{
			return string.Format("{0} ({1}, {2})", this.nativeType, this.size, this.elementType);
		}

		// Token: 0x040002DF RID: 735
		private int size;

		// Token: 0x040002E0 RID: 736
		private NativeType elementType;
	}
}
