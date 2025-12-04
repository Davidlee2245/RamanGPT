using System;

namespace System.Windows.Media
{
	// Token: 0x02000601 RID: 1537
	public class RenderingEventArgs : EventArgs
	{
		// Token: 0x06003D32 RID: 15666 RVA: 0x001585DF File Offset: 0x00156BDF
		internal RenderingEventArgs(TimeSpan renderingTime)
		{
			this._renderingTime = renderingTime;
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x001585EE File Offset: 0x00156BEE
		public TimeSpan RenderingTime
		{
			get
			{
				return this._renderingTime;
			}
		}

		// Token: 0x040027BC RID: 10172
		private TimeSpan _renderingTime;
	}
}
