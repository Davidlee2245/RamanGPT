using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200089C RID: 2204
	public sealed class WriteableBitmap : BitmapSource
	{
		// Token: 0x060056F8 RID: 22264 RVA: 0x001A472F File Offset: 0x001A2D2F
		internal WriteableBitmap()
		{
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x001A474A File Offset: 0x001A2D4A
		public WriteableBitmap(BitmapSource source) : base(true)
		{
			this.InitFromBitmapSource(source);
		}

		// Token: 0x060056FA RID: 22266 RVA: 0x001A4770 File Offset: 0x001A2D70
		public WriteableBitmap(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette) : base(true)
		{
			this.BeginInit();
			if (pixelFormat.Palettized && palette == null)
			{
				throw new InvalidOperationException(SR.Get("Image_IndexedPixelFormatRequiresPalette"));
			}
			if (pixelFormat.Format == PixelFormatEnum.Default)
			{
				throw new ArgumentException(SR.Get("Effect_PixelFormat"), "pixelFormat");
			}
			if (pixelWidth < 0)
			{
				HRESULT.Check(-2147024362);
			}
			if (pixelWidth == 0)
			{
				HRESULT.Check(-2147024809);
			}
			if (pixelHeight < 0)
			{
				HRESULT.Check(-2147024362);
			}
			if (pixelHeight == 0)
			{
				HRESULT.Check(-2147024809);
			}
			Guid guid = pixelFormat.Guid;
			SafeMILHandle pPalette = new SafeMILHandle();
			if (pixelFormat.Palettized)
			{
				pPalette = palette.InternalPalette;
			}
			HRESULT.Check(MILSwDoubleBufferedBitmap.Create((uint)pixelWidth, (uint)pixelHeight, dpiX, dpiY, ref guid, pPalette, out this._pDoubleBufferedBitmap));
			this._pDoubleBufferedBitmap.UpdateEstimatedSize(this.GetEstimatedSize(pixelWidth, pixelHeight, pixelFormat));
			this.Lock();
			this.Unlock();
			this.EndInit();
		}

		// Token: 0x060056FB RID: 22267 RVA: 0x001A486C File Offset: 0x001A2E6C
		public void AddDirtyRect(Int32Rect dirtyRect)
		{
			base.WritePreamble();
			if (this._lockCount == 0U)
			{
				throw new InvalidOperationException(SR.Get("Image_MustBeLocked"));
			}
			dirtyRect.ValidateForDirtyRect("dirtyRect", this._pixelWidth, this._pixelHeight);
			if (dirtyRect.HasArea)
			{
				MILSwDoubleBufferedBitmap.AddDirtyRect(this._pDoubleBufferedBitmap, ref dirtyRect);
				this._hasDirtyRects = true;
			}
		}

		// Token: 0x060056FC RID: 22268 RVA: 0x001A48CC File Offset: 0x001A2ECC
		public new WriteableBitmap Clone()
		{
			return (WriteableBitmap)base.Clone();
		}

		// Token: 0x060056FD RID: 22269 RVA: 0x001A48D9 File Offset: 0x001A2ED9
		public new WriteableBitmap CloneCurrentValue()
		{
			return (WriteableBitmap)base.CloneCurrentValue();
		}

		// Token: 0x060056FE RID: 22270 RVA: 0x001A48E6 File Offset: 0x001A2EE6
		public void Lock()
		{
			this.TryLock(Duration.Forever);
		}

		// Token: 0x060056FF RID: 22271 RVA: 0x001A48F4 File Offset: 0x001A2EF4
		public bool TryLock(Duration timeout)
		{
			base.WritePreamble();
			if (timeout == Duration.Automatic)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			TimeSpan timeout2;
			if (timeout == Duration.Forever)
			{
				timeout2 = TimeSpan.FromMilliseconds(-1.0);
			}
			else
			{
				timeout2 = timeout.TimeSpan;
			}
			if (this._lockCount == 4294967295U)
			{
				throw new InvalidOperationException(SR.Get("Image_LockCountLimit"));
			}
			if (this._lockCount == 0U)
			{
				if (!this.AcquireBackBuffer(timeout2, true))
				{
					return false;
				}
				Int32Rect int32Rect = new Int32Rect(0, 0, this._pixelWidth, this._pixelHeight);
				HRESULT.Check(UnsafeNativeMethods.WICBitmap.Lock(base.WicSourceHandle, ref int32Rect, LockFlags.MIL_LOCK_WRITE, out this._pBackBufferLock));
				if (this._backBuffer == IntPtr.Zero)
				{
					IntPtr zero = IntPtr.Zero;
					uint num = 0U;
					HRESULT.Check(UnsafeNativeMethods.WICBitmapLock.GetDataPointer(this._pBackBufferLock, ref num, ref zero));
					this.BackBuffer = zero;
					uint num2 = 0U;
					HRESULT.Check(UnsafeNativeMethods.WICBitmapLock.GetStride(this._pBackBufferLock, ref num2));
					Invariant.Assert(num2 <= 2147483647U);
					this._backBufferStride.Value = (int)num2;
				}
				this.UnsubscribeFromCommittingBatch();
			}
			this._lockCount += 1U;
			return true;
		}

		// Token: 0x06005700 RID: 22272 RVA: 0x001A4A20 File Offset: 0x001A3020
		public void Unlock()
		{
			base.WritePreamble();
			if (this._lockCount == 0U)
			{
				throw new InvalidOperationException(SR.Get("Image_MustBeLocked"));
			}
			Invariant.Assert(this._lockCount > 0U, "Lock count should never be negative!");
			this._lockCount -= 1U;
			if (this._lockCount == 0U)
			{
				this._pBackBufferLock.Dispose();
				this._pBackBufferLock = null;
				if (this._hasDirtyRects)
				{
					this.SubscribeToCommittingBatch();
					base.WritePostscript();
				}
			}
		}

		// Token: 0x06005701 RID: 22273 RVA: 0x001A4A9A File Offset: 0x001A309A
		public void WritePixels(Int32Rect sourceRect, IntPtr sourceBuffer, int sourceBufferSize, int sourceBufferStride, int destinationX, int destinationY)
		{
			base.WritePreamble();
			this.WritePixelsImpl(sourceRect, sourceBuffer, sourceBufferSize, sourceBufferStride, destinationX, destinationY, false);
		}

		// Token: 0x06005702 RID: 22274 RVA: 0x001A4AB4 File Offset: 0x001A30B4
		public void WritePixels(Int32Rect sourceRect, Array sourceBuffer, int sourceBufferStride, int destinationX, int destinationY)
		{
			base.WritePreamble();
			int num;
			int sourceBufferSize;
			Type type;
			this.ValidateArrayAndGetInfo(sourceBuffer, false, out num, out sourceBufferSize, out type);
			if (type == null || !type.IsValueType)
			{
				throw new ArgumentException(SR.Get("Image_InvalidArrayForPixel"));
			}
			GCHandle gchandle = GCHandle.Alloc(sourceBuffer, GCHandleType.Pinned);
			try
			{
				IntPtr sourceBuffer2 = gchandle.AddrOfPinnedObject();
				this.WritePixelsImpl(sourceRect, sourceBuffer2, sourceBufferSize, sourceBufferStride, destinationX, destinationY, false);
			}
			finally
			{
				gchandle.Free();
			}
		}

		// Token: 0x06005703 RID: 22275 RVA: 0x001A4B34 File Offset: 0x001A3134
		public void WritePixels(Int32Rect sourceRect, IntPtr buffer, int bufferSize, int stride)
		{
			base.WritePreamble();
			if (bufferSize < 1)
			{
				throw new ArgumentOutOfRangeException("bufferSize", SR.Get("ParameterCannotBeLessThan", new object[]
				{
					1
				}));
			}
			if (stride < 1)
			{
				throw new ArgumentOutOfRangeException("stride", SR.Get("ParameterCannotBeLessThan", new object[]
				{
					1
				}));
			}
			if (sourceRect.IsEmpty || sourceRect.Width <= 0 || sourceRect.Height <= 0)
			{
				return;
			}
			int x = sourceRect.X;
			int y = sourceRect.Y;
			sourceRect.X = 0;
			sourceRect.Y = 0;
			this.WritePixelsImpl(sourceRect, buffer, bufferSize, stride, x, y, true);
		}

		// Token: 0x06005704 RID: 22276 RVA: 0x001A4BE4 File Offset: 0x001A31E4
		public void WritePixels(Int32Rect sourceRect, Array pixels, int stride, int offset)
		{
			base.WritePreamble();
			if (sourceRect.IsEmpty || sourceRect.Width <= 0 || sourceRect.Height <= 0)
			{
				return;
			}
			int num;
			int num2;
			Type type;
			this.ValidateArrayAndGetInfo(pixels, true, out num, out num2, out type);
			if (stride < 1)
			{
				throw new ArgumentOutOfRangeException("stride", SR.Get("ParameterCannotBeLessThan", new object[]
				{
					1
				}));
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.Get("ParameterCannotBeLessThan", new object[]
				{
					0
				}));
			}
			if (type == null || !type.IsValueType)
			{
				throw new ArgumentException(SR.Get("Image_InvalidArrayForPixel"));
			}
			checked
			{
				int num3 = offset * num;
				if (num3 >= num2)
				{
					throw new IndexOutOfRangeException();
				}
				int x = sourceRect.X;
				int y = sourceRect.Y;
				sourceRect.X = 0;
				sourceRect.Y = 0;
				GCHandle gchandle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
				try
				{
					IntPtr intPtr = gchandle.AddrOfPinnedObject();
					intPtr = new IntPtr((long)intPtr + unchecked((long)num3));
					num2 -= num3;
					this.WritePixelsImpl(sourceRect, intPtr, num2, stride, x, y, true);
				}
				finally
				{
					gchandle.Free();
				}
			}
		}

		// Token: 0x06005705 RID: 22277 RVA: 0x001A4D18 File Offset: 0x001A3318
		protected override Freezable CreateInstanceCore()
		{
			return new WriteableBitmap();
		}

		// Token: 0x06005706 RID: 22278 RVA: 0x001A4D20 File Offset: 0x001A3320
		protected override void CloneCore(Freezable sourceFreezable)
		{
			WriteableBitmap sourceBitmap = (WriteableBitmap)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06005707 RID: 22279 RVA: 0x001A4D44 File Offset: 0x001A3344
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = this._lockCount == 0U && base.FreezeCore(isChecking);
			if (flag && !isChecking)
			{
				HRESULT.Check(MILSwDoubleBufferedBitmap.ProtectBackBuffer(this._pDoubleBufferedBitmap));
				this.AcquireBackBuffer(TimeSpan.Zero, false);
				this._needsUpdate = true;
				this._hasDirtyRects = false;
				base.WicSourceHandle.CopyMemoryPressure(this._pDoubleBufferedBitmap);
				this._actLikeSimpleBitmap = true;
				int channelCount = this._duceResource.GetChannelCount();
				for (int i = 0; i < channelCount; i++)
				{
					DUCE.Channel channel = this._duceResource.GetChannel(i);
					uint refCountOnChannel = this._duceResource.GetRefCountOnChannel(channel);
					for (uint num = 0U; num < refCountOnChannel; num += 1U)
					{
						((DUCE.IResource)this).ReleaseOnChannel(channel);
					}
					for (uint num2 = 0U; num2 < refCountOnChannel; num2 += 1U)
					{
						((DUCE.IResource)this).AddRefOnChannel(channel);
					}
				}
				this._pDoubleBufferedBitmap.Dispose();
				this._pDoubleBufferedBitmap = null;
				this._copyCompletedEvent.Close();
				this._copyCompletedEvent = null;
				this._committingBatchHandler = null;
				this._pBackBuffer = null;
			}
			return flag;
		}

		// Token: 0x06005708 RID: 22280 RVA: 0x001A4E50 File Offset: 0x001A3450
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			WriteableBitmap sourceBitmap = (WriteableBitmap)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06005709 RID: 22281 RVA: 0x001A4E74 File Offset: 0x001A3474
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			WriteableBitmap sourceBitmap = (WriteableBitmap)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x0600570A RID: 22282 RVA: 0x001A4E98 File Offset: 0x001A3498
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			WriteableBitmap sourceBitmap = (WriteableBitmap)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x0600570B RID: 22283 RVA: 0x001A4EBA File Offset: 0x001A34BA
		private long GetEstimatedSize(int pixelWidth, int pixelHeight, PixelFormat pixelFormat)
		{
			return (long)(pixelWidth * pixelHeight * pixelFormat.InternalBitsPerPixel / 8 * 2);
		}

		// Token: 0x0600570C RID: 22284 RVA: 0x001A4ECC File Offset: 0x001A34CC
		private void InitFromBitmapSource(BitmapSource source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (source.PixelWidth < 0)
			{
				HRESULT.Check(-2147024362);
			}
			if (source.PixelHeight < 0)
			{
				HRESULT.Check(-2147024362);
			}
			this.BeginInit();
			this._syncObject = source.SyncObject;
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				Guid guid = source.Format.Guid;
				SafeMILHandle pPalette = new SafeMILHandle();
				if (source.Format.Palettized)
				{
					pPalette = source.Palette.InternalPalette;
				}
				HRESULT.Check(MILSwDoubleBufferedBitmap.Create((uint)source.PixelWidth, (uint)source.PixelHeight, source.DpiX, source.DpiY, ref guid, pPalette, out this._pDoubleBufferedBitmap));
				this._pDoubleBufferedBitmap.UpdateEstimatedSize(this.GetEstimatedSize(source.PixelWidth, source.PixelHeight, source.Format));
				this.Lock();
				Int32Rect int32Rect = new Int32Rect(0, 0, this._pixelWidth, this._pixelHeight);
				int bufferSize = checked(this._backBufferStride.Value * source.PixelHeight);
				source.CriticalCopyPixels(int32Rect, this._backBuffer, bufferSize, this._backBufferStride.Value);
				this.AddDirtyRect(int32Rect);
				this.Unlock();
			}
			this.EndInit();
		}

		// Token: 0x0600570D RID: 22285 RVA: 0x001A502C File Offset: 0x001A362C
		private unsafe void WritePixelsImpl(Int32Rect sourceRect, IntPtr sourceBuffer, int sourceBufferSize, int sourceBufferStride, int destinationX, int destinationY, bool backwardsCompat)
		{
			if (sourceRect.X < 0)
			{
				throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterCannotBeNegative"));
			}
			if (sourceRect.Y < 0)
			{
				throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterCannotBeNegative"));
			}
			if (sourceRect.Width < 0)
			{
				throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					this._pixelWidth
				}));
			}
			if (sourceRect.Width > this._pixelWidth)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._pixelWidth
					}));
				}
				HRESULT.Check(-2147024809);
			}
			if (sourceRect.Height < 0)
			{
				throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					this._pixelHeight
				}));
			}
			if (sourceRect.Height > this._pixelHeight)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._pixelHeight
					}));
				}
				HRESULT.Check(-2147024809);
			}
			if (destinationX < 0)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("sourceRect", SR.Get("ParameterCannotBeNegative"));
				}
				HRESULT.Check(-2147024362);
			}
			if (destinationX > this._pixelWidth - sourceRect.Width)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("destinationX", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._pixelWidth - sourceRect.Width
					}));
				}
				HRESULT.Check(-2147024809);
			}
			if (destinationY < 0)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("destinationY", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._pixelHeight - sourceRect.Height
					}));
				}
				HRESULT.Check(-2147024362);
			}
			if (destinationY > this._pixelHeight - sourceRect.Height)
			{
				if (!backwardsCompat)
				{
					throw new ArgumentOutOfRangeException("destinationY", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._pixelHeight - sourceRect.Height
					}));
				}
				HRESULT.Check(-2147024809);
			}
			if (sourceBuffer == IntPtr.Zero)
			{
				throw new ArgumentNullException(backwardsCompat ? "buffer" : "sourceBuffer");
			}
			if (sourceBufferStride < 1)
			{
				throw new ArgumentOutOfRangeException("sourceBufferStride", SR.Get("ParameterCannotBeLessThan", new object[]
				{
					1
				}));
			}
			if (sourceRect.Width == 0 || sourceRect.Height == 0)
			{
				return;
			}
			checked
			{
				uint num = ((uint)((sourceRect.X + sourceRect.Width) * this._format.InternalBitsPerPixel) + 7U) / 8U;
				uint num2 = (uint)((sourceRect.Y + sourceRect.Height - 1) * sourceBufferStride) + num;
				if (unchecked((long)sourceBufferSize < (long)((ulong)num2)))
				{
					if (!backwardsCompat)
					{
						throw new ArgumentException(SR.Get("Image_InsufficientBufferSize"), "sourceBufferSize");
					}
					HRESULT.Check(-2003292276);
				}
				uint copyWidthInBits = (uint)(sourceRect.Width * this._format.InternalBitsPerPixel);
				uint num3 = (uint)(sourceRect.X * this._format.InternalBitsPerPixel / 8);
				uint inputBufferOffsetInBits = (uint)(sourceRect.X * this._format.InternalBitsPerPixel % 8);
				uint num4 = (uint)(unchecked((long)(checked(sourceRect.Y * sourceBufferStride))) + (long)(unchecked((ulong)num3)));
				uint num5 = (uint)(destinationX * this._format.InternalBitsPerPixel / 8);
				uint outputBufferOffsetInBits = (uint)(destinationX * this._format.InternalBitsPerPixel % 8);
				Int32Rect dirtyRect = sourceRect;
				dirtyRect.X = destinationX;
				dirtyRect.Y = destinationY;
				uint num6 = (uint)(destinationY * this._backBufferStride.Value) + num5;
				byte* ptr = (byte*)this._backBuffer.ToPointer();
				ptr += num6;
				uint outputBufferSize = this._backBufferSize - num6;
				byte* ptr2 = (byte*)sourceBuffer.ToPointer();
				ptr2 += num4;
				uint inputBufferSize = (uint)sourceBufferSize - num4;
				this.Lock();
				MILUtilities.MILCopyPixelBuffer(ptr, outputBufferSize, (uint)this._backBufferStride.Value, outputBufferOffsetInBits, ptr2, inputBufferSize, (uint)sourceBufferStride, inputBufferOffsetInBits, (uint)sourceRect.Height, copyWidthInBits);
				this.AddDirtyRect(dirtyRect);
				this.Unlock();
			}
		}

		// Token: 0x0600570E RID: 22286 RVA: 0x001A54A0 File Offset: 0x001A3AA0
		private bool AcquireBackBuffer(TimeSpan timeout, bool waitForCopy)
		{
			bool result = false;
			if (this._pBackBuffer == null)
			{
				bool flag = true;
				if (waitForCopy)
				{
					flag = this._copyCompletedEvent.WaitOne(timeout, false);
				}
				if (flag)
				{
					MILSwDoubleBufferedBitmap.GetBackBuffer(this._pDoubleBufferedBitmap, out this._pBackBuffer, out this._backBufferSize);
					this._syncObject = (base.WicSourceHandle = this._pBackBuffer);
					result = true;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600570F RID: 22287 RVA: 0x001A5500 File Offset: 0x001A3B00
		private void CopyCommon(WriteableBitmap sourceBitmap)
		{
			base.Animatable_IsResourceInvalidationNecessary = false;
			this._actLikeSimpleBitmap = false;
			this.InitFromBitmapSource(sourceBitmap);
			base.Animatable_IsResourceInvalidationNecessary = true;
		}

		// Token: 0x06005710 RID: 22288 RVA: 0x0014B89C File Offset: 0x00149E9C
		private void BeginInit()
		{
			this._bitmapInit.BeginInit();
		}

		// Token: 0x06005711 RID: 22289 RVA: 0x001A551E File Offset: 0x001A3B1E
		private void EndInit()
		{
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06005712 RID: 22290 RVA: 0x001A5531 File Offset: 0x001A3B31
		internal override void FinalizeCreation()
		{
			base.IsSourceCached = true;
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x06005713 RID: 22291 RVA: 0x001A5548 File Offset: 0x001A3B48
		private void ValidateArrayAndGetInfo(Array sourceBuffer, bool backwardsCompat, out int elementSize, out int sourceBufferSize, out Type elementType)
		{
			if (sourceBuffer == null)
			{
				throw new ArgumentNullException(backwardsCompat ? "pixels" : "sourceBuffer");
			}
			checked
			{
				if (sourceBuffer.Rank == 1)
				{
					if (sourceBuffer.GetLength(0) > 0)
					{
						object value = sourceBuffer.GetValue(0);
						elementSize = Marshal.SizeOf(value);
						sourceBufferSize = sourceBuffer.GetLength(0) * elementSize;
						elementType = value.GetType();
						return;
					}
					if (backwardsCompat)
					{
						elementSize = 1;
						sourceBufferSize = 0;
						elementType = null;
						return;
					}
					throw new ArgumentException(SR.Get("Image_InsufficientBuffer"), "sourceBuffer");
				}
				else
				{
					if (sourceBuffer.Rank != 2)
					{
						throw new ArgumentException(SR.Get("Collection_BadRank"), backwardsCompat ? "pixels" : "sourceBuffer");
					}
					if (sourceBuffer.GetLength(0) > 0 && sourceBuffer.GetLength(1) > 0)
					{
						object value2 = sourceBuffer.GetValue(0, 0);
						elementSize = Marshal.SizeOf(value2);
						sourceBufferSize = sourceBuffer.GetLength(0) * sourceBuffer.GetLength(1) * elementSize;
						elementType = value2.GetType();
						return;
					}
					if (backwardsCompat)
					{
						elementSize = 1;
						sourceBufferSize = 0;
						elementType = null;
						return;
					}
					throw new ArgumentException(SR.Get("Image_InsufficientBuffer"), "sourceBuffer");
				}
			}
		}

		// Token: 0x06005714 RID: 22292 RVA: 0x001A565C File Offset: 0x001A3C5C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._actLikeSimpleBitmap)
			{
				return base.AddRefOnChannelCore(channel);
			}
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DOUBLEBUFFEREDBITMAP))
			{
				if (!channel.IsSynchronous && this._hasDirtyRects)
				{
					this.SubscribeToCommittingBatch();
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06005715 RID: 22293 RVA: 0x001A56BB File Offset: 0x001A3CBB
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				if (!channel.IsSynchronous)
				{
					this.UnsubscribeFromCommittingBatch();
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06005716 RID: 22294 RVA: 0x001A56E0 File Offset: 0x001A3CE0
		internal unsafe override void UpdateBitmapSourceResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (this._actLikeSimpleBitmap)
			{
				base.UpdateBitmapSourceResource(channel, skipOnChannelCheck);
				return;
			}
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				DUCE.MILCMD_DOUBLEBUFFEREDBITMAP milcmd_DOUBLEBUFFEREDBITMAP;
				milcmd_DOUBLEBUFFEREDBITMAP.Type = MILCMD.MilCmdDoubleBufferedBitmap;
				milcmd_DOUBLEBUFFEREDBITMAP.Handle = this._duceResource.GetHandle(channel);
				milcmd_DOUBLEBUFFEREDBITMAP.SwDoubleBufferedBitmap = this._pDoubleBufferedBitmap.DangerousGetHandle().ToPointer();
				milcmd_DOUBLEBUFFEREDBITMAP.UseBackBuffer = (channel.IsSynchronous ? 1U : 0U);
				UnsafeNativeMethods.MILUnknown.AddRef(this._pDoubleBufferedBitmap);
				channel.SendCommand((byte*)(&milcmd_DOUBLEBUFFEREDBITMAP), sizeof(DUCE.MILCMD_DOUBLEBUFFEREDBITMAP), false);
			}
		}

		// Token: 0x06005717 RID: 22295 RVA: 0x001A5778 File Offset: 0x001A3D78
		private void SubscribeToCommittingBatch()
		{
			if (!this._isWaitingForCommit)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				if (this._duceResource.IsOnChannel(mediaContext.Channel))
				{
					mediaContext.CommittingBatch += this.CommittingBatchHandler;
					this._isWaitingForCommit = true;
				}
			}
		}

		// Token: 0x06005718 RID: 22296 RVA: 0x001A57BF File Offset: 0x001A3DBF
		private void UnsubscribeFromCommittingBatch()
		{
			if (this._isWaitingForCommit)
			{
				MediaContext.From(base.Dispatcher).CommittingBatch -= this.CommittingBatchHandler;
				this._isWaitingForCommit = false;
			}
		}

		// Token: 0x06005719 RID: 22297 RVA: 0x001A57E8 File Offset: 0x001A3DE8
		private unsafe void OnCommittingBatch(object sender, EventArgs args)
		{
			this.UnsubscribeFromCommittingBatch();
			this._copyCompletedEvent.Reset();
			this._pBackBuffer = null;
			DUCE.Channel channel = sender as DUCE.Channel;
			IntPtr currentProcess = UnsafeNativeMethods.GetCurrentProcess();
			IntPtr intPtr;
			if (!UnsafeNativeMethods.DuplicateHandle(currentProcess, this._copyCompletedEvent.SafeWaitHandle, currentProcess, out intPtr, 0U, false, 2U))
			{
				throw new Win32Exception();
			}
			DUCE.MILCMD_DOUBLEBUFFEREDBITMAP_COPYFORWARD milcmd_DOUBLEBUFFEREDBITMAP_COPYFORWARD;
			milcmd_DOUBLEBUFFEREDBITMAP_COPYFORWARD.Type = MILCMD.MilCmdDoubleBufferedBitmapCopyForward;
			milcmd_DOUBLEBUFFEREDBITMAP_COPYFORWARD.Handle = this._duceResource.GetHandle(channel);
			milcmd_DOUBLEBUFFEREDBITMAP_COPYFORWARD.CopyCompletedEvent = (ulong)intPtr.ToInt64();
			channel.SendCommand((byte*)(&milcmd_DOUBLEBUFFEREDBITMAP_COPYFORWARD), sizeof(DUCE.MILCMD_DOUBLEBUFFEREDBITMAP_COPYFORWARD));
			channel.CloseBatch();
			this._hasDirtyRects = false;
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x001A5880 File Offset: 0x001A3E80
		// (set) Token: 0x0600571B RID: 22299 RVA: 0x001A588E File Offset: 0x001A3E8E
		public IntPtr BackBuffer
		{
			get
			{
				base.ReadPreamble();
				return this._backBuffer;
			}
			private set
			{
				this._backBuffer = value;
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x0600571C RID: 22300 RVA: 0x001A5897 File Offset: 0x001A3E97
		public int BackBufferStride
		{
			get
			{
				base.ReadPreamble();
				return this._backBufferStride.Value;
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x0600571D RID: 22301 RVA: 0x001A58AA File Offset: 0x001A3EAA
		private EventHandler CommittingBatchHandler
		{
			get
			{
				if (this._committingBatchHandler == null)
				{
					this._committingBatchHandler = new EventHandler(this.OnCommittingBatch);
				}
				return this._committingBatchHandler;
			}
		}

		// Token: 0x0400303C RID: 12348
		private IntPtr _backBuffer;

		// Token: 0x0400303D RID: 12349
		private uint _backBufferSize;

		// Token: 0x0400303E RID: 12350
		private SecurityCriticalDataForSet<int> _backBufferStride;

		// Token: 0x0400303F RID: 12351
		private SafeMILHandle _pDoubleBufferedBitmap;

		// Token: 0x04003040 RID: 12352
		private SafeMILHandle _pBackBufferLock;

		// Token: 0x04003041 RID: 12353
		private BitmapSourceSafeMILHandle _pBackBuffer;

		// Token: 0x04003042 RID: 12354
		private uint _lockCount;

		// Token: 0x04003043 RID: 12355
		private bool _hasDirtyRects = true;

		// Token: 0x04003044 RID: 12356
		private bool _isWaitingForCommit;

		// Token: 0x04003045 RID: 12357
		private ManualResetEvent _copyCompletedEvent = new ManualResetEvent(true);

		// Token: 0x04003046 RID: 12358
		private EventHandler _committingBatchHandler;

		// Token: 0x04003047 RID: 12359
		private bool _actLikeSimpleBitmap;
	}
}
