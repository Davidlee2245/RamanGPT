using System;

namespace dnlib.Utils
{
	// Token: 0x02000014 RID: 20
	public interface IListListener<TListValue>
	{
		// Token: 0x06000055 RID: 85
		void OnLazyAdd(int index, ref TListValue value);

		// Token: 0x06000056 RID: 86
		void OnAdd(int index, TListValue value);

		// Token: 0x06000057 RID: 87
		void OnRemove(int index, TListValue value);

		// Token: 0x06000058 RID: 88
		void OnResize(int index);

		// Token: 0x06000059 RID: 89
		void OnClear();
	}
}
