using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D2 RID: 210
	internal class TrackingMemoryStreamFactory : ITrackingMemoryStreamFactory
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0003C7C8 File Offset: 0x0003ADC8
		public MemoryStream Create()
		{
			return new TrackingMemoryStream(this);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0003C7D0 File Offset: 0x0003ADD0
		public MemoryStream Create(int capacity)
		{
			return new TrackingMemoryStream(this, capacity);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0003C7D9 File Offset: 0x0003ADD9
		public void ReportMemoryUsageDelta(int delta)
		{
			checked
			{
				this._bufferedMemoryConsumption += unchecked((long)delta);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0003C7EA File Offset: 0x0003ADEA
		internal long CurrentMemoryConsumption
		{
			get
			{
				return this._bufferedMemoryConsumption;
			}
		}

		// Token: 0x04000CC5 RID: 3269
		private long _bufferedMemoryConsumption;
	}
}
