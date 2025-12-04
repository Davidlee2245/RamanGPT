using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086B RID: 2155
	public class BitmapMetadata : ImageMetadata, IEnumerable, IEnumerable<string>
	{
		// Token: 0x060054A8 RID: 21672 RVA: 0x0019D010 File Offset: 0x0019B610
		public BitmapMetadata(string containerFormat)
		{
			if (containerFormat == null)
			{
				throw new ArgumentNullException("containerFormat");
			}
			Guid containerFormat2 = default(Guid);
			HRESULT.Check(UnsafeNativeMethods.WICCodec.WICMapShortNameToGuid(containerFormat, ref containerFormat2));
			this.Init(containerFormat2, false, false);
		}

		// Token: 0x060054A9 RID: 21673 RVA: 0x0019D05A File Offset: 0x0019B65A
		internal BitmapMetadata()
		{
			this._metadataHandle = null;
			this._readOnly = true;
			this._fixedSize = false;
			this._blockWriter = null;
		}

		// Token: 0x060054AA RID: 21674 RVA: 0x0019D089 File Offset: 0x0019B689
		internal BitmapMetadata(SafeMILHandle metadataHandle, bool readOnly, bool fixedSize, object syncObject)
		{
			this._metadataHandle = metadataHandle;
			this._readOnly = readOnly;
			this._fixedSize = fixedSize;
			this._blockWriter = null;
			this._syncObject = syncObject;
		}

		// Token: 0x060054AB RID: 21675 RVA: 0x0019D0C0 File Offset: 0x0019B6C0
		internal BitmapMetadata(BitmapMetadata bitmapMetadata)
		{
			if (bitmapMetadata == null)
			{
				throw new ArgumentNullException("bitmapMetadata");
			}
			this.Init(bitmapMetadata.GuidFormat, false, bitmapMetadata._fixedSize);
		}

		// Token: 0x060054AC RID: 21676 RVA: 0x0019D0F4 File Offset: 0x0019B6F4
		private void Init(Guid containerFormat, bool readOnly, bool fixedSize)
		{
			int hr = 0;
			IntPtr zero = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
				hr = UnsafeNativeMethods.WICImagingFactory.CreateQueryWriter(factoryMaker.ImagingFactoryPtr, ref containerFormat, ref guid, out zero);
			}
			if (HRESULT.Succeeded(hr))
			{
				this._readOnly = readOnly;
				this._fixedSize = fixedSize;
				this._blockWriter = null;
				this._metadataHandle = new SafeMILHandle(zero);
				this._syncObject = this._metadataHandle;
				return;
			}
			this.InitializeFromBlockWriter(containerFormat, readOnly, fixedSize);
		}

		// Token: 0x060054AD RID: 21677 RVA: 0x0019D188 File Offset: 0x0019B788
		private void InitializeFromBlockWriter(Guid containerFormat, bool readOnly, bool fixedSize)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					this._blockWriter = new BitmapMetadata.BitmapMetadataBlockWriter(containerFormat, fixedSize);
					intPtr = Marshal.GetComInterfaceForObject(this._blockWriter, typeof(BitmapMetadata.IWICMetadataBlockWriter));
					HRESULT.Check(UnsafeNativeMethods.WICComponentFactory.CreateQueryWriterFromBlockWriter(factoryMaker.ImagingFactoryPtr, intPtr, ref zero));
					this._readOnly = readOnly;
					this._fixedSize = fixedSize;
					this._metadataHandle = new SafeMILHandle(zero);
					zero = IntPtr.Zero;
					this._syncObject = this._metadataHandle;
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.Release(intPtr);
					}
					if (zero != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.Release(zero);
					}
				}
			}
		}

		// Token: 0x060054AE RID: 21678 RVA: 0x0019D25C File Offset: 0x0019B85C
		private void InitializeFromBlockWriter(BitmapMetadata.BitmapMetadataBlockWriter sourceBlockWriter, object syncObject)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					this._blockWriter = new BitmapMetadata.BitmapMetadataBlockWriter(sourceBlockWriter, syncObject);
					intPtr = Marshal.GetComInterfaceForObject(this._blockWriter, typeof(BitmapMetadata.IWICMetadataBlockWriter));
					HRESULT.Check(UnsafeNativeMethods.WICComponentFactory.CreateQueryWriterFromBlockWriter(factoryMaker.ImagingFactoryPtr, intPtr, ref zero));
					this._readOnly = false;
					this._fixedSize = false;
					this._metadataHandle = new SafeMILHandle(zero);
					zero = IntPtr.Zero;
					this._syncObject = this._metadataHandle;
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.Release(intPtr);
					}
					if (zero != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.Release(zero);
					}
				}
			}
		}

		// Token: 0x060054AF RID: 21679 RVA: 0x0019D330 File Offset: 0x0019B930
		private void InitializeFromMetadataWriter(SafeMILHandle metadataHandle, object syncObject)
		{
			IntPtr zero = IntPtr.Zero;
			Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
			try
			{
				int hr;
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					lock (syncObject)
					{
						hr = UnsafeNativeMethods.WICImagingFactory.CreateQueryWriterFromReader(factoryMaker.ImagingFactoryPtr, metadataHandle, ref guid, out zero);
					}
				}
				if (HRESULT.Succeeded(hr))
				{
					this._readOnly = false;
					this._fixedSize = false;
					this._blockWriter = null;
					this._metadataHandle = new SafeMILHandle(zero);
					zero = IntPtr.Zero;
					this._syncObject = this._metadataHandle;
				}
				else if (!HRESULT.IsWindowsCodecError(hr))
				{
					HRESULT.Check(hr);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					UnsafeNativeMethods.MILUnknown.Release(zero);
				}
			}
		}

		// Token: 0x060054B0 RID: 21680 RVA: 0x0019D418 File Offset: 0x0019BA18
		public new BitmapMetadata Clone()
		{
			return (BitmapMetadata)base.Clone();
		}

		// Token: 0x060054B1 RID: 21681 RVA: 0x0019D425 File Offset: 0x0019BA25
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapMetadata();
		}

		// Token: 0x060054B2 RID: 21682 RVA: 0x0019D42C File Offset: 0x0019BA2C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			BitmapMetadata sourceBitmapMetadata = (BitmapMetadata)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmapMetadata);
		}

		// Token: 0x060054B3 RID: 21683 RVA: 0x0019D450 File Offset: 0x0019BA50
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			BitmapMetadata sourceBitmapMetadata = (BitmapMetadata)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmapMetadata);
		}

		// Token: 0x060054B4 RID: 21684 RVA: 0x0019D474 File Offset: 0x0019BA74
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapMetadata sourceBitmapMetadata = (BitmapMetadata)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapMetadata);
		}

		// Token: 0x060054B5 RID: 21685 RVA: 0x0019D498 File Offset: 0x0019BA98
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapMetadata sourceBitmapMetadata = (BitmapMetadata)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapMetadata);
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060054B6 RID: 21686 RVA: 0x0019D4BC File Offset: 0x0019BABC
		public string Format
		{
			get
			{
				this.EnsureBitmapMetadata();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				Guid guidFormat = this.GuidFormat;
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICCodec.WICMapGuidToShortName(ref guidFormat, 0U, stringBuilder, ref num));
					if (num > 0U)
					{
						stringBuilder = new StringBuilder((int)num);
						HRESULT.Check(UnsafeNativeMethods.WICCodec.WICMapGuidToShortName(ref guidFormat, num, stringBuilder, ref num));
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060054B7 RID: 21687 RVA: 0x0019D53C File Offset: 0x0019BB3C
		public string Location
		{
			get
			{
				StringBuilder stringBuilder = null;
				uint num = 0U;
				this.EnsureBitmapMetadata();
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryReader.GetLocation(this._metadataHandle, 0U, stringBuilder, out num));
					if (num > 0U)
					{
						stringBuilder = new StringBuilder((int)num);
						HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryReader.GetLocation(this._metadataHandle, num, stringBuilder, out num));
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x0019D5BC File Offset: 0x0019BBBC
		public bool IsReadOnly
		{
			get
			{
				this.EnsureBitmapMetadata();
				return this._readOnly;
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060054B9 RID: 21689 RVA: 0x0019D5CA File Offset: 0x0019BBCA
		public bool IsFixedSize
		{
			get
			{
				this.EnsureBitmapMetadata();
				return this._fixedSize;
			}
		}

		// Token: 0x060054BA RID: 21690 RVA: 0x0019D5D8 File Offset: 0x0019BBD8
		public void SetQuery(string query, object value)
		{
			base.WritePreamble();
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.Get("Image_MetadataReadOnly"));
			}
			this._setQueryString = query;
			this._setQueryValue = value;
			this.EnsureBitmapMetadata();
			PROPVARIANT propvariant = default(PROPVARIANT);
			try
			{
				propvariant.Init(value);
				object syncObject;
				if (propvariant.RequiresSyncObject)
				{
					BitmapMetadata bitmapMetadata = value as BitmapMetadata;
					Invariant.Assert(bitmapMetadata != null);
					bitmapMetadata.VerifyAccess();
					syncObject = bitmapMetadata._syncObject;
					lock (syncObject)
					{
						object syncObject2 = this._syncObject;
						lock (syncObject2)
						{
							HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryWriter.SetMetadataByName(this._metadataHandle, query, ref propvariant));
							goto IL_100;
						}
					}
				}
				syncObject = this._syncObject;
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryWriter.SetMetadataByName(this._metadataHandle, query, ref propvariant));
				}
			}
			finally
			{
				propvariant.Clear();
			}
			IL_100:
			base.WritePostscript();
		}

		// Token: 0x060054BB RID: 21691 RVA: 0x0019D720 File Offset: 0x0019BD20
		public object GetQuery(string query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.EnsureBitmapMetadata();
			PROPVARIANT propvariant = default(PROPVARIANT);
			try
			{
				propvariant.Init(null);
				object syncObject = this._syncObject;
				int metadataByName;
				lock (syncObject)
				{
					metadataByName = UnsafeNativeMethods.WICMetadataQueryReader.GetMetadataByName(this._metadataHandle, query, ref propvariant);
				}
				if (metadataByName != -2003292352)
				{
					HRESULT.Check(metadataByName);
					object obj = propvariant.ToObject(this._syncObject);
					if (base.IsFrozenInternal)
					{
						BitmapMetadata bitmapMetadata = obj as BitmapMetadata;
						if (bitmapMetadata != null)
						{
							bitmapMetadata.Freeze();
						}
					}
					return obj;
				}
			}
			finally
			{
				propvariant.Clear();
			}
			return null;
		}

		// Token: 0x060054BC RID: 21692 RVA: 0x0019D7E4 File Offset: 0x0019BDE4
		public void RemoveQuery(string query)
		{
			base.WritePreamble();
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.Get("Image_MetadataReadOnly"));
			}
			this.EnsureBitmapMetadata();
			object syncObject = this._syncObject;
			int num;
			lock (syncObject)
			{
				num = UnsafeNativeMethods.WICMetadataQueryWriter.RemoveMetadataByName(this._metadataHandle, query);
			}
			if (num != -2003292352)
			{
				HRESULT.Check(num);
			}
		}

		// Token: 0x060054BD RID: 21693 RVA: 0x0019D86C File Offset: 0x0019BE6C
		IEnumerator IEnumerable.GetEnumerator()
		{
			this.EnsureBitmapMetadata();
			return new BitmapMetadataEnumerator(this._metadataHandle);
		}

		// Token: 0x060054BE RID: 21694 RVA: 0x0019D86C File Offset: 0x0019BE6C
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			this.EnsureBitmapMetadata();
			return new BitmapMetadataEnumerator(this._metadataHandle);
		}

		// Token: 0x060054BF RID: 21695 RVA: 0x0019D884 File Offset: 0x0019BE84
		public bool ContainsQuery(string query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.EnsureBitmapMetadata();
			object syncObject = this._syncObject;
			int hr;
			lock (syncObject)
			{
				hr = UnsafeNativeMethods.WICMetadataQueryReader.ContainsMetadataByName(this._metadataHandle, query, IntPtr.Zero);
			}
			if (HRESULT.IsWindowsCodecError(hr))
			{
				return false;
			}
			HRESULT.Check(hr);
			return true;
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060054C0 RID: 21696 RVA: 0x0019D8F8 File Offset: 0x0019BEF8
		// (set) Token: 0x060054C1 RID: 21697 RVA: 0x0019D924 File Offset: 0x0019BF24
		public ReadOnlyCollection<string> Author
		{
			get
			{
				string[] array = this.GetQuery("System.Author") as string[];
				if (array != null)
				{
					return new ReadOnlyCollection<string>(array);
				}
				return null;
			}
			set
			{
				string[] array = null;
				if (value != null)
				{
					array = new string[value.Count];
					value.CopyTo(array, 0);
				}
				this.SetQuery("System.Author", array);
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060054C2 RID: 21698 RVA: 0x0019D956 File Offset: 0x0019BF56
		// (set) Token: 0x060054C3 RID: 21699 RVA: 0x0019D968 File Offset: 0x0019BF68
		public string Title
		{
			get
			{
				return this.GetQuery("System.Title") as string;
			}
			set
			{
				this.SetQuery("System.Title", value);
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060054C4 RID: 21700 RVA: 0x0019D978 File Offset: 0x0019BF78
		// (set) Token: 0x060054C5 RID: 21701 RVA: 0x0019D9B8 File Offset: 0x0019BFB8
		public int Rating
		{
			get
			{
				object query = this.GetQuery("System.SimpleRating");
				if (query != null && query.GetType() == typeof(ushort))
				{
					return Convert.ToInt32(query, CultureInfo.InvariantCulture);
				}
				return 0;
			}
			set
			{
				this.SetQuery("System.SimpleRating", Convert.ToUInt16(value, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x060054C6 RID: 21702 RVA: 0x0019D9DA File Offset: 0x0019BFDA
		// (set) Token: 0x060054C7 RID: 21703 RVA: 0x0019D9EC File Offset: 0x0019BFEC
		public string Subject
		{
			get
			{
				return this.GetQuery("System.Subject") as string;
			}
			set
			{
				this.SetQuery("System.Subject", value);
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x060054C8 RID: 21704 RVA: 0x0019D9FA File Offset: 0x0019BFFA
		// (set) Token: 0x060054C9 RID: 21705 RVA: 0x0019DA0C File Offset: 0x0019C00C
		public string Comment
		{
			get
			{
				return this.GetQuery("System.Comment") as string;
			}
			set
			{
				this.SetQuery("System.Comment", value);
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x060054CA RID: 21706 RVA: 0x0019DA1C File Offset: 0x0019C01C
		// (set) Token: 0x060054CB RID: 21707 RVA: 0x0019DA78 File Offset: 0x0019C078
		public string DateTaken
		{
			get
			{
				object query = this.GetQuery("System.Photo.DateTaken");
				if (query != null && query.GetType() == typeof(FILETIME))
				{
					FILETIME filetime = (FILETIME)query;
					return DateTime.FromFileTime(((long)filetime.dwHighDateTime << 32) + (long)((ulong)filetime.dwLowDateTime)).ToString();
				}
				return null;
			}
			set
			{
				DateTime dateTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				PROPVARIANT propvariant = default(PROPVARIANT);
				propvariant.varType = 64;
				long num = dateTime.ToFileTime();
				propvariant.filetime.dwLowDateTime = (int)num;
				propvariant.filetime.dwHighDateTime = (int)(num >> 32 & (long)((ulong)-1));
				object value2 = propvariant.ToObject(this._syncObject);
				this.SetQuery("System.Photo.DateTaken", value2);
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x060054CC RID: 21708 RVA: 0x0019DAE6 File Offset: 0x0019C0E6
		// (set) Token: 0x060054CD RID: 21709 RVA: 0x0019DAF8 File Offset: 0x0019C0F8
		public string ApplicationName
		{
			get
			{
				return this.GetQuery("System.ApplicationName") as string;
			}
			set
			{
				this.SetQuery("System.ApplicationName", value);
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x060054CE RID: 21710 RVA: 0x0019DB06 File Offset: 0x0019C106
		// (set) Token: 0x060054CF RID: 21711 RVA: 0x0019DB18 File Offset: 0x0019C118
		public string Copyright
		{
			get
			{
				return this.GetQuery("System.Copyright") as string;
			}
			set
			{
				this.SetQuery("System.Copyright", value);
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x060054D0 RID: 21712 RVA: 0x0019DB26 File Offset: 0x0019C126
		// (set) Token: 0x060054D1 RID: 21713 RVA: 0x0019DB38 File Offset: 0x0019C138
		public string CameraManufacturer
		{
			get
			{
				return this.GetQuery("System.Photo.CameraManufacturer") as string;
			}
			set
			{
				this.SetQuery("System.Photo.CameraManufacturer", value);
			}
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060054D2 RID: 21714 RVA: 0x0019DB46 File Offset: 0x0019C146
		// (set) Token: 0x060054D3 RID: 21715 RVA: 0x0019DB58 File Offset: 0x0019C158
		public string CameraModel
		{
			get
			{
				return this.GetQuery("System.Photo.CameraModel") as string;
			}
			set
			{
				this.SetQuery("System.Photo.CameraModel", value);
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x060054D4 RID: 21716 RVA: 0x0019DB68 File Offset: 0x0019C168
		// (set) Token: 0x060054D5 RID: 21717 RVA: 0x0019DB94 File Offset: 0x0019C194
		public ReadOnlyCollection<string> Keywords
		{
			get
			{
				string[] array = this.GetQuery("System.Keywords") as string[];
				if (array != null)
				{
					return new ReadOnlyCollection<string>(array);
				}
				return null;
			}
			set
			{
				string[] array = null;
				if (value != null)
				{
					array = new string[value.Count];
					value.CopyTo(array, 0);
				}
				this.SetQuery("System.Keywords", array);
			}
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x0019DBC8 File Offset: 0x0019C1C8
		private void CopyCommon(BitmapMetadata sourceBitmapMetadata)
		{
			BitmapMetadata.BitmapMetadataBlockWriter blockWriter = sourceBitmapMetadata.BlockWriter;
			if (blockWriter == null)
			{
				this.InitializeFromMetadataWriter(sourceBitmapMetadata._metadataHandle, sourceBitmapMetadata._syncObject);
			}
			if (this._metadataHandle == null)
			{
				if (blockWriter != null)
				{
					this.InitializeFromBlockWriter(blockWriter, sourceBitmapMetadata._syncObject);
				}
				else
				{
					this.InitializeFromBlockWriter(sourceBitmapMetadata.GuidFormat, false, false);
					this.SetQuery("/", sourceBitmapMetadata);
				}
			}
			this._fixedSize = sourceBitmapMetadata._fixedSize;
		}

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x060054D7 RID: 21719 RVA: 0x0019DC34 File Offset: 0x0019C234
		internal Guid GuidFormat
		{
			get
			{
				Guid result = default(Guid);
				this.EnsureBitmapMetadata();
				HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryReader.GetContainerFormat(this._metadataHandle, out result));
				return result;
			}
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060054D8 RID: 21720 RVA: 0x0019DC62 File Offset: 0x0019C262
		internal SafeMILHandle InternalMetadataHandle
		{
			get
			{
				return this._metadataHandle;
			}
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x060054D9 RID: 21721 RVA: 0x0019DC6A File Offset: 0x0019C26A
		internal object SyncObject
		{
			get
			{
				return this._syncObject;
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x060054DA RID: 21722 RVA: 0x0019DC72 File Offset: 0x0019C272
		internal BitmapMetadata.BitmapMetadataBlockWriter BlockWriter
		{
			get
			{
				return this._blockWriter;
			}
		}

		// Token: 0x060054DB RID: 21723 RVA: 0x0019DC7A File Offset: 0x0019C27A
		private void EnsureBitmapMetadata()
		{
			base.ReadPreamble();
			if (this._metadataHandle == null)
			{
				throw new InvalidOperationException(SR.Get("Image_MetadataInitializationIncomplete"));
			}
		}

		// Token: 0x04002F5F RID: 12127
		private const string policy_Author = "System.Author";

		// Token: 0x04002F60 RID: 12128
		private const string policy_Title = "System.Title";

		// Token: 0x04002F61 RID: 12129
		private const string policy_Subject = "System.Subject";

		// Token: 0x04002F62 RID: 12130
		private const string policy_Comment = "System.Comment";

		// Token: 0x04002F63 RID: 12131
		private const string policy_Keywords = "System.Keywords";

		// Token: 0x04002F64 RID: 12132
		private const string policy_DateTaken = "System.Photo.DateTaken";

		// Token: 0x04002F65 RID: 12133
		private const string policy_ApplicationName = "System.ApplicationName";

		// Token: 0x04002F66 RID: 12134
		private const string policy_Copyright = "System.Copyright";

		// Token: 0x04002F67 RID: 12135
		private const string policy_CameraManufacturer = "System.Photo.CameraManufacturer";

		// Token: 0x04002F68 RID: 12136
		private const string policy_CameraModel = "System.Photo.CameraModel";

		// Token: 0x04002F69 RID: 12137
		private const string policy_Rating = "System.SimpleRating";

		// Token: 0x04002F6A RID: 12138
		private SafeMILHandle _metadataHandle;

		// Token: 0x04002F6B RID: 12139
		private BitmapMetadata.BitmapMetadataBlockWriter _blockWriter;

		// Token: 0x04002F6C RID: 12140
		private bool _readOnly;

		// Token: 0x04002F6D RID: 12141
		private bool _fixedSize;

		// Token: 0x04002F6E RID: 12142
		private object _setQueryValue;

		// Token: 0x04002F6F RID: 12143
		private string _setQueryString;

		// Token: 0x04002F70 RID: 12144
		private object _syncObject = new object();

		// Token: 0x0200088A RID: 2186
		[Guid("FEAA2A8D-B3F3-43E4-B25C-D1DE990A1AE1")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IWICMetadataBlockReader
		{
			// Token: 0x0600568C RID: 22156
			[PreserveSig]
			int GetContainerFormat(out Guid containerFormat);

			// Token: 0x0600568D RID: 22157
			[PreserveSig]
			int GetCount(out uint count);

			// Token: 0x0600568E RID: 22158
			[PreserveSig]
			int GetReaderByIndex(uint index, out IntPtr ppIMetadataReader);

			// Token: 0x0600568F RID: 22159
			[PreserveSig]
			int GetEnumerator(out IntPtr pIEnumMetadata);
		}

		// Token: 0x0200088B RID: 2187
		[Guid("08FB9676-B444-41E8-8DBE-6A53A542BFF1")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IWICMetadataBlockWriter : BitmapMetadata.IWICMetadataBlockReader
		{
			// Token: 0x06005690 RID: 22160
			[PreserveSig]
			int GetContainerFormat(out Guid containerFormat);

			// Token: 0x06005691 RID: 22161
			[PreserveSig]
			int GetCount(out uint count);

			// Token: 0x06005692 RID: 22162
			[PreserveSig]
			int GetReaderByIndex(uint index, out IntPtr ppIMetadataReader);

			// Token: 0x06005693 RID: 22163
			[PreserveSig]
			int GetEnumerator(out IntPtr pIEnumMetadata);

			// Token: 0x06005694 RID: 22164
			[PreserveSig]
			int InitializeFromBlockReader(IntPtr pIBlockReader);

			// Token: 0x06005695 RID: 22165
			[PreserveSig]
			int GetWriterByIndex(uint index, out IntPtr ppIMetadataWriter);

			// Token: 0x06005696 RID: 22166
			[PreserveSig]
			int AddWriter(IntPtr pIMetadataWriter);

			// Token: 0x06005697 RID: 22167
			[PreserveSig]
			int SetWriterByIndex(uint index, IntPtr pIMetadataWriter);

			// Token: 0x06005698 RID: 22168
			[PreserveSig]
			int RemoveWriterByIndex(uint index);
		}

		// Token: 0x0200088C RID: 2188
		[ClassInterface(ClassInterfaceType.None)]
		internal sealed class BitmapMetadataBlockWriter : BitmapMetadata.IWICMetadataBlockWriter, BitmapMetadata.IWICMetadataBlockReader
		{
			// Token: 0x06005699 RID: 22169 RVA: 0x001A3628 File Offset: 0x001A1C28
			internal BitmapMetadataBlockWriter(Guid containerFormat, bool fixedSize)
			{
				this._fixedSize = fixedSize;
				this._containerFormat = containerFormat;
				this._metadataBlocks = new ArrayList();
			}

			// Token: 0x0600569A RID: 22170 RVA: 0x001A364C File Offset: 0x001A1C4C
			internal BitmapMetadataBlockWriter(BitmapMetadata.BitmapMetadataBlockWriter blockWriter, object syncObject)
			{
				Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
				this._fixedSize = blockWriter._fixedSize;
				this._containerFormat = blockWriter._containerFormat;
				this._metadataBlocks = new ArrayList();
				ArrayList metadataBlocks = blockWriter.MetadataBlocks;
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					foreach (object obj in metadataBlocks)
					{
						SafeMILHandle pIMetadataReader = (SafeMILHandle)obj;
						lock (syncObject)
						{
							IntPtr zero = IntPtr.Zero;
							try
							{
								HRESULT.Check(UnsafeNativeMethods.WICComponentFactory.CreateMetadataWriterFromReader(factoryMaker.ImagingFactoryPtr, pIMetadataReader, ref guid, out zero));
								SafeMILHandle value = new SafeMILHandle(zero);
								zero = IntPtr.Zero;
								this._metadataBlocks.Add(value);
							}
							finally
							{
								if (zero != IntPtr.Zero)
								{
									UnsafeNativeMethods.MILUnknown.Release(zero);
								}
							}
						}
					}
				}
			}

			// Token: 0x0600569B RID: 22171 RVA: 0x001A3780 File Offset: 0x001A1D80
			public int GetContainerFormat(out Guid containerFormat)
			{
				containerFormat = this._containerFormat;
				return 0;
			}

			// Token: 0x0600569C RID: 22172 RVA: 0x001A378F File Offset: 0x001A1D8F
			public int GetCount(out uint count)
			{
				count = (uint)this._metadataBlocks.Count;
				return 0;
			}

			// Token: 0x0600569D RID: 22173 RVA: 0x001A37A0 File Offset: 0x001A1DA0
			public int GetReaderByIndex(uint index, out IntPtr pIMetadataReader)
			{
				if ((ulong)index >= (ulong)((long)this._metadataBlocks.Count))
				{
					pIMetadataReader = IntPtr.Zero;
					return -2003292352;
				}
				SafeMILHandle pIUnknown = (SafeMILHandle)this._metadataBlocks[(int)index];
				Guid iid_IWICMetadataReader = MILGuidData.IID_IWICMetadataReader;
				return UnsafeNativeMethods.MILUnknown.QueryInterface(pIUnknown, ref iid_IWICMetadataReader, out pIMetadataReader);
			}

			// Token: 0x0600569E RID: 22174 RVA: 0x001A37EC File Offset: 0x001A1DEC
			public int GetEnumerator(out IntPtr pIEnumMetadata)
			{
				BitmapMetadata.BitmapMetadataBlockWriterEnumerator o = new BitmapMetadata.BitmapMetadataBlockWriterEnumerator(this);
				pIEnumMetadata = Marshal.GetComInterfaceForObject(o, typeof(BitmapMetadata.IEnumUnknown));
				return 0;
			}

			// Token: 0x0600569F RID: 22175 RVA: 0x001A3814 File Offset: 0x001A1E14
			public int InitializeFromBlockReader(IntPtr pIBlockReader)
			{
				Invariant.Assert(pIBlockReader != IntPtr.Zero);
				int num = 0;
				uint num2 = 0U;
				Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
				ArrayList arrayList = new ArrayList();
				num = UnsafeNativeMethods.WICMetadataBlockReader.GetCount(pIBlockReader, out num2);
				if (HRESULT.Succeeded(num))
				{
					using (FactoryMaker factoryMaker = new FactoryMaker())
					{
						for (uint num3 = 0U; num3 < num2; num3 += 1U)
						{
							SafeMILHandle safeMILHandle = null;
							IntPtr zero = IntPtr.Zero;
							try
							{
								num = UnsafeNativeMethods.WICMetadataBlockReader.GetReaderByIndex(pIBlockReader, num3, out safeMILHandle);
								if (HRESULT.Failed(num))
								{
									break;
								}
								num = UnsafeNativeMethods.WICComponentFactory.CreateMetadataWriterFromReader(factoryMaker.ImagingFactoryPtr, safeMILHandle, ref guid, out zero);
								if (HRESULT.Failed(num))
								{
									break;
								}
								SafeMILHandle value = new SafeMILHandle(zero);
								zero = IntPtr.Zero;
								arrayList.Add(value);
							}
							finally
							{
								if (safeMILHandle != null)
								{
									safeMILHandle.Dispose();
								}
								if (zero != IntPtr.Zero)
								{
									UnsafeNativeMethods.MILUnknown.Release(zero);
								}
							}
						}
					}
					this._metadataBlocks = arrayList;
				}
				return num;
			}

			// Token: 0x060056A0 RID: 22176 RVA: 0x001A3920 File Offset: 0x001A1F20
			public int GetWriterByIndex(uint index, out IntPtr pIMetadataWriter)
			{
				if ((ulong)index >= (ulong)((long)this._metadataBlocks.Count))
				{
					pIMetadataWriter = IntPtr.Zero;
					return -2003292352;
				}
				SafeMILHandle pIUnknown = (SafeMILHandle)this._metadataBlocks[(int)index];
				Guid iid_IWICMetadataWriter = MILGuidData.IID_IWICMetadataWriter;
				return UnsafeNativeMethods.MILUnknown.QueryInterface(pIUnknown, ref iid_IWICMetadataWriter, out pIMetadataWriter);
			}

			// Token: 0x060056A1 RID: 22177 RVA: 0x001A396C File Offset: 0x001A1F6C
			public int AddWriter(IntPtr pIMetadataWriter)
			{
				if (pIMetadataWriter == IntPtr.Zero)
				{
					return -2147483645;
				}
				if (this._fixedSize && this._metadataBlocks.Count > 0)
				{
					return -2003292287;
				}
				SafeMILHandle safeMILHandle = new SafeMILHandle(pIMetadataWriter);
				UnsafeNativeMethods.MILUnknown.AddRef(safeMILHandle);
				this._metadataBlocks.Add(safeMILHandle);
				return 0;
			}

			// Token: 0x060056A2 RID: 22178 RVA: 0x001A39C4 File Offset: 0x001A1FC4
			public int SetWriterByIndex(uint index, IntPtr pIMetadataWriter)
			{
				if ((ulong)index >= (ulong)((long)this._metadataBlocks.Count))
				{
					return -2003292352;
				}
				if (pIMetadataWriter == IntPtr.Zero)
				{
					return -2147483645;
				}
				if (this._fixedSize)
				{
					return -2003292287;
				}
				SafeMILHandle safeMILHandle = new SafeMILHandle(pIMetadataWriter);
				UnsafeNativeMethods.MILUnknown.AddRef(safeMILHandle);
				this._metadataBlocks[(int)index] = safeMILHandle;
				return 0;
			}

			// Token: 0x060056A3 RID: 22179 RVA: 0x001A3A24 File Offset: 0x001A2024
			public int RemoveWriterByIndex(uint index)
			{
				if ((ulong)index >= (ulong)((long)this._metadataBlocks.Count))
				{
					return -2003292352;
				}
				if (this._fixedSize)
				{
					return -2003292287;
				}
				this._metadataBlocks.Remove(index);
				return 0;
			}

			// Token: 0x17001233 RID: 4659
			// (get) Token: 0x060056A4 RID: 22180 RVA: 0x001A3A5C File Offset: 0x001A205C
			internal ArrayList MetadataBlocks
			{
				get
				{
					return this._metadataBlocks;
				}
			}

			// Token: 0x0400301A RID: 12314
			private bool _fixedSize;

			// Token: 0x0400301B RID: 12315
			private Guid _containerFormat;

			// Token: 0x0400301C RID: 12316
			private ArrayList _metadataBlocks;
		}

		// Token: 0x0200088D RID: 2189
		[ClassInterface(ClassInterfaceType.None)]
		internal sealed class BitmapMetadataBlockWriterEnumerator : BitmapMetadata.IEnumUnknown
		{
			// Token: 0x060056A5 RID: 22181 RVA: 0x001A3A64 File Offset: 0x001A2064
			internal BitmapMetadataBlockWriterEnumerator(BitmapMetadata.BitmapMetadataBlockWriter blockWriter)
			{
				this._metadataBlocks = blockWriter.MetadataBlocks;
				this._index = 0U;
			}

			// Token: 0x060056A6 RID: 22182 RVA: 0x001A3A80 File Offset: 0x001A2080
			public int Next(uint celt, out IntPtr rgelt, ref uint pceltFetched)
			{
				if (celt > 1U)
				{
					rgelt = IntPtr.Zero;
					pceltFetched = 0U;
					return -2003292287;
				}
				if ((ulong)this._index >= (ulong)((long)this._metadataBlocks.Count) || celt == 0U)
				{
					rgelt = IntPtr.Zero;
					pceltFetched = 0U;
					return 1;
				}
				SafeMILHandle pIUnknown = (SafeMILHandle)this._metadataBlocks[(int)this._index];
				Guid iid_IWICMetadataReader = MILGuidData.IID_IWICMetadataReader;
				int num = UnsafeNativeMethods.MILUnknown.QueryInterface(pIUnknown, ref iid_IWICMetadataReader, out rgelt);
				if (HRESULT.Succeeded(num))
				{
					pceltFetched = 1U;
					this._index += 1U;
				}
				return num;
			}

			// Token: 0x060056A7 RID: 22183 RVA: 0x001A3B02 File Offset: 0x001A2102
			public int Skip(uint celt)
			{
				if ((ulong)(this._index + celt) > (ulong)((long)this._metadataBlocks.Count))
				{
					this._index = (uint)this._metadataBlocks.Count;
					return 1;
				}
				this._index += celt;
				return 0;
			}

			// Token: 0x060056A8 RID: 22184 RVA: 0x001A3B3D File Offset: 0x001A213D
			public int Reset()
			{
				this._index = 0U;
				return 0;
			}

			// Token: 0x060056A9 RID: 22185 RVA: 0x001A3B47 File Offset: 0x001A2147
			public int Clone(ref IntPtr ppEnum)
			{
				ppEnum = IntPtr.Zero;
				return -2003292287;
			}

			// Token: 0x0400301D RID: 12317
			private ArrayList _metadataBlocks;

			// Token: 0x0400301E RID: 12318
			private uint _index;
		}

		// Token: 0x0200088E RID: 2190
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00000100-0000-0000-C000-000000000046")]
		[ComImport]
		internal interface IEnumUnknown
		{
			// Token: 0x060056AA RID: 22186
			[PreserveSig]
			int Next(uint celt, out IntPtr rgelt, ref uint pceltFetched);

			// Token: 0x060056AB RID: 22187
			[PreserveSig]
			int Skip(uint celt);

			// Token: 0x060056AC RID: 22188
			[PreserveSig]
			int Reset();

			// Token: 0x060056AD RID: 22189
			[PreserveSig]
			int Clone(ref IntPtr ppEnum);
		}
	}
}
