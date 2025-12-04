using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E6 RID: 230
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class RemoveExtraTextLineVerticalPixelsEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00023219 File Offset: 0x00021419
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.RemoveExtraTextLineVerticalPixelsId;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00023220 File Offset: 0x00021420
		public override bool Default
		{
			get
			{
				return false;
			}
		}
	}
}
