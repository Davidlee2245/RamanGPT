using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000024 RID: 36
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct PROPBAG2
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00085ADC File Offset: 0x000840DC
		internal void Init(string name)
		{
			this.pstrName = Marshal.StringToCoTaskMemUni(name);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00085AEA File Offset: 0x000840EA
		internal void Clear()
		{
			Marshal.FreeCoTaskMem(this.pstrName);
			this.pstrName = IntPtr.Zero;
		}

		// Token: 0x04000067 RID: 103
		internal uint dwType;

		// Token: 0x04000068 RID: 104
		internal ushort vt;

		// Token: 0x04000069 RID: 105
		internal ushort cfType;

		// Token: 0x0400006A RID: 106
		internal IntPtr dwHint;

		// Token: 0x0400006B RID: 107
		internal IntPtr pstrName;

		// Token: 0x0400006C RID: 108
		internal Guid clsid;
	}
}
