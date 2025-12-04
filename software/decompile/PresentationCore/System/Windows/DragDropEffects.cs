using System;

namespace System.Windows
{
	// Token: 0x02000443 RID: 1091
	[Flags]
	public enum DragDropEffects
	{
		// Token: 0x04001ECB RID: 7883
		None = 0,
		// Token: 0x04001ECC RID: 7884
		Copy = 1,
		// Token: 0x04001ECD RID: 7885
		Move = 2,
		// Token: 0x04001ECE RID: 7886
		Link = 4,
		// Token: 0x04001ECF RID: 7887
		Scroll = -2147483648,
		// Token: 0x04001ED0 RID: 7888
		All = -2147483645
	}
}
