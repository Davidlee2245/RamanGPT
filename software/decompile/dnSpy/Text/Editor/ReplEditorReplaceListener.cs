using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000147 RID: 327
	internal sealed class ReplEditorReplaceListener : IReplaceListener
	{
		// Token: 0x06000AAE RID: 2734 RVA: 0x00031DE4 File Offset: 0x0002FFE4
		public ReplEditorReplaceListener(ReplEditor replEditor)
		{
			if (replEditor == null)
			{
				throw new ArgumentNullException("replEditor");
			}
			this.replEditor = replEditor;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00031E02 File Offset: 0x00030002
		public bool CanReplace(SnapshotSpan span, string newText)
		{
			return this.replEditor.CanReplace(span, newText);
		}

		// Token: 0x040003A3 RID: 931
		private readonly ReplEditor replEditor;
	}
}
