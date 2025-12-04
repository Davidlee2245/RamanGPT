using System;
using System.Collections.Generic;
using dnSpy.Contracts.Extension;

namespace dnSpy.Extension
{
	// Token: 0x020004FA RID: 1274
	internal interface IExtensionService
	{
		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002932 RID: 10546
		IEnumerable<IExtension> Extensions { get; }

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002933 RID: 10547
		IEnumerable<LoadedExtension> LoadedExtensions { get; }
	}
}
