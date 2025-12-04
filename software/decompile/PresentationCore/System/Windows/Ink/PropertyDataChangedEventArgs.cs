using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x02000346 RID: 838
	public class PropertyDataChangedEventArgs : EventArgs
	{
		// Token: 0x060023CD RID: 9165 RVA: 0x000FD570 File Offset: 0x000FBB70
		public PropertyDataChangedEventArgs(Guid propertyGuid, object newValue, object previousValue)
		{
			if (newValue == null && previousValue == null)
			{
				throw new ArgumentException(SR.Get("CannotBothBeNull", new object[]
				{
					"newValue",
					"previousValue"
				}));
			}
			this._propertyGuid = propertyGuid;
			this._newValue = newValue;
			this._previousValue = previousValue;
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x000FD5C4 File Offset: 0x000FBBC4
		public Guid PropertyGuid
		{
			get
			{
				return this._propertyGuid;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x000FD5CC File Offset: 0x000FBBCC
		public object NewValue
		{
			get
			{
				return this._newValue;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000FD5D4 File Offset: 0x000FBBD4
		public object PreviousValue
		{
			get
			{
				return this._previousValue;
			}
		}

		// Token: 0x040016BE RID: 5822
		private Guid _propertyGuid;

		// Token: 0x040016BF RID: 5823
		private object _newValue;

		// Token: 0x040016C0 RID: 5824
		private object _previousValue;
	}
}
