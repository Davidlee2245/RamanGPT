using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F2 RID: 498
	public sealed class PdbLocal : IHasCustomDebugInformation
	{
		// Token: 0x06001976 RID: 6518 RVA: 0x0004E46F File Offset: 0x0004C66F
		public PdbLocal()
		{
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0004E482 File Offset: 0x0004C682
		public PdbLocal(Local local, string name, PdbLocalAttributes attributes)
		{
			this.Local = local;
			this.Name = name;
			this.Attributes = attributes;
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x0004E4AA File Offset: 0x0004C6AA
		// (set) Token: 0x06001979 RID: 6521 RVA: 0x0004E4B2 File Offset: 0x0004C6B2
		public Local Local { get; set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x0004E4BB File Offset: 0x0004C6BB
		// (set) Token: 0x0600197B RID: 6523 RVA: 0x0004E4C3 File Offset: 0x0004C6C3
		public string Name { get; set; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x0004E4CC File Offset: 0x0004C6CC
		// (set) Token: 0x0600197D RID: 6525 RVA: 0x0004E4D4 File Offset: 0x0004C6D4
		public PdbLocalAttributes Attributes { get; set; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0004E4DD File Offset: 0x0004C6DD
		public int Index
		{
			get
			{
				return this.Local.Index;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x0004E4EA File Offset: 0x0004C6EA
		// (set) Token: 0x06001980 RID: 6528 RVA: 0x0004E4F7 File Offset: 0x0004C6F7
		public bool IsDebuggerHidden
		{
			get
			{
				return (this.Attributes & PdbLocalAttributes.DebuggerHidden) > PdbLocalAttributes.None;
			}
			set
			{
				if (value)
				{
					this.Attributes |= PdbLocalAttributes.DebuggerHidden;
					return;
				}
				this.Attributes &= ~PdbLocalAttributes.DebuggerHidden;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x0004E51A File Offset: 0x0004C71A
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x0004E51E File Offset: 0x0004C71E
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x0004E52E File Offset: 0x0004C72E
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x04000927 RID: 2343
		private readonly IList<PdbCustomDebugInfo> customDebugInfos = new List<PdbCustomDebugInfo>();
	}
}
