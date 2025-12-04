using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E4 RID: 228
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class CompressNonLetterLinesEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000231F5 File Offset: 0x000213F5
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.CompressNonLetterLinesId;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x000231FC File Offset: 0x000213FC
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
