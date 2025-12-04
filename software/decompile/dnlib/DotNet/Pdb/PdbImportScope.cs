using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E6 RID: 486
	public sealed class PdbImportScope : IHasCustomDebugInformation
	{
		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0004E0A4 File Offset: 0x0004C2A4
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x0004E0AC File Offset: 0x0004C2AC
		public PdbImportScope Parent { get; set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x0004E0B5 File Offset: 0x0004C2B5
		public IList<PdbImport> Imports
		{
			get
			{
				return this.imports;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x0004E0BD File Offset: 0x0004C2BD
		public bool HasImports
		{
			get
			{
				return this.imports.Count > 0;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x0004E0CD File Offset: 0x0004C2CD
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 26;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x0004E0D1 File Offset: 0x0004C2D1
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x0004E0E1 File Offset: 0x0004C2E1
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x04000907 RID: 2311
		private readonly IList<PdbImport> imports = new List<PdbImport>();

		// Token: 0x04000909 RID: 2313
		private readonly IList<PdbCustomDebugInfo> customDebugInfos = new List<PdbCustomDebugInfo>();
	}
}
