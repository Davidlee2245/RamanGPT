using System;

namespace dnlib.DotNet
{
	// Token: 0x0200013F RID: 319
	public sealed class CorLibTypeSig : TypeDefOrRefSig
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x00030B24 File Offset: 0x0002ED24
		public override ElementType ElementType
		{
			get
			{
				return this.elementType;
			}
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00030B2C File Offset: 0x0002ED2C
		public CorLibTypeSig(ITypeDefOrRef corType, ElementType elementType) : base(corType)
		{
			if (!(corType is TypeRef) && !(corType is TypeDef))
			{
				throw new ArgumentException("corType must be a TypeDef or a TypeRef. null and TypeSpec are invalid inputs.");
			}
			this.elementType = elementType;
		}

		// Token: 0x04000564 RID: 1380
		private readonly ElementType elementType;
	}
}
