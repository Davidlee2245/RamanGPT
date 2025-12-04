using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200025E RID: 606
	// (Invoke) Token: 0x06001BC7 RID: 7111
	internal delegate LsErr GetPrevHyphenOpp(IntPtr pols, int lscpStartSearch, int lsdcpSearch, ref int fHyphenFound, ref int lscpHyphen, ref LsHyph lsHyph);
}
