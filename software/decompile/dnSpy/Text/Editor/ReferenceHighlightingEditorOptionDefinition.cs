using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DF RID: 223
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class ReferenceHighlightingEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0002319B File Offset: 0x0002139B
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.ReferenceHighlightingId;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x000231A2 File Offset: 0x000213A2
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
