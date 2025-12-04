using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DE RID: 222
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class EnableColorizationEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00023189 File Offset: 0x00021389
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.EnableColorizationId;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00023190 File Offset: 0x00021390
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
