using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001FA RID: 506
	internal static class PdbUtils
	{
		// Token: 0x060019BC RID: 6588 RVA: 0x0004F2A7 File Offset: 0x0004D4A7
		public static bool IsEndInclusive(PdbFileKind pdbFileKind, Compiler compiler)
		{
			return pdbFileKind == PdbFileKind.WindowsPDB && compiler == Compiler.VisualBasic;
		}
	}
}
