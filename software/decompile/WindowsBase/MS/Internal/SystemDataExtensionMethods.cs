using System;
using System.ComponentModel;

namespace MS.Internal
{
	// Token: 0x02000053 RID: 83
	internal abstract class SystemDataExtensionMethods
	{
		// Token: 0x060003E1 RID: 993
		internal abstract bool IsDataView(IBindingList list);

		// Token: 0x060003E2 RID: 994
		internal abstract bool IsDataRowView(object item);

		// Token: 0x060003E3 RID: 995
		internal abstract bool IsSqlNull(object value);

		// Token: 0x060003E4 RID: 996
		internal abstract bool IsSqlNullableType(Type type);

		// Token: 0x060003E5 RID: 997
		internal abstract bool IsDataSetCollectionProperty(PropertyDescriptor pd);

		// Token: 0x060003E6 RID: 998
		internal abstract object GetValue(object item, PropertyDescriptor pd, bool useFollowParent);

		// Token: 0x060003E7 RID: 999
		internal abstract bool DetermineWhetherDBNullIsValid(object item, string columnName, object arg);
	}
}
