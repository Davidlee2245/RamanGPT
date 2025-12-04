using System;

namespace dnlib.DotNet
{
	// Token: 0x020000DB RID: 219
	public sealed class InterfaceMarshalType : MarshalType
	{
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0001896F File Offset: 0x00016B6F
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00018977 File Offset: 0x00016B77
		public int IidParamIndex
		{
			get
			{
				return this.iidParamIndex;
			}
			set
			{
				this.iidParamIndex = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00018980 File Offset: 0x00016B80
		public bool IsIidParamIndexValid
		{
			get
			{
				return this.iidParamIndex >= 0;
			}
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0001898E File Offset: 0x00016B8E
		public InterfaceMarshalType(NativeType nativeType) : this(nativeType, -1)
		{
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00018998 File Offset: 0x00016B98
		public InterfaceMarshalType(NativeType nativeType, int iidParamIndex) : base(nativeType)
		{
			if (nativeType != NativeType.IUnknown && nativeType != NativeType.IDispatch && nativeType != NativeType.IntF)
			{
				throw new ArgumentException("Invalid nativeType");
			}
			this.iidParamIndex = iidParamIndex;
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000189C2 File Offset: 0x00016BC2
		public override string ToString()
		{
			return string.Format("{0} ({1})", this.nativeType, this.iidParamIndex);
		}

		// Token: 0x040002EA RID: 746
		private int iidParamIndex;
	}
}
