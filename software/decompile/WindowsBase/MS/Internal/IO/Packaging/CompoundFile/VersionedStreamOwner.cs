using System;
using System.Globalization;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000EE RID: 238
	internal class VersionedStreamOwner : VersionedStream
	{
		// Token: 0x060007BC RID: 1980 RVA: 0x0004085F File Offset: 0x0003EE5F
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.ReadAttempt(true);
			return base.BaseStream.Read(buffer, offset, count);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00040876 File Offset: 0x0003EE76
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.WriteAttempt();
			base.BaseStream.Write(buffer, offset, count);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0004088C File Offset: 0x0003EE8C
		public override int ReadByte()
		{
			this.ReadAttempt(true);
			return base.BaseStream.ReadByte();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000408A0 File Offset: 0x0003EEA0
		public override void WriteByte(byte b)
		{
			this.WriteAttempt();
			base.BaseStream.WriteByte(b);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000408B4 File Offset: 0x0003EEB4
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.ReadAttempt();
			long num = -1L;
			checked
			{
				switch (origin)
				{
				case SeekOrigin.Begin:
					num = offset;
					break;
				case SeekOrigin.Current:
					num = this.Position + offset;
					break;
				case SeekOrigin.End:
					num = this.Length + offset;
					break;
				}
				if (num < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				base.BaseStream.Position = num + this._dataOffset;
				return num;
			}
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0004091F File Offset: 0x0003EF1F
		public override void SetLength(long newLength)
		{
			if (newLength < 0L)
			{
				throw new ArgumentOutOfRangeException("newLength");
			}
			this.WriteAttempt();
			base.BaseStream.SetLength(checked(newLength + this._dataOffset));
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0004094A File Offset: 0x0003EF4A
		public override void Flush()
		{
			base.CheckDisposed();
			base.BaseStream.Flush();
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0004095D File Offset: 0x0003EF5D
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0003EEBE File Offset: 0x0003D4BE
		public override long Position
		{
			get
			{
				this.ReadAttempt();
				return checked(base.BaseStream.Position - this._dataOffset);
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00040977 File Offset: 0x0003EF77
		public override long Length
		{
			get
			{
				this.ReadAttempt();
				long num = checked(base.BaseStream.Length - this._dataOffset);
				Invariant.Assert(num >= 0L);
				return num;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0004099E File Offset: 0x0003EF9E
		public override bool CanRead
		{
			get
			{
				return base.BaseStream != null && base.BaseStream.CanRead && this.IsReadable;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x000409BD File Offset: 0x0003EFBD
		public override bool CanSeek
		{
			get
			{
				return base.BaseStream != null && base.BaseStream.CanSeek && this.IsReadable;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x000409DC File Offset: 0x0003EFDC
		public override bool CanWrite
		{
			get
			{
				return base.BaseStream != null && base.BaseStream.CanWrite && this.IsUpdatable;
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000409FB File Offset: 0x0003EFFB
		internal VersionedStreamOwner(Stream baseStream, FormatVersion codeVersion) : base(baseStream)
		{
			this._codeVersion = codeVersion;
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00040A0B File Offset: 0x0003F00B
		internal bool IsUpdatable
		{
			get
			{
				base.CheckDisposed();
				this.EnsureParsed();
				return this._fileVersion == null || this._fileVersion.IsUpdatableBy(this._codeVersion.UpdaterVersion);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00040A39 File Offset: 0x0003F039
		internal bool IsReadable
		{
			get
			{
				base.CheckDisposed();
				this.EnsureParsed();
				return this._fileVersion == null || this._fileVersion.IsReadableBy(this._codeVersion.ReaderVersion);
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00040A68 File Offset: 0x0003F068
		internal void WriteAttempt()
		{
			base.CheckDisposed();
			if (!this._writeOccurred)
			{
				this.EnsureParsed();
				if (this._fileVersion == null)
				{
					this.PersistVersion(this._codeVersion);
				}
				else
				{
					if (!this._fileVersion.IsUpdatableBy(this._codeVersion.UpdaterVersion))
					{
						throw new FileFormatException(SR.Get("UpdaterVersionError", new object[]
						{
							this._fileVersion.UpdaterVersion,
							this._codeVersion
						}));
					}
					if (this._codeVersion.UpdaterVersion != this._fileVersion.UpdaterVersion)
					{
						this._fileVersion.UpdaterVersion = this._codeVersion.UpdaterVersion;
						this.PersistVersion(this._fileVersion);
					}
				}
				this._writeOccurred = true;
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00040B30 File Offset: 0x0003F130
		internal void ReadAttempt()
		{
			this.ReadAttempt(false);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00040B3C File Offset: 0x0003F13C
		internal void ReadAttempt(bool throwIfEmpty)
		{
			base.CheckDisposed();
			if (!this._readOccurred)
			{
				this.EnsureParsed();
				if (throwIfEmpty || base.BaseStream.Length > 0L)
				{
					if (this._fileVersion == null)
					{
						throw new FileFormatException(SR.Get("VersionStreamMissing"));
					}
					if (!this._fileVersion.IsReadableBy(this._codeVersion.ReaderVersion))
					{
						throw new FileFormatException(SR.Get("ReaderVersionError", new object[]
						{
							this._fileVersion.ReaderVersion,
							this._codeVersion
						}));
					}
				}
				this._readOccurred = true;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00040BD4 File Offset: 0x0003F1D4
		private void PersistVersion(FormatVersion version)
		{
			if (!base.BaseStream.CanWrite)
			{
				throw new NotSupportedException(SR.Get("WriteNotSupported"));
			}
			long num = checked(base.BaseStream.Position - this._dataOffset);
			base.BaseStream.Seek(0L, SeekOrigin.Begin);
			long num2 = (long)version.SaveToStream(base.BaseStream);
			this._fileVersion = version;
			if (this._dataOffset != 0L && num2 != this._dataOffset)
			{
				throw new FileFormatException(SR.Get("VersionUpdateFailure"));
			}
			this._dataOffset = num2;
			base.BaseStream.Position = checked(num + this._dataOffset);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00040C70 File Offset: 0x0003F270
		private void EnsureParsed()
		{
			if (this._fileVersion == null && base.BaseStream.Length > 0L)
			{
				if (!base.BaseStream.CanRead)
				{
					throw new NotSupportedException(SR.Get("ReadNotSupported"));
				}
				base.BaseStream.Seek(0L, SeekOrigin.Begin);
				this._fileVersion = FormatVersion.LoadFromStream(base.BaseStream);
				if (string.CompareOrdinal(this._fileVersion.FeatureIdentifier.ToUpper(CultureInfo.InvariantCulture), this._codeVersion.FeatureIdentifier.ToUpper(CultureInfo.InvariantCulture)) != 0)
				{
					throw new FileFormatException(SR.Get("InvalidTransformFeatureName", new object[]
					{
						this._fileVersion.FeatureIdentifier,
						this._codeVersion.FeatureIdentifier
					}));
				}
				this._dataOffset = base.BaseStream.Position;
			}
		}

		// Token: 0x04000D61 RID: 3425
		private bool _writeOccurred;

		// Token: 0x04000D62 RID: 3426
		private bool _readOccurred;

		// Token: 0x04000D63 RID: 3427
		private FormatVersion _codeVersion;

		// Token: 0x04000D64 RID: 3428
		private FormatVersion _fileVersion;

		// Token: 0x04000D65 RID: 3429
		private long _dataOffset;
	}
}
