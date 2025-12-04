using System;
using System.Runtime.InteropServices;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000480 RID: 1152
	internal class DefaultTextStoreTextComposition : TextComposition
	{
		// Token: 0x0600307C RID: 12412 RVA: 0x0012D316 File Offset: 0x0012B916
		internal DefaultTextStoreTextComposition(InputManager inputManager, IInputElement source, string text, TextCompositionAutoComplete autoComplete) : base(inputManager, source, text, autoComplete)
		{
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x0012D324 File Offset: 0x0012B924
		public override void Complete()
		{
			UnsafeNativeMethods.ITfContext transitoryContext = this.GetTransitoryContext();
			UnsafeNativeMethods.ITfContextOwnerCompositionServices tfContextOwnerCompositionServices = transitoryContext as UnsafeNativeMethods.ITfContextOwnerCompositionServices;
			UnsafeNativeMethods.ITfCompositionView composition = this.GetComposition(transitoryContext);
			if (composition != null)
			{
				tfContextOwnerCompositionServices.TerminateComposition(composition);
				Marshal.ReleaseComObject(composition);
			}
			Marshal.ReleaseComObject(transitoryContext);
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x0012D360 File Offset: 0x0012B960
		private UnsafeNativeMethods.ITfContext GetTransitoryContext()
		{
			UnsafeNativeMethods.ITfDocumentMgr transitoryDocumentManager = DefaultTextStore.Current.TransitoryDocumentManager;
			UnsafeNativeMethods.ITfContext result;
			transitoryDocumentManager.GetBase(out result);
			Marshal.ReleaseComObject(transitoryDocumentManager);
			return result;
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x0012D388 File Offset: 0x0012B988
		private UnsafeNativeMethods.ITfCompositionView GetComposition(UnsafeNativeMethods.ITfContext context)
		{
			UnsafeNativeMethods.ITfCompositionView[] array = new UnsafeNativeMethods.ITfCompositionView[1];
			UnsafeNativeMethods.IEnumITfCompositionView enumITfCompositionView;
			((UnsafeNativeMethods.ITfContextComposition)context).EnumCompositions(out enumITfCompositionView);
			int num;
			enumITfCompositionView.Next(1, array, out num);
			Marshal.ReleaseComObject(enumITfCompositionView);
			return array[0];
		}
	}
}
