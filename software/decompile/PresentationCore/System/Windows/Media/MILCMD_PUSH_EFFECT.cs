using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B9 RID: 1721
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_EFFECT
	{
		// Token: 0x0600437B RID: 17275 RVA: 0x0016B42C File Offset: 0x00169A2C
		public MILCMD_PUSH_EFFECT(uint hEffect, uint hEffectInput)
		{
			this.hEffect = hEffect;
			this.hEffectInput = hEffectInput;
		}

		// Token: 0x04002AFA RID: 11002
		[FieldOffset(0)]
		public uint hEffect;

		// Token: 0x04002AFB RID: 11003
		[FieldOffset(4)]
		public uint hEffectInput;
	}
}
