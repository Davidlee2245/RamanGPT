using System;
using System.Collections.ObjectModel;

namespace System.ComponentModel
{
	// Token: 0x02000130 RID: 304
	public interface IItemProperties
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000A8F RID: 2703
		ReadOnlyCollection<ItemPropertyInfo> ItemProperties { get; }
	}
}
