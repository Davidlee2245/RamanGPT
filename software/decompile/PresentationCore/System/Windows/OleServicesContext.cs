using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Windows.Input;
using System.Windows.Threading;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x02000420 RID: 1056
	internal class OleServicesContext
	{
		// Token: 0x06002CFD RID: 11517 RVA: 0x001221D2 File Offset: 0x001207D2
		private OleServicesContext()
		{
			this.SetDispatcherThread();
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x001221E0 File Offset: 0x001207E0
		internal static OleServicesContext CurrentOleServicesContext
		{
			get
			{
				OleServicesContext oleServicesContext = (OleServicesContext)Thread.GetData(OleServicesContext._threadDataSlot);
				if (oleServicesContext == null)
				{
					oleServicesContext = new OleServicesContext();
					Thread.SetData(OleServicesContext._threadDataSlot, oleServicesContext);
				}
				return oleServicesContext;
			}
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x00122212 File Offset: 0x00120812
		internal int OleSetClipboard(IDataObject dataObject)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.OleSetClipboard(dataObject);
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x00122236 File Offset: 0x00120836
		internal int OleGetClipboard(ref IDataObject dataObject)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.OleGetClipboard(ref dataObject);
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x0012225A File Offset: 0x0012085A
		internal int OleFlushClipboard()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.OleFlushClipboard();
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x0012227D File Offset: 0x0012087D
		internal int OleIsCurrentClipboard(IDataObject dataObject)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.OleIsCurrentClipboard(dataObject);
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x001222A4 File Offset: 0x001208A4
		internal void OleDoDragDrop(IDataObject dataObject, UnsafeNativeMethods.IOleDropSource dropSource, int allowedEffects, int[] finalEffect)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			InputManager inputManager = (InputManager)Dispatcher.CurrentDispatcher.InputManager;
			if (inputManager != null)
			{
				inputManager.InDragDrop = true;
			}
			try
			{
				UnsafeNativeMethods.DoDragDrop(dataObject, dropSource, allowedEffects, finalEffect);
			}
			finally
			{
				if (inputManager != null)
				{
					inputManager.InDragDrop = false;
				}
			}
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x00122310 File Offset: 0x00120910
		internal int OleRegisterDragDrop(HandleRef windowHandle, UnsafeNativeMethods.IOleDropTarget dropTarget)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.RegisterDragDrop(windowHandle, dropTarget);
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x00122335 File Offset: 0x00120935
		internal int OleRevokeDragDrop(HandleRef windowHandle)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			return UnsafeNativeMethods.RevokeDragDrop(windowHandle);
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x0012235C File Offset: 0x0012095C
		private void SetDispatcherThread()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			int num = this.OleInitialize();
			if (!NativeMethods.Succeeded(num))
			{
				throw new SystemException(SR.Get("OleServicesContext_oleInitializeFailure", new object[]
				{
					num
				}));
			}
			Dispatcher.CurrentDispatcher.ShutdownFinished += this.OnDispatcherShutdown;
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x001223C9 File Offset: 0x001209C9
		private void OnDispatcherShutdown(object sender, EventArgs args)
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.Get("OleServicesContext_ThreadMustBeSTA"));
			}
			this.OleUninitialize();
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x001223EE File Offset: 0x001209EE
		private int OleInitialize()
		{
			return UnsafeNativeMethods.OleInitialize();
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x001223F5 File Offset: 0x001209F5
		private int OleUninitialize()
		{
			return UnsafeNativeMethods.OleUninitialize();
		}

		// Token: 0x04001E38 RID: 7736
		private static readonly LocalDataStoreSlot _threadDataSlot = Thread.AllocateDataSlot();
	}
}
