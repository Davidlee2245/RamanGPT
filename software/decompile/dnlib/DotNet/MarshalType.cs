using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D4 RID: 212
	public class MarshalType
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x000184F3 File Offset: 0x000166F3
		public NativeType NativeType
		{
			get
			{
				return this.nativeType;
			}
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000184FB File Offset: 0x000166FB
		public MarshalType(NativeType nativeType)
		{
			this.nativeType = nativeType;
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0001850A File Offset: 0x0001670A
		public override string ToString()
		{
			return this.nativeType.ToString();
		}

		// Token: 0x040002DA RID: 730
		protected readonly NativeType nativeType;
	}
}
