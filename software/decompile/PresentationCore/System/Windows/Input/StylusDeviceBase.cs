using System;
using System.Windows.Input.StylusPlugIns;
using System.Windows.Threading;

namespace System.Windows.Input
{
	// Token: 0x020004CD RID: 1229
	internal abstract class StylusDeviceBase : DispatcherObject, IDisposable
	{
		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x001340AE File Offset: 0x001326AE
		// (set) Token: 0x06003289 RID: 12937 RVA: 0x001340B6 File Offset: 0x001326B6
		internal StylusDevice StylusDevice { get; private set; }

		// Token: 0x0600328A RID: 12938 RVA: 0x00132D77 File Offset: 0x00131377
		internal T As<T>() where T : StylusDeviceBase
		{
			return this as T;
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x001340BF File Offset: 0x001326BF
		protected StylusDeviceBase()
		{
			this.StylusDevice = new StylusDevice(this);
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x001340D3 File Offset: 0x001326D3
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600328D RID: 12941
		protected abstract void Dispose(bool disposing);

		// Token: 0x0600328E RID: 12942 RVA: 0x001340E4 File Offset: 0x001326E4
		~StylusDeviceBase()
		{
			this.Dispose(false);
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600328F RID: 12943
		internal abstract IInputElement Target { get; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06003290 RID: 12944
		internal abstract PresentationSource ActiveSource { get; }

		// Token: 0x06003291 RID: 12945
		internal abstract void UpdateEventStylusPoints(RawStylusInputReport report, bool resetIfNoOverride);

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06003292 RID: 12946
		internal abstract PresentationSource CriticalActiveSource { get; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003293 RID: 12947
		internal abstract StylusPoint RawStylusPoint { get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06003294 RID: 12948
		internal abstract bool IsValid { get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003295 RID: 12949
		internal abstract IInputElement DirectlyOver { get; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003296 RID: 12950
		internal abstract IInputElement Captured { get; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06003297 RID: 12951
		internal abstract CaptureMode CapturedMode { get; }

		// Token: 0x06003298 RID: 12952
		internal abstract bool Capture(IInputElement element, CaptureMode captureMode);

		// Token: 0x06003299 RID: 12953
		internal abstract bool Capture(IInputElement element);

		// Token: 0x0600329A RID: 12954
		internal abstract void Synchronize();

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600329B RID: 12955
		internal abstract TabletDevice TabletDevice { get; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600329C RID: 12956
		internal abstract string Name { get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600329D RID: 12957
		internal abstract int Id { get; }

		// Token: 0x0600329E RID: 12958
		internal abstract StylusPointCollection GetStylusPoints(IInputElement relativeTo);

		// Token: 0x0600329F RID: 12959
		internal abstract StylusPointCollection GetStylusPoints(IInputElement relativeTo, StylusPointDescription subsetToReformatTo);

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x060032A0 RID: 12960
		internal abstract StylusButtonCollection StylusButtons { get; }

		// Token: 0x060032A1 RID: 12961
		internal abstract Point GetPosition(IInputElement relativeTo);

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060032A2 RID: 12962
		internal abstract bool InAir { get; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060032A3 RID: 12963
		internal abstract bool Inverted { get; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060032A4 RID: 12964
		internal abstract bool InRange { get; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060032A5 RID: 12965
		internal abstract int DoubleTapDeltaX { get; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060032A6 RID: 12966
		internal abstract int DoubleTapDeltaY { get; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060032A7 RID: 12967
		internal abstract int DoubleTapDeltaTime { get; }

		// Token: 0x060032A8 RID: 12968
		internal abstract Point GetMouseScreenPosition(MouseDevice mouseDevice);

		// Token: 0x060032A9 RID: 12969
		internal abstract MouseButtonState GetMouseButtonState(MouseButton mouseButton, MouseDevice mouseDevice);

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060032AA RID: 12970
		// (set) Token: 0x060032AB RID: 12971
		internal abstract int TapCount { get; set; }

		// Token: 0x060032AC RID: 12972
		internal abstract StylusPlugInCollection GetCapturedPlugInCollection(ref bool elementHasCapture);

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060032AD RID: 12973
		// (set) Token: 0x060032AE RID: 12974
		internal abstract StylusPlugInCollection CurrentVerifiedTarget { get; set; }

		// Token: 0x040020DD RID: 8413
		protected bool _disposed;
	}
}
