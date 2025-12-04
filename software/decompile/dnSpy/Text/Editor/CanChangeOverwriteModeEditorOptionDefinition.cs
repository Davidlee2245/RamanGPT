using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D8 RID: 216
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class CanChangeOverwriteModeEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0002310F File Offset: 0x0002130F
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.CanChangeOverwriteModeId;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00023116 File Offset: 0x00021316
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
