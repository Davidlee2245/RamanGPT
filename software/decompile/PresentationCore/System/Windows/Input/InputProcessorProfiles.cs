using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000494 RID: 1172
	internal class InputProcessorProfiles
	{
		// Token: 0x06003137 RID: 12599 RVA: 0x001306AB File Offset: 0x0012ECAB
		internal InputProcessorProfiles()
		{
			this._ipp.Value = null;
			this._cookie = -1;
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x001306C6 File Offset: 0x0012ECC6
		internal bool Initialize(object o)
		{
			this._ipp.Value = InputProcessorProfilesLoader.Load();
			if (this._ipp.Value == null)
			{
				return false;
			}
			this.AdviseNotifySink(o);
			return true;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x001306EF File Offset: 0x0012ECEF
		internal void Uninitialize()
		{
			this.UnadviseNotifySink();
			Marshal.ReleaseComObject(this._ipp.Value);
			this._ipp.Value = null;
		}

		// Token: 0x17000975 RID: 2421
		// (set) Token: 0x0600313A RID: 12602 RVA: 0x00130714 File Offset: 0x0012ED14
		internal short CurrentInputLanguage
		{
			set
			{
				if (this._ipp.Value != null && this._ipp.Value.ChangeCurrentLanguage(value) != 0)
				{
					int keyboardLayoutList = SafeNativeMethods.GetKeyboardLayoutList(0, null);
					if (keyboardLayoutList > 1)
					{
						IntPtr[] array = new IntPtr[keyboardLayoutList];
						keyboardLayoutList = SafeNativeMethods.GetKeyboardLayoutList(keyboardLayoutList, array);
						int num = 0;
						while (num < array.Length && num < keyboardLayoutList)
						{
							if (value == (short)((int)array[num]))
							{
								SafeNativeMethods.ActivateKeyboardLayout(new HandleRef(this, array[num]), 0);
								return;
							}
							num++;
						}
					}
				}
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x00130790 File Offset: 0x0012ED90
		internal ArrayList InputLanguageList
		{
			get
			{
				IntPtr intPtr;
				int num;
				this._ipp.Value.GetLanguageList(out intPtr, out num);
				ArrayList arrayList = new ArrayList();
				int num2 = Marshal.SizeOf(typeof(short));
				for (int i = 0; i < num; i++)
				{
					short culture = (short)Marshal.PtrToStructure((IntPtr)((long)intPtr + (long)(num2 * i)), typeof(short));
					arrayList.Add(new CultureInfo((int)culture));
				}
				Marshal.FreeCoTaskMem(intPtr);
				return arrayList;
			}
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x00130814 File Offset: 0x0012EE14
		private void AdviseNotifySink(object o)
		{
			UnsafeNativeMethods.ITfSource tfSource = this._ipp.Value as UnsafeNativeMethods.ITfSource;
			Guid iid_ITfLanguageProfileNotifySink = UnsafeNativeMethods.IID_ITfLanguageProfileNotifySink;
			tfSource.AdviseSink(ref iid_ITfLanguageProfileNotifySink, o, out this._cookie);
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x00130845 File Offset: 0x0012EE45
		private void UnadviseNotifySink()
		{
			(this._ipp.Value as UnsafeNativeMethods.ITfSource).UnadviseSink(this._cookie);
			this._cookie = -1;
		}

		// Token: 0x04001FCB RID: 8139
		private SecurityCriticalDataForSet<UnsafeNativeMethods.ITfInputProcessorProfiles> _ipp;

		// Token: 0x04001FCC RID: 8140
		private int _cookie;
	}
}
