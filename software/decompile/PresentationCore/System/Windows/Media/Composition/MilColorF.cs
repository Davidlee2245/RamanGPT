using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000673 RID: 1651
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MilColorF
	{
		// Token: 0x0600412A RID: 16682 RVA: 0x001641BA File Offset: 0x001627BA
		public override int GetHashCode()
		{
			return this.a.GetHashCode() ^ this.r.GetHashCode() ^ this.g.GetHashCode() ^ this.b.GetHashCode();
		}

		// Token: 0x0600412B RID: 16683 RVA: 0x001641EB File Offset: 0x001627EB
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x04002995 RID: 10645
		internal float r;

		// Token: 0x04002996 RID: 10646
		internal float g;

		// Token: 0x04002997 RID: 10647
		internal float b;

		// Token: 0x04002998 RID: 10648
		internal float a;
	}
}
