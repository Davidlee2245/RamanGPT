using System;
using System.Runtime.InteropServices;

namespace MS.Internal
{
	// Token: 0x0200009A RID: 154
	internal struct MILAVInstruction
	{
		// Token: 0x040003BC RID: 956
		internal IntPtr m_pMedia;

		// Token: 0x040003BD RID: 957
		internal MILAVInstructionType m_instType;

		// Token: 0x040003BE RID: 958
		internal MILAVInstruction.nested_u u;

		// Token: 0x0200009B RID: 155
		[StructLayout(LayoutKind.Explicit)]
		internal struct nested_u
		{
			// Token: 0x040003BF RID: 959
			[FieldOffset(0)]
			[MarshalAs(UnmanagedType.Bool)]
			internal bool m_fValue;

			// Token: 0x040003C0 RID: 960
			[FieldOffset(0)]
			internal double m_dblValue;

			// Token: 0x040003C1 RID: 961
			[FieldOffset(0)]
			internal int m_iValue;

			// Token: 0x040003C2 RID: 962
			[FieldOffset(0)]
			internal long m_lValue;

			// Token: 0x040003C3 RID: 963
			[FieldOffset(0)]
			internal float m_flValue;
		}
	}
}
