using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Output
{
	// Token: 0x02000241 RID: 577
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class ShowTimestampsEditorOptionDefinition : ViewOptionDefinition<bool>
	{
		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x000577AE File Offset: 0x000559AE
		public override EditorOptionKey<bool> Key
		{
			get
			{
				return DefaultOutputOptions.ShowTimestampsId;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x000577B5 File Offset: 0x000559B5
		public override bool Default
		{
			get
			{
				return true;
			}
		}
	}
}
