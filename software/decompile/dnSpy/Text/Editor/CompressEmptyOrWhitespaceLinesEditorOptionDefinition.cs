using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E3 RID: 227
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class CompressEmptyOrWhitespaceLinesEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x000231E3 File Offset: 0x000213E3
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.CompressEmptyOrWhitespaceLinesId;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000231EA File Offset: 0x000213EA
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
