using System;
using MS.Internal;

namespace System.Windows
{
	// Token: 0x02000459 RID: 1113
	internal class MeasureData
	{
		// Token: 0x06002F4F RID: 12111 RVA: 0x0012A4EC File Offset: 0x00128AEC
		public MeasureData(Size availableSize, Rect viewport)
		{
			this._availableSize = availableSize;
			this._viewport = viewport;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x0012A502 File Offset: 0x00128B02
		public MeasureData(MeasureData data) : this(data.AvailableSize, data.Viewport)
		{
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002F51 RID: 12113 RVA: 0x0012A516 File Offset: 0x00128B16
		public bool HasViewport
		{
			get
			{
				return this.Viewport != Rect.Empty;
			}
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x0012A528 File Offset: 0x00128B28
		public bool IsCloseTo(MeasureData other)
		{
			return other != null && (DoubleUtil.AreClose(this.AvailableSize, other.AvailableSize) & DoubleUtil.AreClose(this.Viewport, other.Viewport));
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x0012A552 File Offset: 0x00128B52
		// (set) Token: 0x06002F54 RID: 12116 RVA: 0x0012A55A File Offset: 0x00128B5A
		public Size AvailableSize
		{
			get
			{
				return this._availableSize;
			}
			set
			{
				this._availableSize = value;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x0012A563 File Offset: 0x00128B63
		// (set) Token: 0x06002F56 RID: 12118 RVA: 0x0012A56B File Offset: 0x00128B6B
		public Rect Viewport
		{
			get
			{
				return this._viewport;
			}
			set
			{
				this._viewport = value;
			}
		}

		// Token: 0x04001F08 RID: 7944
		private Size _availableSize;

		// Token: 0x04001F09 RID: 7945
		private Rect _viewport;
	}
}
