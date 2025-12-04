using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D6 RID: 214
	public sealed class FixedSysStringMarshalType : MarshalType
	{
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0001853E File Offset: 0x0001673E
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00018546 File Offset: 0x00016746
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

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0001854F File Offset: 0x0001674F
		public bool IsSizeValid
		{
			get
			{
				return this.size >= 0;
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0001855D File Offset: 0x0001675D
		public FixedSysStringMarshalType() : this(-1)
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00018566 File Offset: 0x00016766
		public FixedSysStringMarshalType(int size) : base(NativeType.FixedSysString)
		{
			this.size = size;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00018577 File Offset: 0x00016777
		public override string ToString()
		{
			if (this.IsSizeValid)
			{
				return string.Format("{0} ({1})", this.nativeType, this.size);
			}
			return string.Format("{0} (<no size>)", this.nativeType);
		}

		// Token: 0x040002DC RID: 732
		private int size;
	}
}
