using System;

namespace System.Xml
{
	// Token: 0x020000E2 RID: 226
	public interface IXmlLineInfo
	{
		// Token: 0x06000B26 RID: 2854
		bool HasLineInfo();

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000B27 RID: 2855
		int LineNumber { get; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000B28 RID: 2856
		int LinePosition { get; }
	}
}
