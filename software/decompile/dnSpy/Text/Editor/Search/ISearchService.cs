using System;
using System.Collections.Generic;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x0200018C RID: 396
	internal interface ISearchService
	{
		// Token: 0x06000D51 RID: 3409
		void ShowFind();

		// Token: 0x06000D52 RID: 3410
		void ShowReplace();

		// Token: 0x06000D53 RID: 3411
		void ShowIncrementalSearch(bool forward);

		// Token: 0x06000D54 RID: 3412
		void FindNext(bool forward);

		// Token: 0x06000D55 RID: 3413
		void FindNextSelected(bool forward);

		// Token: 0x06000D56 RID: 3414
		CommandTargetStatus CanExecuteSearchControl(Guid group, int cmdId);

		// Token: 0x06000D57 RID: 3415
		CommandTargetStatus ExecuteSearchControl(Guid group, int cmdId, object args, ref object result);

		// Token: 0x06000D58 RID: 3416
		IEnumerable<SnapshotSpan> GetSpans(NormalizedSnapshotSpanCollection spans);

		// Token: 0x06000D59 RID: 3417
		void RegisterTextMarkerListener(ITextMarkerListener listener);
	}
}
