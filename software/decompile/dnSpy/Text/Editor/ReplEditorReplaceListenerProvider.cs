using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000146 RID: 326
	[Export(typeof(IReplaceListenerProvider))]
	internal sealed class ReplEditorReplaceListenerProvider : IReplaceListenerProvider
	{
		// Token: 0x06000AAC RID: 2732 RVA: 0x00031DB8 File Offset: 0x0002FFB8
		public IReplaceListener Create(ITextView textView)
		{
			ReplEditor replEditor = ReplEditorUtils.TryGetInstance(textView) as ReplEditor;
			if (replEditor == null)
			{
				return null;
			}
			return new ReplEditorReplaceListener(replEditor);
		}
	}
}
