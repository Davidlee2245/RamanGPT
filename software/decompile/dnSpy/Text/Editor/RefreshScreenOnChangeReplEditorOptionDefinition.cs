using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D2 RID: 210
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class RefreshScreenOnChangeReplEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00022232 File Offset: 0x00020432
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultReplEditorOptions.RefreshScreenOnChangeId;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00022239 File Offset: 0x00020439
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
