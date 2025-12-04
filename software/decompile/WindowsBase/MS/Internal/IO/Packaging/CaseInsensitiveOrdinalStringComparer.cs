using System;
using System.Collections;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B3 RID: 179
	internal class CaseInsensitiveOrdinalStringComparer : IEqualityComparer, IComparer
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x00038542 File Offset: 0x00036B42
		bool IEqualityComparer.Equals(object x, object y)
		{
			Invariant.Assert(x is string && y is string);
			return string.CompareOrdinal(((string)x).ToUpperInvariant(), ((string)y).ToUpperInvariant()) == 0;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0003857B File Offset: 0x00036B7B
		int IComparer.Compare(object x, object y)
		{
			Invariant.Assert(x is string && y is string);
			return string.CompareOrdinal(((string)x).ToUpperInvariant(), ((string)y).ToUpperInvariant());
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000385B1 File Offset: 0x00036BB1
		int IEqualityComparer.GetHashCode(object str)
		{
			Invariant.Assert(str is string);
			return ((string)str).ToUpperInvariant().GetHashCode();
		}
	}
}
