using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D3 RID: 211
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class RefreshScreenOnChangeWaitMilliSecsReplEditorOptionDefinition : ViewOptionDefinition<int>
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00022244 File Offset: 0x00020444
		public override EditorOptionKey<int> Key
		{
			get
			{
				return DefaultReplEditorOptions.RefreshScreenOnChangeWaitMilliSecondsId;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0002224B File Offset: 0x0002044B
		public override int Default
		{
			get
			{
				return 150;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00022252 File Offset: 0x00020452
		public override bool IsValid(ref int proposedValue)
		{
			return proposedValue >= 0;
		}
	}
}
