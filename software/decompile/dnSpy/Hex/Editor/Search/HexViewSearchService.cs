using System;
using System.Collections.Generic;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000486 RID: 1158
	internal abstract class HexViewSearchService
	{
		// Token: 0x060026B9 RID: 9913
		public abstract void ShowFind();

		// Token: 0x060026BA RID: 9914
		public abstract void ShowReplace();

		// Token: 0x060026BB RID: 9915
		public abstract void ShowIncrementalSearch(bool forward);

		// Token: 0x060026BC RID: 9916
		public abstract void FindNext(bool forward);

		// Token: 0x060026BD RID: 9917
		public abstract void FindNextSelected(bool forward);

		// Token: 0x060026BE RID: 9918
		public abstract CommandTargetStatus CanExecuteSearchControl(Guid group, int cmdId);

		// Token: 0x060026BF RID: 9919
		public abstract CommandTargetStatus ExecuteSearchControl(Guid group, int cmdId, object args, ref object result);

		// Token: 0x060026C0 RID: 9920
		public abstract IEnumerable<HexBufferSpan> GetSpans(NormalizedHexBufferSpanCollection spans);

		// Token: 0x060026C1 RID: 9921
		public abstract void RegisterHexMarkerListener(IHexMarkerListener listener);
	}
}
