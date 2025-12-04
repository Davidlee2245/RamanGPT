using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B4 RID: 1716
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_OPACITY_ANIMATE
	{
		// Token: 0x06004376 RID: 17270 RVA: 0x0016B3DC File Offset: 0x001699DC
		public MILCMD_PUSH_OPACITY_ANIMATE(double opacity, uint hOpacityAnimations)
		{
			this.opacity = opacity;
			this.hOpacityAnimations = hOpacityAnimations;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AF0 RID: 10992
		[FieldOffset(0)]
		public double opacity;

		// Token: 0x04002AF1 RID: 10993
		[FieldOffset(8)]
		public uint hOpacityAnimations;

		// Token: 0x04002AF2 RID: 10994
		[FieldOffset(12)]
		private uint QuadWordPad0;
	}
}
