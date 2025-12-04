using System;
using System.Collections.Generic;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000231 RID: 561
	public sealed class TextBounds
	{
		// Token: 0x06001B02 RID: 6914 RVA: 0x000D850B File Offset: 0x000D6B0B
		internal TextBounds(Rect bounds, FlowDirection flowDirection, IList<TextRunBounds> runBounds)
		{
			this._bounds = bounds;
			this._flowDirection = flowDirection;
			this._runBounds = runBounds;
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000D8528 File Offset: 0x000D6B28
		public Rect Rectangle
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000D8530 File Offset: 0x000D6B30
		public IList<TextRunBounds> TextRunBounds
		{
			get
			{
				return this._runBounds;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x000D8538 File Offset: 0x000D6B38
		public FlowDirection FlowDirection
		{
			get
			{
				return this._flowDirection;
			}
		}

		// Token: 0x040010D7 RID: 4311
		private FlowDirection _flowDirection;

		// Token: 0x040010D8 RID: 4312
		private Rect _bounds;

		// Token: 0x040010D9 RID: 4313
		private IList<TextRunBounds> _runBounds;
	}
}
