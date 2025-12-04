using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001C9 RID: 457
	public sealed class PdbConstant : IHasCustomDebugInformation
	{
		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x0004D734 File Offset: 0x0004B934
		// (set) Token: 0x06001874 RID: 6260 RVA: 0x0004D73C File Offset: 0x0004B93C
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x0004D745 File Offset: 0x0004B945
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x0004D74D File Offset: 0x0004B94D
		public TypeSig Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x0004D756 File Offset: 0x0004B956
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x0004D75E File Offset: 0x0004B95E
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0004D767 File Offset: 0x0004B967
		public PdbConstant()
		{
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0004D77A File Offset: 0x0004B97A
		public PdbConstant(string name, TypeSig type, object value)
		{
			this.name = name;
			this.type = type;
			this.value = value;
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0004D7A2 File Offset: 0x0004B9A2
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x0004D7A6 File Offset: 0x0004B9A6
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x0004D7B6 File Offset: 0x0004B9B6
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0004D7C0 File Offset: 0x0004B9C0
		public override string ToString()
		{
			TypeSig typeSig = this.Type;
			return string.Concat(new string[]
			{
				(typeSig == null) ? "" : typeSig.ToString(),
				" ",
				this.Name,
				" = ",
				(this.Value == null) ? "null" : (this.Value.ToString() + " (" + this.Value.GetType().FullName + ")")
			});
		}

		// Token: 0x040008B9 RID: 2233
		private string name;

		// Token: 0x040008BA RID: 2234
		private TypeSig type;

		// Token: 0x040008BB RID: 2235
		private object value;

		// Token: 0x040008BC RID: 2236
		private readonly IList<PdbCustomDebugInfo> customDebugInfos = new List<PdbCustomDebugInfo>();
	}
}
