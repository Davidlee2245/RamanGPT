using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E1 RID: 225
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class LineSeparatorEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x000231BF File Offset: 0x000213BF
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.LineSeparatorsId;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x000231C6 File Offset: 0x000213C6
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
