using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DC RID: 220
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class RefreshScreenOnChangeEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00023157 File Offset: 0x00021357
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsTextViewOptions.RefreshScreenOnChangeId;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0002315E File Offset: 0x0002135E
		public override bool Default
		{
			get
			{
				return false;
			}
		}
	}
}
