using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007C RID: 124
	internal static class EditorOptionsExtensions
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00017928 File Offset: 0x00015B28
		public static string GetLineBreak(this IEditorOptions editorOptions, SnapshotPoint pos)
		{
			if (editorOptions.GetReplicateNewLineCharacter())
			{
				ITextSnapshotLine line = pos.GetContainingLine();
				if (line.LineBreakLength != 0)
				{
					return pos.Snapshot.GetText(line.Extent.End.Position, line.LineBreakLength);
				}
				if (line.LineNumber != 0)
				{
					line = pos.Snapshot.GetLineFromLineNumber(line.LineNumber - 1);
					return pos.Snapshot.GetText(line.Extent.End.Position, line.LineBreakLength);
				}
			}
			string linebreak = editorOptions.GetNewLineCharacter();
			if (linebreak.Length == 0)
			{
				return Environment.NewLine;
			}
			return linebreak;
		}
	}
}
