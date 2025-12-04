using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004A4 RID: 1188
	internal class TextServicesCompartmentEventSink : UnsafeNativeMethods.ITfCompartmentEventSink
	{
		// Token: 0x0600316A RID: 12650 RVA: 0x00130B42 File Offset: 0x0012F142
		internal TextServicesCompartmentEventSink(InputMethod inputmethod)
		{
			this._inputmethod = inputmethod;
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x00130B51 File Offset: 0x0012F151
		public void OnChange(ref Guid rguid)
		{
			this._inputmethod.OnChange(ref rguid);
		}

		// Token: 0x04001FF5 RID: 8181
		private InputMethod _inputmethod;
	}
}
