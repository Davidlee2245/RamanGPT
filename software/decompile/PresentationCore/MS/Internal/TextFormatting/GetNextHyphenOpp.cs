using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200025D RID: 605
	// (Invoke) Token: 0x06001BC3 RID: 7107
	internal delegate LsErr GetNextHyphenOpp(IntPtr pols, int lscpStartSearch, int lsdcpSearch, ref int fHyphenFound, ref int lscpHyphen, ref LsHyph lsHyph);
}
