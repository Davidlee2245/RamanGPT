using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000117 RID: 279
	internal interface IReplEditor2 : IReplEditor, ICommandTargetCollectionProvider, IUIObjectProvider2, IUIObjectProvider, IDisposable
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000915 RID: 2325
		int? OffsetOfPrompt { get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000916 RID: 2326
		bool IsAtEditingPosition { get; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000917 RID: 2327
		string PrimaryPrompt { get; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000918 RID: 2328
		string SecondaryPrompt { get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000919 RID: 2329
		// (set) Token: 0x0600091A RID: 2330
		string SearchText { get; set; }

		// Token: 0x0600091B RID: 2331
		int FilterOffset(int offset);

		// Token: 0x0600091C RID: 2332
		void ClearInput();

		// Token: 0x0600091D RID: 2333
		void SelectSameTextPreviousCommand();

		// Token: 0x0600091E RID: 2334
		void SelectSameTextNextCommand();

		// Token: 0x0600091F RID: 2335
		bool TrySubmit(bool force);

		// Token: 0x06000920 RID: 2336
		ReplSubBufferInfo FindBuffer(int offset);
	}
}
