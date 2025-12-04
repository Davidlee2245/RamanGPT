using System;
using System.IO;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000EF RID: 239
	[FriendAccessAllowed]
	internal class FormatVersion
	{
		// Token: 0x060007D1 RID: 2001 RVA: 0x00022FCE File Offset: 0x000215CE
		private FormatVersion()
		{
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00040D4B File Offset: 0x0003F34B
		public FormatVersion(string featureId, VersionPair version) : this(featureId, version, version, version)
		{
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00040D58 File Offset: 0x0003F358
		public FormatVersion(string featureId, VersionPair writerVersion, VersionPair readerVersion, VersionPair updaterVersion)
		{
			if (featureId == null)
			{
				throw new ArgumentNullException("featureId");
			}
			if (writerVersion == null)
			{
				throw new ArgumentNullException("writerVersion");
			}
			if (readerVersion == null)
			{
				throw new ArgumentNullException("readerVersion");
			}
			if (updaterVersion == null)
			{
				throw new ArgumentNullException("updaterVersion");
			}
			if (featureId.Length == 0)
			{
				throw new ArgumentException(SR.Get("ZeroLengthFeatureID"));
			}
			this._featureIdentifier = featureId;
			this._reader = readerVersion;
			this._updater = updaterVersion;
			this._writer = writerVersion;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00040DEB File Offset: 0x0003F3EB
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00040DF3 File Offset: 0x0003F3F3
		public VersionPair ReaderVersion
		{
			get
			{
				return this._reader;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._reader = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00040E10 File Offset: 0x0003F410
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00040E18 File Offset: 0x0003F418
		public VersionPair WriterVersion
		{
			get
			{
				return this._writer;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._writer = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00040E35 File Offset: 0x0003F435
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00040E3D File Offset: 0x0003F43D
		public VersionPair UpdaterVersion
		{
			get
			{
				return this._updater;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._updater = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00040E5A File Offset: 0x0003F45A
		public string FeatureIdentifier
		{
			get
			{
				return this._featureIdentifier;
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00040E64 File Offset: 0x0003F464
		public static FormatVersion LoadFromStream(Stream stream)
		{
			int num;
			return FormatVersion.LoadFromStream(stream, out num);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00040E7C File Offset: 0x0003F47C
		public int SaveToStream(Stream stream)
		{
			int num = 0;
			BinaryWriter binaryWriter = null;
			if (stream != null)
			{
				binaryWriter = new BinaryWriter(stream, Encoding.Unicode);
			}
			checked
			{
				int num2 = num + ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(binaryWriter, this._featureIdentifier);
				if (stream != null)
				{
					binaryWriter.Write(this._reader.Major);
					binaryWriter.Write(this._reader.Minor);
				}
				int num3 = num2 + ContainerUtilities.Int16Size + ContainerUtilities.Int16Size;
				if (stream != null)
				{
					binaryWriter.Write(this._updater.Major);
					binaryWriter.Write(this._updater.Minor);
				}
				int num4 = num3 + ContainerUtilities.Int16Size + ContainerUtilities.Int16Size;
				if (stream != null)
				{
					binaryWriter.Write(this._writer.Major);
					binaryWriter.Write(this._writer.Minor);
				}
				return num4 + ContainerUtilities.Int16Size + ContainerUtilities.Int16Size;
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00040F3B File Offset: 0x0003F53B
		public bool IsReadableBy(VersionPair version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			return this._reader <= version;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00040F5D File Offset: 0x0003F55D
		public bool IsUpdatableBy(VersionPair version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			return this._updater <= version;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00040F80 File Offset: 0x0003F580
		private static FormatVersion LoadFromBinaryReader(BinaryReader reader, out int bytesRead)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			FormatVersion formatVersion = new FormatVersion();
			bytesRead = 0;
			int num;
			formatVersion._featureIdentifier = ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(reader, out num);
			checked
			{
				bytesRead += num;
				short major = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				short minor = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				formatVersion.ReaderVersion = new VersionPair(major, minor);
				major = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				minor = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				formatVersion.UpdaterVersion = new VersionPair(major, minor);
				major = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				minor = reader.ReadInt16();
				bytesRead += ContainerUtilities.Int16Size;
				formatVersion.WriterVersion = new VersionPair(major, minor);
				return formatVersion;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00041044 File Offset: 0x0003F644
		internal static FormatVersion LoadFromStream(Stream stream, out int bytesRead)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return FormatVersion.LoadFromBinaryReader(new BinaryReader(stream, Encoding.Unicode), out bytesRead);
		}

		// Token: 0x04000D66 RID: 3430
		private VersionPair _reader;

		// Token: 0x04000D67 RID: 3431
		private VersionPair _updater;

		// Token: 0x04000D68 RID: 3432
		private VersionPair _writer;

		// Token: 0x04000D69 RID: 3433
		private string _featureIdentifier;
	}
}
