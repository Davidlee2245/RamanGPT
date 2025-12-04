using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E8 RID: 232
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class ForceClearTypeIfNeededEditorOptionDefinition : WpfViewOptionDefinition<bool>
	{
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00023E6C File Offset: 0x0002206C
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultDsWpfViewOptions.ForceClearTypeIfNeededId;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00023E73 File Offset: 0x00022073
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
