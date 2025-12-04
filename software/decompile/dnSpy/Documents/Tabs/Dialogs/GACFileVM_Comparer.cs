using System;
using System.Collections;
using dnlib.DotNet;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000675 RID: 1653
	internal sealed class GACFileVM_Comparer : IComparer
	{
		// Token: 0x060031FC RID: 12796 RVA: 0x000C8F78 File Offset: 0x000C7178
		public int Compare(object x, object y)
		{
			GACFileVM a = x as GACFileVM;
			GACFileVM b = y as GACFileVM;
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return new AssemblyNameComparer(AssemblyNameComparerFlags.All).CompareTo(a.Assembly, b.Assembly);
		}
	}
}
