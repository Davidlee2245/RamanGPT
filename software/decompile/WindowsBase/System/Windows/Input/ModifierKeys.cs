using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x0200019E RID: 414
	[TypeConverter(typeof(ModifierKeysConverter))]
	[ValueSerializer(typeof(ModifierKeysValueSerializer))]
	[Flags]
	public enum ModifierKeys
	{
		// Token: 0x0400139A RID: 5018
		None = 0,
		// Token: 0x0400139B RID: 5019
		Alt = 1,
		// Token: 0x0400139C RID: 5020
		Control = 2,
		// Token: 0x0400139D RID: 5021
		Shift = 4,
		// Token: 0x0400139E RID: 5022
		Windows = 8
	}
}
