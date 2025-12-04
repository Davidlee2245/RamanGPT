using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E0 RID: 224
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class BraceMatchingEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x000231AD File Offset: 0x000213AD
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.BraceMatchingId;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000231B4 File Offset: 0x000213B4
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
