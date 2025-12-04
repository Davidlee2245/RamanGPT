using System;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020001A1 RID: 417
	[Serializable]
	public class TraversalRequest
	{
		// Token: 0x0600104D RID: 4173 RVA: 0x0005B7EC File Offset: 0x00059DEC
		public TraversalRequest(FocusNavigationDirection focusNavigationDirection)
		{
			if (focusNavigationDirection != FocusNavigationDirection.Next && focusNavigationDirection != FocusNavigationDirection.Previous && focusNavigationDirection != FocusNavigationDirection.First && focusNavigationDirection != FocusNavigationDirection.Last && focusNavigationDirection != FocusNavigationDirection.Left && focusNavigationDirection != FocusNavigationDirection.Right && focusNavigationDirection != FocusNavigationDirection.Up && focusNavigationDirection != FocusNavigationDirection.Down)
			{
				throw new InvalidEnumArgumentException("focusNavigationDirection", (int)focusNavigationDirection, typeof(FocusNavigationDirection));
			}
			this._focusNavigationDirection = focusNavigationDirection;
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0005B83B File Offset: 0x00059E3B
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x0005B843 File Offset: 0x00059E43
		public bool Wrapped
		{
			get
			{
				return this._wrapped;
			}
			set
			{
				this._wrapped = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0005B84C File Offset: 0x00059E4C
		public FocusNavigationDirection FocusNavigationDirection
		{
			get
			{
				return this._focusNavigationDirection;
			}
		}

		// Token: 0x040013A1 RID: 5025
		private bool _wrapped;

		// Token: 0x040013A2 RID: 5026
		private FocusNavigationDirection _focusNavigationDirection;
	}
}
