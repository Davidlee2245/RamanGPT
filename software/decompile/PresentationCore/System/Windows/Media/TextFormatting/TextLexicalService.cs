using System;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000241 RID: 577
	[FriendAccessAllowed]
	internal abstract class TextLexicalService
	{
		// Token: 0x06001B21 RID: 6945
		public abstract bool IsCultureSupported(CultureInfo culture);

		// Token: 0x06001B22 RID: 6946
		public abstract TextLexicalBreaks AnalyzeText(char[] characterSource, int length, CultureInfo textCulture);
	}
}
