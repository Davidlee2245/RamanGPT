using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x0200053D RID: 1341
	internal class PointerTabletDeviceInfo : TabletDeviceInfo
	{
		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x0600369A RID: 13978 RVA: 0x001445B7 File Offset: 0x00142BB7
		// (set) Token: 0x0600369B RID: 13979 RVA: 0x001445BF File Offset: 0x00142BBF
		internal UnsafeNativeMethods.POINTER_DEVICE_PROPERTY[] SupportedPointerProperties { get; private set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x001445C8 File Offset: 0x00142BC8
		// (set) Token: 0x0600369D RID: 13981 RVA: 0x001445D0 File Offset: 0x00142BD0
		internal int SupportedButtonPropertyIndex { get; private set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x001445D9 File Offset: 0x00142BD9
		// (set) Token: 0x0600369F RID: 13983 RVA: 0x001445E1 File Offset: 0x00142BE1
		internal StylusButtonCollection StylusButtons { get; private set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x001445EA File Offset: 0x00142BEA
		internal IntPtr Device
		{
			get
			{
				return this._deviceInfo.device;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x001445F7 File Offset: 0x00142BF7
		// (set) Token: 0x060036A2 RID: 13986 RVA: 0x001445FF File Offset: 0x00142BFF
		internal bool UsingFakePressure { get; private set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060036A3 RID: 13987 RVA: 0x00144608 File Offset: 0x00142C08
		// (set) Token: 0x060036A4 RID: 13988 RVA: 0x00144610 File Offset: 0x00142C10
		internal UnsafeNativeMethods.RECT DeviceRect { get; private set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x00144619 File Offset: 0x00142C19
		// (set) Token: 0x060036A6 RID: 13990 RVA: 0x00144621 File Offset: 0x00142C21
		internal UnsafeNativeMethods.RECT DisplayRect { get; private set; }

		// Token: 0x060036A7 RID: 13991 RVA: 0x0014462A File Offset: 0x00142C2A
		internal PointerTabletDeviceInfo(int id, UnsafeNativeMethods.POINTER_DEVICE_INFO deviceInfo)
		{
			this._deviceInfo = deviceInfo;
			this.Id = id;
			this.Name = this._deviceInfo.productString;
			this.PlugAndPlayId = this._deviceInfo.productString;
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x00144664 File Offset: 0x00142C64
		internal bool TryInitialize()
		{
			this.InitializeDeviceType();
			bool flag = this.TryInitializeSupportedStylusPointProperties();
			if (flag)
			{
				flag = this.TryInitializeDeviceRects();
			}
			return flag;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x0014468C File Offset: 0x00142C8C
		private void InitializeDeviceType()
		{
			switch (this._deviceInfo.pointerDeviceType)
			{
			case UnsafeNativeMethods.POINTER_DEVICE_TYPE.POINTER_DEVICE_TYPE_INTEGRATED_PEN:
				this.DeviceType = TabletDeviceType.Stylus;
				this.HardwareCapabilities |= TabletHardwareCapabilities.Integrated;
				break;
			case UnsafeNativeMethods.POINTER_DEVICE_TYPE.POINTER_DEVICE_TYPE_EXTERNAL_PEN:
				this.DeviceType = TabletDeviceType.Stylus;
				break;
			case UnsafeNativeMethods.POINTER_DEVICE_TYPE.POINTER_DEVICE_TYPE_TOUCH:
				this.DeviceType = TabletDeviceType.Touch;
				this.HardwareCapabilities |= TabletHardwareCapabilities.Integrated;
				break;
			case UnsafeNativeMethods.POINTER_DEVICE_TYPE.POINTER_DEVICE_TYPE_TOUCH_PAD:
				this.DeviceType = TabletDeviceType.Touch;
				break;
			}
			this.HardwareCapabilities |= TabletHardwareCapabilities.HardProximity;
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x0014470C File Offset: 0x00142D0C
		private bool TryInitializeSupportedStylusPointProperties()
		{
			uint num = 0U;
			this.PressureIndex = -1;
			this.UsingFakePressure = true;
			bool pointerDeviceProperties = UnsafeNativeMethods.GetPointerDeviceProperties(this.Device, ref num, null);
			if (pointerDeviceProperties)
			{
				this.SupportedPointerProperties = new UnsafeNativeMethods.POINTER_DEVICE_PROPERTY[num];
				pointerDeviceProperties = UnsafeNativeMethods.GetPointerDeviceProperties(this.Device, ref num, this.SupportedPointerProperties);
				if (pointerDeviceProperties)
				{
					List<StylusPointProperty> list = new List<StylusPointProperty>
					{
						StylusPointPropertyInfoDefaults.X,
						StylusPointPropertyInfoDefaults.Y,
						StylusPointPropertyInfoDefaults.NormalPressure
					};
					List<StylusPointProperty> list2 = new List<StylusPointProperty>();
					List<UnsafeNativeMethods.POINTER_DEVICE_PROPERTY> list3 = new List<UnsafeNativeMethods.POINTER_DEVICE_PROPERTY>
					{
						default(UnsafeNativeMethods.POINTER_DEVICE_PROPERTY),
						default(UnsafeNativeMethods.POINTER_DEVICE_PROPERTY)
					};
					List<UnsafeNativeMethods.POINTER_DEVICE_PROPERTY> list4 = new List<UnsafeNativeMethods.POINTER_DEVICE_PROPERTY>();
					bool flag = false;
					foreach (UnsafeNativeMethods.POINTER_DEVICE_PROPERTY pointer_DEVICE_PROPERTY in this.SupportedPointerProperties)
					{
						StylusPointPropertyInfo stylusPointPropertyInfo = PointerStylusPointPropertyInfoHelper.CreatePropertyInfo(pointer_DEVICE_PROPERTY);
						if (stylusPointPropertyInfo != null)
						{
							if (stylusPointPropertyInfo.Id == StylusPointPropertyIds.NormalPressure)
							{
								flag = true;
								list[StylusPointDescription.RequiredPressureIndex] = stylusPointPropertyInfo;
								list3.Insert(StylusPointDescription.RequiredPressureIndex, pointer_DEVICE_PROPERTY);
							}
							else if (stylusPointPropertyInfo.Id == StylusPointPropertyIds.X)
							{
								list[StylusPointDescription.RequiredXIndex] = stylusPointPropertyInfo;
								list3[StylusPointDescription.RequiredXIndex] = pointer_DEVICE_PROPERTY;
							}
							else if (stylusPointPropertyInfo.Id == StylusPointPropertyIds.Y)
							{
								list[StylusPointDescription.RequiredYIndex] = stylusPointPropertyInfo;
								list3[StylusPointDescription.RequiredYIndex] = pointer_DEVICE_PROPERTY;
							}
							else if (stylusPointPropertyInfo.IsButton)
							{
								list2.Add(stylusPointPropertyInfo);
								list4.Add(pointer_DEVICE_PROPERTY);
							}
							else
							{
								list.Add(stylusPointPropertyInfo);
								list3.Add(pointer_DEVICE_PROPERTY);
							}
						}
					}
					if (flag)
					{
						this.PressureIndex = StylusPointDescription.RequiredPressureIndex;
						this.UsingFakePressure = false;
						this.HardwareCapabilities |= TabletHardwareCapabilities.SupportsPressure;
					}
					list.AddRange(list2);
					this.SupportedButtonPropertyIndex = list3.Count;
					list3.AddRange(list4);
					this.StylusPointProperties = new ReadOnlyCollection<StylusPointProperty>(list);
					this.SupportedPointerProperties = list3.ToArray();
				}
			}
			return pointerDeviceProperties;
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x00144924 File Offset: 0x00142F24
		private bool TryInitializeDeviceRects()
		{
			UnsafeNativeMethods.RECT deviceRect = default(UnsafeNativeMethods.RECT);
			UnsafeNativeMethods.RECT rect = default(UnsafeNativeMethods.RECT);
			bool pointerDeviceRects = UnsafeNativeMethods.GetPointerDeviceRects(this._deviceInfo.device, ref deviceRect, ref rect);
			if (pointerDeviceRects)
			{
				this.DeviceRect = deviceRect;
				this.DisplayRect = rect;
				this.SizeInfo = new TabletDeviceSizeInfo(new Size((double)this.SupportedPointerProperties[StylusPointDescription.RequiredXIndex].logicalMax, (double)this.SupportedPointerProperties[StylusPointDescription.RequiredYIndex].logicalMax), new Size((double)(rect.right - rect.left), (double)(rect.bottom - rect.top)));
			}
			return pointerDeviceRects;
		}

		// Token: 0x040023B1 RID: 9137
		private UnsafeNativeMethods.POINTER_DEVICE_INFO _deviceInfo;
	}
}
