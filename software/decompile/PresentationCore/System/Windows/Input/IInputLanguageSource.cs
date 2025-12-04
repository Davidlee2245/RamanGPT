using System;
using System.Collections;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x02000484 RID: 1156
	public interface IInputLanguageSource
	{
		// Token: 0x0600308F RID: 12431
		void Initialize();

		// Token: 0x06003090 RID: 12432
		void Uninitialize();

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003091 RID: 12433
		// (set) Token: 0x06003092 RID: 12434
		CultureInfo CurrentInputLanguage { get; set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003093 RID: 12435
		IEnumerable InputLanguageList { get; }
	}
}
