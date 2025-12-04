using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004F5 RID: 1269
	[TypeConverter(typeof(MouseActionConverter))]
	[ValueSerializer(typeof(MouseActionValueSerializer))]
	public enum MouseAction : byte
	{
		// Token: 0x040021D0 RID: 8656
		None,
		// Token: 0x040021D1 RID: 8657
		LeftClick,
		// Token: 0x040021D2 RID: 8658
		RightClick,
		// Token: 0x040021D3 RID: 8659
		MiddleClick,
		// Token: 0x040021D4 RID: 8660
		WheelClick,
		// Token: 0x040021D5 RID: 8661
		LeftDoubleClick,
		// Token: 0x040021D6 RID: 8662
		RightDoubleClick,
		// Token: 0x040021D7 RID: 8663
		MiddleDoubleClick
	}
}
