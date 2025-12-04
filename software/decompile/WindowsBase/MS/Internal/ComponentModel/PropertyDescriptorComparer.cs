using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AE RID: 174
	internal class PropertyDescriptorComparer : IEqualityComparer<PropertyDescriptor>
	{
		// Token: 0x060005B2 RID: 1458 RVA: 0x00037DC5 File Offset: 0x000363C5
		public bool Equals(PropertyDescriptor p1, PropertyDescriptor p2)
		{
			return p1 == p2;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00037DCB File Offset: 0x000363CB
		public int GetHashCode(PropertyDescriptor p)
		{
			return p.GetHashCode();
		}
	}
}
