using System;

namespace System.Xaml
{
	// Token: 0x02000020 RID: 32
	public interface IXamlLineInfo
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000136 RID: 310
		bool HasLineInfo { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000137 RID: 311
		int LineNumber { get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000138 RID: 312
		int LinePosition { get; }
	}
}
