using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Composition;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;
using MS.Win32;
using MS.Win32.PresentationCore;

namespace System.Windows.Interop
{
	// Token: 0x02000586 RID: 1414
	public class D3DImage : ImageSource, IAppDomainShutdownListener
	{
		// Token: 0x06003894 RID: 14484 RVA: 0x0014A92C File Offset: 0x00148F2C
		static D3DImage()
		{
			D3DImage.IsFrontBufferAvailableProperty = D3DImage.IsFrontBufferAvailablePropertyKey.DependencyProperty;
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x0014A981 File Offset: 0x00148F81
		public D3DImage() : this(96.0, 96.0)
		{
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x0014A99C File Offset: 0x00148F9C
		public D3DImage(double dpiX, double dpiY)
		{
			if (dpiX < 0.0)
			{
				throw new ArgumentOutOfRangeException("dpiX", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (dpiY < 0.0)
			{
				throw new ArgumentOutOfRangeException("dpiY", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			this._canWriteEvent = new ManualResetEvent(true);
			this._availableCallback = new UnsafeNativeMethods.InteropDeviceBitmap.FrontBufferAvailableCallback(this.Callback);
			this._sendPresentDelegate = new EventHandler(this.SendPresent);
			this._dpiX = dpiX;
			this._dpiY = dpiY;
			this._listener = new WeakReference(this);
			AppDomainShutdownMonitor.Add(this._listener);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x0014AA48 File Offset: 0x00149048
		~D3DImage()
		{
			if (this._pInteropDeviceBitmap != null)
			{
				UnsafeNativeMethods.InteropDeviceBitmap.Detach(this._pInteropDeviceBitmap);
			}
			AppDomainShutdownMonitor.Remove(this._listener);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x0014AA8C File Offset: 0x0014908C
		public void SetBackBuffer(D3DResourceType backBufferType, IntPtr backBuffer)
		{
			this.SetBackBuffer(backBufferType, backBuffer, false);
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x0014AA98 File Offset: 0x00149098
		public void SetBackBuffer(D3DResourceType backBufferType, IntPtr backBuffer, bool enableSoftwareFallback)
		{
			base.WritePreamble();
			if (this._lockCount == 0U)
			{
				throw new InvalidOperationException(SR.Get("Image_MustBeLocked"));
			}
			if (backBufferType != D3DResourceType.IDirect3DSurface9)
			{
				throw new ArgumentOutOfRangeException("backBufferType");
			}
			if (backBuffer != IntPtr.Zero && backBuffer == this._pUserSurfaceUnsafe)
			{
				return;
			}
			SafeMILHandle pInteropDeviceBitmap = null;
			uint pixelWidth = 0U;
			uint pixelHeight = 0U;
			if (backBuffer != IntPtr.Zero)
			{
				double dpiX = this._dpiX;
				double dpiY = this._dpiY;
				uint version = this._version + 1U;
				this._version = version;
				HRESULT.Check(UnsafeNativeMethods.InteropDeviceBitmap.Create(backBuffer, dpiX, dpiY, version, this._availableCallback, enableSoftwareFallback, out pInteropDeviceBitmap, out pixelWidth, out pixelHeight));
			}
			if (this._pInteropDeviceBitmap != null)
			{
				UnsafeNativeMethods.InteropDeviceBitmap.Detach(this._pInteropDeviceBitmap);
				this.UnsubscribeFromCommittingBatch();
				this._isDirty = false;
			}
			this._pInteropDeviceBitmap = pInteropDeviceBitmap;
			this._pUserSurfaceUnsafe = backBuffer;
			this._pixelWidth = pixelWidth;
			this._pixelHeight = pixelHeight;
			this._isSoftwareFallbackEnabled = enableSoftwareFallback;
			if (this._pInteropDeviceBitmap == null)
			{
				this._isChangePending = true;
			}
			base.RegisterForAsyncUpdateResource();
			this._waitingForUpdateResourceBecauseBitmapChanged = true;
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x0014AB94 File Offset: 0x00149194
		public void Lock()
		{
			base.WritePreamble();
			this.LockImpl(Duration.Forever);
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x0014ABA8 File Offset: 0x001491A8
		public bool TryLock(Duration timeout)
		{
			base.WritePreamble();
			if (timeout == Duration.Automatic)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			return this.LockImpl(timeout);
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x0014ABD0 File Offset: 0x001491D0
		public void Unlock()
		{
			base.WritePreamble();
			if (this._lockCount == 0U)
			{
				throw new InvalidOperationException(SR.Get("Image_MustBeLocked"));
			}
			this._lockCount -= 1U;
			if (this._isDirty && this._lockCount == 0U)
			{
				this.SubscribeToCommittingBatch();
			}
			if (this._isChangePending)
			{
				this._isChangePending = false;
				base.WritePostscript();
			}
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x0014AC34 File Offset: 0x00149234
		public void AddDirtyRect(Int32Rect dirtyRect)
		{
			base.WritePreamble();
			if (this._lockCount == 0U)
			{
				throw new InvalidOperationException(SR.Get("Image_MustBeLocked"));
			}
			if (this._pInteropDeviceBitmap == null)
			{
				throw new InvalidOperationException(SR.Get("D3DImage_MustHaveBackBuffer"));
			}
			dirtyRect.ValidateForDirtyRect("dirtyRect", this.PixelWidth, this.PixelHeight);
			if (dirtyRect.HasArea)
			{
				HRESULT.Check(UnsafeNativeMethods.InteropDeviceBitmap.AddDirtyRect(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height, this._pInteropDeviceBitmap));
				this._isDirty = true;
				this._isChangePending = true;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x0014ACD2 File Offset: 0x001492D2
		public bool IsFrontBufferAvailable
		{
			get
			{
				return (bool)base.GetValue(D3DImage.IsFrontBufferAvailableProperty);
			}
		}

		// Token: 0x14000199 RID: 409
		// (add) Token: 0x0600389F RID: 14495 RVA: 0x0014ACE4 File Offset: 0x001492E4
		// (remove) Token: 0x060038A0 RID: 14496 RVA: 0x0014AD06 File Offset: 0x00149306
		public event DependencyPropertyChangedEventHandler IsFrontBufferAvailableChanged
		{
			add
			{
				base.WritePreamble();
				if (value != null)
				{
					this._isFrontBufferAvailableChangedHandlers = (DependencyPropertyChangedEventHandler)Delegate.Combine(this._isFrontBufferAvailableChangedHandlers, value);
				}
			}
			remove
			{
				base.WritePreamble();
				if (value != null)
				{
					this._isFrontBufferAvailableChangedHandlers = (DependencyPropertyChangedEventHandler)Delegate.Remove(this._isFrontBufferAvailableChangedHandlers, value);
				}
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060038A1 RID: 14497 RVA: 0x0014AD28 File Offset: 0x00149328
		public int PixelWidth
		{
			get
			{
				base.ReadPreamble();
				return (int)this._pixelWidth;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x0014AD36 File Offset: 0x00149336
		public int PixelHeight
		{
			get
			{
				base.ReadPreamble();
				return (int)this._pixelHeight;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060038A3 RID: 14499 RVA: 0x0014AD44 File Offset: 0x00149344
		public sealed override double Width
		{
			get
			{
				base.ReadPreamble();
				return ImageSource.PixelsToDIPs(this._dpiX, (int)this._pixelWidth);
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060038A4 RID: 14500 RVA: 0x0014AD5D File Offset: 0x0014935D
		public sealed override double Height
		{
			get
			{
				base.ReadPreamble();
				return ImageSource.PixelsToDIPs(this._dpiY, (int)this._pixelHeight);
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x060038A5 RID: 14501 RVA: 0x00122D9D File Offset: 0x0012139D
		public sealed override ImageMetadata Metadata
		{
			get
			{
				base.ReadPreamble();
				return null;
			}
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x0014AD76 File Offset: 0x00149376
		public new D3DImage Clone()
		{
			return (D3DImage)base.Clone();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x0014AD83 File Offset: 0x00149383
		public new D3DImage CloneCurrentValue()
		{
			return (D3DImage)base.CloneCurrentValue();
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x0014AD90 File Offset: 0x00149390
		protected override Freezable CreateInstanceCore()
		{
			return new D3DImage();
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected sealed override bool FreezeCore(bool isChecking)
		{
			return false;
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x0014AD97 File Offset: 0x00149397
		protected override void CloneCore(Freezable sourceFreezable)
		{
			base.CloneCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x0014ADA7 File Offset: 0x001493A7
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			base.CloneCurrentValueCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x0014ADB7 File Offset: 0x001493B7
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetAsFrozenCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x0014ADC7 File Offset: 0x001493C7
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x0014ADD8 File Offset: 0x001493D8
		protected internal virtual BitmapSource CopyBackBuffer()
		{
			BitmapSource result = null;
			BitmapSourceSafeMILHandle bitmap;
			if (this._pInteropDeviceBitmap != null && HRESULT.Succeeded(UnsafeNativeMethods.InteropDeviceBitmap.GetAsSoftwareBitmap(this._pInteropDeviceBitmap, out bitmap)))
			{
				result = new CachedBitmap(bitmap);
			}
			return result;
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x0014AE0C File Offset: 0x0014940C
		private void CloneCommon(Freezable sourceFreezable)
		{
			D3DImage d3DImage = (D3DImage)sourceFreezable;
			this._dpiX = d3DImage._dpiX;
			this._dpiY = d3DImage._dpiY;
			this.Lock();
			this.SetBackBuffer(D3DResourceType.IDirect3DSurface9, d3DImage._pUserSurfaceUnsafe);
			this.Unlock();
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x0014AE54 File Offset: 0x00149454
		private void SubscribeToCommittingBatch()
		{
			if (!this._isWaitingForPresent)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				if (this._duceResource.IsOnChannel(mediaContext.Channel))
				{
					mediaContext.CommittingBatch += this._sendPresentDelegate;
					this._isWaitingForPresent = true;
				}
			}
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x0014AE9B File Offset: 0x0014949B
		private void UnsubscribeFromCommittingBatch()
		{
			if (this._isWaitingForPresent)
			{
				MediaContext.From(base.Dispatcher).CommittingBatch -= this._sendPresentDelegate;
				this._isWaitingForPresent = false;
			}
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x0014AEC4 File Offset: 0x001494C4
		private bool LockImpl(Duration timeout)
		{
			bool result = false;
			if (this._lockCount == 4294967295U)
			{
				throw new InvalidOperationException(SR.Get("Image_LockCountLimit"));
			}
			if (this._lockCount == 0U)
			{
				if (timeout == Duration.Forever)
				{
					result = this._canWriteEvent.WaitOne();
				}
				else
				{
					result = this._canWriteEvent.WaitOne(timeout.TimeSpan, false);
				}
				this.UnsubscribeFromCommittingBatch();
			}
			this._lockCount += 1U;
			return result;
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x0014AF38 File Offset: 0x00149538
		private static void IsFrontBufferAvailablePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			bool flag = (bool)e.NewValue;
			D3DImage d3DImage = (D3DImage)d;
			if (!flag && !d3DImage._isSoftwareFallbackEnabled)
			{
				d3DImage._pUserSurfaceUnsafe = IntPtr.Zero;
			}
			if (d3DImage._isFrontBufferAvailableChangedHandlers != null)
			{
				d3DImage._isFrontBufferAvailableChangedHandlers(d3DImage, e);
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x0014AF84 File Offset: 0x00149584
		private unsafe void SendPresent(object sender, EventArgs args)
		{
			if (this._waitingForUpdateResourceBecauseBitmapChanged)
			{
				return;
			}
			this.UnsubscribeFromCommittingBatch();
			DUCE.Channel channel = sender as DUCE.Channel;
			DUCE.MILCMD_D3DIMAGE_PRESENT milcmd_D3DIMAGE_PRESENT;
			milcmd_D3DIMAGE_PRESENT.Type = MILCMD.MilCmdD3DImagePresent;
			milcmd_D3DIMAGE_PRESENT.Handle = this._duceResource.GetHandle(channel);
			IntPtr currentProcess = UnsafeNativeMethods.GetCurrentProcess();
			IntPtr intPtr;
			if (!UnsafeNativeMethods.DuplicateHandle(currentProcess, this._canWriteEvent.SafeWaitHandle, currentProcess, out intPtr, 0U, false, 2U))
			{
				throw new Win32Exception();
			}
			milcmd_D3DIMAGE_PRESENT.hEvent = intPtr.ToPointer();
			channel.SendCommand((byte*)(&milcmd_D3DIMAGE_PRESENT), sizeof(DUCE.MILCMD_D3DIMAGE_PRESENT), true);
			this._isDirty = false;
			this._canWriteEvent.Reset();
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x0014B01C File Offset: 0x0014961C
		private object SetIsFrontBufferAvailable(object isAvailableVersionPair)
		{
			Pair pair = (Pair)isAvailableVersionPair;
			if ((uint)pair.Second == this._version)
			{
				bool value = (bool)pair.First;
				base.SetValue(D3DImage.IsFrontBufferAvailablePropertyKey, value);
			}
			return null;
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x0014B05C File Offset: 0x0014965C
		private void Callback(bool isFrontBufferAvailable, uint version)
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(this.SetIsFrontBufferAvailable), new Pair(BooleanBoxes.Box(isFrontBufferAvailable), version));
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x0014B08C File Offset: 0x0014968C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				bool isSynchronous = channel.IsSynchronous;
				DUCE.MILCMD_D3DIMAGE milcmd_D3DIMAGE;
				milcmd_D3DIMAGE.Type = MILCMD.MilCmdD3DImage;
				milcmd_D3DIMAGE.Handle = this._duceResource.GetHandle(channel);
				if (this._pInteropDeviceBitmap != null)
				{
					UnsafeNativeMethods.MILUnknown.AddRef(this._pInteropDeviceBitmap);
					milcmd_D3DIMAGE.pInteropDeviceBitmap = this._pInteropDeviceBitmap.DangerousGetHandle().ToPointer();
				}
				else
				{
					milcmd_D3DIMAGE.pInteropDeviceBitmap = 0UL;
				}
				milcmd_D3DIMAGE.pSoftwareBitmap = 0UL;
				if (isSynchronous)
				{
					this._softwareCopy = this.CopyBackBuffer();
					if (this._softwareCopy != null)
					{
						UnsafeNativeMethods.MILUnknown.AddRef(this._softwareCopy.WicSourceHandle);
						milcmd_D3DIMAGE.pSoftwareBitmap = this._softwareCopy.WicSourceHandle.DangerousGetHandle().ToPointer();
					}
				}
				channel.SendCommand((byte*)(&milcmd_D3DIMAGE), sizeof(DUCE.MILCMD_D3DIMAGE), false);
				if (!isSynchronous)
				{
					this._waitingForUpdateResourceBecauseBitmapChanged = false;
				}
			}
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x0014B17C File Offset: 0x0014977C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_D3DIMAGE))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
				if (!channel.IsSynchronous && this._isDirty)
				{
					this.SubscribeToCommittingBatch();
				}
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x0014B1CB File Offset: 0x001497CB
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
				if (!channel.IsSynchronous)
				{
					this.UnsubscribeFromCommittingBatch();
				}
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x0014B1F0 File Offset: 0x001497F0
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x0014B1FE File Offset: 0x001497FE
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x0014B20B File Offset: 0x0014980B
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x0014B219 File Offset: 0x00149819
		void IAppDomainShutdownListener.NotifyShutdown()
		{
			if (this._pInteropDeviceBitmap != null)
			{
				UnsafeNativeMethods.InteropDeviceBitmap.Detach(this._pInteropDeviceBitmap);
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x040024B7 RID: 9399
		public static readonly DependencyProperty IsFrontBufferAvailableProperty;

		// Token: 0x040024B8 RID: 9400
		private static readonly DependencyPropertyKey IsFrontBufferAvailablePropertyKey = DependencyProperty.RegisterReadOnly("IsFrontBufferAvailable", typeof(bool), typeof(D3DImage), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(D3DImage.IsFrontBufferAvailablePropertyChanged)));

		// Token: 0x040024B9 RID: 9401
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040024BA RID: 9402
		private double _dpiX;

		// Token: 0x040024BB RID: 9403
		private double _dpiY;

		// Token: 0x040024BC RID: 9404
		private SafeMILHandle _pInteropDeviceBitmap;

		// Token: 0x040024BD RID: 9405
		private BitmapSource _softwareCopy;

		// Token: 0x040024BE RID: 9406
		private IntPtr _pUserSurfaceUnsafe;

		// Token: 0x040024BF RID: 9407
		private bool _isSoftwareFallbackEnabled;

		// Token: 0x040024C0 RID: 9408
		private ManualResetEvent _canWriteEvent;

		// Token: 0x040024C1 RID: 9409
		private UnsafeNativeMethods.InteropDeviceBitmap.FrontBufferAvailableCallback _availableCallback;

		// Token: 0x040024C2 RID: 9410
		private DependencyPropertyChangedEventHandler _isFrontBufferAvailableChangedHandlers;

		// Token: 0x040024C3 RID: 9411
		private EventHandler _sendPresentDelegate;

		// Token: 0x040024C4 RID: 9412
		private WeakReference _listener;

		// Token: 0x040024C5 RID: 9413
		private uint _lockCount;

		// Token: 0x040024C6 RID: 9414
		private uint _pixelWidth;

		// Token: 0x040024C7 RID: 9415
		private uint _pixelHeight;

		// Token: 0x040024C8 RID: 9416
		private uint _version;

		// Token: 0x040024C9 RID: 9417
		private bool _isDirty;

		// Token: 0x040024CA RID: 9418
		private bool _isWaitingForPresent;

		// Token: 0x040024CB RID: 9419
		private bool _isChangePending;

		// Token: 0x040024CC RID: 9420
		private bool _waitingForUpdateResourceBecauseBitmapChanged;
	}
}
