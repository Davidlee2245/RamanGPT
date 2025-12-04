using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x020000B7 RID: 183
	public interface ICustomAttribute
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000835 RID: 2101
		ITypeDefOrRef AttributeType { get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000836 RID: 2102
		string TypeFullName { get; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000837 RID: 2103
		IList<CANamedArgument> NamedArguments { get; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000838 RID: 2104
		bool HasNamedArguments { get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000839 RID: 2105
		IEnumerable<CANamedArgument> Fields { get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600083A RID: 2106
		IEnumerable<CANamedArgument> Properties { get; }
	}
}
