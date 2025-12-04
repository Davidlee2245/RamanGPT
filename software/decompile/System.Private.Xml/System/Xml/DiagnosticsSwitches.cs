using System;
using System.Diagnostics;

namespace System.Xml
{
	// Token: 0x020000DA RID: 218
	internal static class DiagnosticsSwitches
	{
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x0009A296 File Offset: 0x00098E96
		public static BooleanSwitch NonRecursiveTypeLoading
		{
			get
			{
				if (DiagnosticsSwitches.s_nonRecursiveTypeLoading == null)
				{
					DiagnosticsSwitches.s_nonRecursiveTypeLoading = new BooleanSwitch("XmlSerialization.NonRecursiveTypeLoading", "Turn on non-recursive algorithm generating XmlMappings for CLR types.");
				}
				return DiagnosticsSwitches.s_nonRecursiveTypeLoading;
			}
		}

		// Token: 0x040004A2 RID: 1186
		private static volatile BooleanSwitch s_nonRecursiveTypeLoading;
	}
}
