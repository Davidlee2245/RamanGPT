using System;

namespace dnlib.DotNet
{
	// Token: 0x0200014F RID: 335
	public abstract class ModifierSig : NonLeafSig
	{
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x00030F50 File Offset: 0x0002F150
		public ITypeDefOrRef Modifier
		{
			get
			{
				return this.modifier;
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00030F58 File Offset: 0x0002F158
		protected ModifierSig(ITypeDefOrRef modifier, TypeSig nextSig) : base(nextSig)
		{
			this.modifier = modifier;
		}

		// Token: 0x0400056F RID: 1391
		private readonly ITypeDefOrRef modifier;
	}
}
