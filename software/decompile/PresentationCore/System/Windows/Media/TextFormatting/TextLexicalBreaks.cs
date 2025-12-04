using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000242 RID: 578
	[FriendAccessAllowed]
	internal abstract class TextLexicalBreaks
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001B24 RID: 6948
		public abstract int Length { get; }

		// Token: 0x06001B25 RID: 6949
		public abstract int GetNextBreak(int currentIndex);

		// Token: 0x06001B26 RID: 6950
		public abstract int GetPreviousBreak(int currentIndex);
	}
}
