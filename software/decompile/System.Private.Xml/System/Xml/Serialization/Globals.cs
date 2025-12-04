using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200065D RID: 1629
	internal static class Globals
	{
		// Token: 0x0600440A RID: 17418 RVA: 0x001D9829 File Offset: 0x001D8429
		internal static Exception NotSupported(string msg)
		{
			return new NotSupportedException(msg);
		}
	}
}
