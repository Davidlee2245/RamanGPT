using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200011D RID: 285
	public sealed class MethodEqualityComparer : IEqualityComparer<IMethod>, IEqualityComparer<IMethodDefOrRef>, IEqualityComparer<MethodDef>, IEqualityComparer<MemberRef>, IEqualityComparer<MethodSpec>
	{
		// Token: 0x06000E8E RID: 3726 RVA: 0x000245F7 File Offset: 0x000227F7
		public MethodEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00024608 File Offset: 0x00022808
		public bool Equals(IMethod x, IMethod y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0002462C File Offset: 0x0002282C
		public int GetHashCode(IMethod obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00024650 File Offset: 0x00022850
		public bool Equals(IMethodDefOrRef x, IMethodDefOrRef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00024674 File Offset: 0x00022874
		public int GetHashCode(IMethodDefOrRef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00024698 File Offset: 0x00022898
		public bool Equals(MethodDef x, MethodDef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000246BC File Offset: 0x000228BC
		public int GetHashCode(MethodDef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x000246E0 File Offset: 0x000228E0
		public bool Equals(MemberRef x, MemberRef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00024704 File Offset: 0x00022904
		public int GetHashCode(MemberRef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00024728 File Offset: 0x00022928
		public bool Equals(MethodSpec x, MethodSpec y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0002474C File Offset: 0x0002294C
		public int GetHashCode(MethodSpec obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x040004A3 RID: 1187
		private readonly SigComparerOptions options;

		// Token: 0x040004A4 RID: 1188
		public static readonly MethodEqualityComparer CompareDeclaringTypes = new MethodEqualityComparer(SigComparerOptions.CompareMethodFieldDeclaringType);

		// Token: 0x040004A5 RID: 1189
		public static readonly MethodEqualityComparer DontCompareDeclaringTypes = new MethodEqualityComparer((SigComparerOptions)0U);

		// Token: 0x040004A6 RID: 1190
		public static readonly MethodEqualityComparer CaseInsensitiveCompareDeclaringTypes = new MethodEqualityComparer(SigComparerOptions.CompareMethodFieldDeclaringType | SigComparerOptions.CaseInsensitiveTypeNamespaces | SigComparerOptions.CaseInsensitiveTypeNames | SigComparerOptions.CaseInsensitiveMethodFieldNames | SigComparerOptions.CaseInsensitivePropertyNames | SigComparerOptions.CaseInsensitiveEventNames);

		// Token: 0x040004A7 RID: 1191
		public static readonly MethodEqualityComparer CaseInsensitiveDontCompareDeclaringTypes = new MethodEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
