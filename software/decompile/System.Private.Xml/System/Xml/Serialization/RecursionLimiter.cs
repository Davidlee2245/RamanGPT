using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000625 RID: 1573
	internal class RecursionLimiter
	{
		// Token: 0x06003FE0 RID: 16352 RVA: 0x001AC0F5 File Offset: 0x001AACF5
		internal RecursionLimiter()
		{
			this._depth = 0;
			this._maxDepth = (DiagnosticsSwitches.NonRecursiveTypeLoading.Enabled ? 1 : int.MaxValue);
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06003FE1 RID: 16353 RVA: 0x001AC11E File Offset: 0x001AAD1E
		internal bool IsExceededLimit
		{
			get
			{
				return this._depth > this._maxDepth;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06003FE2 RID: 16354 RVA: 0x001AC12E File Offset: 0x001AAD2E
		// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x001AC136 File Offset: 0x001AAD36
		internal int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x001AC13F File Offset: 0x001AAD3F
		internal WorkItems DeferredWorkItems
		{
			get
			{
				if (this._deferredWorkItems == null)
				{
					this._deferredWorkItems = new WorkItems();
				}
				return this._deferredWorkItems;
			}
		}

		// Token: 0x040022A0 RID: 8864
		private readonly int _maxDepth;

		// Token: 0x040022A1 RID: 8865
		private int _depth;

		// Token: 0x040022A2 RID: 8866
		private WorkItems _deferredWorkItems;
	}
}
