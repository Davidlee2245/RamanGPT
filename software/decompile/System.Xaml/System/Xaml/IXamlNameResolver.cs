using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000023 RID: 35
	public interface IXamlNameResolver
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013C RID: 316
		bool IsFixupTokenAvailable { get; }

		// Token: 0x0600013D RID: 317
		object Resolve(string name);

		// Token: 0x0600013E RID: 318
		object Resolve(string name, out bool isFullyInitialized);

		// Token: 0x0600013F RID: 319
		object GetFixupToken(IEnumerable<string> names);

		// Token: 0x06000140 RID: 320
		object GetFixupToken(IEnumerable<string> names, bool canAssignDirectly);

		// Token: 0x06000141 RID: 321
		IEnumerable<KeyValuePair<string, object>> GetAllNamesAndValuesInScope();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000142 RID: 322
		// (remove) Token: 0x06000143 RID: 323
		event EventHandler OnNameScopeInitializationComplete;
	}
}
