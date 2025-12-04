using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006D RID: 109
	internal interface IReplOptions : ICommonEditorOptions
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003F7 RID: 1015
		Guid Guid { get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003F8 RID: 1016
		string LanguageName { get; }
	}
}
