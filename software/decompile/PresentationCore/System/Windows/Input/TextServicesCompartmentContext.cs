using System;
using System.Collections;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004A5 RID: 1189
	internal class TextServicesCompartmentContext
	{
		// Token: 0x0600316C RID: 12652 RVA: 0x00084533 File Offset: 0x00082B33
		private TextServicesCompartmentContext()
		{
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x00130B60 File Offset: 0x0012F160
		internal TextServicesCompartment GetCompartment(InputMethodStateType statetype)
		{
			for (int i = 0; i < InputMethodEventTypeInfo.InfoList.Length; i++)
			{
				InputMethodEventTypeInfo inputMethodEventTypeInfo = InputMethodEventTypeInfo.InfoList[i];
				if (inputMethodEventTypeInfo.Type == statetype)
				{
					if (inputMethodEventTypeInfo.Scope == CompartmentScope.Thread)
					{
						return this.GetThreadCompartment(inputMethodEventTypeInfo.Guid);
					}
					if (inputMethodEventTypeInfo.Scope == CompartmentScope.Global)
					{
						return this.GetGlobalCompartment(inputMethodEventTypeInfo.Guid);
					}
				}
			}
			return null;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x00130BC0 File Offset: 0x0012F1C0
		internal TextServicesCompartment GetThreadCompartment(Guid guid)
		{
			if (!TextServicesLoader.ServicesInstalled || TextServicesContext.DispatcherCurrent == null)
			{
				return null;
			}
			UnsafeNativeMethods.ITfThreadMgr threadManager = TextServicesContext.DispatcherCurrent.ThreadManager;
			if (threadManager == null)
			{
				return null;
			}
			if (this._compartmentTable == null)
			{
				this._compartmentTable = new Hashtable();
			}
			TextServicesCompartment textServicesCompartment = this._compartmentTable[guid] as TextServicesCompartment;
			if (textServicesCompartment == null)
			{
				textServicesCompartment = new TextServicesCompartment(guid, threadManager as UnsafeNativeMethods.ITfCompartmentMgr);
				this._compartmentTable[guid] = textServicesCompartment;
			}
			return textServicesCompartment;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x00130C3C File Offset: 0x0012F23C
		internal TextServicesCompartment GetGlobalCompartment(Guid guid)
		{
			if (!TextServicesLoader.ServicesInstalled || TextServicesContext.DispatcherCurrent == null)
			{
				return null;
			}
			if (this._globalcompartmentTable == null)
			{
				this._globalcompartmentTable = new Hashtable();
			}
			if (this._globalcompartmentmanager == null)
			{
				UnsafeNativeMethods.ITfThreadMgr threadManager = TextServicesContext.DispatcherCurrent.ThreadManager;
				if (threadManager == null)
				{
					return null;
				}
				threadManager.GetGlobalCompartment(out this._globalcompartmentmanager);
			}
			TextServicesCompartment textServicesCompartment = this._globalcompartmentTable[guid] as TextServicesCompartment;
			if (textServicesCompartment == null)
			{
				textServicesCompartment = new TextServicesCompartment(guid, this._globalcompartmentmanager);
				this._globalcompartmentTable[guid] = textServicesCompartment;
			}
			return textServicesCompartment;
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06003170 RID: 12656 RVA: 0x00130CCC File Offset: 0x0012F2CC
		internal static TextServicesCompartmentContext Current
		{
			get
			{
				if (InputMethod.Current.TextServicesCompartmentContext == null)
				{
					InputMethod.Current.TextServicesCompartmentContext = new TextServicesCompartmentContext();
				}
				return InputMethod.Current.TextServicesCompartmentContext;
			}
		}

		// Token: 0x04001FF6 RID: 8182
		private Hashtable _compartmentTable;

		// Token: 0x04001FF7 RID: 8183
		private Hashtable _globalcompartmentTable;

		// Token: 0x04001FF8 RID: 8184
		private UnsafeNativeMethods.ITfCompartmentMgr _globalcompartmentmanager;
	}
}
