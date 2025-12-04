using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000661 RID: 1633
	internal sealed class DecompilerVM : ViewModelBase
	{
		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x0600317B RID: 12667 RVA: 0x000C78F3 File Offset: 0x000C5AF3
		public IDecompiler Decompiler { get; }

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x0600317C RID: 12668 RVA: 0x000C78FB File Offset: 0x000C5AFB
		public string UniqueNameUI
		{
			get
			{
				return this.Decompiler.UniqueNameUI;
			}
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x000C7908 File Offset: 0x000C5B08
		public DecompilerVM(IDecompiler decompiler)
		{
			this.Decompiler = decompiler;
		}
	}
}
