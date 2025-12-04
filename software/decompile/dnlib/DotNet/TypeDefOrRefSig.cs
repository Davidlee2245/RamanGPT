using System;

namespace dnlib.DotNet
{
	// Token: 0x0200013E RID: 318
	public abstract class TypeDefOrRefSig : LeafSig
	{
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x00030ABC File Offset: 0x0002ECBC
		public ITypeDefOrRef TypeDefOrRef
		{
			get
			{
				return this.typeDefOrRef;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x00030AC4 File Offset: 0x0002ECC4
		public bool IsTypeRef
		{
			get
			{
				return this.TypeRef != null;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x00030AD2 File Offset: 0x0002ECD2
		public bool IsTypeDef
		{
			get
			{
				return this.TypeDef != null;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x00030AE0 File Offset: 0x0002ECE0
		public bool IsTypeSpec
		{
			get
			{
				return this.TypeSpec != null;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x00030AEE File Offset: 0x0002ECEE
		public TypeRef TypeRef
		{
			get
			{
				return this.typeDefOrRef as TypeRef;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x00030AFB File Offset: 0x0002ECFB
		public TypeDef TypeDef
		{
			get
			{
				return this.typeDefOrRef as TypeDef;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x00030B08 File Offset: 0x0002ED08
		public TypeSpec TypeSpec
		{
			get
			{
				return this.typeDefOrRef as TypeSpec;
			}
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00030B15 File Offset: 0x0002ED15
		protected TypeDefOrRefSig(ITypeDefOrRef typeDefOrRef)
		{
			this.typeDefOrRef = typeDefOrRef;
		}

		// Token: 0x04000563 RID: 1379
		private readonly ITypeDefOrRef typeDefOrRef;
	}
}
