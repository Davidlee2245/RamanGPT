using System;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010F RID: 271
	internal static class IndentHelper
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x00028F5C File Offset: 0x0002715C
		public static int? GetDesiredIndentation(ITextView textView, ISmartIndentationService smartIndentationService, ITextSnapshotLine line)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (smartIndentationService == null)
			{
				throw new ArgumentNullException("smartIndentationService");
			}
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			switch (textView.Options.GetIndentStyle())
			{
			case IndentStyle.None:
				return new int?(0);
			case IndentStyle.Block:
				return IndentHelper.GetDesiredBlockIndentation(textView, line);
			case IndentStyle.Smart:
				return smartIndentationService.GetDesiredIndentation(textView, line);
			default:
				return null;
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00028FD4 File Offset: 0x000271D4
		public static int? GetDesiredBlockIndentation(ITextView textView, ITextSnapshotLine line)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			while (line.LineNumber != 0)
			{
				line = line.Snapshot.GetLineFromLineNumber(line.LineNumber - 1);
				if (line.Length != 0)
				{
					return IndentHelper.GetDesiredBlockIndentation(line, textView.Options.GetTabSize());
				}
			}
			return null;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00029040 File Offset: 0x00027240
		private static int? GetDesiredBlockIndentation(ITextSnapshotLine line, int tabSize)
		{
			ITextSnapshot snapshot = line.Snapshot;
			int len = line.Length;
			int offset = line.Start.Position;
			int indentation = 0;
			int i = 0;
			while (i < len)
			{
				char c = snapshot[offset];
				if (c == '\t')
				{
					indentation = indentation / tabSize * tabSize + tabSize;
				}
				else
				{
					if (!char.IsWhiteSpace(c))
					{
						break;
					}
					indentation++;
				}
				i++;
				offset++;
			}
			return new int?(indentation);
		}
	}
}
