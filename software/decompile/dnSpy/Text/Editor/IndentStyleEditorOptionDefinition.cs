using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D0 RID: 208
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class IndentStyleEditorOptionDefinition : EditorOptionDefinition<IndentStyle>
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000221EA File Offset: 0x000203EA
		public override EditorOptionKey<IndentStyle> Key
		{
			get
			{
				return DefaultDsOptions.IndentStyleOptionId;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x000221F1 File Offset: 0x000203F1
		public override IndentStyle Default
		{
			get
			{
				return IndentStyle.Smart;
			}
		}
	}
}
