using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000162 RID: 354
	internal static class TextSnapshotLineExtensions
	{
		// Token: 0x06000BCE RID: 3022 RVA: 0x00036D24 File Offset: 0x00034F24
		public static bool IsEmptyOrWhitespace(this ITextSnapshotLine line)
		{
			if (line.Length == 0)
			{
				return true;
			}
			if (!char.IsWhiteSpace((line.End - 1).GetChar()))
			{
				return false;
			}
			int end = line.End.Position - 1;
			for (int offset = line.Start.Position; offset < end; offset++)
			{
				if (!char.IsWhiteSpace(line.Snapshot[offset]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
