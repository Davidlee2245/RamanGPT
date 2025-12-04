using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E5 RID: 229
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class BlockStructureLineKindEditorOptionDefinition : ViewOptionDefinition<BlockStructureLineKind>
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00023207 File Offset: 0x00021407
		public override EditorOptionKey<BlockStructureLineKind> Key
		{
			get
			{
				return DefaultDsTextViewOptions.BlockStructureLineKindId;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x0002320E File Offset: 0x0002140E
		public override BlockStructureLineKind Default
		{
			get
			{
				return BlockStructureLineKind.Dashed_3_3;
			}
		}
	}
}
