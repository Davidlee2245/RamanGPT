using System;
using System.Runtime.InteropServices;

namespace MS.Internal
{
	// Token: 0x020000D0 RID: 208
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct CharacterAttribute
	{
		// Token: 0x04000516 RID: 1302
		internal byte Script;

		// Token: 0x04000517 RID: 1303
		internal byte ItemClass;

		// Token: 0x04000518 RID: 1304
		internal ushort Flags;

		// Token: 0x04000519 RID: 1305
		internal byte BreakType;

		// Token: 0x0400051A RID: 1306
		internal DirectionClass BiDi;

		// Token: 0x0400051B RID: 1307
		internal short LineBreak;
	}
}
