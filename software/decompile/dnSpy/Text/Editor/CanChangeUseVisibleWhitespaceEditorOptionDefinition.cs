using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D9 RID: 217
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class CanChangeUseVisibleWhitespaceEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00023121 File Offset: 0x00021321
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.CanChangeUseVisibleWhitespaceId;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00023128 File Offset: 0x00021328
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
