using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A3 RID: 419
	internal interface ICodeEditorOptions : ICommonEditorOptions
	{
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000E38 RID: 3640
		Guid Guid { get; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000E39 RID: 3641
		string LanguageName { get; }
	}
}
