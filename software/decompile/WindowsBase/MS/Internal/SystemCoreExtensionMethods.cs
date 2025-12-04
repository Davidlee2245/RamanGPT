using System;

namespace MS.Internal
{
	// Token: 0x02000052 RID: 82
	internal abstract class SystemCoreExtensionMethods
	{
		// Token: 0x060003DD RID: 989
		internal abstract bool IsIDynamicMetaObjectProvider(object item);

		// Token: 0x060003DE RID: 990
		internal abstract object NewDynamicPropertyAccessor(Type ownerType, string propertyName);

		// Token: 0x060003DF RID: 991
		internal abstract object GetIndexerAccessor(int rank);
	}
}
