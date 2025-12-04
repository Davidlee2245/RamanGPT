using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200011C RID: 284
	public sealed class FieldEqualityComparer : IEqualityComparer<IField>, IEqualityComparer<FieldDef>, IEqualityComparer<MemberRef>
	{
		// Token: 0x06000E86 RID: 3718 RVA: 0x000244DD File Offset: 0x000226DD
		public FieldEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x000244EC File Offset: 0x000226EC
		public bool Equals(IField x, IField y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00024510 File Offset: 0x00022710
		public int GetHashCode(IField obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00024534 File Offset: 0x00022734
		public bool Equals(FieldDef x, FieldDef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00024558 File Offset: 0x00022758
		public int GetHashCode(FieldDef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0002457C File Offset: 0x0002277C
		public bool Equals(MemberRef x, MemberRef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000245A0 File Offset: 0x000227A0
		public int GetHashCode(MemberRef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x0400049E RID: 1182
		private readonly SigComparerOptions options;

		// Token: 0x0400049F RID: 1183
		public static readonly FieldEqualityComparer CompareDeclaringTypes = new FieldEqualityComparer(SigComparerOptions.CompareMethodFieldDeclaringType);

		// Token: 0x040004A0 RID: 1184
		public static readonly FieldEqualityComparer DontCompareDeclaringTypes = new FieldEqualityComparer((SigComparerOptions)0U);

		// Token: 0x040004A1 RID: 1185
		public static readonly FieldEqualityComparer CaseInsensitiveCompareDeclaringTypes = new FieldEqualityComparer(SigComparerOptions.CompareMethodFieldDeclaringType | SigComparerOptions.CaseInsensitiveTypeNamespaces | SigComparerOptions.CaseInsensitiveTypeNames | SigComparerOptions.CaseInsensitiveMethodFieldNames | SigComparerOptions.CaseInsensitivePropertyNames | SigComparerOptions.CaseInsensitiveEventNames);

		// Token: 0x040004A2 RID: 1186
		public static readonly FieldEqualityComparer CaseInsensitiveDontCompareDeclaringTypes = new FieldEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
