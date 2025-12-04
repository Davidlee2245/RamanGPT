using System;

namespace dnlib.DotNet
{
	// Token: 0x0200009C RID: 156
	public interface IScope
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060007E9 RID: 2025
		ScopeType ScopeType { get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060007EA RID: 2026
		string ScopeName { get; }
	}
}
