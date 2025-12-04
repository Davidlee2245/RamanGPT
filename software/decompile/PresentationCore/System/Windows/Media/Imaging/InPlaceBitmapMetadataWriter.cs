using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000878 RID: 2168
	public sealed class InPlaceBitmapMetadataWriter : BitmapMetadata
	{
		// Token: 0x06005525 RID: 21797 RVA: 0x0019E45A File Offset: 0x0019CA5A
		private InPlaceBitmapMetadataWriter()
		{
		}

		// Token: 0x06005526 RID: 21798 RVA: 0x0019E462 File Offset: 0x0019CA62
		internal InPlaceBitmapMetadataWriter(SafeMILHandle fmeHandle, SafeMILHandle metadataHandle, object syncObject) : base(metadataHandle, false, false, syncObject)
		{
			this._fmeHandle = fmeHandle;
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x0019E478 File Offset: 0x0019CA78
		internal static InPlaceBitmapMetadataWriter CreateFromFrameDecode(BitmapSourceSafeMILHandle frameHandle, object syncObject)
		{
			Invariant.Assert(frameHandle != null);
			SafeMILHandle safeMILHandle = null;
			SafeMILHandle metadataHandle = null;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateFastMetadataEncoderFromFrameDecode(factoryMaker.ImagingFactoryPtr, frameHandle, out safeMILHandle));
				}
			}
			HRESULT.Check(UnsafeNativeMethods.WICFastMetadataEncoder.GetMetadataQueryWriter(safeMILHandle, out metadataHandle));
			return new InPlaceBitmapMetadataWriter(safeMILHandle, metadataHandle, syncObject);
		}

		// Token: 0x06005528 RID: 21800 RVA: 0x0019E500 File Offset: 0x0019CB00
		internal static InPlaceBitmapMetadataWriter CreateFromDecoder(SafeMILHandle decoderHandle, object syncObject)
		{
			Invariant.Assert(decoderHandle != null);
			SafeMILHandle safeMILHandle = null;
			SafeMILHandle metadataHandle = null;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateFastMetadataEncoderFromDecoder(factoryMaker.ImagingFactoryPtr, decoderHandle, out safeMILHandle));
				}
			}
			HRESULT.Check(UnsafeNativeMethods.WICFastMetadataEncoder.GetMetadataQueryWriter(safeMILHandle, out metadataHandle));
			return new InPlaceBitmapMetadataWriter(safeMILHandle, metadataHandle, syncObject);
		}

		// Token: 0x06005529 RID: 21801 RVA: 0x0019E588 File Offset: 0x0019CB88
		public bool TrySave()
		{
			Invariant.Assert(this._fmeHandle != null);
			object syncObject = base.SyncObject;
			int hr;
			lock (syncObject)
			{
				hr = UnsafeNativeMethods.WICFastMetadataEncoder.Commit(this._fmeHandle);
			}
			return HRESULT.Succeeded(hr);
		}

		// Token: 0x0600552A RID: 21802 RVA: 0x0019E5E4 File Offset: 0x0019CBE4
		public new InPlaceBitmapMetadataWriter Clone()
		{
			return (InPlaceBitmapMetadataWriter)base.Clone();
		}

		// Token: 0x0600552B RID: 21803 RVA: 0x0019E5F1 File Offset: 0x0019CBF1
		protected override Freezable CreateInstanceCore()
		{
			throw new InvalidOperationException(SR.Get("Image_InplaceMetadataNoCopy"));
		}

		// Token: 0x0600552C RID: 21804 RVA: 0x0019E5F1 File Offset: 0x0019CBF1
		protected override void CloneCore(Freezable sourceFreezable)
		{
			throw new InvalidOperationException(SR.Get("Image_InplaceMetadataNoCopy"));
		}

		// Token: 0x0600552D RID: 21805 RVA: 0x0019E5F1 File Offset: 0x0019CBF1
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			throw new InvalidOperationException(SR.Get("Image_InplaceMetadataNoCopy"));
		}

		// Token: 0x0600552E RID: 21806 RVA: 0x0019E5F1 File Offset: 0x0019CBF1
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			throw new InvalidOperationException(SR.Get("Image_InplaceMetadataNoCopy"));
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x0019E5F1 File Offset: 0x0019CBF1
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			throw new InvalidOperationException(SR.Get("Image_InplaceMetadataNoCopy"));
		}

		// Token: 0x04002F7A RID: 12154
		private SafeMILHandle _fmeHandle;
	}
}
