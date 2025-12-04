using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200011E RID: 286
	public sealed class PropertyEqualityComparer : IEqualityComparer<PropertyDef>
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x000247A3 File Offset: 0x000229A3
		public PropertyEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x000247B4 File Offset: 0x000229B4
		public bool Equals(PropertyDef x, PropertyDef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x000247D8 File Offset: 0x000229D8
		public int GetHashCode(PropertyDef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x040004A8 RID: 1192
		private readonly SigComparerOptions options;

		// Token: 0x040004A9 RID: 1193
		public static readonly PropertyEqualityComparer CompareDeclaringTypes = new PropertyEqualityComparer(SigComparerOptions.ComparePropertyDeclaringType);

		// Token: 0x040004AA RID: 1194
		public static readonly PropertyEqualityComparer DontCompareDeclaringTypes = new PropertyEqualityComparer((SigComparerOptions)0U);

		// Token: 0x040004AB RID: 1195
		public static readonly PropertyEqualityComparer CaseInsensitiveCompareDeclaringTypes = new PropertyEqualityComparer(SigComparerOptions.ComparePropertyDeclaringType | SigComparerOptions.CaseInsensitiveTypeNamespaces | SigComparerOptions.CaseInsensitiveTypeNames | SigComparerOptions.CaseInsensitiveMethodFieldNames | SigComparerOptions.CaseInsensitivePropertyNames | SigComparerOptions.CaseInsensitiveEventNames);

		// Token: 0x040004AC RID: 1196
		public static readonly PropertyEqualityComparer CaseInsensitiveDontCompareDeclaringTypes = new PropertyEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
