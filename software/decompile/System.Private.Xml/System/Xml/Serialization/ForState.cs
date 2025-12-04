using System;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000593 RID: 1427
	internal class ForState
	{
		// Token: 0x06003B5C RID: 15196 RVA: 0x001948BE File Offset: 0x001934BE
		internal ForState(LocalBuilder indexVar, Label beginLabel, Label testLabel, object end)
		{
			this._indexVar = indexVar;
			this._beginLabel = beginLabel;
			this._testLabel = testLabel;
			this._end = end;
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06003B5D RID: 15197 RVA: 0x001948E3 File Offset: 0x001934E3
		internal LocalBuilder Index
		{
			get
			{
				return this._indexVar;
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06003B5E RID: 15198 RVA: 0x001948EB File Offset: 0x001934EB
		internal Label BeginLabel
		{
			get
			{
				return this._beginLabel;
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06003B5F RID: 15199 RVA: 0x001948F3 File Offset: 0x001934F3
		internal Label TestLabel
		{
			get
			{
				return this._testLabel;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003B60 RID: 15200 RVA: 0x001948FB File Offset: 0x001934FB
		internal object End
		{
			get
			{
				return this._end;
			}
		}

		// Token: 0x040020C3 RID: 8387
		private readonly LocalBuilder _indexVar;

		// Token: 0x040020C4 RID: 8388
		private readonly Label _beginLabel;

		// Token: 0x040020C5 RID: 8389
		private readonly Label _testLabel;

		// Token: 0x040020C6 RID: 8390
		private readonly object _end;
	}
}
