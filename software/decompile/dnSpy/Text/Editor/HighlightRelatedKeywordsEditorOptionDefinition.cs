using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E2 RID: 226
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class HighlightRelatedKeywordsEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x000231D1 File Offset: 0x000213D1
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.HighlightRelatedKeywordsId;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x000231D8 File Offset: 0x000213D8
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
