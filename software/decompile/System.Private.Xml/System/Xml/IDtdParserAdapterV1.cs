using System;

namespace System.Xml
{
	// Token: 0x0200011B RID: 283
	internal interface IDtdParserAdapterV1 : IDtdParserAdapterWithValidation, IDtdParserAdapter
	{
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000CF5 RID: 3317
		bool V1CompatibilityMode { get; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000CF6 RID: 3318
		bool Normalization { get; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000CF7 RID: 3319
		bool Namespaces { get; }
	}
}
