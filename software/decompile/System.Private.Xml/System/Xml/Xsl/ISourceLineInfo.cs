using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003E8 RID: 1000
	internal interface ISourceLineInfo
	{
		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x0600293B RID: 10555
		string Uri { get; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x0600293C RID: 10556
		bool IsNoSource { get; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x0600293D RID: 10557
		Location Start { get; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x0600293E RID: 10558
		Location End { get; }
	}
}
