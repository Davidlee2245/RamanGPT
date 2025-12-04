using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xaml.Schema
{
	// Token: 0x02000078 RID: 120
	internal class ReferenceEqualityTuple<T1, T2, T3> : Tuple<T1, T2, T3>
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x0002EC0A File Offset: 0x0002DA0A
		public ReferenceEqualityTuple(T1 item1, T2 item2, T3 item3) : base(item1, item2, item3)
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002EBEF File Offset: 0x0002D9EF
		public override bool Equals(object obj)
		{
			return ((IStructuralEquatable)this).Equals(obj, ReferenceEqualityComparer.Instance);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002EBFD File Offset: 0x0002D9FD
		public override int GetHashCode()
		{
			return ((IStructuralEquatable)this).GetHashCode(ReferenceEqualityComparer.Instance);
		}
	}
}
