using System;
using System.Collections.Generic;
using dnlib.DotNet;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000544 RID: 1348
	internal sealed class TypeRefInfo
	{
		// Token: 0x040010BF RID: 4287
		private const SigComparerOptions memberOptions = SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence;

		// Token: 0x040010C0 RID: 4288
		public readonly Dictionary<ITypeDefOrRef, TypeRefInfo> TypeDict = new Dictionary<ITypeDefOrRef, TypeRefInfo>(new TypeEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));

		// Token: 0x040010C1 RID: 4289
		public readonly Dictionary<IMethod, HashSet<IMethod>> MethodDict = new Dictionary<IMethod, HashSet<IMethod>>(new MethodEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));

		// Token: 0x040010C2 RID: 4290
		public readonly Dictionary<MemberRef, MemberRef> FieldDict = new Dictionary<MemberRef, MemberRef>(new MethodEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));

		// Token: 0x040010C3 RID: 4291
		public readonly Dictionary<IMethod, HashSet<IMethod>> PropertyDict = new Dictionary<IMethod, HashSet<IMethod>>(new MethodEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));

		// Token: 0x040010C4 RID: 4292
		public readonly Dictionary<IMethod, HashSet<IMethod>> EventDict = new Dictionary<IMethod, HashSet<IMethod>>(new MethodEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));
	}
}
