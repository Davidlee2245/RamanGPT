using System;

namespace dnlib.DotNet
{
	// Token: 0x02000154 RID: 340
	public sealed class ModuleSig : NonLeafSig
	{
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x00030FB6 File Offset: 0x0002F1B6
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Module;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x00030FBA File Offset: 0x0002F1BA
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x00030FC2 File Offset: 0x0002F1C2
		public uint Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00030FCB File Offset: 0x0002F1CB
		public ModuleSig(uint index, TypeSig nextSig) : base(nextSig)
		{
			this.index = index;
		}

		// Token: 0x04000571 RID: 1393
		private uint index;
	}
}
