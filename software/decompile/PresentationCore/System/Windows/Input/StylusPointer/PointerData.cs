using System;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x02000537 RID: 1335
	internal class PointerData
	{
		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x001436A3 File Offset: 0x00141CA3
		// (set) Token: 0x06003658 RID: 13912 RVA: 0x001436AB File Offset: 0x00141CAB
		internal bool IsValid { get; private set; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x001436B4 File Offset: 0x00141CB4
		internal UnsafeNativeMethods.POINTER_INFO Info
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x001436BC File Offset: 0x00141CBC
		internal UnsafeNativeMethods.POINTER_TOUCH_INFO TouchInfo
		{
			get
			{
				return this._touchInfo;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x001436C4 File Offset: 0x00141CC4
		internal UnsafeNativeMethods.POINTER_PEN_INFO PenInfo
		{
			get
			{
				return this._penInfo;
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x0600365C RID: 13916 RVA: 0x001436CC File Offset: 0x00141CCC
		internal UnsafeNativeMethods.POINTER_INFO[] History
		{
			get
			{
				return this._history;
			}
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x001436D4 File Offset: 0x00141CD4
		internal PointerData(uint pointerId)
		{
			if (this.IsValid = UnsafeNativeMethods.GetPointerInfo(pointerId, ref this._info))
			{
				this._history = new UnsafeNativeMethods.POINTER_INFO[this._info.historyCount];
				if (!UnsafeNativeMethods.GetPointerInfoHistory(pointerId, ref this._info.historyCount, this._history))
				{
					this._history = Array.Empty<UnsafeNativeMethods.POINTER_INFO>();
				}
				UnsafeNativeMethods.POINTER_INPUT_TYPE pointerType = this._info.pointerType;
				if (pointerType == UnsafeNativeMethods.POINTER_INPUT_TYPE.PT_TOUCH)
				{
					this.IsValid &= UnsafeNativeMethods.GetPointerTouchInfo(pointerId, ref this._touchInfo);
					return;
				}
				if (pointerType == UnsafeNativeMethods.POINTER_INPUT_TYPE.PT_PEN)
				{
					this.IsValid &= UnsafeNativeMethods.GetPointerPenInfo(pointerId, ref this._penInfo);
					return;
				}
				this.IsValid = false;
			}
		}

		// Token: 0x04002369 RID: 9065
		private UnsafeNativeMethods.POINTER_INFO _info;

		// Token: 0x0400236A RID: 9066
		private UnsafeNativeMethods.POINTER_TOUCH_INFO _touchInfo;

		// Token: 0x0400236B RID: 9067
		private UnsafeNativeMethods.POINTER_PEN_INFO _penInfo;

		// Token: 0x0400236C RID: 9068
		private UnsafeNativeMethods.POINTER_INFO[] _history;
	}
}
