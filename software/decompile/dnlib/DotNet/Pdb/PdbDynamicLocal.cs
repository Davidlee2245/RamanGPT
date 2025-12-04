using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D4 RID: 468
	public sealed class PdbDynamicLocal
	{
		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x0004DA2D File Offset: 0x0004BC2D
		public IList<byte> Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0004DA38 File Offset: 0x0004BC38
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x0004DA62 File Offset: 0x0004BC62
		public string Name
		{
			get
			{
				string text = this.name;
				if (text != null)
				{
					return text;
				}
				Local local = this.local;
				if (local == null)
				{
					return null;
				}
				return local.Name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0004DA6B File Offset: 0x0004BC6B
		public bool IsConstant
		{
			get
			{
				return this.Local == null;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x0004DA76 File Offset: 0x0004BC76
		public bool IsVariable
		{
			get
			{
				return this.Local != null;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0004DA84 File Offset: 0x0004BC84
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0004DA8C File Offset: 0x0004BC8C
		public Local Local
		{
			get
			{
				return this.local;
			}
			set
			{
				this.local = value;
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0004DA95 File Offset: 0x0004BC95
		public PdbDynamicLocal()
		{
			this.flags = new List<byte>();
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0004DAA8 File Offset: 0x0004BCA8
		public PdbDynamicLocal(int capacity)
		{
			this.flags = new List<byte>(capacity);
		}

		// Token: 0x040008DB RID: 2267
		private readonly IList<byte> flags;

		// Token: 0x040008DC RID: 2268
		private string name;

		// Token: 0x040008DD RID: 2269
		private Local local;
	}
}
