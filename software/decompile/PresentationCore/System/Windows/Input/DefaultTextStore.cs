using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x0200047F RID: 1151
	internal class DefaultTextStore : UnsafeNativeMethods.ITfContextOwner, UnsafeNativeMethods.ITfContextOwnerCompositionSink, UnsafeNativeMethods.ITfTransitoryExtensionSink
	{
		// Token: 0x06003068 RID: 12392 RVA: 0x0012D0BF File Offset: 0x0012B6BF
		internal DefaultTextStore(Dispatcher dispatcher)
		{
			this._dispatcher = dispatcher;
			this._editCookie = -1;
			this._transitoryExtensionSinkCookie = -1;
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x0012D0DC File Offset: 0x0012B6DC
		public void GetACPFromPoint(ref UnsafeNativeMethods.POINT point, UnsafeNativeMethods.GetPositionFromPointFlags flags, out int position)
		{
			position = 0;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x0012D0E1 File Offset: 0x0012B6E1
		public void GetTextExt(int start, int end, out UnsafeNativeMethods.RECT rect, out bool clipped)
		{
			rect = default(UnsafeNativeMethods.RECT);
			clipped = false;
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x0012D0EE File Offset: 0x0012B6EE
		public void GetScreenExt(out UnsafeNativeMethods.RECT rect)
		{
			rect = default(UnsafeNativeMethods.RECT);
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x0012D0F7 File Offset: 0x0012B6F7
		public void GetStatus(out UnsafeNativeMethods.TS_STATUS status)
		{
			status = default(UnsafeNativeMethods.TS_STATUS);
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x0012D100 File Offset: 0x0012B700
		public void GetWnd(out IntPtr hwnd)
		{
			hwnd = IntPtr.Zero;
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x0012D109 File Offset: 0x0012B709
		public void GetValue(ref Guid guidAttribute, out object varValue)
		{
			varValue = null;
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x0012D10E File Offset: 0x0012B70E
		public void OnStartComposition(UnsafeNativeMethods.ITfCompositionView view, out bool ok)
		{
			ok = true;
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x00087B63 File Offset: 0x00086163
		public void OnUpdateComposition(UnsafeNativeMethods.ITfCompositionView view, UnsafeNativeMethods.ITfRange rangeNew)
		{
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x00087B63 File Offset: 0x00086163
		public void OnEndComposition(UnsafeNativeMethods.ITfCompositionView view)
		{
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x0012D114 File Offset: 0x0012B714
		public void OnTransitoryExtensionUpdated(UnsafeNativeMethods.ITfContext context, int ecReadOnly, UnsafeNativeMethods.ITfRange rangeResult, UnsafeNativeMethods.ITfRange rangeComposition, out bool fDeleteResultRange)
		{
			fDeleteResultRange = true;
			TextCompositionManager textCompositionManager = InputManager.Current.PrimaryKeyboardDevice.TextCompositionManager;
			if (rangeResult != null)
			{
				string text = this.StringFromITfRange(rangeResult, ecReadOnly);
				if (text.Length > 0)
				{
					if (this._composition == null)
					{
						this._composition = new DefaultTextStoreTextComposition(InputManager.Current, Keyboard.FocusedElement, text, TextCompositionAutoComplete.On);
						TextCompositionManager.StartComposition(this._composition);
						this._composition = null;
					}
					else
					{
						this._composition.SetCompositionText("");
						this._composition.SetText(text);
						TextCompositionManager.CompleteComposition(this._composition);
						this._composition = null;
					}
				}
			}
			if (rangeComposition != null)
			{
				string text2 = this.StringFromITfRange(rangeComposition, ecReadOnly);
				if (text2.Length > 0)
				{
					if (this._composition == null)
					{
						this._composition = new DefaultTextStoreTextComposition(InputManager.Current, Keyboard.FocusedElement, "", TextCompositionAutoComplete.Off);
						this._composition.SetCompositionText(text2);
						TextCompositionManager.StartComposition(this._composition);
						return;
					}
					this._composition.SetCompositionText(text2);
					this._composition.SetText("");
					TextCompositionManager.UpdateComposition(this._composition);
				}
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x0012D228 File Offset: 0x0012B828
		internal static DefaultTextStore Current
		{
			get
			{
				DefaultTextStore defaultTextStore = InputMethod.Current.DefaultTextStore;
				if (defaultTextStore == null)
				{
					defaultTextStore = new DefaultTextStore(Dispatcher.CurrentDispatcher);
					InputMethod.Current.DefaultTextStore = defaultTextStore;
					defaultTextStore.Register();
				}
				return defaultTextStore;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x0012D260 File Offset: 0x0012B860
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x0012D26D File Offset: 0x0012B86D
		internal UnsafeNativeMethods.ITfDocumentMgr DocumentManager
		{
			get
			{
				return this._doc.Value;
			}
			set
			{
				this._doc = new SecurityCriticalData<UnsafeNativeMethods.ITfDocumentMgr>(value);
			}
		}

		// Token: 0x17000948 RID: 2376
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x0012D27B File Offset: 0x0012B87B
		internal int EditCookie
		{
			set
			{
				this._editCookie = value;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x0012D284 File Offset: 0x0012B884
		// (set) Token: 0x06003078 RID: 12408 RVA: 0x0012D28C File Offset: 0x0012B88C
		internal int TransitoryExtensionSinkCookie
		{
			get
			{
				return this._transitoryExtensionSinkCookie;
			}
			set
			{
				this._transitoryExtensionSinkCookie = value;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x0012D298 File Offset: 0x0012B898
		internal UnsafeNativeMethods.ITfDocumentMgr TransitoryDocumentManager
		{
			get
			{
				UnsafeNativeMethods.ITfCompartmentMgr tfCompartmentMgr = (UnsafeNativeMethods.ITfCompartmentMgr)this.DocumentManager;
				Guid guid_COMPARTMENT_TRANSITORYEXTENSION_DOCUMENTMANAGER = UnsafeNativeMethods.GUID_COMPARTMENT_TRANSITORYEXTENSION_DOCUMENTMANAGER;
				UnsafeNativeMethods.ITfCompartment tfCompartment;
				tfCompartmentMgr.GetCompartment(ref guid_COMPARTMENT_TRANSITORYEXTENSION_DOCUMENTMANAGER, out tfCompartment);
				object obj;
				tfCompartment.GetValue(out obj);
				UnsafeNativeMethods.ITfDocumentMgr result = obj as UnsafeNativeMethods.ITfDocumentMgr;
				Marshal.ReleaseComObject(tfCompartment);
				return result;
			}
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x0012D2D4 File Offset: 0x0012B8D4
		private string StringFromITfRange(UnsafeNativeMethods.ITfRange range, int ecReadOnly)
		{
			UnsafeNativeMethods.ITfRangeACP tfRangeACP = (UnsafeNativeMethods.ITfRangeACP)range;
			int num;
			int num2;
			tfRangeACP.GetExtent(out num, out num2);
			char[] array = new char[num2];
			int num3;
			tfRangeACP.GetText(ecReadOnly, 0, array, num2, out num3);
			return new string(array);
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x0012D309 File Offset: 0x0012B909
		private void Register()
		{
			TextServicesContext.DispatcherCurrent.RegisterTextStore(this);
		}

		// Token: 0x04001F7D RID: 8061
		private readonly Dispatcher _dispatcher;

		// Token: 0x04001F7E RID: 8062
		private TextComposition _composition;

		// Token: 0x04001F7F RID: 8063
		private SecurityCriticalData<UnsafeNativeMethods.ITfDocumentMgr> _doc;

		// Token: 0x04001F80 RID: 8064
		private int _editCookie;

		// Token: 0x04001F81 RID: 8065
		private int _transitoryExtensionSinkCookie;
	}
}
