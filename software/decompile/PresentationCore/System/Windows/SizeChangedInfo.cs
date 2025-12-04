using System;

namespace System.Windows
{
	// Token: 0x020003D6 RID: 982
	public class SizeChangedInfo
	{
		// Token: 0x06002943 RID: 10563 RVA: 0x00115483 File Offset: 0x00113A83
		public SizeChangedInfo(UIElement element, Size previousSize, bool widthChanged, bool heightChanged)
		{
			this._element = element;
			this._previousSize = previousSize;
			this._widthChanged = widthChanged;
			this._heightChanged = heightChanged;
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x001154A8 File Offset: 0x00113AA8
		public Size PreviousSize
		{
			get
			{
				return this._previousSize;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x001154B0 File Offset: 0x00113AB0
		public Size NewSize
		{
			get
			{
				return this._element.RenderSize;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x001154BD File Offset: 0x00113ABD
		public bool WidthChanged
		{
			get
			{
				return this._widthChanged;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x001154C5 File Offset: 0x00113AC5
		public bool HeightChanged
		{
			get
			{
				return this._heightChanged;
			}
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x001154CD File Offset: 0x00113ACD
		internal void Update(bool widthChanged, bool heightChanged)
		{
			this._widthChanged = (this._widthChanged || widthChanged);
			this._heightChanged = (this._heightChanged || heightChanged);
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x001154EB File Offset: 0x00113AEB
		internal UIElement Element
		{
			get
			{
				return this._element;
			}
		}

		// Token: 0x04001D18 RID: 7448
		private UIElement _element;

		// Token: 0x04001D19 RID: 7449
		private Size _previousSize;

		// Token: 0x04001D1A RID: 7450
		private bool _widthChanged;

		// Token: 0x04001D1B RID: 7451
		private bool _heightChanged;

		// Token: 0x04001D1C RID: 7452
		internal SizeChangedInfo Next;
	}
}
