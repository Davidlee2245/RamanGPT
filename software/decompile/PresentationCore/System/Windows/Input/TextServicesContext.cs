using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000481 RID: 1153
	internal class TextServicesContext
	{
		// Token: 0x06003080 RID: 12416 RVA: 0x0012D3BE File Offset: 0x0012B9BE
		private TextServicesContext()
		{
			new TextServicesContext.TextServicesContextShutDownListener(this, ShutDownEvents.DomainUnload | ShutDownEvents.DispatcherShutdown);
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0012D3D0 File Offset: 0x0012B9D0
		internal void Uninitialize(bool appDomainShutdown)
		{
			if (this._defaultTextStore != null)
			{
				this.StopTransitoryExtension();
				if (this._defaultTextStore.DocumentManager != null)
				{
					this._defaultTextStore.DocumentManager.Pop(UnsafeNativeMethods.PopFlags.TF_POPF_ALL);
					Marshal.ReleaseComObject(this._defaultTextStore.DocumentManager);
					this._defaultTextStore.DocumentManager = null;
				}
				if (!appDomainShutdown)
				{
					InputMethod.Current.DefaultTextStore = null;
				}
				this._defaultTextStore = null;
			}
			if (this._istimactivated)
			{
				if (!appDomainShutdown || Environment.OSVersion.Version.Major >= 6)
				{
					this._threadManager.Value.Deactivate();
				}
				this._istimactivated = false;
			}
			if (this._dimEmpty != null)
			{
				if (this._dimEmpty.Value != null)
				{
					Marshal.ReleaseComObject(this._dimEmpty.Value);
				}
				this._dimEmpty = null;
			}
			if (this._threadManager != null)
			{
				if (this._threadManager.Value != null)
				{
					Marshal.ReleaseComObject(this._threadManager.Value);
				}
				this._threadManager = null;
			}
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x0012D4CC File Offset: 0x0012BACC
		internal bool Keystroke(int wParam, int lParam, TextServicesContext.KeyOp op)
		{
			if (this._threadManager == null || this._threadManager.Value == null)
			{
				return false;
			}
			UnsafeNativeMethods.ITfKeystrokeMgr tfKeystrokeMgr = this._threadManager.Value as UnsafeNativeMethods.ITfKeystrokeMgr;
			bool result;
			switch (op)
			{
			case TextServicesContext.KeyOp.TestUp:
				tfKeystrokeMgr.TestKeyUp(wParam, lParam, out result);
				break;
			case TextServicesContext.KeyOp.TestDown:
				tfKeystrokeMgr.TestKeyDown(wParam, lParam, out result);
				break;
			case TextServicesContext.KeyOp.Up:
				tfKeystrokeMgr.KeyUp(wParam, lParam, out result);
				break;
			case TextServicesContext.KeyOp.Down:
				tfKeystrokeMgr.KeyDown(wParam, lParam, out result);
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x0012D54C File Offset: 0x0012BB4C
		internal void RegisterTextStore(DefaultTextStore defaultTextStore)
		{
			this._defaultTextStore = defaultTextStore;
			UnsafeNativeMethods.ITfThreadMgr threadManager = this.ThreadManager;
			if (threadManager != null)
			{
				int editCookie = -1;
				if (!this._istimactivated)
				{
					int value;
					threadManager.Activate(out value);
					this._clientId = new SecurityCriticalData<int>(value);
					this._istimactivated = true;
				}
				UnsafeNativeMethods.ITfDocumentMgr tfDocumentMgr;
				threadManager.CreateDocumentMgr(out tfDocumentMgr);
				UnsafeNativeMethods.ITfContext tfContext;
				tfDocumentMgr.CreateContext(this._clientId.Value, (UnsafeNativeMethods.CreateContextFlags)0, this._defaultTextStore, out tfContext, out editCookie);
				tfDocumentMgr.Push(tfContext);
				Marshal.ReleaseComObject(tfContext);
				this._defaultTextStore.DocumentManager = tfDocumentMgr;
				this._defaultTextStore.EditCookie = editCookie;
				this.StartTransitoryExtension();
			}
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x0012D5E0 File Offset: 0x0012BBE0
		internal void SetFocusOnDefaultTextStore()
		{
			this.SetFocusOnDim(DefaultTextStore.Current.DocumentManager);
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x0012D5F2 File Offset: 0x0012BBF2
		internal void SetFocusOnEmptyDim()
		{
			this.SetFocusOnDim(this.EmptyDocumentManager);
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0012D600 File Offset: 0x0012BC00
		internal static TextServicesContext DispatcherCurrent
		{
			get
			{
				if (InputMethod.Current.TextServicesContext == null)
				{
					InputMethod.Current.TextServicesContext = new TextServicesContext();
				}
				return InputMethod.Current.TextServicesContext;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06003087 RID: 12423 RVA: 0x0012D627 File Offset: 0x0012BC27
		internal UnsafeNativeMethods.ITfThreadMgr ThreadManager
		{
			get
			{
				if (this._threadManager == null)
				{
					this._threadManager = new SecurityCriticalDataClass<UnsafeNativeMethods.ITfThreadMgr>(TextServicesLoader.Load());
				}
				return this._threadManager.Value;
			}
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x0012D64C File Offset: 0x0012BC4C
		private void SetFocusOnDim(UnsafeNativeMethods.ITfDocumentMgr dim)
		{
			UnsafeNativeMethods.ITfThreadMgr threadManager = this.ThreadManager;
			if (threadManager != null)
			{
				threadManager.SetFocus(dim);
			}
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x0012D66C File Offset: 0x0012BC6C
		private void StartTransitoryExtension()
		{
			UnsafeNativeMethods.ITfCompartmentMgr tfCompartmentMgr = this._defaultTextStore.DocumentManager as UnsafeNativeMethods.ITfCompartmentMgr;
			Guid guid = UnsafeNativeMethods.GUID_COMPARTMENT_TRANSITORYEXTENSION;
			UnsafeNativeMethods.ITfCompartment tfCompartment;
			tfCompartmentMgr.GetCompartment(ref guid, out tfCompartment);
			object obj = 1;
			tfCompartment.SetValue(0, ref obj);
			guid = UnsafeNativeMethods.IID_ITfTransitoryExtensionSink;
			UnsafeNativeMethods.ITfSource tfSource = this._defaultTextStore.DocumentManager as UnsafeNativeMethods.ITfSource;
			if (tfSource != null)
			{
				int transitoryExtensionSinkCookie;
				tfSource.AdviseSink(ref guid, this._defaultTextStore, out transitoryExtensionSinkCookie);
				this._defaultTextStore.TransitoryExtensionSinkCookie = transitoryExtensionSinkCookie;
			}
			Marshal.ReleaseComObject(tfCompartment);
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x0012D6E8 File Offset: 0x0012BCE8
		private void StopTransitoryExtension()
		{
			if (this._defaultTextStore.TransitoryExtensionSinkCookie != -1)
			{
				UnsafeNativeMethods.ITfSource tfSource = this._defaultTextStore.DocumentManager as UnsafeNativeMethods.ITfSource;
				if (tfSource != null)
				{
					tfSource.UnadviseSink(this._defaultTextStore.TransitoryExtensionSinkCookie);
				}
				this._defaultTextStore.TransitoryExtensionSinkCookie = -1;
			}
			UnsafeNativeMethods.ITfCompartmentMgr tfCompartmentMgr = this._defaultTextStore.DocumentManager as UnsafeNativeMethods.ITfCompartmentMgr;
			if (tfCompartmentMgr != null)
			{
				Guid guid_COMPARTMENT_TRANSITORYEXTENSION = UnsafeNativeMethods.GUID_COMPARTMENT_TRANSITORYEXTENSION;
				UnsafeNativeMethods.ITfCompartment tfCompartment;
				tfCompartmentMgr.GetCompartment(ref guid_COMPARTMENT_TRANSITORYEXTENSION, out tfCompartment);
				if (tfCompartment != null)
				{
					object obj = 0;
					tfCompartment.SetValue(0, ref obj);
					Marshal.ReleaseComObject(tfCompartment);
				}
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x0012D778 File Offset: 0x0012BD78
		private UnsafeNativeMethods.ITfDocumentMgr EmptyDocumentManager
		{
			get
			{
				if (this._dimEmpty == null)
				{
					UnsafeNativeMethods.ITfThreadMgr threadManager = this.ThreadManager;
					if (threadManager == null)
					{
						return null;
					}
					UnsafeNativeMethods.ITfDocumentMgr value;
					threadManager.CreateDocumentMgr(out value);
					this._dimEmpty = new SecurityCriticalDataClass<UnsafeNativeMethods.ITfDocumentMgr>(value);
				}
				return this._dimEmpty.Value;
			}
		}

		// Token: 0x04001F82 RID: 8066
		private DefaultTextStore _defaultTextStore;

		// Token: 0x04001F83 RID: 8067
		private bool _istimactivated;

		// Token: 0x04001F84 RID: 8068
		private SecurityCriticalDataClass<UnsafeNativeMethods.ITfThreadMgr> _threadManager;

		// Token: 0x04001F85 RID: 8069
		private SecurityCriticalData<int> _clientId;

		// Token: 0x04001F86 RID: 8070
		private SecurityCriticalDataClass<UnsafeNativeMethods.ITfDocumentMgr> _dimEmpty;

		// Token: 0x020004D6 RID: 1238
		internal enum KeyOp
		{
			// Token: 0x04002105 RID: 8453
			TestUp,
			// Token: 0x04002106 RID: 8454
			TestDown,
			// Token: 0x04002107 RID: 8455
			Up,
			// Token: 0x04002108 RID: 8456
			Down
		}

		// Token: 0x020004D7 RID: 1239
		private sealed class TextServicesContextShutDownListener : ShutDownListener
		{
			// Token: 0x060032BD RID: 12989 RVA: 0x0013427E File Offset: 0x0013287E
			public TextServicesContextShutDownListener(TextServicesContext target, ShutDownEvents events) : base(target, events)
			{
			}

			// Token: 0x060032BE RID: 12990 RVA: 0x00134288 File Offset: 0x00132888
			internal override void OnShutDown(object target, object sender, EventArgs e)
			{
				((TextServicesContext)target).Uninitialize(!(sender is Dispatcher));
			}
		}
	}
}
