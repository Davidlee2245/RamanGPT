using System;

namespace dnlib.DotNet
{
	// Token: 0x02000153 RID: 339
	public sealed class ValueArraySig : NonLeafSig
	{
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x00030F91 File Offset: 0x0002F191
		public override ElementType ElementType
		{
			get
			{
				return ElementType.ValueArray;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x00030F95 File Offset: 0x0002F195
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x00030F9D File Offset: 0x0002F19D
		public uint Size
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

		// Token: 0x06001267 RID: 4711 RVA: 0x00030FA6 File Offset: 0x0002F1A6
		public ValueArraySig(TypeSig nextSig, uint size) : base(nextSig)
		{
			this.size = size;
		}

		// Token: 0x04000570 RID: 1392
		private uint size;
	}
}
