using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200008A RID: 138
	[NullableContext(1)]
	public interface ITextViewRoleMetadata
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005DE RID: 1502
		IEnumerable<string> TextViewRoles { get; }
	}
}
