using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000143 RID: 323
	public abstract class GenericSig : LeafSig
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x00030B7A File Offset: 0x0002ED7A
		public bool HasOwner
		{
			get
			{
				return this.genericParamProvider != null;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x00030B88 File Offset: 0x0002ED88
		public bool HasOwnerType
		{
			get
			{
				return this.OwnerType != null;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x00030B96 File Offset: 0x0002ED96
		public bool HasOwnerMethod
		{
			get
			{
				return this.OwnerMethod != null;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00030BA4 File Offset: 0x0002EDA4
		public TypeDef OwnerType
		{
			get
			{
				return this.genericParamProvider as TypeDef;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x00030BB1 File Offset: 0x0002EDB1
		public MethodDef OwnerMethod
		{
			get
			{
				return this.genericParamProvider as MethodDef;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x00030BBE File Offset: 0x0002EDBE
		public uint Number
		{
			get
			{
				return this.number;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x00030BC8 File Offset: 0x0002EDC8
		public GenericParam GenericParam
		{
			get
			{
				ITypeOrMethodDef typeOrMethodDef = this.genericParamProvider;
				if (typeOrMethodDef == null)
				{
					return null;
				}
				IList<GenericParam> genericParameters = typeOrMethodDef.GenericParameters;
				int count = genericParameters.Count;
				for (int i = 0; i < count; i++)
				{
					GenericParam genericParam = genericParameters[i];
					if ((uint)genericParam.Number == this.number)
					{
						return genericParam;
					}
				}
				return null;
			}
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00030C17 File Offset: 0x0002EE17
		protected GenericSig(bool isTypeVar, uint number) : this(isTypeVar, number, null)
		{
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00030C22 File Offset: 0x0002EE22
		protected GenericSig(bool isTypeVar, uint number, ITypeOrMethodDef genericParamProvider)
		{
			this.isTypeVar = isTypeVar;
			this.number = number;
			this.genericParamProvider = genericParamProvider;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x00030C3F File Offset: 0x0002EE3F
		public bool IsMethodVar
		{
			get
			{
				return !this.isTypeVar;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x00030C4A File Offset: 0x0002EE4A
		public bool IsTypeVar
		{
			get
			{
				return this.isTypeVar;
			}
		}

		// Token: 0x04000565 RID: 1381
		private readonly bool isTypeVar;

		// Token: 0x04000566 RID: 1382
		private readonly uint number;

		// Token: 0x04000567 RID: 1383
		private readonly ITypeOrMethodDef genericParamProvider;
	}
}
