using System;
using System.Collections;

namespace MS.Utility
{
	// Token: 0x0200001B RID: 27
	internal abstract class FrugalMapBase
	{
		// Token: 0x06000247 RID: 583
		public abstract FrugalMapStoreState InsertEntry(int key, object value);

		// Token: 0x06000248 RID: 584
		public abstract void RemoveEntry(int key);

		// Token: 0x06000249 RID: 585
		public abstract object Search(int key);

		// Token: 0x0600024A RID: 586
		public abstract void Sort();

		// Token: 0x0600024B RID: 587
		public abstract void GetKeyValuePair(int index, out int key, out object value);

		// Token: 0x0600024C RID: 588
		public abstract void Iterate(ArrayList list, FrugalMapIterationCallback callback);

		// Token: 0x0600024D RID: 589
		public abstract void Promote(FrugalMapBase newMap);

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600024E RID: 590
		public abstract int Count { get; }

		// Token: 0x040007DF RID: 2015
		protected const int INVALIDKEY = 2147483647;

		// Token: 0x020002C1 RID: 705
		internal struct Entry
		{
			// Token: 0x040017DE RID: 6110
			public int Key;

			// Token: 0x040017DF RID: 6111
			public object Value;
		}
	}
}
