using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E8 RID: 488
	public abstract class PdbImport
	{
		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001926 RID: 6438
		public abstract PdbImportDefinitionKind Kind { get; }

		// Token: 0x06001927 RID: 6439
		internal abstract void PreventNewClasses();
	}
}
