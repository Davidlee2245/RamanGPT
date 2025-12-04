using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Packaging;
using System.Security.RightsManagement;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000EA RID: 234
	internal class RightsManagementEncryptionTransform : IDataTransform
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x0003F810 File Offset: 0x0003DE10
		internal RightsManagementEncryptionTransform(TransformEnvironment transformEnvironment)
		{
			Stream primaryInstanceData = transformEnvironment.GetPrimaryInstanceData();
			this._useLicenseStorage = transformEnvironment.GetInstanceDataStorage();
			this._publishLicenseStream = new VersionedStreamOwner(primaryInstanceData, new FormatVersion("Microsoft.Metadata.DRMTransform", RightsManagementEncryptionTransform.MinimumReaderVersion, RightsManagementEncryptionTransform.MinimumUpdaterVersion, RightsManagementEncryptionTransform.CurrentFeatureVersion));
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0003F85C File Offset: 0x0003DE5C
		internal PublishLicense LoadPublishLicense()
		{
			if (this._publishLicenseStream.Length <= 0L)
			{
				return null;
			}
			this._publishLicenseStream.Seek(0L, SeekOrigin.Begin);
			BinaryReader binaryReader = new BinaryReader(this._publishLicenseStream, Encoding.UTF8);
			int num = binaryReader.ReadInt32();
			if (num < ContainerUtilities.Int32Size)
			{
				throw new FileFormatException(SR.Get("PublishLicenseStreamCorrupt"));
			}
			if (num > 4096)
			{
				throw new FileFormatException(SR.Get("PublishLicenseStreamHeaderTooLong", new object[]
				{
					num,
					4096
				}));
			}
			int num2 = num - ContainerUtilities.Int32Size;
			if (num2 > 0)
			{
				this._publishLicenseHeaderExtraBytes = new byte[num2];
				if (PackagingUtilities.ReliableRead(this._publishLicenseStream, this._publishLicenseHeaderExtraBytes, 0, num2) != num2)
				{
					throw new FileFormatException(SR.Get("PublishLicenseStreamCorrupt"));
				}
			}
			this._publishLicense = new PublishLicense(RightsManagementEncryptionTransform.ReadLengthPrefixedString(binaryReader, Encoding.UTF8, 1000000));
			return this._publishLicense;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0003F94C File Offset: 0x0003DF4C
		internal void SavePublishLicense(PublishLicense publishLicense)
		{
			if (publishLicense == null)
			{
				throw new ArgumentNullException("publishLicense");
			}
			if (this._fixedSettings)
			{
				throw new InvalidOperationException(SR.Get("CannotChangePublishLicense"));
			}
			this._publishLicenseStream.Seek(0L, SeekOrigin.Begin);
			BinaryWriter binaryWriter = new BinaryWriter(this._publishLicenseStream, Encoding.UTF8);
			int num = ContainerUtilities.Int32Size;
			checked
			{
				if (this._publishLicenseHeaderExtraBytes != null)
				{
					num += this._publishLicenseHeaderExtraBytes.Length;
				}
				binaryWriter.Write(num);
				if (this._publishLicenseHeaderExtraBytes != null)
				{
					this._publishLicenseStream.Write(this._publishLicenseHeaderExtraBytes, 0, this._publishLicenseHeaderExtraBytes.Length);
				}
				RightsManagementEncryptionTransform.WriteByteLengthPrefixedDwordPaddedString(publishLicense.ToString(), binaryWriter, Encoding.UTF8);
				binaryWriter.Flush();
				this._publishLicense = publishLicense;
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0003FA00 File Offset: 0x0003E000
		internal UseLicense LoadUseLicense(ContentUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			RightsManagementEncryptionTransform.LoadUseLicenseForUserParams loadUseLicenseForUserParams = new RightsManagementEncryptionTransform.LoadUseLicenseForUserParams(user);
			this.EnumUseLicenseStreams(new RightsManagementEncryptionTransform.UseLicenseStreamCallback(this.LoadUseLicenseForUser), loadUseLicenseForUserParams);
			return loadUseLicenseForUserParams.UseLicense;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0003FA3C File Offset: 0x0003E03C
		internal void SaveUseLicense(ContentUser user, UseLicense useLicense)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (useLicense == null)
			{
				throw new ArgumentNullException("useLicense");
			}
			if (user.AuthenticationType != AuthenticationType.Windows && user.AuthenticationType != AuthenticationType.Passport)
			{
				throw new ArgumentException(SR.Get("OnlyPassportOrWindowsAuthenticatedUsersAreAllowed"), "user");
			}
			this.EnumUseLicenseStreams(new RightsManagementEncryptionTransform.UseLicenseStreamCallback(this.DeleteUseLicenseForUser), user);
			this.SaveUseLicenseForUser(user, useLicense);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0003FAA6 File Offset: 0x0003E0A6
		internal void DeleteUseLicense(ContentUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			this.EnumUseLicenseStreams(new RightsManagementEncryptionTransform.UseLicenseStreamCallback(this.DeleteUseLicenseForUser), user);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0003FAC9 File Offset: 0x0003E0C9
		internal IDictionary<ContentUser, UseLicense> GetEmbeddedUseLicenses()
		{
			return new ReadOnlyDictionary<ContentUser, UseLicense>(new UserUseLicenseDictionaryLoader(this).LoadedDictionary);
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0003FADB File Offset: 0x0003E0DB
		public bool IsReady
		{
			get
			{
				return this._cryptoProvider != null && (this._cryptoProvider.CanDecrypt || this._cryptoProvider.CanEncrypt);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0003FB01 File Offset: 0x0003E101
		public bool FixedSettings
		{
			get
			{
				return this._fixedSettings;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002537C File Offset: 0x0002397C
		internal int TransformIdentifierType
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0003FB09 File Offset: 0x0003E109
		public object TransformIdentifier
		{
			get
			{
				return RightsManagementEncryptionTransform.ClassTransformIdentifier;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0003FB10 File Offset: 0x0003E110
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0003FB18 File Offset: 0x0003E118
		internal CryptoProvider CryptoProvider
		{
			get
			{
				return this._cryptoProvider;
			}
			set
			{
				if (this._fixedSettings)
				{
					throw new InvalidOperationException(SR.Get("CannotChangeCryptoProvider"));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!value.CanEncrypt && !value.CanDecrypt)
				{
					throw new ArgumentException(SR.Get("CryptoProviderIsNotReady"), "value");
				}
				this._cryptoProvider = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0003FB77 File Offset: 0x0003E177
		internal static string ClassTransformIdentifier
		{
			get
			{
				return "{C73DFACD-061F-43B0-8B64-0C620D2A8B50}";
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0003FB7E File Offset: 0x0003E17E
		Stream IDataTransform.GetTransformedStream(Stream encodedStream, IDictionary transformContext)
		{
			this._fixedSettings = true;
			return new VersionedStream(new RightsManagementEncryptedStream(encodedStream, this._cryptoProvider), this._publishLicenseStream);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0003FBA0 File Offset: 0x0003E1A0
		internal void EnumUseLicenseStreams(RightsManagementEncryptionTransform.UseLicenseStreamCallback callback, object param)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			bool flag = false;
			foreach (StreamInfo streamInfo in this._useLicenseStorage.GetStreams())
			{
				if (string.CompareOrdinal("EUL-".ToUpperInvariant(), 0, streamInfo.Name.ToUpperInvariant(), 0, RightsManagementEncryptionTransform.LicenseStreamNamePrefixLength) == 0)
				{
					callback(this, streamInfo, param, ref flag);
					if (flag)
					{
						break;
					}
				}
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0003FC0C File Offset: 0x0003E20C
		internal UseLicense LoadUseLicenseAndUserFromStream(BinaryReader utf8Reader, out ContentUser user)
		{
			utf8Reader.BaseStream.Seek(0L, SeekOrigin.Begin);
			if (utf8Reader.ReadInt32() < RightsManagementEncryptionTransform.UseLicenseStreamLengthMin)
			{
				throw new FileFormatException(SR.Get("UseLicenseStreamCorrupt"));
			}
			byte[] bytes = Convert.FromBase64String(RightsManagementEncryptionTransform.ReadLengthPrefixedString(utf8Reader, Encoding.UTF8, 1000));
			AuthenticationType authenticationType;
			string name;
			RightsManagementEncryptionTransform.ParseTypePrefixedUserName(new string(RightsManagementEncryptionTransform._unicodeEncoding.GetChars(bytes)), out authenticationType, out name);
			user = new ContentUser(name, authenticationType);
			return new UseLicense(RightsManagementEncryptionTransform.ReadLengthPrefixedString(utf8Reader, Encoding.UTF8, 1000000));
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0003FC94 File Offset: 0x0003E294
		private void LoadUseLicenseForUser(RightsManagementEncryptionTransform rmet, StreamInfo si, object param, ref bool stop)
		{
			RightsManagementEncryptionTransform.LoadUseLicenseForUserParams loadUseLicenseForUserParams = param as RightsManagementEncryptionTransform.LoadUseLicenseForUserParams;
			if (loadUseLicenseForUserParams == null)
			{
				throw new ArgumentException(SR.Get("CallbackParameterInvalid"), "param");
			}
			ContentUser user = loadUseLicenseForUserParams.User;
			using (Stream stream = si.GetStream(FileMode.Open, FileAccess.Read))
			{
				using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
				{
					if (rmet.LoadUserFromStream(binaryReader).GenericEquals(user))
					{
						loadUseLicenseForUserParams.UseLicense = rmet.LoadUseLicenseFromStream(binaryReader);
						stop = true;
					}
				}
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0003FD30 File Offset: 0x0003E330
		private void DeleteUseLicenseForUser(RightsManagementEncryptionTransform rmet, StreamInfo si, object param, ref bool stop)
		{
			ContentUser contentUser = param as ContentUser;
			if (contentUser == null)
			{
				throw new ArgumentException(SR.Get("CallbackParameterInvalid"), "param");
			}
			ContentUser contentUser2 = null;
			using (Stream stream = si.GetStream(FileMode.Open, FileAccess.Read))
			{
				using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
				{
					contentUser2 = rmet.LoadUserFromStream(binaryReader);
				}
			}
			if (contentUser2.GenericEquals(contentUser))
			{
				si.Delete();
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0003FDBC File Offset: 0x0003E3BC
		internal void SaveUseLicenseForUser(ContentUser user, UseLicense useLicense)
		{
			string streamName = RightsManagementEncryptionTransform.MakeUseLicenseStreamName();
			using (Stream stream = new StreamInfo(this._useLicenseStorage, streamName).Create())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8))
				{
					string s = RightsManagementEncryptionTransform.MakeTypePrefixedUserName(user);
					string s2 = Convert.ToBase64String(RightsManagementEncryptionTransform._unicodeEncoding.GetBytes(s));
					byte[] bytes = Encoding.UTF8.GetBytes(s2);
					int num = bytes.Length;
					int value = checked(2 * ContainerUtilities.Int32Size + num + ContainerUtilities.CalculateDWordPadBytesLength(num));
					binaryWriter.Write(value);
					binaryWriter.Write(num);
					binaryWriter.Write(bytes, 0, num);
					RightsManagementEncryptionTransform.WriteDwordPadding(num, binaryWriter);
					RightsManagementEncryptionTransform.WriteByteLengthPrefixedDwordPaddedString(useLicense.ToString(), binaryWriter, Encoding.UTF8);
				}
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0003FE94 File Offset: 0x0003E494
		private static char[] Base32EncodeWithoutPadding(byte[] bytes)
		{
			int num = checked(bytes.Length * 8);
			int num2 = num / 5;
			if (num % 5 != 0)
			{
				num2++;
			}
			char[] array = new char[num2];
			for (int i = 0; i < num2; i++)
			{
				int num3 = i * 5;
				int num4 = 0;
				int num5 = num3;
				while (num5 - num3 < 5 && num5 < num)
				{
					int num6 = num5 / 8;
					int num7 = num5 % 8;
					if (((int)bytes[num6] & 1 << num7) != 0)
					{
						num4 += 1 << num5 - num3;
					}
					num5++;
				}
				array[i] = RightsManagementEncryptionTransform.Base32EncodingTable[num4];
			}
			return array;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0003FF20 File Offset: 0x0003E520
		private static string MakeUseLicenseStreamName()
		{
			return "EUL-" + new string(RightsManagementEncryptionTransform.Base32EncodeWithoutPadding(Guid.NewGuid().ToByteArray()));
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0003FF50 File Offset: 0x0003E550
		private static string MakeTypePrefixedUserName(ContentUser user)
		{
			StringBuilder stringBuilder = new StringBuilder(9 + user.Name.Length);
			stringBuilder.Append(user.AuthenticationType.ToString());
			stringBuilder.Append(':');
			stringBuilder.Append(user.Name);
			return stringBuilder.ToString();
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0003FFA8 File Offset: 0x0003E5A8
		private static void ParseTypePrefixedUserName(string typePrefixedUserName, out AuthenticationType authenticationType, out string userName)
		{
			authenticationType = AuthenticationType.Windows;
			int num = typePrefixedUserName.IndexOf(':');
			if (num < 1 || num >= typePrefixedUserName.Length - 1)
			{
				throw new FileFormatException(SR.Get("InvalidTypePrefixedUserName"));
			}
			userName = typePrefixedUserName.Substring(num + 1);
			string x = typePrefixedUserName.Substring(0, num);
			bool flag = false;
			if (((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(x, Enum.GetName(typeof(AuthenticationType), AuthenticationType.Windows)))
			{
				authenticationType = AuthenticationType.Windows;
				flag = true;
			}
			else if (((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(x, Enum.GetName(typeof(AuthenticationType), AuthenticationType.Passport)))
			{
				authenticationType = AuthenticationType.Passport;
				flag = true;
			}
			if (!flag)
			{
				throw new FileFormatException(SR.Get("InvalidAuthenticationTypeString", new object[]
				{
					typePrefixedUserName
				}));
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00040064 File Offset: 0x0003E664
		private UseLicense LoadUseLicenseFromStream(BinaryReader utf8Reader)
		{
			utf8Reader.BaseStream.Seek(0L, SeekOrigin.Begin);
			if (utf8Reader.ReadInt32() < RightsManagementEncryptionTransform.UseLicenseStreamLengthMin)
			{
				throw new FileFormatException(SR.Get("UseLicenseStreamCorrupt"));
			}
			RightsManagementEncryptionTransform.ReadLengthPrefixedString(utf8Reader, Encoding.UTF8, 1000);
			return new UseLicense(RightsManagementEncryptionTransform.ReadLengthPrefixedString(utf8Reader, Encoding.UTF8, 1000000));
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000400C4 File Offset: 0x0003E6C4
		private ContentUser LoadUserFromStream(BinaryReader utf8Reader)
		{
			utf8Reader.BaseStream.Seek(0L, SeekOrigin.Begin);
			if (utf8Reader.ReadInt32() < RightsManagementEncryptionTransform.UseLicenseStreamLengthMin)
			{
				throw new FileFormatException(SR.Get("UseLicenseStreamCorrupt"));
			}
			byte[] bytes = Convert.FromBase64String(RightsManagementEncryptionTransform.ReadLengthPrefixedString(utf8Reader, Encoding.UTF8, 1000));
			AuthenticationType authenticationType;
			string name;
			RightsManagementEncryptionTransform.ParseTypePrefixedUserName(new string(RightsManagementEncryptionTransform._unicodeEncoding.GetChars(bytes)), out authenticationType, out name);
			return new ContentUser(name, authenticationType);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00040134 File Offset: 0x0003E734
		private static string ReadLengthPrefixedString(BinaryReader reader, Encoding encoding, int maxLength)
		{
			int num = reader.ReadInt32();
			if (num > maxLength)
			{
				throw new FileFormatException(SR.Get("ExcessiveLengthPrefix", new object[]
				{
					num,
					maxLength
				}));
			}
			byte[] array = reader.ReadBytes(num);
			if (array.Length != num)
			{
				throw new FileFormatException(SR.Get("InvalidStringFormat"));
			}
			string @string = encoding.GetString(array);
			RightsManagementEncryptionTransform.SkipDwordPadding(array.Length, reader);
			return @string;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000401A4 File Offset: 0x0003E7A4
		private static void SkipDwordPadding(int length, BinaryReader reader)
		{
			int num = length % ContainerUtilities.Int32Size;
			if (num != 0 && reader.ReadBytes(ContainerUtilities.Int32Size - num).Length != ContainerUtilities.Int32Size - num)
			{
				throw new FileFormatException(SR.Get("InvalidStringFormat"));
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000401E4 File Offset: 0x0003E7E4
		private static void WriteDwordPadding(int length, BinaryWriter writer)
		{
			int num = length % ContainerUtilities.Int32Size;
			if (num != 0)
			{
				writer.Write(RightsManagementEncryptionTransform.Padding, 0, ContainerUtilities.Int32Size - num);
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00040210 File Offset: 0x0003E810
		private static void WriteByteLengthPrefixedDwordPaddedString(string s, BinaryWriter writer, Encoding encoding)
		{
			byte[] bytes = encoding.GetBytes(s);
			int num = bytes.Length;
			writer.Write(num);
			writer.Write(bytes);
			RightsManagementEncryptionTransform.WriteDwordPadding(num, writer);
		}

		// Token: 0x04000D45 RID: 3397
		private CryptoProvider _cryptoProvider;

		// Token: 0x04000D46 RID: 3398
		private PublishLicense _publishLicense;

		// Token: 0x04000D47 RID: 3399
		private bool _fixedSettings;

		// Token: 0x04000D48 RID: 3400
		private static readonly UnicodeEncoding _unicodeEncoding = new UnicodeEncoding(false, false);

		// Token: 0x04000D49 RID: 3401
		private VersionedStreamOwner _publishLicenseStream;

		// Token: 0x04000D4A RID: 3402
		private byte[] _publishLicenseHeaderExtraBytes;

		// Token: 0x04000D4B RID: 3403
		private StorageInfo _useLicenseStorage;

		// Token: 0x04000D4C RID: 3404
		private const string LicenseStreamNamePrefix = "EUL-";

		// Token: 0x04000D4D RID: 3405
		private static readonly int LicenseStreamNamePrefixLength = "EUL-".Length;

		// Token: 0x04000D4E RID: 3406
		private const string FeatureName = "Microsoft.Metadata.DRMTransform";

		// Token: 0x04000D4F RID: 3407
		private const int PublishLicenseLengthMax = 1000000;

		// Token: 0x04000D50 RID: 3408
		private const int UseLicenseLengthMax = 1000000;

		// Token: 0x04000D51 RID: 3409
		private const int UserNameLengthMax = 1000;

		// Token: 0x04000D52 RID: 3410
		private static readonly int UseLicenseStreamLengthMin = 2 * ContainerUtilities.Int32Size + 1;

		// Token: 0x04000D53 RID: 3411
		private static readonly VersionPair CurrentFeatureVersion = new VersionPair(1, 0);

		// Token: 0x04000D54 RID: 3412
		private static readonly VersionPair MinimumReaderVersion = new VersionPair(1, 0);

		// Token: 0x04000D55 RID: 3413
		private static readonly VersionPair MinimumUpdaterVersion = new VersionPair(1, 0);

		// Token: 0x04000D56 RID: 3414
		private const int MaxPublishLicenseHeaderLen = 4096;

		// Token: 0x04000D57 RID: 3415
		private static readonly char[] Base32EncodingTable = new char[]
		{
			'A',
			'B',
			'C',
			'D',
			'E',
			'F',
			'G',
			'H',
			'I',
			'J',
			'K',
			'L',
			'M',
			'N',
			'O',
			'P',
			'Q',
			'R',
			'S',
			'T',
			'U',
			'V',
			'W',
			'X',
			'Y',
			'Z',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'='
		};

		// Token: 0x04000D58 RID: 3416
		private static readonly byte[] Padding = new byte[3];

		// Token: 0x04000D59 RID: 3417
		private const int SizeofByte = 1;

		// Token: 0x020002FB RID: 763
		// (Invoke) Token: 0x06001652 RID: 5714
		internal delegate void UseLicenseStreamCallback(RightsManagementEncryptionTransform rmet, StreamInfo si, object param, ref bool stop);

		// Token: 0x020002FC RID: 764
		private class LoadUseLicenseForUserParams
		{
			// Token: 0x06001655 RID: 5717 RVA: 0x00061217 File Offset: 0x0005F817
			internal LoadUseLicenseForUserParams(ContentUser user)
			{
				this._user = user;
				this._useLicense = null;
			}

			// Token: 0x17000385 RID: 901
			// (get) Token: 0x06001656 RID: 5718 RVA: 0x0006122D File Offset: 0x0005F82D
			internal ContentUser User
			{
				get
				{
					return this._user;
				}
			}

			// Token: 0x17000386 RID: 902
			// (get) Token: 0x06001657 RID: 5719 RVA: 0x00061235 File Offset: 0x0005F835
			// (set) Token: 0x06001658 RID: 5720 RVA: 0x0006123D File Offset: 0x0005F83D
			internal UseLicense UseLicense
			{
				get
				{
					return this._useLicense;
				}
				set
				{
					this._useLicense = value;
				}
			}

			// Token: 0x040019CB RID: 6603
			private ContentUser _user;

			// Token: 0x040019CC RID: 6604
			private UseLicense _useLicense;
		}
	}
}
