using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DA RID: 218
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class CanChangeWordWrapStyleEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00023133 File Offset: 0x00021333
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.CanChangeWordWrapStyleId;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0002313A File Offset: 0x0002133A
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
