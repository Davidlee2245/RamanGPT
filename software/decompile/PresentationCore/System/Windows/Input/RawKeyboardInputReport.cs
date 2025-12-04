using System;
using System.ComponentModel;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x020004BB RID: 1211
	internal class RawKeyboardInputReport : InputReport
	{
		// Token: 0x060031B9 RID: 12729 RVA: 0x00131724 File Offset: 0x0012FD24
		public RawKeyboardInputReport(PresentationSource inputSource, InputMode mode, int timestamp, RawKeyboardActions actions, int scanCode, bool isExtendedKey, bool isSystemKey, int virtualKey, IntPtr extraInformation) : base(inputSource, InputType.Keyboard, mode, timestamp)
		{
			if (!RawKeyboardInputReport.IsValidRawKeyboardActions(actions))
			{
				throw new InvalidEnumArgumentException("actions", (int)actions, typeof(RawKeyboardActions));
			}
			this._actions = actions;
			this._scanCode = scanCode;
			this._isExtendedKey = isExtendedKey;
			this._isSystemKey = isSystemKey;
			this._virtualKey = virtualKey;
			this._extraInformation = new SecurityCriticalData<IntPtr>(extraInformation);
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x00131790 File Offset: 0x0012FD90
		public RawKeyboardActions Actions
		{
			get
			{
				return this._actions;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x00131798 File Offset: 0x0012FD98
		public int ScanCode
		{
			get
			{
				return this._scanCode;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x001317A0 File Offset: 0x0012FDA0
		public bool IsExtendedKey
		{
			get
			{
				return this._isExtendedKey;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x001317A8 File Offset: 0x0012FDA8
		public bool IsSystemKey
		{
			get
			{
				return this._isSystemKey;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x001317B0 File Offset: 0x0012FDB0
		public int VirtualKey
		{
			get
			{
				return this._virtualKey;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x001317B8 File Offset: 0x0012FDB8
		public IntPtr ExtraInformation
		{
			get
			{
				return this._extraInformation.Value;
			}
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x001317C5 File Offset: 0x0012FDC5
		internal static bool IsValidRawKeyboardActions(RawKeyboardActions actions)
		{
			return ((RawKeyboardActions.AttributesChanged | RawKeyboardActions.Activate | RawKeyboardActions.Deactivate | RawKeyboardActions.KeyDown | RawKeyboardActions.KeyUp) & actions) == actions && ((RawKeyboardActions.KeyDown | RawKeyboardActions.KeyUp) & actions) != (RawKeyboardActions.KeyDown | RawKeyboardActions.KeyUp) && ((RawKeyboardActions.Deactivate & actions) != actions || RawKeyboardActions.Deactivate == actions);
		}

		// Token: 0x04002063 RID: 8291
		private RawKeyboardActions _actions;

		// Token: 0x04002064 RID: 8292
		private int _scanCode;

		// Token: 0x04002065 RID: 8293
		private bool _isExtendedKey;

		// Token: 0x04002066 RID: 8294
		private bool _isSystemKey;

		// Token: 0x04002067 RID: 8295
		private int _virtualKey;

		// Token: 0x04002068 RID: 8296
		private SecurityCriticalData<IntPtr> _extraInformation;
	}
}
