using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Threading;

namespace System.Windows.Input
{
	// Token: 0x02000517 RID: 1303
	internal abstract class TabletDeviceBase : DispatcherObject, IDisposable
	{
		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06003523 RID: 13603 RVA: 0x0013E871 File Offset: 0x0013CE71
		// (set) Token: 0x06003524 RID: 13604 RVA: 0x0013E879 File Offset: 0x0013CE79
		internal TabletDevice TabletDevice { get; private set; }

		// Token: 0x06003525 RID: 13605 RVA: 0x00132D77 File Offset: 0x00131377
		internal T As<T>() where T : TabletDeviceBase
		{
			return this as T;
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x0013E882 File Offset: 0x0013CE82
		protected TabletDeviceBase(TabletDeviceInfo info)
		{
			this.TabletDevice = new TabletDevice(this);
			this._tabletInfo = info;
			if (this._tabletInfo.DeviceType == TabletDeviceType.Touch)
			{
				this._multiTouchSystemGestureLogic = new MultiTouchSystemGestureLogic();
			}
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x0013E8C1 File Offset: 0x0013CEC1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x0013E8D0 File Offset: 0x0013CED0
		protected virtual void Dispose(bool disposing)
		{
			this._disposed = true;
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x0013E8DC File Offset: 0x0013CEDC
		~TabletDeviceBase()
		{
			this.Dispose(false);
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600352A RID: 13610
		internal abstract IInputElement Target { get; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x0600352B RID: 13611
		internal abstract PresentationSource ActiveSource { get; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x0013E90C File Offset: 0x0013CF0C
		internal int Id
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.Id;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x0013E91F File Offset: 0x0013CF1F
		internal string Name
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.Name;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x0013E932 File Offset: 0x0013CF32
		internal string ProductId
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.PlugAndPlayId;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x0013E945 File Offset: 0x0013CF45
		internal TabletHardwareCapabilities TabletHardwareCapabilities
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.HardwareCapabilities;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x0013E958 File Offset: 0x0013CF58
		internal ReadOnlyCollection<StylusPointProperty> SupportedStylusPointProperties
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.StylusPointProperties;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06003531 RID: 13617 RVA: 0x0013E96B File Offset: 0x0013CF6B
		internal TabletDeviceType Type
		{
			get
			{
				base.VerifyAccess();
				return this._tabletInfo.DeviceType;
			}
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x0013E97E File Offset: 0x0013CF7E
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", base.ToString(), this.Name);
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06003533 RID: 13619
		internal abstract StylusDeviceCollection StylusDevices { get; }

		// Token: 0x06003534 RID: 13620 RVA: 0x0013E99C File Offset: 0x0013CF9C
		internal SystemGesture? GenerateStaticGesture(RawStylusInputReport stylusInputReport)
		{
			MultiTouchSystemGestureLogic multiTouchSystemGestureLogic = this._multiTouchSystemGestureLogic;
			if (multiTouchSystemGestureLogic == null)
			{
				return null;
			}
			return multiTouchSystemGestureLogic.GenerateStaticGesture(stylusInputReport);
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06003535 RID: 13621 RVA: 0x0013E9C4 File Offset: 0x0013CFC4
		internal Matrix TabletToScreen
		{
			get
			{
				return new Matrix(this._tabletInfo.SizeInfo.ScreenSize.Width / this._tabletInfo.SizeInfo.TabletSize.Width, 0.0, 0.0, this._tabletInfo.SizeInfo.ScreenSize.Height / this._tabletInfo.SizeInfo.TabletSize.Height, 0.0, 0.0);
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x0013EA50 File Offset: 0x0013D050
		internal Size TabletSize
		{
			get
			{
				return this._tabletInfo.SizeInfo.TabletSize;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003537 RID: 13623 RVA: 0x0013EA62 File Offset: 0x0013D062
		internal Size ScreenSize
		{
			get
			{
				return this._tabletInfo.SizeInfo.ScreenSize;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06003538 RID: 13624
		internal abstract Size DoubleTapSize { get; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06003539 RID: 13625 RVA: 0x0013EA74 File Offset: 0x0013D074
		internal StylusPointDescription StylusPointDescription
		{
			get
			{
				if (this._stylusPointDescription == null)
				{
					ReadOnlyCollection<StylusPointProperty> supportedStylusPointProperties = this.SupportedStylusPointProperties;
					List<StylusPointPropertyInfo> list = new List<StylusPointPropertyInfo>();
					foreach (StylusPointProperty stylusPointProperty in supportedStylusPointProperties)
					{
						list.Add((stylusPointProperty is StylusPointPropertyInfo) ? ((StylusPointPropertyInfo)stylusPointProperty) : new StylusPointPropertyInfo(stylusPointProperty));
					}
					this._stylusPointDescription = new StylusPointDescription(list, this._tabletInfo.PressureIndex);
				}
				return this._stylusPointDescription;
			}
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x0013EB04 File Offset: 0x0013D104
		protected static uint GetPropertyValue(StylusPointPropertyInfo propertyInfo)
		{
			uint result = 1000U;
			StylusPointPropertyUnit unit = propertyInfo.Unit;
			if (unit != StylusPointPropertyUnit.Inches)
			{
				if (unit == StylusPointPropertyUnit.Centimeters)
				{
					if (propertyInfo.Resolution != 0f)
					{
						result = (uint)((float)((propertyInfo.Maximum - propertyInfo.Minimum) * 100) / propertyInfo.Resolution);
					}
				}
			}
			else if (propertyInfo.Resolution != 0f)
			{
				result = (uint)((float)((propertyInfo.Maximum - propertyInfo.Minimum) * 254) / propertyInfo.Resolution);
			}
			return result;
		}

		// Token: 0x040022CB RID: 8907
		private const uint DefaultPropertyValue = 1000U;

		// Token: 0x040022CD RID: 8909
		protected bool _disposed;

		// Token: 0x040022CE RID: 8910
		protected Size _doubleTapSize = Size.Empty;

		// Token: 0x040022CF RID: 8911
		protected bool _forceUpdateSizeDeltas;

		// Token: 0x040022D0 RID: 8912
		private MultiTouchSystemGestureLogic _multiTouchSystemGestureLogic;

		// Token: 0x040022D1 RID: 8913
		protected TabletDeviceInfo _tabletInfo;

		// Token: 0x040022D2 RID: 8914
		protected StylusPointDescription _stylusPointDescription;
	}
}
