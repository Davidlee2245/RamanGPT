using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000DD RID: 221
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class RefreshScreenOnChangeWaitMilliSecondsEditorOptionDefinition : ViewOptionDefinition<int>
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00023169 File Offset: 0x00021369
		public override EditorOptionKey<int> Key
		{
			get
			{
				return DefaultDsTextViewOptions.RefreshScreenOnChangeWaitMilliSecondsId;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00023170 File Offset: 0x00021370
		public override int Default
		{
			get
			{
				return 150;
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00023177 File Offset: 0x00021377
		public override bool IsValid(ref int proposedValue)
		{
			return proposedValue >= 0;
		}
	}
}
