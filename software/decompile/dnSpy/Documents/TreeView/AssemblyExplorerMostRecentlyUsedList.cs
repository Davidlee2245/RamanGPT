using System;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000513 RID: 1299
	internal abstract class AssemblyExplorerMostRecentlyUsedList
	{
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060029DA RID: 10714
		public abstract string[] RecentFiles { get; }

		// Token: 0x060029DB RID: 10715
		public abstract void Add(string filename);
	}
}
