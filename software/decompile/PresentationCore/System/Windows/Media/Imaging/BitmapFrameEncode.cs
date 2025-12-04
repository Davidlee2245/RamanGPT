using System;
using System.Collections.ObjectModel;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000883 RID: 2179
	internal sealed class BitmapFrameEncode : BitmapFrame
	{
		// Token: 0x060055AF RID: 21935 RVA: 0x001A07F8 File Offset: 0x0019EDF8
		internal BitmapFrameEncode(BitmapSource source, BitmapSource thumbnail, BitmapMetadata metadata, ReadOnlyCollection<ColorContext> colorContexts) : base(true)
		{
			this._bitmapInit.BeginInit();
			this._source = source;
			base.WicSourceHandle = this._source.WicSourceHandle;
			base.IsSourceCached = this._source.IsSourceCached;
			this._isColorCorrected = this._source._isColorCorrected;
			this._thumbnail = thumbnail;
			this._readOnlycolorContexts = colorContexts;
			this.InternalMetadata = metadata;
			this._syncObject = source.SyncObject;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x060055B0 RID: 21936 RVA: 0x0019E845 File Offset: 0x0019CE45
		private BitmapFrameEncode() : base(true)
		{
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060055B1 RID: 21937 RVA: 0x00122D9D File Offset: 0x0012139D
		// (set) Token: 0x060055B2 RID: 21938 RVA: 0x00113D47 File Offset: 0x00112347
		public override Uri BaseUri
		{
			get
			{
				base.ReadPreamble();
				return null;
			}
			set
			{
				base.WritePreamble();
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060055B3 RID: 21939 RVA: 0x001A0884 File Offset: 0x0019EE84
		public override BitmapSource Thumbnail
		{
			get
			{
				base.ReadPreamble();
				return this._thumbnail;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060055B4 RID: 21940 RVA: 0x0019E875 File Offset: 0x0019CE75
		public override ImageMetadata Metadata
		{
			get
			{
				base.ReadPreamble();
				return this.InternalMetadata;
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060055B5 RID: 21941 RVA: 0x00122D9D File Offset: 0x0012139D
		public override BitmapDecoder Decoder
		{
			get
			{
				base.ReadPreamble();
				return null;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060055B6 RID: 21942 RVA: 0x001A0892 File Offset: 0x0019EE92
		public override ReadOnlyCollection<ColorContext> ColorContexts
		{
			get
			{
				base.ReadPreamble();
				return this._readOnlycolorContexts;
			}
		}

		// Token: 0x060055B7 RID: 21943 RVA: 0x00122D9D File Offset: 0x0012139D
		public override InPlaceBitmapMetadataWriter CreateInPlaceBitmapMetadataWriter()
		{
			base.ReadPreamble();
			return null;
		}

		// Token: 0x060055B8 RID: 21944 RVA: 0x001A08A0 File Offset: 0x0019EEA0
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapFrameEncode();
		}

		// Token: 0x060055B9 RID: 21945 RVA: 0x001A08A8 File Offset: 0x0019EEA8
		private void CopyCommon(BitmapFrameEncode sourceBitmapFrameEncode)
		{
			this._bitmapInit.BeginInit();
			this._source = sourceBitmapFrameEncode._source;
			this._thumbnail = sourceBitmapFrameEncode._thumbnail;
			this._readOnlycolorContexts = sourceBitmapFrameEncode.ColorContexts;
			if (sourceBitmapFrameEncode.InternalMetadata != null)
			{
				this.InternalMetadata = sourceBitmapFrameEncode.InternalMetadata.Clone();
			}
			this._bitmapInit.EndInit();
		}

		// Token: 0x060055BA RID: 21946 RVA: 0x001A0908 File Offset: 0x0019EF08
		protected override void CloneCore(Freezable sourceFreezable)
		{
			BitmapFrameEncode sourceBitmapFrameEncode = (BitmapFrameEncode)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameEncode);
		}

		// Token: 0x060055BB RID: 21947 RVA: 0x001A092C File Offset: 0x0019EF2C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			BitmapFrameEncode sourceBitmapFrameEncode = (BitmapFrameEncode)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameEncode);
		}

		// Token: 0x060055BC RID: 21948 RVA: 0x001A0950 File Offset: 0x0019EF50
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapFrameEncode sourceBitmapFrameEncode = (BitmapFrameEncode)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameEncode);
		}

		// Token: 0x060055BD RID: 21949 RVA: 0x001A0974 File Offset: 0x0019EF74
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapFrameEncode sourceBitmapFrameEncode = (BitmapFrameEncode)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameEncode);
		}

		// Token: 0x060055BE RID: 21950 RVA: 0x001A0996 File Offset: 0x0019EF96
		internal override void FinalizeCreation()
		{
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060055BF RID: 21951 RVA: 0x001A09A5 File Offset: 0x0019EFA5
		// (set) Token: 0x060055C0 RID: 21952 RVA: 0x001A09B3 File Offset: 0x0019EFB3
		internal override BitmapMetadata InternalMetadata
		{
			get
			{
				base.CheckIfSiteOfOrigin();
				return this._metadata;
			}
			set
			{
				base.CheckIfSiteOfOrigin();
				this._metadata = value;
			}
		}

		// Token: 0x04002FD4 RID: 12244
		private BitmapSource _source;
	}
}
