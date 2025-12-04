using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DB RID: 219
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class AllowBoxSelectionEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00023145 File Offset: 0x00021345
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.AllowBoxSelectionId;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0002314C File Offset: 0x0002134C
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
