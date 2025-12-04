using System;
using dnlib.PE;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002BB RID: 699
	public sealed class NativeMethodBody : MethodBody
	{
		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x0006436B File Offset: 0x0006256B
		// (set) Token: 0x0600208E RID: 8334 RVA: 0x00064373 File Offset: 0x00062573
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
			set
			{
				this.rva = value;
			}
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x0006437C File Offset: 0x0006257C
		public NativeMethodBody()
		{
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x00064384 File Offset: 0x00062584
		public NativeMethodBody(RVA rva)
		{
			this.rva = rva;
		}

		// Token: 0x04000E3D RID: 3645
		private RVA rva;
	}
}
