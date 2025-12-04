using System;

namespace System.Xaml
{
	// Token: 0x0200002D RID: 45
	public interface IXamlIndexingReader
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000178 RID: 376
		int Count { get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000179 RID: 377
		// (set) Token: 0x0600017A RID: 378
		int CurrentIndex { get; set; }
	}
}
