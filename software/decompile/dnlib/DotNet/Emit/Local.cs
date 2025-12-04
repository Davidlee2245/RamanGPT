using System;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B9 RID: 697
	public sealed class Local : IVariable
	{
		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x0600207E RID: 8318 RVA: 0x00064297 File Offset: 0x00062497
		// (set) Token: 0x0600207F RID: 8319 RVA: 0x0006429F File Offset: 0x0006249F
		public TypeSig Type
		{
			get
			{
				return this.typeSig;
			}
			set
			{
				this.typeSig = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x000642A8 File Offset: 0x000624A8
		// (set) Token: 0x06002081 RID: 8321 RVA: 0x000642B0 File Offset: 0x000624B0
		public int Index
		{
			get
			{
				return this.index;
			}
			internal set
			{
				this.index = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000642B9 File Offset: 0x000624B9
		// (set) Token: 0x06002083 RID: 8323 RVA: 0x000642C1 File Offset: 0x000624C1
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

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x000642CA File Offset: 0x000624CA
		// (set) Token: 0x06002085 RID: 8325 RVA: 0x000642D2 File Offset: 0x000624D2
		public PdbLocalAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000642DB File Offset: 0x000624DB
		internal void SetName(string name)
		{
			this.name = name;
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000642E4 File Offset: 0x000624E4
		internal void SetAttributes(PdbLocalAttributes attributes)
		{
			this.attributes = attributes;
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000642ED File Offset: 0x000624ED
		public Local(TypeSig typeSig)
		{
			this.typeSig = typeSig;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000642FC File Offset: 0x000624FC
		public Local(TypeSig typeSig, string name)
		{
			this.typeSig = typeSig;
			this.name = name;
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x00064312 File Offset: 0x00062512
		public Local(TypeSig typeSig, string name, int index)
		{
			this.typeSig = typeSig;
			this.name = name;
			this.index = index;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x00064330 File Offset: 0x00062530
		public override string ToString()
		{
			string text = this.name;
			if (string.IsNullOrEmpty(text))
			{
				return string.Format("V_{0}", this.Index);
			}
			return text;
		}

		// Token: 0x04000E39 RID: 3641
		private TypeSig typeSig;

		// Token: 0x04000E3A RID: 3642
		private int index;

		// Token: 0x04000E3B RID: 3643
		private string name;

		// Token: 0x04000E3C RID: 3644
		private PdbLocalAttributes attributes;
	}
}
