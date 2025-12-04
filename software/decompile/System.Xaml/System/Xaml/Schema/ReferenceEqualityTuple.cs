using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xaml.Schema
{
	// Token: 0x02000077 RID: 119
	internal class ReferenceEqualityTuple<T1, T2> : Tuple<T1, T2>
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x0002EBE5 File Offset: 0x0002D9E5
		public ReferenceEqualityTuple(T1 item1, T2 item2) : base(item1, item2)
		{
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0002EBEF File Offset: 0x0002D9EF
		public override bool Equals(object obj)
		{
			return ((IStructuralEquatable)this).Equals(obj, ReferenceEqualityComparer.Instance);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0002EBFD File Offset: 0x0002D9FD
		public override int GetHashCode()
		{
			return ((IStructuralEquatable)this).GetHashCode(ReferenceEqualityComparer.Instance);
		}
	}
}
