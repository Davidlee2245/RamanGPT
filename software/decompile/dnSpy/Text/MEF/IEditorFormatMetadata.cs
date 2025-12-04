using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200008C RID: 140
	[NullableContext(1)]
	public interface IEditorFormatMetadata
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005DF RID: 1503
		string Name { get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005E0 RID: 1504
		[DefaultValue(false)]
		bool UserVisible { get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005E1 RID: 1505
		[DefaultValue(0)]
		int Priority { get; }
	}
}
