using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200025C RID: 604
	// (Invoke) Token: 0x06001BBF RID: 7103
	internal delegate LsErr Hyphenate(IntPtr pols, int fLastHyphenationFound, int lscpLastHyphenation, ref LsHyph lastHyphenation, int lscpBeginWord, int lscpExceed, ref int fHyphenFound, ref int lscpHyphen, ref LsHyph plsHyph);
}
