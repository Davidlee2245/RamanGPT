using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Output
{
	// Token: 0x02000242 RID: 578
	[Export(typeof(EditorOptionDefinition))]
	internal sealed class TimestampDateTimeFormatEditorOptionDefinition : ViewOptionDefinition<string>
	{
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x000577C0 File Offset: 0x000559C0
		public override EditorOptionKey<string> Key
		{
			get
			{
				return DefaultOutputOptions.TimestampDateTimeFormatId;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x000577C7 File Offset: 0x000559C7
		public override string Default
		{
			get
			{
				return "HH:mm:ss.fff";
			}
		}
	}
}
