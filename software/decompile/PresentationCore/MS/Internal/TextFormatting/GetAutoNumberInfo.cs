using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200025F RID: 607
	// (Invoke) Token: 0x06001BCB RID: 7115
	internal delegate LsErr GetAutoNumberInfo(IntPtr pols, ref LsKAlign alignment, ref LsChp lschp, ref IntPtr lsplsrun, ref ushort addedChar, ref LsChp lschpAddedChar, ref IntPtr lsplsrunAddedChar, ref int fWord95Model, ref int offset, ref int width);
}
