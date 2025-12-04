using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000148 RID: 328
	public sealed class GenericInstSig : LeafSig
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x00030CE2 File Offset: 0x0002EEE2
		public override ElementType ElementType
		{
			get
			{
				return ElementType.GenericInst;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x00030CE6 File Offset: 0x0002EEE6
		// (set) Token: 0x06001231 RID: 4657 RVA: 0x00030CEE File Offset: 0x0002EEEE
		public ClassOrValueTypeSig GenericType
		{
			get
			{
				return this.genericType;
			}
			set
			{
				this.genericType = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x00030CF7 File Offset: 0x0002EEF7
		public IList<TypeSig> GenericArguments
		{
			get
			{
				return this.genericArgs;
			}
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00030CFF File Offset: 0x0002EEFF
		public GenericInstSig()
		{
			this.genericArgs = new List<TypeSig>();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00030D12 File Offset: 0x0002EF12
		public GenericInstSig(ClassOrValueTypeSig genericType)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>();
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00030D2C File Offset: 0x0002EF2C
		public GenericInstSig(ClassOrValueTypeSig genericType, uint genArgCount)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>((int)genArgCount);
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00030D47 File Offset: 0x0002EF47
		public GenericInstSig(ClassOrValueTypeSig genericType, int genArgCount) : this(genericType, (uint)genArgCount)
		{
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00030D51 File Offset: 0x0002EF51
		public GenericInstSig(ClassOrValueTypeSig genericType, TypeSig genArg1)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>
			{
				genArg1
			};
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00030D72 File Offset: 0x0002EF72
		public GenericInstSig(ClassOrValueTypeSig genericType, TypeSig genArg1, TypeSig genArg2)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>
			{
				genArg1,
				genArg2
			};
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00030D9A File Offset: 0x0002EF9A
		public GenericInstSig(ClassOrValueTypeSig genericType, TypeSig genArg1, TypeSig genArg2, TypeSig genArg3)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>
			{
				genArg1,
				genArg2,
				genArg3
			};
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00030DCA File Offset: 0x0002EFCA
		public GenericInstSig(ClassOrValueTypeSig genericType, params TypeSig[] genArgs)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>(genArgs);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00030DE5 File Offset: 0x0002EFE5
		public GenericInstSig(ClassOrValueTypeSig genericType, IList<TypeSig> genArgs)
		{
			this.genericType = genericType;
			this.genericArgs = new List<TypeSig>(genArgs);
		}

		// Token: 0x04000569 RID: 1385
		private ClassOrValueTypeSig genericType;

		// Token: 0x0400056A RID: 1386
		private readonly IList<TypeSig> genericArgs;
	}
}
