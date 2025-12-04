using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020006E0 RID: 1760
	internal class MapClass
	{
		// Token: 0x06004440 RID: 17472 RVA: 0x0016CE02 File Offset: 0x0016B402
		internal MapClass()
		{
			this._map_ofBrushes = default(DUCE.Map<bool>);
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06004441 RID: 17473 RVA: 0x0016CE16 File Offset: 0x0016B416
		internal bool IsEmpty
		{
			get
			{
				return this._map_ofBrushes.IsEmpty();
			}
		}

		// Token: 0x04002B63 RID: 11107
		public DUCE.Map<bool> _map_ofBrushes;
	}
}
