using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D5 RID: 213
	public sealed class RawMarshalType : MarshalType
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0001851D File Offset: 0x0001671D
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x00018525 File Offset: 0x00016725
		public byte[] Data
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0001852E File Offset: 0x0001672E
		public RawMarshalType(byte[] data) : base((NativeType)4294967295U)
		{
			this.data = data;
		}

		// Token: 0x040002DB RID: 731
		private byte[] data;
	}
}
