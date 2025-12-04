using System;

namespace System.Xml
{
	// Token: 0x0200011A RID: 282
	internal interface IDtdParserAdapterWithValidation : IDtdParserAdapter
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000CF3 RID: 3315
		bool DtdValidation { get; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000CF4 RID: 3316
		IValidationEventHandling ValidationEventHandling { get; }
	}
}
