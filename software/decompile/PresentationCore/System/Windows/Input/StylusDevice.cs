using System;
using System.Globalization;
using System.Windows.Media;

namespace System.Windows.Input
{
	// Token: 0x0200045A RID: 1114
	public sealed class StylusDevice : InputDevice
	{
		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x0012A574 File Offset: 0x00128B74
		// (set) Token: 0x06002F58 RID: 12120 RVA: 0x0012A57C File Offset: 0x00128B7C
		internal StylusDeviceBase StylusDeviceImpl { get; set; }

		// Token: 0x06002F59 RID: 12121 RVA: 0x0012A585 File Offset: 0x00128B85
		internal StylusDevice(StylusDeviceBase impl)
		{
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			this.StylusDeviceImpl = impl;
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x0012A5A2 File Offset: 0x00128BA2
		public override IInputElement Target
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.Target;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x0012A5B5 File Offset: 0x00128BB5
		public bool IsValid
		{
			get
			{
				return this.StylusDeviceImpl.IsValid;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x0012A5C2 File Offset: 0x00128BC2
		public override PresentationSource ActiveSource
		{
			get
			{
				return this.StylusDeviceImpl.ActiveSource;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x0012A5CF File Offset: 0x00128BCF
		public IInputElement DirectlyOver
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.DirectlyOver;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x0012A5E2 File Offset: 0x00128BE2
		public IInputElement Captured
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.Captured;
			}
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x0012A5F5 File Offset: 0x00128BF5
		public bool Capture(IInputElement element, CaptureMode captureMode)
		{
			return this.StylusDeviceImpl.Capture(element, captureMode);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x0012A604 File Offset: 0x00128C04
		public bool Capture(IInputElement element)
		{
			return this.Capture(element, CaptureMode.Element);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x0012A60E File Offset: 0x00128C0E
		public void Synchronize()
		{
			this.StylusDeviceImpl.Synchronize();
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002F62 RID: 12130 RVA: 0x0012A61B File Offset: 0x00128C1B
		public TabletDevice TabletDevice
		{
			get
			{
				return this.StylusDeviceImpl.TabletDevice;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x0012A628 File Offset: 0x00128C28
		public string Name
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.Name;
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x0012A63B File Offset: 0x00128C3B
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", base.ToString(), this.Name);
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x0012A658 File Offset: 0x00128C58
		public int Id
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.Id;
			}
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x0012A66B File Offset: 0x00128C6B
		public StylusPointCollection GetStylusPoints(IInputElement relativeTo)
		{
			base.VerifyAccess();
			return this.StylusDeviceImpl.GetStylusPoints(relativeTo);
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x0012A67F File Offset: 0x00128C7F
		public StylusPointCollection GetStylusPoints(IInputElement relativeTo, StylusPointDescription subsetToReformatTo)
		{
			return this.StylusDeviceImpl.GetStylusPoints(relativeTo, subsetToReformatTo);
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x0012A68E File Offset: 0x00128C8E
		public StylusButtonCollection StylusButtons
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.StylusButtons;
			}
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x0012A6A1 File Offset: 0x00128CA1
		public Point GetPosition(IInputElement relativeTo)
		{
			base.VerifyAccess();
			return this.StylusDeviceImpl.GetPosition(relativeTo);
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x0012A6B5 File Offset: 0x00128CB5
		public bool InAir
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.InAir;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x0012A6C8 File Offset: 0x00128CC8
		public bool Inverted
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.Inverted;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x0012A6DB File Offset: 0x00128CDB
		public bool InRange
		{
			get
			{
				base.VerifyAccess();
				return this.StylusDeviceImpl.InRange;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x0012A6EE File Offset: 0x00128CEE
		internal int DoubleTapDeltaX
		{
			get
			{
				return this.StylusDeviceImpl.DoubleTapDeltaX;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x0012A6FB File Offset: 0x00128CFB
		internal int DoubleTapDeltaY
		{
			get
			{
				return this.StylusDeviceImpl.DoubleTapDeltaY;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x0012A708 File Offset: 0x00128D08
		internal int DoubleTapDeltaTime
		{
			get
			{
				return this.StylusDeviceImpl.DoubleTapDeltaTime;
			}
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x0012A715 File Offset: 0x00128D15
		internal Point GetMouseScreenPosition(MouseDevice mouseDevice)
		{
			return this.StylusDeviceImpl.GetMouseScreenPosition(mouseDevice);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x0012A723 File Offset: 0x00128D23
		internal MouseButtonState GetMouseButtonState(MouseButton mouseButton, MouseDevice mouseDevice)
		{
			return this.StylusDeviceImpl.GetMouseButtonState(mouseButton, mouseDevice);
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x0012A732 File Offset: 0x00128D32
		internal static IInputElement LocalHitTest(PresentationSource inputSource, Point pt)
		{
			return MouseDevice.LocalHitTest(pt, inputSource);
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x0012A73B File Offset: 0x00128D3B
		internal static IInputElement GlobalHitTest(PresentationSource inputSource, Point pt)
		{
			return MouseDevice.GlobalHitTest(pt, inputSource);
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x0012A744 File Offset: 0x00128D44
		internal static GeneralTransform GetElementTransform(IInputElement relativeTo)
		{
			GeneralTransform result = Transform.Identity;
			DependencyObject dependencyObject = relativeTo as DependencyObject;
			if (dependencyObject != null)
			{
				Visual containingVisual2D = VisualTreeHelper.GetContainingVisual2D(InputElement.GetContainingVisual(dependencyObject));
				GeneralTransform generalTransform = VisualTreeHelper.GetContainingVisual2D(InputElement.GetRootVisual(dependencyObject)).TransformToDescendant(containingVisual2D);
				if (generalTransform != null)
				{
					result = generalTransform;
				}
			}
			return result;
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x0012A785 File Offset: 0x00128D85
		internal T As<T>() where T : StylusDeviceBase
		{
			return this.StylusDeviceImpl as T;
		}
	}
}
