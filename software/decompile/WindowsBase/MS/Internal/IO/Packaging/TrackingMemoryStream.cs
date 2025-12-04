using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D1 RID: 209
	internal sealed class TrackingMemoryStream : MemoryStream
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x0003C6E7 File Offset: 0x0003ACE7
		internal TrackingMemoryStream(ITrackingMemoryStreamFactory memoryStreamFactory)
		{
			this._memoryStreamFactory = memoryStreamFactory;
			this.ReportIfNeccessary();
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0003C6FC File Offset: 0x0003ACFC
		internal TrackingMemoryStream(ITrackingMemoryStreamFactory memoryStreamFactory, int capacity) : base(capacity)
		{
			this._memoryStreamFactory = memoryStreamFactory;
			this.ReportIfNeccessary();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0003C712 File Offset: 0x0003AD12
		public override int Read(byte[] buffer, int offset, int count)
		{
			int result = base.Read(buffer, offset, count);
			this.ReportIfNeccessary();
			return result;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0003C723 File Offset: 0x0003AD23
		public override void Write(byte[] buffer, int offset, int count)
		{
			base.Write(buffer, offset, count);
			this.ReportIfNeccessary();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0003C734 File Offset: 0x0003AD34
		public override void SetLength(long value)
		{
			base.SetLength(value);
			this.ReportIfNeccessary();
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0003C744 File Offset: 0x0003AD44
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._memoryStreamFactory != null)
				{
					this.SetLength(0L);
					this.Capacity = 0;
					this.ReportIfNeccessary();
					this._memoryStreamFactory = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0003C794 File Offset: 0x0003AD94
		private void ReportIfNeccessary()
		{
			if (this.Capacity != this._lastReportedHighWaterMark)
			{
				this._memoryStreamFactory.ReportMemoryUsageDelta(checked(this.Capacity - this._lastReportedHighWaterMark));
				this._lastReportedHighWaterMark = this.Capacity;
			}
		}

		// Token: 0x04000CC3 RID: 3267
		private ITrackingMemoryStreamFactory _memoryStreamFactory;

		// Token: 0x04000CC4 RID: 3268
		private int _lastReportedHighWaterMark;
	}
}
