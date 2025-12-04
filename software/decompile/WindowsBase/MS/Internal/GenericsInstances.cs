using System;
using System.Collections.ObjectModel;

namespace MS.Internal
{
	// Token: 0x0200004A RID: 74
	internal static class GenericsInstances
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x000312DA File Offset: 0x0002F8DA
		private static bool PredicateMethod(object item)
		{
			return false;
		}

		// Token: 0x04000897 RID: 2199
		private static ObservableCollection<object> s_OC_Empty = new ObservableCollection<object>();

		// Token: 0x04000898 RID: 2200
		private static ReadOnlyObservableCollection<object> s_ROOC_Empty = new ReadOnlyObservableCollection<object>(new ObservableCollection<object>());

		// Token: 0x04000899 RID: 2201
		private static Predicate<object> s_PM_Empty = new Predicate<object>(GenericsInstances.PredicateMethod);
	}
}
