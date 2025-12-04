using System;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004A7 RID: 1191
	internal class TextServicesCompartment
	{
		// Token: 0x06003178 RID: 12664 RVA: 0x00130D69 File Offset: 0x0012F369
		internal TextServicesCompartment(Guid guid, UnsafeNativeMethods.ITfCompartmentMgr compartmentmgr)
		{
			this._guid = guid;
			this._compartmentmgr = new SecurityCriticalData<UnsafeNativeMethods.ITfCompartmentMgr>(compartmentmgr);
			this._cookie = -1;
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x00130D8C File Offset: 0x0012F38C
		internal void AdviseNotifySink(UnsafeNativeMethods.ITfCompartmentEventSink sink)
		{
			UnsafeNativeMethods.ITfCompartment itfCompartment = this.GetITfCompartment();
			if (itfCompartment == null)
			{
				return;
			}
			UnsafeNativeMethods.ITfSource tfSource = itfCompartment as UnsafeNativeMethods.ITfSource;
			Guid iid_ITfCompartmentEventSink = UnsafeNativeMethods.IID_ITfCompartmentEventSink;
			tfSource.AdviseSink(ref iid_ITfCompartmentEventSink, sink, out this._cookie);
			Marshal.ReleaseComObject(itfCompartment);
			Marshal.ReleaseComObject(tfSource);
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x00130DCC File Offset: 0x0012F3CC
		internal void UnadviseNotifySink()
		{
			UnsafeNativeMethods.ITfCompartment itfCompartment = this.GetITfCompartment();
			if (itfCompartment == null)
			{
				return;
			}
			UnsafeNativeMethods.ITfSource tfSource = itfCompartment as UnsafeNativeMethods.ITfSource;
			tfSource.UnadviseSink(this._cookie);
			this._cookie = -1;
			Marshal.ReleaseComObject(itfCompartment);
			Marshal.ReleaseComObject(tfSource);
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x00130E0C File Offset: 0x0012F40C
		internal UnsafeNativeMethods.ITfCompartment GetITfCompartment()
		{
			UnsafeNativeMethods.ITfCompartment result;
			this._compartmentmgr.Value.GetCompartment(ref this._guid, out result);
			return result;
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600317C RID: 12668 RVA: 0x00130E38 File Offset: 0x0012F438
		// (set) Token: 0x0600317D RID: 12669 RVA: 0x00130E5C File Offset: 0x0012F45C
		internal bool BooleanValue
		{
			get
			{
				object value = this.Value;
				return value != null && (int)value != 0;
			}
			set
			{
				this.Value = (value ? 1 : 0);
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600317E RID: 12670 RVA: 0x00130E70 File Offset: 0x0012F470
		// (set) Token: 0x0600317F RID: 12671 RVA: 0x00130E8F File Offset: 0x0012F48F
		internal int IntValue
		{
			get
			{
				object value = this.Value;
				if (value == null)
				{
					return 0;
				}
				return (int)value;
			}
			set
			{
				this.Value = value;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06003180 RID: 12672 RVA: 0x00130EA0 File Offset: 0x0012F4A0
		// (set) Token: 0x06003181 RID: 12673 RVA: 0x00130ECC File Offset: 0x0012F4CC
		internal object Value
		{
			get
			{
				UnsafeNativeMethods.ITfCompartment itfCompartment = this.GetITfCompartment();
				if (itfCompartment == null)
				{
					return null;
				}
				object result;
				itfCompartment.GetValue(out result);
				Marshal.ReleaseComObject(itfCompartment);
				return result;
			}
			set
			{
				UnsafeNativeMethods.ITfCompartment itfCompartment = this.GetITfCompartment();
				if (itfCompartment == null)
				{
					return;
				}
				itfCompartment.SetValue(0, ref value);
				Marshal.ReleaseComObject(itfCompartment);
			}
		}

		// Token: 0x04001FFD RID: 8189
		private readonly SecurityCriticalData<UnsafeNativeMethods.ITfCompartmentMgr> _compartmentmgr;

		// Token: 0x04001FFE RID: 8190
		private Guid _guid;

		// Token: 0x04001FFF RID: 8191
		private int _cookie;
	}
}
