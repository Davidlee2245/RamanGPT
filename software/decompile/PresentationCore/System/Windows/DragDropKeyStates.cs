using System;

namespace System.Windows
{
	// Token: 0x02000445 RID: 1093
	[Flags]
	public enum DragDropKeyStates
	{
		// Token: 0x04001ED5 RID: 7893
		None = 0,
		// Token: 0x04001ED6 RID: 7894
		LeftMouseButton = 1,
		// Token: 0x04001ED7 RID: 7895
		RightMouseButton = 2,
		// Token: 0x04001ED8 RID: 7896
		ShiftKey = 4,
		// Token: 0x04001ED9 RID: 7897
		ControlKey = 8,
		// Token: 0x04001EDA RID: 7898
		MiddleMouseButton = 16,
		// Token: 0x04001EDB RID: 7899
		AltKey = 32
	}
}
