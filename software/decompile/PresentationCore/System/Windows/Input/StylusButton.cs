using System;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x02000509 RID: 1289
	public class StylusButton
	{
		// Token: 0x0600347E RID: 13438 RVA: 0x0013953A File Offset: 0x00137B3A
		internal StylusButton(string name, Guid id)
		{
			this._name = name;
			this._guid = id;
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600347F RID: 13439 RVA: 0x00139550 File Offset: 0x00137B50
		public Guid Guid
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x00139558 File Offset: 0x00137B58
		public StylusButtonState StylusButtonState
		{
			get
			{
				StylusPointCollection stylusPoints = this._stylusDevice.GetStylusPoints(null);
				if (stylusPoints == null || stylusPoints.Count == 0)
				{
					return this.CachedButtonState;
				}
				return (StylusButtonState)stylusPoints[stylusPoints.Count - 1].GetPropertyValue(new StylusPointProperty(this.Guid, true));
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06003481 RID: 13441 RVA: 0x001395A6 File Offset: 0x00137BA6
		// (set) Token: 0x06003482 RID: 13442 RVA: 0x001395AE File Offset: 0x00137BAE
		internal StylusButtonState CachedButtonState
		{
			get
			{
				return this._cachedButtonState;
			}
			set
			{
				this._cachedButtonState = value;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06003483 RID: 13443 RVA: 0x001395B7 File Offset: 0x00137BB7
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x001395BF File Offset: 0x00137BBF
		public StylusDevice StylusDevice
		{
			get
			{
				return this._stylusDevice.StylusDevice;
			}
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x001395CC File Offset: 0x00137BCC
		internal void SetOwner(StylusDeviceBase stylusDevice)
		{
			this._stylusDevice = stylusDevice;
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x001395D5 File Offset: 0x00137BD5
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", base.ToString(), this.Name);
		}

		// Token: 0x04002241 RID: 8769
		private StylusDeviceBase _stylusDevice;

		// Token: 0x04002242 RID: 8770
		private string _name;

		// Token: 0x04002243 RID: 8771
		private Guid _guid;

		// Token: 0x04002244 RID: 8772
		private StylusButtonState _cachedButtonState;
	}
}
