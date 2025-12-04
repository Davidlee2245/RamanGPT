using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200011F RID: 287
	public sealed class EventEqualityComparer : IEqualityComparer<EventDef>
	{
		// Token: 0x06000E9E RID: 3742 RVA: 0x0002482F File Offset: 0x00022A2F
		public EventEqualityComparer(SigComparerOptions options)
		{
			this.options = options;
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00024840 File Offset: 0x00022A40
		public bool Equals(EventDef x, EventDef y)
		{
			return new SigComparer(this.options).Equals(x, y);
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00024864 File Offset: 0x00022A64
		public int GetHashCode(EventDef obj)
		{
			return new SigComparer(this.options).GetHashCode(obj);
		}

		// Token: 0x040004AD RID: 1197
		private readonly SigComparerOptions options;

		// Token: 0x040004AE RID: 1198
		public static readonly EventEqualityComparer CompareDeclaringTypes = new EventEqualityComparer(SigComparerOptions.CompareEventDeclaringType);

		// Token: 0x040004AF RID: 1199
		public static readonly EventEqualityComparer DontCompareDeclaringTypes = new EventEqualityComparer((SigComparerOptions)0U);

		// Token: 0x040004B0 RID: 1200
		public static readonly EventEqualityComparer CaseInsensitiveCompareDeclaringTypes = new EventEqualityComparer(SigComparerOptions.CompareEventDeclaringType | SigComparerOptions.CaseInsensitiveTypeNamespaces | SigComparerOptions.CaseInsensitiveTypeNames | SigComparerOptions.CaseInsensitiveMethodFieldNames | SigComparerOptions.CaseInsensitivePropertyNames | SigComparerOptions.CaseInsensitiveEventNames);

		// Token: 0x040004B1 RID: 1201
		public static readonly EventEqualityComparer CaseInsensitiveDontCompareDeclaringTypes = new EventEqualityComparer(SigComparerOptions.CaseInsensitiveAll);
	}
}
