using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000165 RID: 357
	[FriendAccessAllowed]
	internal interface ISealable
	{
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000DB5 RID: 3509
		bool CanSeal { get; }

		// Token: 0x06000DB6 RID: 3510
		void Seal();

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000DB7 RID: 3511
		bool IsSealed { get; }
	}
}
