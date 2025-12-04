using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000093 RID: 147
	[NullableContext(1)]
	public interface IClassificationTypeDefinitionMetadata
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005E7 RID: 1511
		[DefaultValue(null)]
		IEnumerable<string> BaseDefinition { get; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005E8 RID: 1512
		string Name { get; }
	}
}
