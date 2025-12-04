using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200008D RID: 141
	public interface IClassificationFormatMetadata : IEditorFormatMetadata, IOrderable
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005E2 RID: 1506
		[Nullable(1)]
		IEnumerable<string> ClassificationTypeNames { [NullableContext(1)] get; }
	}
}
