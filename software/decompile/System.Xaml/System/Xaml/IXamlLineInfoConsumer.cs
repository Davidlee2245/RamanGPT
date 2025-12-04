using System;

namespace System.Xaml
{
	// Token: 0x02000021 RID: 33
	public interface IXamlLineInfoConsumer
	{
		// Token: 0x06000139 RID: 313
		void SetLineInfo(int lineNumber, int linePosition);

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600013A RID: 314
		bool ShouldProvideLineInfo { get; }
	}
}
