using System;
using System.Reflection;
using System.Windows.Input;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Interop
{
	// Token: 0x0200059D RID: 1437
	public struct HwndSourceParameters
	{
		// Token: 0x0600393F RID: 14655 RVA: 0x0014DE0C File Offset: 0x0014C40C
		public HwndSourceParameters(string name)
		{
			this = default(HwndSourceParameters);
			this._styleBits = 268435456;
			this._styleBits |= 12582912;
			this._styleBits |= 524288;
			this._styleBits |= 262144;
			this._styleBits |= 131072;
			this._styleBits |= 65536;
			this._styleBits |= 33554432;
			this._width = 1;
			this._height = 1;
			this._x = int.MinValue;
			this._y = int.MinValue;
			this.WindowName = name;
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x0014DEC2 File Offset: 0x0014C4C2
		public HwndSourceParameters(string name, int width, int height)
		{
			this = new HwndSourceParameters(name);
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x0014DED9 File Offset: 0x0014C4D9
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x0014DEEB File Offset: 0x0014C4EB
		// (set) Token: 0x06003943 RID: 14659 RVA: 0x0014DEF3 File Offset: 0x0014C4F3
		public int WindowClassStyle
		{
			get
			{
				return this._classStyleBits;
			}
			set
			{
				this._classStyleBits = value;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06003944 RID: 14660 RVA: 0x0014DEFC File Offset: 0x0014C4FC
		// (set) Token: 0x06003945 RID: 14661 RVA: 0x0014DF04 File Offset: 0x0014C504
		public int WindowStyle
		{
			get
			{
				return this._styleBits;
			}
			set
			{
				this._styleBits = (value | 33554432);
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x0014DF13 File Offset: 0x0014C513
		// (set) Token: 0x06003947 RID: 14663 RVA: 0x0014DF1B File Offset: 0x0014C51B
		public int ExtendedWindowStyle
		{
			get
			{
				return this._extendedStyleBits;
			}
			set
			{
				this._extendedStyleBits = value;
			}
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x0014DF24 File Offset: 0x0014C524
		public void SetPosition(int x, int y)
		{
			this._x = x;
			this._y = y;
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x0014DF34 File Offset: 0x0014C534
		// (set) Token: 0x0600394A RID: 14666 RVA: 0x0014DF3C File Offset: 0x0014C53C
		public int PositionX
		{
			get
			{
				return this._x;
			}
			set
			{
				this._x = value;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x0014DF45 File Offset: 0x0014C545
		// (set) Token: 0x0600394C RID: 14668 RVA: 0x0014DF4D File Offset: 0x0014C54D
		public int PositionY
		{
			get
			{
				return this._y;
			}
			set
			{
				this._y = value;
			}
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x0014DF56 File Offset: 0x0014C556
		public void SetSize(int width, int height)
		{
			this._width = width;
			this._height = height;
			this._hasAssignedSize = true;
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x0014DF6D File Offset: 0x0014C56D
		// (set) Token: 0x0600394F RID: 14671 RVA: 0x0014DF75 File Offset: 0x0014C575
		public int Width
		{
			get
			{
				return this._width;
			}
			set
			{
				this._width = value;
				this._hasAssignedSize = true;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x0014DF85 File Offset: 0x0014C585
		// (set) Token: 0x06003951 RID: 14673 RVA: 0x0014DF8D File Offset: 0x0014C58D
		public int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
				this._hasAssignedSize = true;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x0014DF9D File Offset: 0x0014C59D
		public bool HasAssignedSize
		{
			get
			{
				return this._hasAssignedSize;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x0014DFA5 File Offset: 0x0014C5A5
		// (set) Token: 0x06003954 RID: 14676 RVA: 0x0014DFAD File Offset: 0x0014C5AD
		public string WindowName
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x0014DFB6 File Offset: 0x0014C5B6
		// (set) Token: 0x06003956 RID: 14678 RVA: 0x0014DFBE File Offset: 0x0014C5BE
		public IntPtr ParentWindow
		{
			get
			{
				return this._parent;
			}
			set
			{
				this._parent = value;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06003957 RID: 14679 RVA: 0x0014DFC7 File Offset: 0x0014C5C7
		// (set) Token: 0x06003958 RID: 14680 RVA: 0x0014DFCF File Offset: 0x0014C5CF
		public HwndSourceHook HwndSourceHook
		{
			get
			{
				return this._hwndSourceHook;
			}
			set
			{
				this._hwndSourceHook = value;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003959 RID: 14681 RVA: 0x0014DFD8 File Offset: 0x0014C5D8
		// (set) Token: 0x0600395A RID: 14682 RVA: 0x0014DFE0 File Offset: 0x0014C5E0
		public bool AdjustSizingForNonClientArea
		{
			get
			{
				return this._adjustSizingForNonClientArea;
			}
			set
			{
				this._adjustSizingForNonClientArea = value;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600395B RID: 14683 RVA: 0x0014DFE9 File Offset: 0x0014C5E9
		// (set) Token: 0x0600395C RID: 14684 RVA: 0x0014DFF1 File Offset: 0x0014C5F1
		public bool TreatAncestorsAsNonClientArea
		{
			get
			{
				return this._treatAncestorsAsNonClientArea;
			}
			set
			{
				this._treatAncestorsAsNonClientArea = value;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600395D RID: 14685 RVA: 0x0014DFFA File Offset: 0x0014C5FA
		// (set) Token: 0x0600395E RID: 14686 RVA: 0x0014E002 File Offset: 0x0014C602
		public bool UsesPerPixelOpacity
		{
			get
			{
				return this._usesPerPixelOpacity;
			}
			set
			{
				this._usesPerPixelOpacity = value;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x0014E00B File Offset: 0x0014C60B
		// (set) Token: 0x06003960 RID: 14688 RVA: 0x0014E013 File Offset: 0x0014C613
		public bool UsesPerPixelTransparency
		{
			get
			{
				return this._usesPerPixelTransparency;
			}
			set
			{
				this._usesPerPixelTransparency = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x0014E01C File Offset: 0x0014C61C
		// (set) Token: 0x06003962 RID: 14690 RVA: 0x0014E046 File Offset: 0x0014C646
		public RestoreFocusMode RestoreFocusMode
		{
			get
			{
				RestoreFocusMode? restoreFocusMode = this._restoreFocusMode;
				if (restoreFocusMode == null)
				{
					return Keyboard.DefaultRestoreFocusMode;
				}
				return restoreFocusMode.GetValueOrDefault();
			}
			set
			{
				this._restoreFocusMode = new RestoreFocusMode?(value);
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x0014E054 File Offset: 0x0014C654
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x0014E07E File Offset: 0x0014C67E
		public bool AcquireHwndFocusInMenuMode
		{
			get
			{
				bool? acquireHwndFocusInMenuMode = this._acquireHwndFocusInMenuMode;
				if (acquireHwndFocusInMenuMode == null)
				{
					return HwndSource.DefaultAcquireHwndFocusInMenuMode;
				}
				return acquireHwndFocusInMenuMode.GetValueOrDefault();
			}
			set
			{
				this._acquireHwndFocusInMenuMode = new bool?(value);
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x0014E08C File Offset: 0x0014C68C
		// (set) Token: 0x06003966 RID: 14694 RVA: 0x0014E0C0 File Offset: 0x0014C6C0
		public bool TreatAsInputRoot
		{
			get
			{
				bool? treatAsInputRoot = this._treatAsInputRoot;
				if (treatAsInputRoot == null)
				{
					return (this._styleBits & 1073741824) == 0;
				}
				return treatAsInputRoot.GetValueOrDefault();
			}
			set
			{
				this._treatAsInputRoot = new bool?(value);
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003967 RID: 14695 RVA: 0x0014E0D0 File Offset: 0x0014C6D0
		internal bool EffectivePerPixelOpacity
		{
			get
			{
				if (!this._usesPerPixelTransparency)
				{
					return this._usesPerPixelOpacity && (this.WindowStyle & 1073741824) == 0;
				}
				if (this._usesPerPixelOpacity)
				{
					throw new InvalidOperationException(SR.Get("UsesPerPixelOpacityIsObsolete"));
				}
				return HwndSourceParameters.PlatformSupportsTransparentChildWindows || (this.WindowStyle & 1073741824) == 0;
			}
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0014E12F File Offset: 0x0014C72F
		public static bool operator ==(HwndSourceParameters a, HwndSourceParameters b)
		{
			return a.Equals(b);
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x0014E139 File Offset: 0x0014C739
		public static bool operator !=(HwndSourceParameters a, HwndSourceParameters b)
		{
			return !a.Equals(b);
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x0014E146 File Offset: 0x0014C746
		public override bool Equals(object obj)
		{
			return obj != null && this.Equals((HwndSourceParameters)obj);
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x0014E15C File Offset: 0x0014C75C
		public bool Equals(HwndSourceParameters obj)
		{
			return this._classStyleBits == obj._classStyleBits && this._styleBits == obj._styleBits && this._extendedStyleBits == obj._extendedStyleBits && this._x == obj._x && this._y == obj._y && this._width == obj._width && this._height == obj._height && this._name == obj._name && this._parent == obj._parent && this._hwndSourceHook == obj._hwndSourceHook && this._adjustSizingForNonClientArea == obj._adjustSizingForNonClientArea && this._hasAssignedSize == obj._hasAssignedSize && this._usesPerPixelOpacity == obj._usesPerPixelOpacity && this._usesPerPixelTransparency == obj._usesPerPixelTransparency;
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x0014E250 File Offset: 0x0014C850
		internal static bool PlatformSupportsTransparentChildWindows
		{
			get
			{
				return HwndSourceParameters._platformSupportsTransparentChildWindows;
			}
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x0014E257 File Offset: 0x0014C857
		internal static void SetPlatformSupportsTransparentChildWindowsForTestingOnly(bool value)
		{
			if (string.Compare(Assembly.GetEntryAssembly().GetName().Name, "drthwndsource", true) == 0)
			{
				HwndSourceParameters._platformSupportsTransparentChildWindows = value;
			}
		}

		// Token: 0x040025FA RID: 9722
		private int _classStyleBits;

		// Token: 0x040025FB RID: 9723
		private int _styleBits;

		// Token: 0x040025FC RID: 9724
		private int _extendedStyleBits;

		// Token: 0x040025FD RID: 9725
		private int _x;

		// Token: 0x040025FE RID: 9726
		private int _y;

		// Token: 0x040025FF RID: 9727
		private int _width;

		// Token: 0x04002600 RID: 9728
		private int _height;

		// Token: 0x04002601 RID: 9729
		private string _name;

		// Token: 0x04002602 RID: 9730
		private IntPtr _parent;

		// Token: 0x04002603 RID: 9731
		private HwndSourceHook _hwndSourceHook;

		// Token: 0x04002604 RID: 9732
		private bool _adjustSizingForNonClientArea;

		// Token: 0x04002605 RID: 9733
		private bool _hasAssignedSize;

		// Token: 0x04002606 RID: 9734
		private bool _usesPerPixelOpacity;

		// Token: 0x04002607 RID: 9735
		private bool _usesPerPixelTransparency;

		// Token: 0x04002608 RID: 9736
		private bool? _treatAsInputRoot;

		// Token: 0x04002609 RID: 9737
		private bool _treatAncestorsAsNonClientArea;

		// Token: 0x0400260A RID: 9738
		private RestoreFocusMode? _restoreFocusMode;

		// Token: 0x0400260B RID: 9739
		private bool? _acquireHwndFocusInMenuMode;

		// Token: 0x0400260C RID: 9740
		private static bool _platformSupportsTransparentChildWindows = Utilities.IsOSWindows8OrNewer;
	}
}
