using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000674 RID: 1652
	internal sealed class GACFileVM_EqualityComparer : IEqualityComparer<GACFileVM>
	{
		// Token: 0x060031F9 RID: 12793 RVA: 0x000C8F10 File Offset: 0x000C7110
		public bool Equals([AllowNull] GACFileVM x, [AllowNull] GACFileVM y)
		{
			return x == y || (x != null && y != null && new AssemblyNameComparer(AssemblyNameComparerFlags.Name | AssemblyNameComparerFlags.Version | AssemblyNameComparerFlags.PublicKeyToken | AssemblyNameComparerFlags.ContentType).Equals(x.Assembly, y.Assembly));
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000C8F48 File Offset: 0x000C7148
		public int GetHashCode([DisallowNull] GACFileVM obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return new AssemblyNameComparer(AssemblyNameComparerFlags.Name | AssemblyNameComparerFlags.Version | AssemblyNameComparerFlags.PublicKeyToken | AssemblyNameComparerFlags.ContentType).GetHashCode(obj.Assembly);
		}

		// Token: 0x0400133D RID: 4925
		private const AssemblyNameComparerFlags flags = AssemblyNameComparerFlags.Name | AssemblyNameComparerFlags.Version | AssemblyNameComparerFlags.PublicKeyToken | AssemblyNameComparerFlags.ContentType;
	}
}
