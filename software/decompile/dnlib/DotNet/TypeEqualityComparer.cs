using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200011B RID: 283
	public sealed class TypeEqualityComparer : IEqualityComparer<IType>, IEqualityComparer<ITypeDefOrRef>, IEqualityComparer<TypeRef>, IEqualityComparer<TypeDef>, IEqualityComparer<TypeSpec>, IEqualityComparer<TypeSig>, IEqualityComparer<ExportedType>
	{
		// Token: 0x06000E76 RID: 3702 RVA: 0x000242BC File Offset: 0x000224BC
		public TypeEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000242CC File Offset: 0x000224CC
		public bool Equals(IType x, IType y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000242F0 File Offset: 0x000224F0
		public int GetHashCode(IType obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00024314 File Offset: 0x00022514
		public bool Equals(ITypeDefOrRef x, ITypeDefOrRef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00024338 File Offset: 0x00022538
		public int GetHashCode(ITypeDefOrRef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0002435C File Offset: 0x0002255C
		public bool Equals(TypeRef x, TypeRef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00024380 File Offset: 0x00022580
		public int GetHashCode(TypeRef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000243A4 File Offset: 0x000225A4
		public bool Equals(TypeDef x, TypeDef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x000243C8 File Offset: 0x000225C8
		public int GetHashCode(TypeDef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x000243EC File Offset: 0x000225EC
		public bool Equals(TypeSpec x, TypeSpec y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00024410 File Offset: 0x00022610
		public int GetHashCode(TypeSpec obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00024434 File Offset: 0x00022634
		public bool Equals(TypeSig x, TypeSig y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00024458 File Offset: 0x00022658
		public int GetHashCode(TypeSig obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0002447C File Offset: 0x0002267C
		public bool Equals(ExportedType x, ExportedType y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000244A0 File Offset: 0x000226A0
		public int GetHashCode(ExportedType obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x0400049B RID: 1179
		private readonly SigComparerOptions options;

		// Token: 0x0400049C RID: 1180
		public static readonly TypeEqualityComparer Instance = new TypeEqualityComparer((SigComparerOptions)0U);

		// Token: 0x0400049D RID: 1181
		public static readonly TypeEqualityComparer CaseInsensitive = new TypeEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
