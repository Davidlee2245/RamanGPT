using System;
using System.IO;
using System.IO.Packaging;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CB RID: 203
	internal class StorageBasedPackageProperties : PackageProperties, IDisposable
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x0003959C File Offset: 0x00037B9C
		internal StorageBasedPackageProperties(StorageRoot root)
		{
			this._pss = (IPropertySetStorage)root.GetRootIStorage();
			this._grfMode = 16;
			SafeNativeCompoundFileMethods.UpdateModeFlagFromFileAccess(root.OpenAccess, ref this._grfMode);
			this.OpenPropertyStorage(ref FormatId.SummaryInformation, out this._psSummInfo);
			this.OpenPropertyStorage(ref FormatId.DocumentSummaryInformation, out this._psDocSummInfo);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000395FC File Offset: 0x00037BFC
		~StorageBasedPackageProperties()
		{
			this.Dispose(false);
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0003962C File Offset: 0x00037C2C
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0003963F File Offset: 0x00037C3F
		public override string Title
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 2U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 2U, value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0003964E File Offset: 0x00037C4E
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00039661 File Offset: 0x00037C61
		public override string Subject
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 3U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 3U, value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00039670 File Offset: 0x00037C70
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00039683 File Offset: 0x00037C83
		public override string Creator
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 4U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 4U, value);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00039692 File Offset: 0x00037C92
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x000396A5 File Offset: 0x00037CA5
		public override string Keywords
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 5U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 5U, value);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x000396B4 File Offset: 0x00037CB4
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x000396C7 File Offset: 0x00037CC7
		public override string Description
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 6U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 6U, value);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x000396D6 File Offset: 0x00037CD6
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x000396E9 File Offset: 0x00037CE9
		public override string LastModifiedBy
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 8U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 8U, value);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x000396F8 File Offset: 0x00037CF8
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0003970C File Offset: 0x00037D0C
		public override string Revision
		{
			get
			{
				return this.GetOleProperty(FormatId.SummaryInformation, 9U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 9U, value);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0003971C File Offset: 0x00037D1C
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0003972B File Offset: 0x00037D2B
		public override DateTime? LastPrinted
		{
			get
			{
				return this.GetDateTimeProperty(FormatId.SummaryInformation, 11U);
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 11U, value);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00039740 File Offset: 0x00037D40
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0003974F File Offset: 0x00037D4F
		public override DateTime? Created
		{
			get
			{
				return this.GetDateTimeProperty(FormatId.SummaryInformation, 12U);
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 12U, value);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00039764 File Offset: 0x00037D64
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00039773 File Offset: 0x00037D73
		public override DateTime? Modified
		{
			get
			{
				return this.GetDateTimeProperty(FormatId.SummaryInformation, 13U);
			}
			set
			{
				this.SetOleProperty(FormatId.SummaryInformation, 13U, value);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00039788 File Offset: 0x00037D88
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0003979B File Offset: 0x00037D9B
		public override string Category
		{
			get
			{
				return this.GetOleProperty(FormatId.DocumentSummaryInformation, 2U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 2U, value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000397AA File Offset: 0x00037DAA
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x000397BE File Offset: 0x00037DBE
		public override string Identifier
		{
			get
			{
				return this.GetOleProperty(FormatId.DocumentSummaryInformation, 18U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 18U, value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000397D0 File Offset: 0x00037DD0
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00039800 File Offset: 0x00037E00
		public override string ContentType
		{
			get
			{
				string text = this.GetOleProperty(FormatId.DocumentSummaryInformation, 26U) as string;
				if (text == null)
				{
					return text;
				}
				return new ContentType(text).ToString();
			}
			set
			{
				if (value == null)
				{
					this.SetOleProperty(FormatId.DocumentSummaryInformation, 26U, value);
					return;
				}
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 26U, new ContentType(value).ToString());
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0003982C File Offset: 0x00037E2C
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00039840 File Offset: 0x00037E40
		public override string Language
		{
			get
			{
				return this.GetOleProperty(FormatId.DocumentSummaryInformation, 27U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 27U, value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00039850 File Offset: 0x00037E50
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00039864 File Offset: 0x00037E64
		public override string Version
		{
			get
			{
				return this.GetOleProperty(FormatId.DocumentSummaryInformation, 28U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 28U, value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00039874 File Offset: 0x00037E74
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00039888 File Offset: 0x00037E88
		public override string ContentStatus
		{
			get
			{
				return this.GetOleProperty(FormatId.DocumentSummaryInformation, 29U) as string;
			}
			set
			{
				this.SetOleProperty(FormatId.DocumentSummaryInformation, 29U, value);
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00039898 File Offset: 0x00037E98
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed && disposing)
				{
					if (this._psSummInfo != null)
					{
						try
						{
							((IDisposable)this._psSummInfo).Dispose();
						}
						finally
						{
							this._psSummInfo = null;
						}
					}
					if (this._psDocSummInfo != null)
					{
						try
						{
							((IDisposable)this._psDocSummInfo).Dispose();
						}
						finally
						{
							this._psDocSummInfo = null;
						}
					}
				}
			}
			finally
			{
				this._disposed = true;
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00039930 File Offset: 0x00037F30
		private object GetOleProperty(Guid fmtid, uint propId)
		{
			this.CheckDisposed();
			IPropertyStorage propertyStorage = (fmtid == FormatId.SummaryInformation) ? this._psSummInfo : this._psDocSummInfo;
			if (propertyStorage == null)
			{
				return null;
			}
			object result = null;
			PROPSPEC[] array = new PROPSPEC[1];
			PROPVARIANT[] array2 = new PROPVARIANT[1];
			array[0].propType = 1U;
			array[0].union.propId = propId;
			VARTYPE vtFromPropId = this.GetVtFromPropId(fmtid, propId);
			int num = propertyStorage.ReadMultiple(1U, array, array2);
			if (num == 0)
			{
				try
				{
					if (array2[0].vt != vtFromPropId)
					{
						throw new FileFormatException(SR.Get("WrongDocumentPropertyVariantType", new object[]
						{
							propId,
							fmtid.ToString(),
							array2[0].vt,
							vtFromPropId
						}));
					}
					VARTYPE vt = array2[0].vt;
					if (vt == VARTYPE.VT_LPSTR)
					{
						IntPtr pszVal = array2[0].union.pszVal;
						int length = Marshal.PtrToStringAnsi(pszVal).Length;
						byte[] array3 = new byte[length];
						Marshal.Copy(pszVal, array3, 0, length);
						return Encoding.UTF8.GetString(array3);
					}
					if (vt != VARTYPE.VT_FILETIME)
					{
						throw new FileFormatException(SR.Get("InvalidDocumentPropertyVariantType", new object[]
						{
							array2[0].vt
						}));
					}
					return DateTime.FromFileTime(array2[0].union.hVal);
				}
				finally
				{
					SafeNativeCompoundFileMethods.SafePropVariantClear(ref array2[0]);
				}
			}
			if (num != 1)
			{
				SecurityHelper.ThrowExceptionForHR(num);
			}
			return result;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00039AE8 File Offset: 0x000380E8
		private void SetOleProperty(Guid fmtid, uint propId, object propVal)
		{
			this.CheckDisposed();
			IPropertyStorage propertyStorage = (fmtid == FormatId.SummaryInformation) ? this._psSummInfo : this._psDocSummInfo;
			if (propertyStorage == null)
			{
				if (propVal == null)
				{
					return;
				}
				this._pss.Create(ref fmtid, ref fmtid, 2U, (uint)this._grfMode, out propertyStorage);
				if (fmtid == FormatId.SummaryInformation)
				{
					this._psSummInfo = propertyStorage;
				}
				else
				{
					this._psDocSummInfo = propertyStorage;
				}
			}
			PROPSPEC[] array = new PROPSPEC[1];
			PROPVARIANT[] array2 = new PROPVARIANT[1];
			array[0].propType = 1U;
			array[0].union.propId = propId;
			if (propVal == null)
			{
				propertyStorage.DeleteMultiple(1U, array);
				return;
			}
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				if (propVal is string)
				{
					string text = propVal as string;
					intPtr = Marshal.StringToCoTaskMemAnsi(text);
					string strB = Marshal.PtrToStringAnsi(intPtr);
					if (string.CompareOrdinal(text, strB) != 0)
					{
						byte[] bytes = Encoding.UTF8.GetBytes(text);
						int num = bytes.Length;
						if (intPtr != IntPtr.Zero)
						{
							Marshal.FreeCoTaskMem(intPtr);
							intPtr = IntPtr.Zero;
						}
						intPtr = Marshal.AllocCoTaskMem(checked(num + 1));
						Marshal.Copy(bytes, 0, intPtr, num);
						Marshal.WriteByte(intPtr, num, 0);
					}
					array2[0].vt = VARTYPE.VT_LPSTR;
					array2[0].union.pszVal = intPtr;
				}
				else
				{
					if (!(propVal is DateTime))
					{
						throw new ArgumentException(SR.Get("InvalidDocumentPropertyType", new object[]
						{
							propVal.GetType().ToString()
						}), "propVal");
					}
					array2[0].vt = VARTYPE.VT_FILETIME;
					array2[0].union.hVal = ((DateTime)propVal).ToFileTime();
				}
				propertyStorage.WriteMultiple(1U, array, array2, 0U);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00039CC8 File Offset: 0x000382C8
		private DateTime? GetDateTimeProperty(Guid fmtid, uint propId)
		{
			object oleProperty = this.GetOleProperty(fmtid, propId);
			if (oleProperty == null)
			{
				return null;
			}
			return (DateTime?)oleProperty;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00039CF4 File Offset: 0x000382F4
		private void OpenPropertyStorage(ref Guid fmtid, out IPropertyStorage ips)
		{
			int num = this._pss.Open(ref fmtid, (uint)this._grfMode, out ips);
			if (num == -2147287038)
			{
				ips = null;
				return;
			}
			SecurityHelper.ThrowExceptionForHR(num);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00039D28 File Offset: 0x00038328
		private VARTYPE GetVtFromPropId(Guid fmtid, uint propId)
		{
			if (fmtid == FormatId.SummaryInformation)
			{
				switch (propId)
				{
				case 2U:
				case 3U:
				case 4U:
				case 5U:
				case 6U:
				case 8U:
				case 9U:
					return VARTYPE.VT_LPSTR;
				case 11U:
				case 12U:
				case 13U:
					return VARTYPE.VT_FILETIME;
				}
				throw new ArgumentException(SR.Get("UnknownDocumentProperty", new object[]
				{
					fmtid.ToString(),
					propId
				}), "propId");
			}
			if (!(fmtid == FormatId.DocumentSummaryInformation))
			{
				throw new ArgumentException(SR.Get("UnknownDocumentProperty", new object[]
				{
					fmtid.ToString(),
					propId
				}), "fmtid");
			}
			if (propId == 2U || propId == 18U || propId - 26U <= 3U)
			{
				return VARTYPE.VT_LPSTR;
			}
			throw new ArgumentException(SR.Get("UnknownDocumentProperty", new object[]
			{
				fmtid.ToString(),
				propId
			}), "propId");
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00039E3D File Offset: 0x0003843D
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StorageBasedPackagePropertiesDiposed"));
			}
		}

		// Token: 0x04000CAC RID: 3244
		private bool _disposed;

		// Token: 0x04000CAD RID: 3245
		private int _grfMode;

		// Token: 0x04000CAE RID: 3246
		private IPropertySetStorage _pss;

		// Token: 0x04000CAF RID: 3247
		private IPropertyStorage _psSummInfo;

		// Token: 0x04000CB0 RID: 3248
		private IPropertyStorage _psDocSummInfo;
	}
}
