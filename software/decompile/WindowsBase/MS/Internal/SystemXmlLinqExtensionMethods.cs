using System;
using System.ComponentModel;

namespace MS.Internal
{
	// Token: 0x02000056 RID: 86
	internal abstract class SystemXmlLinqExtensionMethods
	{
		// Token: 0x060003FF RID: 1023
		internal abstract bool IsXElement(object item);

		// Token: 0x06000400 RID: 1024
		internal abstract string GetXElementTagName(object item);

		// Token: 0x06000401 RID: 1025
		internal abstract bool IsXLinqCollectionProperty(PropertyDescriptor pd);

		// Token: 0x06000402 RID: 1026
		internal abstract bool IsXLinqNonIdempotentProperty(PropertyDescriptor pd);
	}
}
