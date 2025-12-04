using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using Internal.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000010 RID: 16
	[NullableContext(1)]
	[Nullable(0)]
	[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class Uri : ISerializable
	{
		// Token: 0x06000029 RID: 41 RVA: 0x000059D8 File Offset: 0x00004BD8
		private void InterlockedSetFlags(Uri.Flags flags)
		{
			if (this._syntax.IsSimple)
			{
				Interlocked.Or(Unsafe.As<Uri.Flags, ulong>(ref this._flags), (ulong)flags);
				return;
			}
			Uri.UriInfo info = this._info;
			lock (info)
			{
				this._flags |= flags;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00005A40 File Offset: 0x00004C40
		private bool IsImplicitFile
		{
			get
			{
				return (this._flags & Uri.Flags.ImplicitFile) > Uri.Flags.Zero;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00005A53 File Offset: 0x00004C53
		private bool IsUncOrDosPath
		{
			get
			{
				return (this._flags & (Uri.Flags.DosPath | Uri.Flags.UncPath)) > Uri.Flags.Zero;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00005A66 File Offset: 0x00004C66
		private bool IsDosPath
		{
			get
			{
				return (this._flags & Uri.Flags.DosPath) > Uri.Flags.Zero;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00005A79 File Offset: 0x00004C79
		private bool IsUncPath
		{
			get
			{
				return (this._flags & Uri.Flags.UncPath) > Uri.Flags.Zero;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00005A8C File Offset: 0x00004C8C
		private Uri.Flags HostType
		{
			get
			{
				return this._flags & Uri.Flags.HostTypeMask;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00005A9B File Offset: 0x00004C9B
		private UriParser Syntax
		{
			get
			{
				return this._syntax;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00005AA3 File Offset: 0x00004CA3
		private bool IsNotAbsoluteUri
		{
			get
			{
				return this._syntax == null;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00005AAE File Offset: 0x00004CAE
		private bool IriParsing
		{
			get
			{
				return Uri.IriParsingStatic(this._syntax);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005ABB File Offset: 0x00004CBB
		internal static bool IriParsingStatic(UriParser syntax)
		{
			return syntax == null || syntax.InFact(UriSyntaxFlags.AllowIriParsing);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00005ACD File Offset: 0x00004CCD
		internal bool UserDrivenParsing
		{
			get
			{
				return (this._flags & Uri.Flags.UserDrivenParsing) > Uri.Flags.Zero;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00005AE0 File Offset: 0x00004CE0
		private int SecuredPathIndex
		{
			get
			{
				if (!this.IsDosPath)
				{
					return 0;
				}
				char c = this._string[(int)this._info.Offset.Path];
				if (c != '/' && c != '\\')
				{
					return 2;
				}
				return 3;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005B20 File Offset: 0x00004D20
		private bool NotAny(Uri.Flags flags)
		{
			return (this._flags & flags) == Uri.Flags.Zero;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005B2E File Offset: 0x00004D2E
		private bool InFact(Uri.Flags flags)
		{
			return (this._flags & flags) > Uri.Flags.Zero;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005B3C File Offset: 0x00004D3C
		private static bool StaticNotAny(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			return (allFlags & checkFlags) == Uri.Flags.Zero;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005B45 File Offset: 0x00004D45
		private static bool StaticInFact(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			return (allFlags & checkFlags) > Uri.Flags.Zero;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005B50 File Offset: 0x00004D50
		private Uri.UriInfo EnsureUriInfo()
		{
			Uri.Flags flags = this._flags;
			if ((flags & Uri.Flags.MinimalUriInfoSet) == Uri.Flags.Zero)
			{
				this.CreateUriInfo(flags);
			}
			return this._info;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005B7B File Offset: 0x00004D7B
		private void EnsureParseRemaining()
		{
			if ((this._flags & (Uri.Flags)(-2147483648)) == Uri.Flags.Zero)
			{
				this.ParseRemaining();
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005B94 File Offset: 0x00004D94
		private void EnsureHostString(bool allowDnsOptimization)
		{
			Uri.UriInfo uriInfo = this.EnsureUriInfo();
			if (uriInfo.Host == null)
			{
				if (allowDnsOptimization && this.InFact(Uri.Flags.CanonicalDnsHost))
				{
					return;
				}
				this.CreateHostString();
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00005BC8 File Offset: 0x00004DC8
		public Uri(string uriString)
		{
			if (uriString == null)
			{
				throw new ArgumentNullException("uriString");
			}
			this.CreateThis(uriString, false, UriKind.Absolute);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00005BE7 File Offset: 0x00004DE7
		[Obsolete("The constructor has been deprecated. Please use new Uri(string). The dontEscape parameter is deprecated and is always false. https://go.microsoft.com/fwlink/?linkid=14202")]
		public Uri(string uriString, bool dontEscape)
		{
			if (uriString == null)
			{
				throw new ArgumentNullException("uriString");
			}
			this.CreateThis(uriString, dontEscape, UriKind.Absolute);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005C06 File Offset: 0x00004E06
		[Obsolete("The constructor has been deprecated. Please new Uri(Uri, string). The dontEscape parameter is deprecated and is always false. https://go.microsoft.com/fwlink/?linkid=14202")]
		public Uri(Uri baseUri, [Nullable(2)] string relativeUri, bool dontEscape)
		{
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new ArgumentOutOfRangeException("baseUri");
			}
			this.CreateUri(baseUri, relativeUri, dontEscape);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005C38 File Offset: 0x00004E38
		public Uri(string uriString, UriKind uriKind)
		{
			if (uriString == null)
			{
				throw new ArgumentNullException("uriString");
			}
			this.CreateThis(uriString, false, uriKind);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005C57 File Offset: 0x00004E57
		public Uri(Uri baseUri, [Nullable(2)] string relativeUri)
		{
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new ArgumentOutOfRangeException("baseUri");
			}
			this.CreateUri(baseUri, relativeUri, false);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005C8C File Offset: 0x00004E8C
		protected Uri(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			string @string = serializationInfo.GetString("AbsoluteUri");
			if (@string.Length != 0)
			{
				this.CreateThis(@string, false, UriKind.Absolute);
				return;
			}
			@string = serializationInfo.GetString("RelativeUri");
			if (@string == null)
			{
				throw new ArgumentException(SR.Format(SR.InvalidNullArgument, "RelativeUri"), "serializationInfo");
			}
			this.CreateThis(@string, false, UriKind.Relative);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00005CEF File Offset: 0x00004EEF
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005CFC File Offset: 0x00004EFC
		protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			if (this.IsAbsoluteUri)
			{
				serializationInfo.AddValue("AbsoluteUri", this.GetParts(UriComponents.SerializationInfoString, UriFormat.UriEscaped));
				return;
			}
			serializationInfo.AddValue("AbsoluteUri", string.Empty);
			serializationInfo.AddValue("RelativeUri", this.GetParts(UriComponents.SerializationInfoString, UriFormat.UriEscaped));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005D50 File Offset: 0x00004F50
		private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape)
		{
			this.CreateThis(relativeUri, dontEscape, UriKind.RelativeOrAbsolute);
			if (baseUri.Syntax.IsSimple)
			{
				Uri uri = Uri.ResolveHelper(baseUri, this, ref relativeUri, ref dontEscape);
				if (uri != null)
				{
					if (this != uri)
					{
						this.CreateThisFromUri(uri);
					}
					return;
				}
			}
			else
			{
				dontEscape = false;
				UriFormatException ex;
				relativeUri = baseUri.Syntax.InternalResolve(baseUri, this, out ex);
				if (ex != null)
				{
					throw ex;
				}
			}
			this._flags = Uri.Flags.Zero;
			this._info = null;
			this._syntax = null;
			this._originalUnicodeString = null;
			this.CreateThis(relativeUri, dontEscape, UriKind.Absolute);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00005DD4 File Offset: 0x00004FD4
		public Uri(Uri baseUri, Uri relativeUri)
		{
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new ArgumentOutOfRangeException("baseUri");
			}
			this.CreateThisFromUri(relativeUri);
			string uri = null;
			bool dontEscape;
			if (baseUri.Syntax.IsSimple)
			{
				dontEscape = this.InFact(Uri.Flags.UserEscaped);
				Uri uri2 = Uri.ResolveHelper(baseUri, this, ref uri, ref dontEscape);
				if (uri2 != null)
				{
					if (this != uri2)
					{
						this.CreateThisFromUri(uri2);
					}
					return;
				}
			}
			else
			{
				dontEscape = false;
				UriFormatException ex;
				uri = baseUri.Syntax.InternalResolve(baseUri, this, out ex);
				if (ex != null)
				{
					throw ex;
				}
			}
			this._flags = Uri.Flags.Zero;
			this._info = null;
			this._syntax = null;
			this._originalUnicodeString = null;
			this.CreateThis(uri, dontEscape, UriKind.Absolute);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005E8C File Offset: 0x0000508C
		private static void GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result)
		{
			int num = 0;
			while (num < relativeStr.Length && relativeStr[num] != '/' && relativeStr[num] != '\\' && relativeStr[num] != '?' && relativeStr[num] != '#')
			{
				if (relativeStr[num] == ':')
				{
					if (num < 2)
					{
						break;
					}
					UriParser uriParser = null;
					if (Uri.CheckSchemeSyntax(relativeStr.AsSpan(0, num), ref uriParser) != ParsingError.None)
					{
						break;
					}
					if (baseUri.Syntax != uriParser)
					{
						result = relativeStr;
						return;
					}
					if (num + 1 < relativeStr.Length)
					{
						relativeStr = relativeStr.Substring(num + 1);
						break;
					}
					relativeStr = string.Empty;
					break;
				}
				else
				{
					num++;
				}
			}
			if (relativeStr.Length == 0)
			{
				result = baseUri.OriginalString;
				return;
			}
			result = Uri.CombineUri(baseUri, relativeStr, dontEscape ? UriFormat.UriEscaped : UriFormat.SafeUnescaped);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005F50 File Offset: 0x00005150
		private static UriFormatException GetException(ParsingError err)
		{
			switch (err)
			{
			case ParsingError.None:
				return null;
			case ParsingError.BadFormat:
				return new UriFormatException(SR.net_uri_BadFormat);
			case ParsingError.BadScheme:
				return new UriFormatException(SR.net_uri_BadScheme);
			case ParsingError.BadAuthority:
				return new UriFormatException(SR.net_uri_BadAuthority);
			case ParsingError.EmptyUriString:
				return new UriFormatException(SR.net_uri_EmptyUri);
			case ParsingError.SchemeLimit:
				return new UriFormatException(SR.net_uri_SchemeLimit);
			case ParsingError.SizeLimit:
				return new UriFormatException(SR.net_uri_SizeLimit);
			case ParsingError.MustRootedPath:
				return new UriFormatException(SR.net_uri_MustRootedPath);
			case ParsingError.BadHostName:
				return new UriFormatException(SR.net_uri_BadHostName);
			case ParsingError.NonEmptyHost:
				return new UriFormatException(SR.net_uri_BadFormat);
			case ParsingError.BadPort:
				return new UriFormatException(SR.net_uri_BadPort);
			case ParsingError.BadAuthorityTerminator:
				return new UriFormatException(SR.net_uri_BadAuthorityTerminator);
			case ParsingError.CannotCreateRelative:
				return new UriFormatException(SR.net_uri_CannotCreateRelative);
			default:
				return new UriFormatException(SR.net_uri_BadFormat);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000602C File Offset: 0x0000522C
		public string AbsolutePath
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				string text = this.PrivateAbsolutePath;
				if (this.IsDosPath && text[0] == '/')
				{
					text = text.Substring(1);
				}
				return text;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00006070 File Offset: 0x00005270
		private string PrivateAbsolutePath
		{
			get
			{
				Uri.MoreInfo moreInfo = this.EnsureUriInfo().MoreInfo;
				Uri.MoreInfo moreInfo2 = moreInfo;
				string result;
				if ((result = moreInfo2.Path) == null)
				{
					result = (moreInfo2.Path = this.GetParts(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.UriEscaped));
				}
				return result;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000060AC File Offset: 0x000052AC
		public string AbsoluteUri
		{
			get
			{
				if (this._syntax == null)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				Uri.MoreInfo moreInfo = this.EnsureUriInfo().MoreInfo;
				Uri.MoreInfo moreInfo2 = moreInfo;
				string result;
				if ((result = moreInfo2.AbsoluteUri) == null)
				{
					result = (moreInfo2.AbsoluteUri = this.GetParts(UriComponents.AbsoluteUri, UriFormat.UriEscaped));
				}
				return result;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000060F6 File Offset: 0x000052F6
		public string LocalPath
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this.GetLocalPath();
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00006111 File Offset: 0x00005311
		public string Authority
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this.GetParts(UriComponents.Host | UriComponents.Port, UriFormat.UriEscaped);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00006130 File Offset: 0x00005330
		public UriHostNameType HostNameType
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				if (this._syntax.IsSimple)
				{
					this.EnsureUriInfo();
				}
				else
				{
					this.EnsureHostString(false);
				}
				Uri.Flags hostType = this.HostType;
				if (hostType <= Uri.Flags.DnsHostType)
				{
					if (hostType == Uri.Flags.IPv6HostType)
					{
						return UriHostNameType.IPv6;
					}
					if (hostType == Uri.Flags.IPv4HostType)
					{
						return UriHostNameType.IPv4;
					}
					if (hostType == Uri.Flags.DnsHostType)
					{
						return UriHostNameType.Dns;
					}
				}
				else
				{
					if (hostType == Uri.Flags.UncHostType)
					{
						return UriHostNameType.Basic;
					}
					if (hostType == Uri.Flags.BasicHostType)
					{
						return UriHostNameType.Basic;
					}
					if (hostType == Uri.Flags.HostTypeMask)
					{
						return UriHostNameType.Unknown;
					}
				}
				return UriHostNameType.Unknown;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000061C4 File Offset: 0x000053C4
		public bool IsDefaultPort
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				if (this._syntax.IsSimple)
				{
					this.EnsureUriInfo();
				}
				else
				{
					this.EnsureHostString(false);
				}
				return this.NotAny(Uri.Flags.NotDefaultPort);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00006202 File Offset: 0x00005402
		public bool IsFile
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this._syntax.SchemeName == Uri.UriSchemeFile;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00006229 File Offset: 0x00005429
		public bool IsLoopback
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				this.EnsureHostString(false);
				return this.InFact(Uri.Flags.LoopbackHost);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00006254 File Offset: 0x00005454
		public string PathAndQuery
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				Uri.UriInfo uriInfo = this.EnsureUriInfo();
				if (uriInfo.PathAndQuery == null)
				{
					string text = this.GetParts(UriComponents.PathAndQuery, UriFormat.UriEscaped);
					if (this.IsDosPath && text[0] == '/')
					{
						text = text.Substring(1);
					}
					uriInfo.PathAndQuery = text;
				}
				return uriInfo.PathAndQuery;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000062B8 File Offset: 0x000054B8
		public string[] Segments
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				string privateAbsolutePath = this.PrivateAbsolutePath;
				string[] result;
				if (privateAbsolutePath.Length == 0)
				{
					result = Array.Empty<string>();
				}
				else
				{
					ArrayBuilder<string> arrayBuilder = default(ArrayBuilder<string>);
					int num;
					for (int i = 0; i < privateAbsolutePath.Length; i = num + 1)
					{
						num = privateAbsolutePath.IndexOf('/', i);
						if (num == -1)
						{
							num = privateAbsolutePath.Length - 1;
						}
						arrayBuilder.Add(privateAbsolutePath.Substring(i, num - i + 1));
					}
					result = arrayBuilder.ToArray();
				}
				return result;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00006340 File Offset: 0x00005540
		public bool IsUnc
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this.IsUncPath;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000635B File Offset: 0x0000555B
		public string Host
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this.GetParts(UriComponents.Host, UriFormat.UriEscaped);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006378 File Offset: 0x00005578
		private static bool StaticIsFile(UriParser syntax)
		{
			return syntax.InFact(UriSyntaxFlags.FileLikeUri);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006388 File Offset: 0x00005588
		private string GetLocalPath()
		{
			this.EnsureParseRemaining();
			if (!this.IsUncOrDosPath)
			{
				return this.GetUnescapedParts(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.Unescaped);
			}
			this.EnsureHostString(false);
			int num;
			if (this.NotAny(Uri.Flags.HostNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.ShouldBeCompressed))
			{
				num = (int)(this.IsUncPath ? (this._info.Offset.Host - 2) : this._info.Offset.Path);
				string text = (this.IsImplicitFile && this._info.Offset.Host == (this.IsDosPath ? 0 : 2) && this._info.Offset.Query == this._info.Offset.End) ? this._string : ((this.IsDosPath && (this._string[num] == '/' || this._string[num] == '\\')) ? this._string.Substring(num + 1, (int)this._info.Offset.Query - num - 1) : this._string.Substring(num, (int)this._info.Offset.Query - num));
				if (this.IsDosPath && text[1] == '|')
				{
					text = text.Remove(1, 1);
					text = text.Insert(1, ":");
				}
				for (int i = 0; i < text.Length; i++)
				{
					if (text[i] == '/')
					{
						text = text.Replace('/', '\\');
						break;
					}
				}
				return text;
			}
			int num2 = 0;
			num = (int)this._info.Offset.Path;
			string host = this._info.Host;
			char[] array = new char[host.Length + 3 + (int)this._info.Offset.Fragment - (int)this._info.Offset.Path];
			if (this.IsUncPath)
			{
				array[0] = '\\';
				array[1] = '\\';
				num2 = 2;
				UriHelper.UnescapeString(host, 0, host.Length, array, ref num2, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, false);
			}
			else if (this._string[num] == '/' || this._string[num] == '\\')
			{
				num++;
			}
			ushort num3 = (ushort)num2;
			UnescapeMode unescapeMode = (this.InFact(Uri.Flags.PathNotCanonical) && !this.IsImplicitFile) ? (UnescapeMode.Unescape | UnescapeMode.UnescapeAll) : UnescapeMode.CopyOnly;
			UriHelper.UnescapeString(this._string, num, (int)this._info.Offset.Query, array, ref num2, char.MaxValue, char.MaxValue, char.MaxValue, unescapeMode, this._syntax, true);
			if (array[1] == '|')
			{
				array[1] = ':';
			}
			if (this.InFact(Uri.Flags.ShouldBeCompressed))
			{
				array = Uri.Compress(array, (int)(this.IsDosPath ? (num3 + 2) : num3), ref num2, this._syntax);
			}
			for (ushort num4 = 0; num4 < (ushort)num2; num4 += 1)
			{
				if (array[(int)num4] == '/')
				{
					array[(int)num4] = '\\';
				}
			}
			return new string(array, 0, num2);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00006680 File Offset: 0x00005880
		public int Port
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				if (this._syntax.IsSimple)
				{
					this.EnsureUriInfo();
				}
				else
				{
					this.EnsureHostString(false);
				}
				if (this.InFact(Uri.Flags.NotDefaultPort))
				{
					return (int)this._info.Offset.PortValue;
				}
				return this._syntax.DefaultPort;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000066E8 File Offset: 0x000058E8
		public string Query
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				Uri.MoreInfo moreInfo = this.EnsureUriInfo().MoreInfo;
				Uri.MoreInfo moreInfo2 = moreInfo;
				string result;
				if ((result = moreInfo2.Query) == null)
				{
					result = (moreInfo2.Query = this.GetParts(UriComponents.Query | UriComponents.KeepDelimiter, UriFormat.UriEscaped));
				}
				return result;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00006738 File Offset: 0x00005938
		public string Fragment
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				Uri.MoreInfo moreInfo = this.EnsureUriInfo().MoreInfo;
				Uri.MoreInfo moreInfo2 = moreInfo;
				string result;
				if ((result = moreInfo2.Fragment) == null)
				{
					result = (moreInfo2.Fragment = this.GetParts(UriComponents.Fragment | UriComponents.KeepDelimiter, UriFormat.UriEscaped));
				}
				return result;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00006785 File Offset: 0x00005985
		public string Scheme
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this._syntax.SchemeName;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000067A5 File Offset: 0x000059A5
		public string OriginalString
		{
			get
			{
				return this._originalUnicodeString ?? this._string;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000067B8 File Offset: 0x000059B8
		public string DnsSafeHost
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				this.EnsureHostString(false);
				Uri.Flags hostType = this.HostType;
				if (hostType == Uri.Flags.IPv6HostType || (hostType == Uri.Flags.BasicHostType && this.InFact(Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical)))
				{
					return this.IdnHost;
				}
				return this._info.Host;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00006818 File Offset: 0x00005A18
		public unsafe string IdnHost
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				Uri.UriInfo info = this._info;
				if (((info != null) ? info.IdnHost : null) == null)
				{
					this.EnsureHostString(false);
					string text = this._info.Host;
					Uri.Flags hostType = this.HostType;
					if (hostType == Uri.Flags.DnsHostType)
					{
						text = DomainNameHelper.IdnEquivalent(text);
					}
					else if (hostType == Uri.Flags.IPv6HostType)
					{
						text = ((this._info.ScopeId != null) ? (text.AsSpan(1, text.Length - 2) + this._info.ScopeId) : text.Substring(1, text.Length - 2));
					}
					else if (hostType == Uri.Flags.BasicHostType && this.InFact(Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical))
					{
						Span<char> initialBuffer = new Span<char>(stackalloc byte[(UIntPtr)512], 256);
						ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialBuffer);
						UriHelper.UnescapeString(text, 0, text.Length, ref valueStringBuilder, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, this._syntax, false);
						text = valueStringBuilder.ToString();
					}
					this._info.IdnHost = text;
				}
				return this._info.IdnHost;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000694A File Offset: 0x00005B4A
		public bool IsAbsoluteUri
		{
			get
			{
				return this._syntax != null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00006955 File Offset: 0x00005B55
		public bool UserEscaped
		{
			get
			{
				return this.InFact(Uri.Flags.UserEscaped);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00006963 File Offset: 0x00005B63
		public string UserInfo
		{
			get
			{
				if (this.IsNotAbsoluteUri)
				{
					throw new InvalidOperationException(SR.net_uri_NotAbsolute);
				}
				return this.GetParts(UriComponents.UserInfo, UriFormat.UriEscaped);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006980 File Offset: 0x00005B80
		[NullableContext(2)]
		public unsafe static UriHostNameType CheckHostName(string name)
		{
			if (name == null || name.Length == 0 || name.Length > 32767)
			{
				return UriHostNameType.Unknown;
			}
			int num = name.Length;
			char* ptr;
			if (name == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = name.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* name2 = ptr;
			if (name[0] == '[' && name[name.Length - 1] == ']' && IPv6AddressHelper.IsValid(name2, 1, ref num) && num == name.Length)
			{
				return UriHostNameType.IPv6;
			}
			num = name.Length;
			if (IPv4AddressHelper.IsValid(name2, 0, ref num, false, false, false) && num == name.Length)
			{
				return UriHostNameType.IPv4;
			}
			num = name.Length;
			bool flag = false;
			if (DomainNameHelper.IsValid(name2, 0, ref num, ref flag, false) && num == name.Length)
			{
				return UriHostNameType.Dns;
			}
			num = name.Length;
			flag = false;
			if (DomainNameHelper.IsValidByIri(name2, 0, ref num, ref flag, false) && num == name.Length)
			{
				return UriHostNameType.Dns;
			}
			char* ptr2 = null;
			num = name.Length + 2;
			name = "[" + name + "]";
			char* ptr3;
			if (name == null)
			{
				ptr3 = null;
			}
			else
			{
				fixed (char* ptr4 = name.GetPinnableReference())
				{
					ptr3 = ptr4;
				}
			}
			char* name3 = ptr3;
			if (IPv6AddressHelper.IsValid(name3, 1, ref num) && num == name.Length)
			{
				return UriHostNameType.IPv6;
			}
			char* ptr4 = null;
			return UriHostNameType.Unknown;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006AA4 File Offset: 0x00005CA4
		public string GetLeftPart(UriPartial part)
		{
			if (this.IsNotAbsoluteUri)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			this.EnsureUriInfo();
			switch (part)
			{
			case UriPartial.Scheme:
				return this.GetParts(UriComponents.Scheme | UriComponents.KeepDelimiter, UriFormat.UriEscaped);
			case UriPartial.Authority:
				if (this.NotAny(Uri.Flags.AuthorityFound) || this.IsDosPath)
				{
					return string.Empty;
				}
				return this.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port, UriFormat.UriEscaped);
			case UriPartial.Path:
				return this.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path, UriFormat.UriEscaped);
			case UriPartial.Query:
				return this.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query, UriFormat.UriEscaped);
			default:
				throw new ArgumentException(SR.Format(SR.Argument_InvalidUriSubcomponent, part), "part");
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006B44 File Offset: 0x00005D44
		public unsafe static string HexEscape(char character)
		{
			if (character > 'ÿ')
			{
				throw new ArgumentOutOfRangeException("character");
			}
			return string.Create<byte>(3, (byte)character, delegate(Span<char> chars, byte b)
			{
				*chars[0] = '%';
				HexConverter.ToCharsBuffer(b, chars, 1, HexConverter.Casing.Upper);
			});
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006B80 File Offset: 0x00005D80
		public static char HexUnescape(string pattern, ref int index)
		{
			if (index < 0 || index >= pattern.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (pattern[index] == '%' && pattern.Length - index >= 3)
			{
				char c = UriHelper.DecodeHexChars((int)pattern[index + 1], (int)pattern[index + 2]);
				if (c != '￿')
				{
					index += 3;
					return c;
				}
			}
			int num = index;
			index = num + 1;
			return pattern[num];
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006BF8 File Offset: 0x00005DF8
		public static bool IsHexEncoding(string pattern, int index)
		{
			return pattern.Length - index >= 3 && pattern[index] == '%' && Uri.IsHexDigit(pattern[index + 1]) && Uri.IsHexDigit(pattern[index + 2]);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00006C30 File Offset: 0x00005E30
		[NullableContext(2)]
		public static bool CheckSchemeName(string schemeName)
		{
			if (schemeName == null || schemeName.Length == 0 || !UriHelper.IsAsciiLetter(schemeName[0]))
			{
				return false;
			}
			for (int i = schemeName.Length - 1; i > 0; i--)
			{
				if (!UriHelper.IsAsciiLetterOrDigit(schemeName[i]) && schemeName[i] != '+' && schemeName[i] != '-' && schemeName[i] != '.')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006C9D File Offset: 0x00005E9D
		public static bool IsHexDigit(char character)
		{
			return HexConverter.IsHexChar((int)character);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006CA8 File Offset: 0x00005EA8
		public static int FromHex(char digit)
		{
			int num = HexConverter.FromChar((int)digit);
			if (num == 255)
			{
				throw new ArgumentException(null, "digit");
			}
			return num;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006CD4 File Offset: 0x00005ED4
		public override int GetHashCode()
		{
			if (this.IsNotAbsoluteUri)
			{
				return this.OriginalString.GetHashCode();
			}
			Uri.MoreInfo moreInfo = this.EnsureUriInfo().MoreInfo;
			Uri.MoreInfo moreInfo2 = moreInfo;
			string text;
			if ((text = moreInfo2.RemoteUrl) == null)
			{
				text = (moreInfo2.RemoteUrl = this.GetParts(UriComponents.HttpRequestUrl, UriFormat.SafeUnescaped));
			}
			string text2 = text;
			if (this.IsUncOrDosPath)
			{
				return text2.GetHashCode(StringComparison.OrdinalIgnoreCase);
			}
			return text2.GetHashCode();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00006D38 File Offset: 0x00005F38
		public override string ToString()
		{
			if (this._syntax == null)
			{
				return this._string;
			}
			this.EnsureUriInfo();
			if (this._info.String == null)
			{
				if (this._syntax.IsSimple)
				{
					this._info.String = this.GetComponentsHelper(UriComponents.AbsoluteUri, (UriFormat)32767);
				}
				else
				{
					this._info.String = this.GetParts(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
				}
			}
			return this._info.String;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006DAE File Offset: 0x00005FAE
		[NullableContext(2)]
		public static bool operator ==(Uri uri1, Uri uri2)
		{
			return uri1 == uri2 || (uri1 != null && uri2 != null && uri1.Equals(uri2));
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006DC5 File Offset: 0x00005FC5
		[NullableContext(2)]
		public static bool operator !=(Uri uri1, Uri uri2)
		{
			return uri1 != uri2 && (uri1 == null || uri2 == null || !uri1.Equals(uri2));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006DE0 File Offset: 0x00005FE0
		[NullableContext(2)]
		public override bool Equals(object comparand)
		{
			if (comparand == null)
			{
				return false;
			}
			if (this == comparand)
			{
				return true;
			}
			Uri uri = comparand as Uri;
			if (uri == null)
			{
				string text = comparand as string;
				if (text == null)
				{
					return false;
				}
				if (text == this.OriginalString)
				{
					return true;
				}
				if (!Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out uri))
				{
					return false;
				}
			}
			if (this.OriginalString == uri.OriginalString)
			{
				return true;
			}
			if (this.IsAbsoluteUri != uri.IsAbsoluteUri)
			{
				return false;
			}
			if (this.IsNotAbsoluteUri)
			{
				return this.OriginalString.Equals(uri.OriginalString);
			}
			if ((this.NotAny((Uri.Flags)(-2147483648)) || uri.NotAny((Uri.Flags)(-2147483648))) && string.Equals(this._string, uri._string, this.IsUncOrDosPath ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
			{
				return true;
			}
			this.EnsureUriInfo();
			uri.EnsureUriInfo();
			if (!this.UserDrivenParsing && !uri.UserDrivenParsing && this.Syntax.IsSimple && uri.Syntax.IsSimple)
			{
				if (this.InFact(Uri.Flags.CanonicalDnsHost) && uri.InFact(Uri.Flags.CanonicalDnsHost))
				{
					int i = (int)this._info.Offset.Host;
					int num = (int)this._info.Offset.Path;
					int num2 = (int)uri._info.Offset.Host;
					int path = (int)uri._info.Offset.Path;
					string @string = uri._string;
					if (num - i > path - num2)
					{
						num = i + path - num2;
					}
					while (i < num)
					{
						if (this._string[i] != @string[num2])
						{
							return false;
						}
						if (@string[num2] == ':')
						{
							break;
						}
						i++;
						num2++;
					}
					if (i < (int)this._info.Offset.Path && this._string[i] != ':')
					{
						return false;
					}
					if (num2 < path && @string[num2] != ':')
					{
						return false;
					}
				}
				else
				{
					this.EnsureHostString(false);
					uri.EnsureHostString(false);
					if (!this._info.Host.Equals(uri._info.Host))
					{
						return false;
					}
				}
				if (this.Port != uri.Port)
				{
					return false;
				}
			}
			Uri.MoreInfo moreInfo = this._info.MoreInfo;
			Uri.MoreInfo moreInfo2 = uri._info.MoreInfo;
			Uri.MoreInfo moreInfo3 = moreInfo;
			string text2;
			if ((text2 = moreInfo3.RemoteUrl) == null)
			{
				text2 = (moreInfo3.RemoteUrl = this.GetParts(UriComponents.HttpRequestUrl, UriFormat.SafeUnescaped));
			}
			string a = text2;
			moreInfo3 = moreInfo2;
			string text3;
			if ((text3 = moreInfo3.RemoteUrl) == null)
			{
				text3 = (moreInfo3.RemoteUrl = uri.GetParts(UriComponents.HttpRequestUrl, UriFormat.SafeUnescaped));
			}
			string b = text3;
			return string.Equals(a, b, this.IsUncOrDosPath ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007098 File Offset: 0x00006298
		public Uri MakeRelativeUri(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (this.IsNotAbsoluteUri || uri.IsNotAbsoluteUri)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			if (this.Scheme == uri.Scheme && this.Host == uri.Host && this.Port == uri.Port)
			{
				string absolutePath = uri.AbsolutePath;
				string text = Uri.PathDifference(this.AbsolutePath, absolutePath, !this.IsUncOrDosPath);
				if (Uri.CheckForColonInFirstPathSegment(text) && (!uri.IsDosPath || !absolutePath.Equals(text, StringComparison.Ordinal)))
				{
					text = "./" + text;
				}
				text += uri.GetParts(UriComponents.Query | UriComponents.Fragment, UriFormat.UriEscaped);
				return new Uri(text, UriKind.Relative);
			}
			return uri;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007160 File Offset: 0x00006360
		private static bool CheckForColonInFirstPathSegment(string uriString)
		{
			int num = uriString.IndexOfAny(Uri.s_pathDelims);
			return num >= 0 && uriString[num] == ':';
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000718A File Offset: 0x0000638A
		internal static string InternalEscapeString(string rawString)
		{
			if (rawString != null)
			{
				return UriHelper.EscapeString(rawString, true, UriHelper.UnreservedReservedTable, '?', '#');
			}
			return string.Empty;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000071A8 File Offset: 0x000063A8
		private unsafe static ParsingError ParseScheme(string uriString, ref Uri.Flags flags, ref UriParser syntax)
		{
			int length = uriString.Length;
			if (length == 0)
			{
				return ParsingError.EmptyUriString;
			}
			if (length >= 65520)
			{
				return ParsingError.SizeLimit;
			}
			char* ptr;
			if (uriString == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = uriString.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* uriString2 = ptr;
			ParsingError parsingError = ParsingError.None;
			int num = Uri.ParseSchemeCheckImplicitFile(uriString2, length, ref parsingError, ref flags, ref syntax);
			if (parsingError != ParsingError.None)
			{
				return parsingError;
			}
			flags |= (Uri.Flags)((long)num);
			char* ptr2 = null;
			return ParsingError.None;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000071FC File Offset: 0x000063FC
		internal UriFormatException ParseMinimal()
		{
			ParsingError parsingError = this.PrivateParseMinimal();
			if (parsingError == ParsingError.None)
			{
				return null;
			}
			this._flags |= Uri.Flags.ErrorOrParsingRecursion;
			return Uri.GetException(parsingError);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00007230 File Offset: 0x00006430
		private unsafe ParsingError PrivateParseMinimal()
		{
			int num = (int)(this._flags & Uri.Flags.IndexMask);
			int num2 = this._string.Length;
			string text = null;
			this._flags &= ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath | Uri.Flags.UserDrivenParsing);
			string text2 = ((this._flags & Uri.Flags.HostUnicodeNormalized) == Uri.Flags.Zero) ? this.OriginalString : this._string;
			char* ptr;
			if (text2 == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = text2.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			if (num2 > num && UriHelper.IsLWS(ptr3[num2 - 1]))
			{
				num2--;
				while (num2 != num && UriHelper.IsLWS(ptr3[(IntPtr)(--num2) * 2]))
				{
				}
				num2++;
			}
			if (this._syntax.IsAllSet(UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowDOSPath) && this.NotAny(Uri.Flags.ImplicitFile) && num + 1 < num2)
			{
				int num3 = num;
				char c;
				while (num3 < num2 && ((c = ptr3[num3]) == '\\' || c == '/'))
				{
					num3++;
				}
				if (this._syntax.InFact(UriSyntaxFlags.FileLikeUri) || num3 - num <= 3)
				{
					if (num3 - num >= 2)
					{
						this._flags |= Uri.Flags.AuthorityFound;
					}
					if (num3 + 1 < num2 && ((c = ptr3[num3 + 1]) == ':' || c == '|') && UriHelper.IsAsciiLetter(ptr3[num3]))
					{
						if (num3 + 2 >= num2 || ((c = ptr3[num3 + 2]) != '\\' && c != '/'))
						{
							if (this._syntax.InFact(UriSyntaxFlags.FileLikeUri))
							{
								return ParsingError.MustRootedPath;
							}
						}
						else
						{
							this._flags |= Uri.Flags.DosPath;
							if (this._syntax.InFact(UriSyntaxFlags.MustHaveAuthority))
							{
								this._flags |= Uri.Flags.AuthorityFound;
							}
							if (num3 != num && num3 - num != 2)
							{
								num = num3 - 1;
							}
							else
							{
								num = num3;
							}
						}
					}
					else if (this._syntax.InFact(UriSyntaxFlags.FileLikeUri) && num3 - num >= 2 && num3 - num != 3 && num3 < num2 && ptr3[num3] != '?' && ptr3[num3] != '#')
					{
						this._flags |= Uri.Flags.UncPath;
						num = num3;
					}
				}
			}
			if ((this._flags & (Uri.Flags.DosPath | Uri.Flags.UncPath | Uri.Flags.UnixPath)) == Uri.Flags.Zero)
			{
				if (num + 2 <= num2)
				{
					char c2 = ptr3[num];
					char c3 = ptr3[num + 1];
					if (this._syntax.InFact(UriSyntaxFlags.MustHaveAuthority))
					{
						if ((c2 != '/' && c2 != '\\') || (c3 != '/' && c3 != '\\'))
						{
							return ParsingError.BadAuthority;
						}
						this._flags |= Uri.Flags.AuthorityFound;
						num += 2;
					}
					else if (this._syntax.InFact(UriSyntaxFlags.OptionalAuthority) && (this.InFact(Uri.Flags.AuthorityFound) || (c2 == '/' && c3 == '/')))
					{
						this._flags |= Uri.Flags.AuthorityFound;
						num += 2;
					}
					else if (this._syntax.NotAny(UriSyntaxFlags.MailToLikeUri))
					{
						if ((this._flags & (Uri.Flags.HasUnicode | Uri.Flags.HostUnicodeNormalized)) == Uri.Flags.HasUnicode)
						{
							this._string = this._string.Substring(0, num);
						}
						this._flags |= (Uri.Flags)((long)num | 458752L);
						return ParsingError.None;
					}
				}
				else
				{
					if (this._syntax.InFact(UriSyntaxFlags.MustHaveAuthority))
					{
						return ParsingError.BadAuthority;
					}
					if (this._syntax.NotAny(UriSyntaxFlags.MailToLikeUri))
					{
						if ((this._flags & (Uri.Flags.HasUnicode | Uri.Flags.HostUnicodeNormalized)) == Uri.Flags.HasUnicode)
						{
							this._string = this._string.Substring(0, num);
						}
						this._flags |= (Uri.Flags)((long)num | 458752L);
						return ParsingError.None;
					}
				}
			}
			if (this.InFact(Uri.Flags.DosPath))
			{
				this._flags |= (((this._flags & Uri.Flags.AuthorityFound) != Uri.Flags.Zero) ? Uri.Flags.BasicHostType : Uri.Flags.HostTypeMask);
				this._flags |= (Uri.Flags)((long)num);
				return ParsingError.None;
			}
			ParsingError parsingError = ParsingError.None;
			num = this.CheckAuthorityHelper(ptr3, num, num2, ref parsingError, ref this._flags, this._syntax, ref text);
			if (parsingError != ParsingError.None)
			{
				return parsingError;
			}
			if (num < num2)
			{
				char c4 = ptr3[num];
				if (c4 == '\\' && this.NotAny(Uri.Flags.ImplicitFile) && this._syntax.NotAny(UriSyntaxFlags.AllowDOSPath))
				{
					return ParsingError.BadAuthorityTerminator;
				}
			}
			this._flags |= (Uri.Flags)((long)num);
			char* ptr2 = null;
			if (this.IriParsing && text != null)
			{
				this._string = text;
			}
			return ParsingError.None;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000076AC File Offset: 0x000068AC
		private unsafe void CreateUriInfo(Uri.Flags cF)
		{
			Uri.UriInfo uriInfo = new Uri.UriInfo();
			uriInfo.Offset.End = (ushort)this._string.Length;
			if (!this.UserDrivenParsing)
			{
				bool flag = false;
				int i;
				if ((cF & Uri.Flags.ImplicitFile) != Uri.Flags.Zero)
				{
					i = 0;
					while (UriHelper.IsLWS(this._string[i]))
					{
						i++;
						Uri.UriInfo uriInfo2 = uriInfo;
						uriInfo2.Offset.Scheme = uriInfo2.Offset.Scheme + 1;
					}
					if (Uri.StaticInFact(cF, Uri.Flags.UncPath))
					{
						i += 2;
						int num = (int)(cF & Uri.Flags.IndexMask);
						while (i < num)
						{
							if (this._string[i] != '/' && this._string[i] != '\\')
							{
								break;
							}
							i++;
						}
					}
				}
				else
				{
					i = this._syntax.SchemeName.Length;
					while (this._string[i++] != ':')
					{
						Uri.UriInfo uriInfo3 = uriInfo;
						uriInfo3.Offset.Scheme = uriInfo3.Offset.Scheme + 1;
					}
					if ((cF & Uri.Flags.AuthorityFound) != Uri.Flags.Zero)
					{
						if (this._string[i] == '\\' || this._string[i + 1] == '\\')
						{
							flag = true;
						}
						i += 2;
						if ((cF & (Uri.Flags.DosPath | Uri.Flags.UncPath)) != Uri.Flags.Zero)
						{
							int num2 = (int)(cF & Uri.Flags.IndexMask);
							while (i < num2 && (this._string[i] == '/' || this._string[i] == '\\'))
							{
								flag = true;
								i++;
							}
						}
					}
				}
				if (this._syntax.DefaultPort != -1)
				{
					uriInfo.Offset.PortValue = (ushort)this._syntax.DefaultPort;
				}
				if ((cF & Uri.Flags.HostTypeMask) == Uri.Flags.HostTypeMask || Uri.StaticInFact(cF, Uri.Flags.DosPath))
				{
					uriInfo.Offset.User = (ushort)(cF & Uri.Flags.IndexMask);
					uriInfo.Offset.Host = uriInfo.Offset.User;
					uriInfo.Offset.Path = uriInfo.Offset.User;
					cF &= ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath);
					if (flag)
					{
						cF |= Uri.Flags.SchemeNotCanonical;
					}
				}
				else
				{
					uriInfo.Offset.User = (ushort)i;
					if (this.HostType == Uri.Flags.BasicHostType)
					{
						uriInfo.Offset.Host = (ushort)i;
						uriInfo.Offset.Path = (ushort)(cF & Uri.Flags.IndexMask);
						cF &= ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath);
					}
					else
					{
						if ((cF & Uri.Flags.HasUserInfo) != Uri.Flags.Zero)
						{
							while (this._string[i] != '@')
							{
								i++;
							}
							i++;
							uriInfo.Offset.Host = (ushort)i;
						}
						else
						{
							uriInfo.Offset.Host = (ushort)i;
						}
						i = (int)(cF & Uri.Flags.IndexMask);
						cF &= ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath);
						if (flag)
						{
							cF |= Uri.Flags.SchemeNotCanonical;
						}
						uriInfo.Offset.Path = (ushort)i;
						bool flag2 = false;
						if ((cF & Uri.Flags.HasUnicode) != Uri.Flags.Zero)
						{
							uriInfo.Offset.End = (ushort)this._originalUnicodeString.Length;
						}
						if (i < (int)uriInfo.Offset.End)
						{
							string originalString = this.OriginalString;
							char* ptr;
							if (originalString == null)
							{
								ptr = null;
							}
							else
							{
								fixed (char* ptr2 = originalString.GetPinnableReference())
								{
									ptr = ptr2;
								}
							}
							char* ptr3 = ptr;
							if (ptr3[i] == ':')
							{
								int num3 = 0;
								if (++i < (int)uriInfo.Offset.End)
								{
									num3 = (int)(ptr3[i] - '0');
									if (num3 <= 9)
									{
										flag2 = true;
										if (num3 == 0)
										{
											cF |= (Uri.Flags.PortNotCanonical | Uri.Flags.E_PortNotCanonical);
										}
										for (i++; i < (int)uriInfo.Offset.End; i++)
										{
											int num4 = (int)(ptr3[i] - '0');
											if (num4 > 9)
											{
												break;
											}
											num3 = num3 * 10 + num4;
										}
									}
								}
								if (flag2 && (int)uriInfo.Offset.PortValue != num3)
								{
									uriInfo.Offset.PortValue = (ushort)num3;
									cF |= Uri.Flags.NotDefaultPort;
								}
								else
								{
									cF |= (Uri.Flags.PortNotCanonical | Uri.Flags.E_PortNotCanonical);
								}
								uriInfo.Offset.Path = (ushort)i;
							}
							char* ptr2 = null;
						}
					}
				}
			}
			cF |= Uri.Flags.MinimalUriInfoSet;
			Interlocked.CompareExchange<Uri.UriInfo>(ref this._info, uriInfo, null);
			Uri.Flags flags = this._flags;
			while ((flags & Uri.Flags.MinimalUriInfoSet) == Uri.Flags.Zero)
			{
				Uri.Flags value = (flags & ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath)) | cF;
				ulong num5 = Interlocked.CompareExchange(Unsafe.As<Uri.Flags, ulong>(ref this._flags), (ulong)value, (ulong)flags);
				if (num5 == (ulong)flags)
				{
					return;
				}
				flags = (Uri.Flags)num5;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007ADC File Offset: 0x00006CDC
		private unsafe void CreateHostString()
		{
			if (!this._syntax.IsSimple)
			{
				Uri.UriInfo info = this._info;
				lock (info)
				{
					if (this.NotAny(Uri.Flags.ErrorOrParsingRecursion))
					{
						this._flags |= Uri.Flags.ErrorOrParsingRecursion;
						this.GetHostViaCustomSyntax();
						this._flags &= ~Uri.Flags.ErrorOrParsingRecursion;
						return;
					}
				}
			}
			Uri.Flags flags = this._flags;
			string text = Uri.CreateHostStringHelper(this._string, (int)this._info.Offset.Host, (int)this._info.Offset.Path, ref flags, ref this._info.ScopeId);
			if (text.Length != 0)
			{
				if (this.HostType == Uri.Flags.BasicHostType)
				{
					int num = 0;
					char* ptr;
					if (text == null)
					{
						ptr = null;
					}
					else
					{
						fixed (char* ptr2 = text.GetPinnableReference())
						{
							ptr = ptr2;
						}
					}
					char* str = ptr;
					Uri.Check check = this.CheckCanonical(str, ref num, text.Length, char.MaxValue);
					char* ptr2 = null;
					if ((check & Uri.Check.DisplayCanonical) == Uri.Check.None && (this.NotAny(Uri.Flags.ImplicitFile) || (check & Uri.Check.ReservedFound) != Uri.Check.None))
					{
						flags |= Uri.Flags.HostNotCanonical;
					}
					if (this.InFact(Uri.Flags.ImplicitFile) && (check & (Uri.Check.EscapedCanonical | Uri.Check.ReservedFound)) != Uri.Check.None)
					{
						check &= ~Uri.Check.EscapedCanonical;
					}
					if ((check & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath)) != Uri.Check.EscapedCanonical)
					{
						flags |= Uri.Flags.E_HostNotCanonical;
						if (this.NotAny(Uri.Flags.UserEscaped))
						{
							text = UriHelper.EscapeString(text, !this.IsImplicitFile, UriHelper.UnreservedReservedTable, '?', '#');
						}
					}
				}
				else if (this.NotAny(Uri.Flags.CanonicalDnsHost))
				{
					if (this._info.ScopeId != null)
					{
						flags |= (Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical);
					}
					else
					{
						for (int i = 0; i < text.Length; i++)
						{
							if ((int)this._info.Offset.Host + i >= (int)this._info.Offset.End || text[i] != this._string[(int)this._info.Offset.Host + i])
							{
								flags |= (Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical);
								break;
							}
						}
					}
				}
			}
			this._info.Host = text;
			this.InterlockedSetFlags(flags);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007D18 File Offset: 0x00006F18
		private static string CreateHostStringHelper(string str, int idx, int end, ref Uri.Flags flags, ref string scopeId)
		{
			bool flag = false;
			Uri.Flags flags2 = flags & Uri.Flags.HostTypeMask;
			string text;
			if (flags2 <= Uri.Flags.DnsHostType)
			{
				if (flags2 == Uri.Flags.IPv6HostType)
				{
					text = IPv6AddressHelper.ParseCanonicalName(str, idx, ref flag, ref scopeId);
					goto IL_C4;
				}
				if (flags2 == Uri.Flags.IPv4HostType)
				{
					text = IPv4AddressHelper.ParseCanonicalName(str, idx, end, ref flag);
					goto IL_C4;
				}
				if (flags2 == Uri.Flags.DnsHostType)
				{
					text = DomainNameHelper.ParseCanonicalName(str, idx, end, ref flag);
					goto IL_C4;
				}
			}
			else
			{
				if (flags2 == Uri.Flags.UncHostType)
				{
					text = UncNameHelper.ParseCanonicalName(str, idx, end, ref flag);
					goto IL_C4;
				}
				if (flags2 != Uri.Flags.BasicHostType)
				{
					if (flags2 == Uri.Flags.HostTypeMask)
					{
						text = string.Empty;
						goto IL_C4;
					}
				}
				else
				{
					if (Uri.StaticInFact(flags, Uri.Flags.DosPath))
					{
						text = string.Empty;
					}
					else
					{
						text = str.Substring(idx, end - idx);
					}
					if (text.Length == 0)
					{
						flag = true;
						goto IL_C4;
					}
					goto IL_C4;
				}
			}
			throw Uri.GetException(ParsingError.BadHostName);
			IL_C4:
			if (flag)
			{
				flags |= Uri.Flags.LoopbackHost;
			}
			return text;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007DF8 File Offset: 0x00006FF8
		private unsafe void GetHostViaCustomSyntax()
		{
			if (this._info.Host != null)
			{
				return;
			}
			string text = this._syntax.InternalGetComponents(this, UriComponents.Host, UriFormat.UriEscaped);
			if (this._info.Host == null)
			{
				if (text.Length >= 65520)
				{
					throw Uri.GetException(ParsingError.SizeLimit);
				}
				ParsingError parsingError = ParsingError.None;
				Uri.Flags flags = this._flags & ~Uri.Flags.HostTypeMask;
				char* ptr;
				if (text == null)
				{
					ptr = null;
				}
				else
				{
					fixed (char* ptr2 = text.GetPinnableReference())
					{
						ptr = ptr2;
					}
				}
				char* pString = ptr;
				string text2 = null;
				if (this.CheckAuthorityHelper(pString, 0, text.Length, ref parsingError, ref flags, this._syntax, ref text2) != text.Length)
				{
					flags &= ~Uri.Flags.HostTypeMask;
					flags |= Uri.Flags.HostTypeMask;
				}
				char* ptr2 = null;
				if (parsingError != ParsingError.None || (flags & Uri.Flags.HostTypeMask) == Uri.Flags.HostTypeMask)
				{
					this._flags = ((this._flags & ~Uri.Flags.HostTypeMask) | Uri.Flags.BasicHostType);
				}
				else
				{
					text = Uri.CreateHostStringHelper(text, 0, text.Length, ref flags, ref this._info.ScopeId);
					for (int i = 0; i < text.Length; i++)
					{
						if ((int)this._info.Offset.Host + i >= (int)this._info.Offset.End || text[i] != this._string[(int)this._info.Offset.Host + i])
						{
							this._flags |= (Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical);
							break;
						}
					}
					this._flags = ((this._flags & ~Uri.Flags.HostTypeMask) | (flags & Uri.Flags.HostTypeMask));
				}
			}
			string text3 = this._syntax.InternalGetComponents(this, UriComponents.StrongPort, UriFormat.UriEscaped);
			int num = 0;
			if (text3 == null || text3.Length == 0)
			{
				this._flags &= ~Uri.Flags.NotDefaultPort;
				this._flags |= (Uri.Flags.PortNotCanonical | Uri.Flags.E_PortNotCanonical);
				this._info.Offset.PortValue = 0;
			}
			else
			{
				for (int j = 0; j < text3.Length; j++)
				{
					int num2 = (int)(text3[j] - '0');
					if (num2 < 0 || num2 > 9 || (num = num * 10 + num2) > 65535)
					{
						throw new UriFormatException(SR.Format(SR.net_uri_PortOutOfRange, this._syntax.GetType(), text3));
					}
				}
				if (num != (int)this._info.Offset.PortValue)
				{
					if (num == this._syntax.DefaultPort)
					{
						this._flags &= ~Uri.Flags.NotDefaultPort;
					}
					else
					{
						this._flags |= Uri.Flags.NotDefaultPort;
					}
					this._flags |= (Uri.Flags.PortNotCanonical | Uri.Flags.E_PortNotCanonical);
					this._info.Offset.PortValue = (ushort)num;
				}
			}
			this._info.Host = text;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000080BC File Offset: 0x000072BC
		internal string GetParts(UriComponents uriParts, UriFormat formatAs)
		{
			return this.GetComponents(uriParts, formatAs);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000080C8 File Offset: 0x000072C8
		private string GetEscapedParts(UriComponents uriParts)
		{
			ushort num = (ushort)(((ushort)this._flags & 16256) >> 6);
			if (this.InFact(Uri.Flags.SchemeNotCanonical))
			{
				num |= 1;
			}
			if ((uriParts & UriComponents.Path) != (UriComponents)0)
			{
				if (this.InFact(Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath))
				{
					num |= 16;
				}
				else if (this.IsDosPath && this._string[(int)this._info.Offset.Path + this.SecuredPathIndex - 1] == '|')
				{
					num |= 16;
				}
			}
			if (((ushort)uriParts & num) == 0)
			{
				string uriPartsFromUserString = this.GetUriPartsFromUserString(uriParts);
				if (uriPartsFromUserString != null)
				{
					return uriPartsFromUserString;
				}
			}
			return this.ReCreateParts(uriParts, num, UriFormat.UriEscaped);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00008164 File Offset: 0x00007364
		private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs)
		{
			ushort num = (ushort)this._flags & 127;
			if ((uriParts & UriComponents.Path) != (UriComponents)0)
			{
				if ((this._flags & (Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath)) != Uri.Flags.Zero)
				{
					num |= 16;
				}
				else if (this.IsDosPath && this._string[(int)this._info.Offset.Path + this.SecuredPathIndex - 1] == '|')
				{
					num |= 16;
				}
			}
			if (((ushort)uriParts & num) == 0)
			{
				string uriPartsFromUserString = this.GetUriPartsFromUserString(uriParts);
				if (uriPartsFromUserString != null)
				{
					return uriPartsFromUserString;
				}
			}
			return this.ReCreateParts(uriParts, num, formatAs);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000081EC File Offset: 0x000073EC
		private unsafe string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs)
		{
			this.EnsureHostString(false);
			string text = ((parts & UriComponents.Host) == (UriComponents)0) ? string.Empty : this._info.Host;
			int num = (int)((this._info.Offset.End - this._info.Offset.User) * ((formatAs == UriFormat.UriEscaped) ? 12 : 1));
			char[] array = new char[text.Length + num + this._syntax.SchemeName.Length + 3 + 1];
			num = 0;
			if ((parts & UriComponents.Scheme) != (UriComponents)0)
			{
				this._syntax.SchemeName.CopyTo(0, array, num, this._syntax.SchemeName.Length);
				num += this._syntax.SchemeName.Length;
				if (parts != UriComponents.Scheme)
				{
					array[num++] = ':';
					if (this.InFact(Uri.Flags.AuthorityFound))
					{
						array[num++] = '/';
						array[num++] = '/';
					}
				}
			}
			if ((parts & UriComponents.UserInfo) != (UriComponents)0 && this.InFact(Uri.Flags.HasUserInfo))
			{
				if ((nonCanonical & 2) != 0)
				{
					switch (formatAs)
					{
					case UriFormat.UriEscaped:
						if (this.NotAny(Uri.Flags.UserEscaped))
						{
							array = UriHelper.EscapeString(this._string.AsSpan((int)this._info.Offset.User, (int)(this._info.Offset.Host - this._info.Offset.User)), array, ref num, true, '?', '#');
						}
						else
						{
							this.InFact(Uri.Flags.E_UserNotCanonical);
							this._string.CopyTo((int)this._info.Offset.User, array, num, (int)(this._info.Offset.Host - this._info.Offset.User));
							num += (int)(this._info.Offset.Host - this._info.Offset.User);
						}
						break;
					case UriFormat.Unescaped:
						array = UriHelper.UnescapeString(this._string, (int)this._info.Offset.User, (int)this._info.Offset.Host, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, this._syntax, false);
						break;
					case UriFormat.SafeUnescaped:
						array = UriHelper.UnescapeString(this._string, (int)this._info.Offset.User, (int)(this._info.Offset.Host - 1), array, ref num, '@', '/', '\\', this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape, this._syntax, false);
						array[num++] = '@';
						break;
					default:
						array = UriHelper.UnescapeString(this._string, (int)this._info.Offset.User, (int)this._info.Offset.Host, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, false);
						break;
					}
				}
				else
				{
					UriHelper.UnescapeString(this._string, (int)this._info.Offset.User, (int)this._info.Offset.Host, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, false);
				}
				if (parts == UriComponents.UserInfo)
				{
					num--;
				}
			}
			if ((parts & UriComponents.Host) != (UriComponents)0 && text.Length != 0)
			{
				UnescapeMode unescapeMode;
				if (formatAs != UriFormat.UriEscaped && this.HostType == Uri.Flags.BasicHostType && (nonCanonical & 4) != 0)
				{
					unescapeMode = ((formatAs == UriFormat.Unescaped) ? (UnescapeMode.Unescape | UnescapeMode.UnescapeAll) : (this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape));
				}
				else
				{
					unescapeMode = UnescapeMode.CopyOnly;
				}
				if ((parts & UriComponents.NormalizedHost) != (UriComponents)0)
				{
					char* ptr;
					if (text == null)
					{
						ptr = null;
					}
					else
					{
						fixed (char* ptr2 = text.GetPinnableReference())
						{
							ptr = ptr2;
						}
					}
					char* hostname = ptr;
					bool flag = false;
					bool flag2 = false;
					try
					{
						text = DomainNameHelper.UnicodeEquivalent(hostname, 0, text.Length, ref flag, ref flag2);
					}
					catch (UriFormatException)
					{
					}
					char* ptr2 = null;
				}
				array = UriHelper.UnescapeString(text, 0, text.Length, array, ref num, '/', '?', '#', unescapeMode, this._syntax, false);
				if ((parts & UriComponents.SerializationInfoString) != (UriComponents)0 && this.HostType == Uri.Flags.IPv6HostType && this._info.ScopeId != null)
				{
					this._info.ScopeId.CopyTo(0, array, num - 1, this._info.ScopeId.Length);
					num += this._info.ScopeId.Length;
					array[num - 1] = ']';
				}
			}
			if ((parts & UriComponents.Port) != (UriComponents)0)
			{
				if ((nonCanonical & 8) == 0)
				{
					if (this.InFact(Uri.Flags.NotDefaultPort))
					{
						int num2 = (int)this._info.Offset.Path;
						while (this._string[--num2] != ':')
						{
						}
						this._string.CopyTo(num2, array, num, (int)this._info.Offset.Path - num2);
						num += (int)this._info.Offset.Path - num2;
					}
					else if ((parts & UriComponents.StrongPort) != (UriComponents)0 && this._syntax.DefaultPort != -1)
					{
						array[num++] = ':';
						text = this._info.Offset.PortValue.ToString(CultureInfo.InvariantCulture);
						text.CopyTo(0, array, num, text.Length);
						num += text.Length;
					}
				}
				else if (this.InFact(Uri.Flags.NotDefaultPort) || ((parts & UriComponents.StrongPort) != (UriComponents)0 && this._syntax.DefaultPort != -1))
				{
					array[num++] = ':';
					text = this._info.Offset.PortValue.ToString(CultureInfo.InvariantCulture);
					text.CopyTo(0, array, num, text.Length);
					num += text.Length;
				}
			}
			if ((parts & UriComponents.Path) != (UriComponents)0)
			{
				array = this.GetCanonicalPath(array, ref num, formatAs);
				if (parts == UriComponents.Path)
				{
					int num3;
					if (this.InFact(Uri.Flags.AuthorityFound) && num != 0 && array[0] == '/')
					{
						num3 = 1;
						num--;
					}
					else
					{
						num3 = 0;
					}
					if (num != 0)
					{
						return new string(array, num3, num);
					}
					return string.Empty;
				}
			}
			if ((parts & UriComponents.Query) != (UriComponents)0 && this._info.Offset.Query < this._info.Offset.Fragment)
			{
				int num3 = (int)(this._info.Offset.Query + 1);
				if (parts != UriComponents.Query)
				{
					array[num++] = '?';
				}
				if ((nonCanonical & 32) != 0)
				{
					if (formatAs != UriFormat.UriEscaped)
					{
						if (formatAs != UriFormat.Unescaped)
						{
							if (formatAs != (UriFormat)32767)
							{
								array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.Fragment, array, ref num, '#', char.MaxValue, char.MaxValue, this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape, this._syntax, true);
							}
							else
							{
								array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.Fragment, array, ref num, '#', char.MaxValue, char.MaxValue, (this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape) | UnescapeMode.V1ToStringFlag, this._syntax, true);
							}
						}
						else
						{
							array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.Fragment, array, ref num, '#', char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, this._syntax, true);
						}
					}
					else if (this.NotAny(Uri.Flags.UserEscaped))
					{
						array = UriHelper.EscapeString(this._string.AsSpan(num3, (int)this._info.Offset.Fragment - num3), array, ref num, true, '#', '\0');
					}
					else
					{
						UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.Fragment, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, true);
					}
				}
				else
				{
					UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.Fragment, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, true);
				}
			}
			if ((parts & UriComponents.Fragment) != (UriComponents)0 && this._info.Offset.Fragment < this._info.Offset.End)
			{
				int num3 = (int)(this._info.Offset.Fragment + 1);
				if (parts != UriComponents.Fragment)
				{
					array[num++] = '#';
				}
				if ((nonCanonical & 64) != 0)
				{
					if (formatAs != UriFormat.UriEscaped)
					{
						if (formatAs != UriFormat.Unescaped)
						{
							if (formatAs != (UriFormat)32767)
							{
								array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.End, array, ref num, '#', char.MaxValue, char.MaxValue, this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape, this._syntax, false);
							}
							else
							{
								array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.End, array, ref num, '#', char.MaxValue, char.MaxValue, (this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape) | UnescapeMode.V1ToStringFlag, this._syntax, false);
							}
						}
						else
						{
							array = UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.End, array, ref num, '#', char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, this._syntax, false);
						}
					}
					else if (this.NotAny(Uri.Flags.UserEscaped))
					{
						array = UriHelper.EscapeString(this._string.AsSpan(num3, (int)this._info.Offset.End - num3), array, ref num, true, '\0', '\0');
					}
					else
					{
						UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.End, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, false);
					}
				}
				else
				{
					UriHelper.UnescapeString(this._string, num3, (int)this._info.Offset.End, array, ref num, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.CopyOnly, this._syntax, false);
				}
			}
			return new string(array, 0, num);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008BA0 File Offset: 0x00007DA0
		private string GetUriPartsFromUserString(UriComponents uriParts)
		{
			UriComponents uriComponents = uriParts & ~UriComponents.KeepDelimiter;
			if (uriComponents <= UriComponents.Fragment)
			{
				if (uriComponents <= UriComponents.Path)
				{
					switch (uriComponents)
					{
					case UriComponents.Scheme:
						if (uriParts != UriComponents.Scheme)
						{
							return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.User - this._info.Offset.Scheme));
						}
						return this._syntax.SchemeName;
					case UriComponents.UserInfo:
					{
						if (this.NotAny(Uri.Flags.HasUserInfo))
						{
							return string.Empty;
						}
						int num;
						if (uriParts == UriComponents.UserInfo)
						{
							num = (int)(this._info.Offset.Host - 1);
						}
						else
						{
							num = (int)this._info.Offset.Host;
						}
						if ((int)this._info.Offset.User >= num)
						{
							return string.Empty;
						}
						return this._string.Substring((int)this._info.Offset.User, num - (int)this._info.Offset.User);
					}
					case UriComponents.Scheme | UriComponents.UserInfo:
						goto IL_9A1;
					case UriComponents.Host:
					{
						int num2 = (int)this._info.Offset.Path;
						if (this.InFact(Uri.Flags.PortNotCanonical | Uri.Flags.NotDefaultPort))
						{
							while (this._string[--num2] != ':')
							{
							}
						}
						if (num2 - (int)this._info.Offset.Host != 0)
						{
							return this._string.Substring((int)this._info.Offset.Host, num2 - (int)this._info.Offset.Host);
						}
						return string.Empty;
					}
					default:
						switch (uriComponents)
						{
						case UriComponents.SchemeAndServer:
							if (!this.InFact(Uri.Flags.HasUserInfo))
							{
								return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.Path - this._info.Offset.Scheme));
							}
							return this._string.AsSpan((int)this._info.Offset.Scheme, (int)(this._info.Offset.User - this._info.Offset.Scheme)) + this._string.AsSpan((int)this._info.Offset.Host, (int)(this._info.Offset.Path - this._info.Offset.Host));
						case UriComponents.UserInfo | UriComponents.Host | UriComponents.Port:
							break;
						case UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port:
							return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.Path - this._info.Offset.Scheme));
						case UriComponents.Path:
						{
							int num;
							if (uriParts == UriComponents.Path && this.InFact(Uri.Flags.AuthorityFound) && this._info.Offset.End > this._info.Offset.Path && this._string[(int)this._info.Offset.Path] == '/')
							{
								num = (int)(this._info.Offset.Path + 1);
							}
							else
							{
								num = (int)this._info.Offset.Path;
							}
							if (num >= (int)this._info.Offset.Query)
							{
								return string.Empty;
							}
							return this._string.Substring(num, (int)this._info.Offset.Query - num);
						}
						default:
							goto IL_9A1;
						}
						break;
					}
				}
				else if (uriComponents != UriComponents.Query)
				{
					if (uriComponents == UriComponents.PathAndQuery)
					{
						return this._string.Substring((int)this._info.Offset.Path, (int)(this._info.Offset.Fragment - this._info.Offset.Path));
					}
					switch (uriComponents)
					{
					case UriComponents.HttpRequestUrl:
						if (this.InFact(Uri.Flags.HasUserInfo))
						{
							return this._string.AsSpan((int)this._info.Offset.Scheme, (int)(this._info.Offset.User - this._info.Offset.Scheme)) + this._string.AsSpan((int)this._info.Offset.Host, (int)(this._info.Offset.Fragment - this._info.Offset.Host));
						}
						if (this._info.Offset.Scheme == 0 && (int)this._info.Offset.Fragment == this._string.Length)
						{
							return this._string;
						}
						return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.Fragment - this._info.Offset.Scheme));
					case UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query:
						goto IL_9A1;
					case UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query:
						if (this._info.Offset.Scheme == 0 && (int)this._info.Offset.Fragment == this._string.Length)
						{
							return this._string;
						}
						return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.Fragment - this._info.Offset.Scheme));
					case UriComponents.Fragment:
					{
						int num;
						if (uriParts == UriComponents.Fragment)
						{
							num = (int)(this._info.Offset.Fragment + 1);
						}
						else
						{
							num = (int)this._info.Offset.Fragment;
						}
						if (num >= (int)this._info.Offset.End)
						{
							return string.Empty;
						}
						return this._string.Substring(num, (int)this._info.Offset.End - num);
					}
					default:
						goto IL_9A1;
					}
				}
				else
				{
					int num;
					if (uriParts == UriComponents.Query)
					{
						num = (int)(this._info.Offset.Query + 1);
					}
					else
					{
						num = (int)this._info.Offset.Query;
					}
					if (num >= (int)this._info.Offset.Fragment)
					{
						return string.Empty;
					}
					return this._string.Substring(num, (int)this._info.Offset.Fragment - num);
				}
			}
			else if (uriComponents <= (UriComponents.Scheme | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query | UriComponents.Fragment))
			{
				if (uriComponents == (UriComponents.Path | UriComponents.Query | UriComponents.Fragment))
				{
					return this._string.Substring((int)this._info.Offset.Path, (int)(this._info.Offset.End - this._info.Offset.Path));
				}
				if (uriComponents != (UriComponents.Scheme | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query | UriComponents.Fragment))
				{
					goto IL_9A1;
				}
				if (this.InFact(Uri.Flags.HasUserInfo))
				{
					return this._string.AsSpan((int)this._info.Offset.Scheme, (int)(this._info.Offset.User - this._info.Offset.Scheme)) + this._string.AsSpan((int)this._info.Offset.Host, (int)(this._info.Offset.End - this._info.Offset.Host));
				}
				if (this._info.Offset.Scheme == 0 && (int)this._info.Offset.End == this._string.Length)
				{
					return this._string;
				}
				return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.End - this._info.Offset.Scheme));
			}
			else if (uriComponents != UriComponents.AbsoluteUri)
			{
				if (uriComponents != UriComponents.HostAndPort)
				{
					if (uriComponents != UriComponents.StrongAuthority)
					{
						goto IL_9A1;
					}
				}
				else if (this.InFact(Uri.Flags.HasUserInfo))
				{
					if (this.InFact(Uri.Flags.NotDefaultPort) || this._syntax.DefaultPort == -1)
					{
						return this._string.Substring((int)this._info.Offset.Host, (int)(this._info.Offset.Path - this._info.Offset.Host));
					}
					return this._string.AsSpan((int)this._info.Offset.Host, (int)(this._info.Offset.Path - this._info.Offset.Host)) + ":" + this._info.Offset.PortValue.ToString(CultureInfo.InvariantCulture);
				}
				if (!this.InFact(Uri.Flags.NotDefaultPort) && this._syntax.DefaultPort != -1)
				{
					return this._string.AsSpan((int)this._info.Offset.User, (int)(this._info.Offset.Path - this._info.Offset.User)) + ":" + this._info.Offset.PortValue.ToString(CultureInfo.InvariantCulture);
				}
			}
			else
			{
				if (this._info.Offset.Scheme == 0 && (int)this._info.Offset.End == this._string.Length)
				{
					return this._string;
				}
				return this._string.Substring((int)this._info.Offset.Scheme, (int)(this._info.Offset.End - this._info.Offset.Scheme));
			}
			if (this._info.Offset.Path - this._info.Offset.User != 0)
			{
				return this._string.Substring((int)this._info.Offset.User, (int)(this._info.Offset.Path - this._info.Offset.User));
			}
			return string.Empty;
			IL_9A1:
			return null;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00009550 File Offset: 0x00008750
		private void GetLengthWithoutTrailingSpaces(string str, ref int length, int idx)
		{
			int num = length;
			while (num > idx && UriHelper.IsLWS(str[num - 1]))
			{
				num--;
			}
			length = num;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00009580 File Offset: 0x00008780
		private unsafe void ParseRemaining()
		{
			this.EnsureUriInfo();
			Uri.Flags flags = Uri.Flags.Zero;
			if (!this.UserDrivenParsing)
			{
				bool flag = (this._flags & (Uri.Flags.HasUnicode | Uri.Flags.RestUnicodeNormalized)) == Uri.Flags.HasUnicode;
				int num = (int)this._info.Offset.Scheme;
				int length = this._string.Length;
				UriSyntaxFlags flags2 = this._syntax.Flags;
				string @string = this._string;
				char* ptr;
				if (@string == null)
				{
					ptr = null;
				}
				else
				{
					fixed (char* ptr2 = @string.GetPinnableReference())
					{
						ptr = ptr2;
					}
				}
				char* ptr3 = ptr;
				this.GetLengthWithoutTrailingSpaces(this._string, ref length, num);
				if (this.IsImplicitFile)
				{
					flags |= Uri.Flags.SchemeNotCanonical;
				}
				else
				{
					string schemeName = this._syntax.SchemeName;
					int i;
					for (i = 0; i < schemeName.Length; i++)
					{
						if (schemeName[i] != ptr3[num + i])
						{
							flags |= Uri.Flags.SchemeNotCanonical;
						}
					}
					if ((this._flags & Uri.Flags.AuthorityFound) != Uri.Flags.Zero && (num + i + 3 >= length || ptr3[num + i + 1] != '/' || ptr3[num + i + 2] != '/'))
					{
						flags |= Uri.Flags.SchemeNotCanonical;
					}
				}
				Uri.Check check;
				if ((this._flags & Uri.Flags.HasUserInfo) != Uri.Flags.Zero)
				{
					num = (int)this._info.Offset.User;
					check = this.CheckCanonical(ptr3, ref num, (int)this._info.Offset.Host, '@');
					if ((check & Uri.Check.DisplayCanonical) == Uri.Check.None)
					{
						flags |= Uri.Flags.UserNotCanonical;
					}
					if ((check & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath)) != Uri.Check.EscapedCanonical)
					{
						flags |= Uri.Flags.E_UserNotCanonical;
					}
					if (this.IriParsing && (check & (Uri.Check.EscapedCanonical | Uri.Check.DisplayCanonical | Uri.Check.BackslashInPath | Uri.Check.NotIriCanonical | Uri.Check.FoundNonAscii)) == (Uri.Check.DisplayCanonical | Uri.Check.FoundNonAscii))
					{
						flags |= Uri.Flags.UserIriCanonical;
					}
				}
				char* ptr2 = null;
				num = (int)this._info.Offset.Path;
				int num2 = (int)this._info.Offset.Path;
				if (flag)
				{
					if (this.IsFile && !this.IsUncPath)
					{
						if (this.IsImplicitFile)
						{
							this._string = string.Empty;
						}
						else
						{
							this._string = this._syntax.SchemeName + Uri.SchemeDelimiter;
						}
					}
					this._info.Offset.Path = (ushort)this._string.Length;
					num = (int)this._info.Offset.Path;
					int start = num2;
					if (this.IsImplicitFile || (flags2 & (UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment)) == UriSyntaxFlags.None)
					{
						num2 = this._originalUnicodeString.Length;
					}
					else
					{
						ReadOnlySpan<char> span = this._originalUnicodeString.AsSpan(num2);
						int num3;
						if (this._syntax.InFact(UriSyntaxFlags.MayHaveQuery))
						{
							if (this._syntax.InFact(UriSyntaxFlags.MayHaveFragment))
							{
								num3 = span.IndexOfAny('?', '#');
							}
							else
							{
								num3 = span.IndexOf('?');
							}
						}
						else
						{
							num3 = span.IndexOf('#');
						}
						num2 = ((num3 == -1) ? this._originalUnicodeString.Length : (num3 + num2));
					}
					this._string += this.EscapeUnescapeIri(this._originalUnicodeString, start, num2, UriComponents.Path);
					if (this._string.Length > 65535)
					{
						UriFormatException exception = Uri.GetException(ParsingError.SizeLimit);
						throw exception;
					}
					length = this._string.Length;
					if (this._string == this._originalUnicodeString)
					{
						this.GetLengthWithoutTrailingSpaces(this._string, ref length, num);
					}
				}
				string string2 = this._string;
				char* ptr4;
				if (string2 == null)
				{
					ptr4 = null;
				}
				else
				{
					fixed (char* ptr5 = string2.GetPinnableReference())
					{
						ptr4 = ptr5;
					}
				}
				char* ptr6 = ptr4;
				if (this.IsImplicitFile || (flags2 & (UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment)) == UriSyntaxFlags.None)
				{
					check = this.CheckCanonical(ptr6, ref num, length, char.MaxValue);
				}
				else
				{
					check = this.CheckCanonical(ptr6, ref num, length, ((flags2 & UriSyntaxFlags.MayHaveQuery) != UriSyntaxFlags.None) ? '?' : (this._syntax.InFact(UriSyntaxFlags.MayHaveFragment) ? '#' : '￾'));
				}
				if ((this._flags & Uri.Flags.AuthorityFound) != Uri.Flags.Zero && (flags2 & UriSyntaxFlags.PathIsRooted) != UriSyntaxFlags.None && ((int)this._info.Offset.Path == length || (ptr6[this._info.Offset.Path] != '/' && ptr6[this._info.Offset.Path] != '\\')))
				{
					flags |= Uri.Flags.FirstSlashAbsent;
				}
				char* ptr5 = null;
				bool flag2 = false;
				if (this.IsDosPath || ((this._flags & Uri.Flags.AuthorityFound) != Uri.Flags.Zero && ((flags2 & (UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath)) != UriSyntaxFlags.None || this._syntax.InFact(UriSyntaxFlags.UnEscapeDotsAndSlashes))))
				{
					if ((check & Uri.Check.DotSlashEscaped) != Uri.Check.None && this._syntax.InFact(UriSyntaxFlags.UnEscapeDotsAndSlashes))
					{
						flags |= (Uri.Flags.PathNotCanonical | Uri.Flags.E_PathNotCanonical);
						flag2 = true;
					}
					if ((flags2 & UriSyntaxFlags.ConvertPathSlashes) != UriSyntaxFlags.None && (check & Uri.Check.BackslashInPath) != Uri.Check.None)
					{
						flags |= (Uri.Flags.PathNotCanonical | Uri.Flags.E_PathNotCanonical);
						flag2 = true;
					}
					if ((flags2 & UriSyntaxFlags.CompressPath) != UriSyntaxFlags.None && ((flags & Uri.Flags.E_PathNotCanonical) != Uri.Flags.Zero || (check & Uri.Check.DotSlashAttn) != Uri.Check.None))
					{
						flags |= Uri.Flags.ShouldBeCompressed;
					}
					if ((check & Uri.Check.BackslashInPath) != Uri.Check.None)
					{
						flags |= Uri.Flags.BackslashInPath;
					}
				}
				else if ((check & Uri.Check.BackslashInPath) != Uri.Check.None)
				{
					flags |= Uri.Flags.E_PathNotCanonical;
					flag2 = true;
				}
				if ((check & Uri.Check.DisplayCanonical) == Uri.Check.None && ((this._flags & Uri.Flags.ImplicitFile) == Uri.Flags.Zero || (this._flags & Uri.Flags.UserEscaped) != Uri.Flags.Zero || (check & Uri.Check.ReservedFound) != Uri.Check.None))
				{
					flags |= Uri.Flags.PathNotCanonical;
					flag2 = true;
				}
				if ((this._flags & Uri.Flags.ImplicitFile) != Uri.Flags.Zero && (check & (Uri.Check.EscapedCanonical | Uri.Check.ReservedFound)) != Uri.Check.None)
				{
					check &= ~Uri.Check.EscapedCanonical;
				}
				if ((check & Uri.Check.EscapedCanonical) == Uri.Check.None)
				{
					flags |= Uri.Flags.E_PathNotCanonical;
				}
				if (this.IriParsing && (!flag2 & (check & (Uri.Check.EscapedCanonical | Uri.Check.DisplayCanonical | Uri.Check.NotIriCanonical | Uri.Check.FoundNonAscii)) == (Uri.Check.DisplayCanonical | Uri.Check.FoundNonAscii)))
				{
					flags |= Uri.Flags.PathIriCanonical;
				}
				if (flag)
				{
					int start2 = num2;
					if (num2 < this._originalUnicodeString.Length && this._originalUnicodeString[num2] == '?')
					{
						if ((flags2 & UriSyntaxFlags.MayHaveFragment) != UriSyntaxFlags.None)
						{
							num2++;
							int num4 = this._originalUnicodeString.AsSpan(num2).IndexOf('#');
							num2 = ((num4 == -1) ? this._originalUnicodeString.Length : (num4 + num2));
						}
						else
						{
							num2 = this._originalUnicodeString.Length;
						}
						this._string += this.EscapeUnescapeIri(this._originalUnicodeString, start2, num2, UriComponents.Query);
						if (this._string.Length > 65535)
						{
							UriFormatException exception2 = Uri.GetException(ParsingError.SizeLimit);
							throw exception2;
						}
						length = this._string.Length;
						if (this._string == this._originalUnicodeString)
						{
							this.GetLengthWithoutTrailingSpaces(this._string, ref length, num);
						}
					}
				}
				this._info.Offset.Query = (ushort)num;
				string string3 = this._string;
				char* ptr7;
				if (string3 == null)
				{
					ptr7 = null;
				}
				else
				{
					fixed (char* ptr8 = string3.GetPinnableReference())
					{
						ptr7 = ptr8;
					}
				}
				char* ptr9 = ptr7;
				if (num < length && ptr9[num] == '?')
				{
					num++;
					check = this.CheckCanonical(ptr9, ref num, length, ((flags2 & UriSyntaxFlags.MayHaveFragment) != UriSyntaxFlags.None) ? '#' : '￾');
					if ((check & Uri.Check.DisplayCanonical) == Uri.Check.None)
					{
						flags |= Uri.Flags.QueryNotCanonical;
					}
					if ((check & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath)) != Uri.Check.EscapedCanonical)
					{
						flags |= Uri.Flags.E_QueryNotCanonical;
					}
					if (this.IriParsing && (check & (Uri.Check.EscapedCanonical | Uri.Check.DisplayCanonical | Uri.Check.BackslashInPath | Uri.Check.NotIriCanonical | Uri.Check.FoundNonAscii)) == (Uri.Check.DisplayCanonical | Uri.Check.FoundNonAscii))
					{
						flags |= Uri.Flags.QueryIriCanonical;
					}
				}
				char* ptr8 = null;
				if (flag)
				{
					int start3 = num2;
					if (num2 < this._originalUnicodeString.Length && this._originalUnicodeString[num2] == '#')
					{
						num2 = this._originalUnicodeString.Length;
						this._string += this.EscapeUnescapeIri(this._originalUnicodeString, start3, num2, UriComponents.Fragment);
						if (this._string.Length > 65535)
						{
							UriFormatException exception3 = Uri.GetException(ParsingError.SizeLimit);
							throw exception3;
						}
						length = this._string.Length;
						this.GetLengthWithoutTrailingSpaces(this._string, ref length, num);
					}
				}
				this._info.Offset.Fragment = (ushort)num;
				string string4 = this._string;
				char* ptr10;
				if (string4 == null)
				{
					ptr10 = null;
				}
				else
				{
					fixed (char* ptr11 = string4.GetPinnableReference())
					{
						ptr10 = ptr11;
					}
				}
				char* ptr12 = ptr10;
				if (num < length && ptr12[num] == '#')
				{
					num++;
					check = this.CheckCanonical(ptr12, ref num, length, '￾');
					if ((check & Uri.Check.DisplayCanonical) == Uri.Check.None)
					{
						flags |= Uri.Flags.FragmentNotCanonical;
					}
					if ((check & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath)) != Uri.Check.EscapedCanonical)
					{
						flags |= Uri.Flags.E_FragmentNotCanonical;
					}
					if (this.IriParsing && (check & (Uri.Check.EscapedCanonical | Uri.Check.DisplayCanonical | Uri.Check.BackslashInPath | Uri.Check.NotIriCanonical | Uri.Check.FoundNonAscii)) == (Uri.Check.DisplayCanonical | Uri.Check.FoundNonAscii))
					{
						flags |= Uri.Flags.FragmentIriCanonical;
					}
				}
				char* ptr11 = null;
				this._info.Offset.End = (ushort)num;
			}
			flags |= (Uri.Flags.AllUriInfoSet | Uri.Flags.RestUnicodeNormalized);
			this.InterlockedSetFlags(flags);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00009D98 File Offset: 0x00008F98
		private unsafe static int ParseSchemeCheckImplicitFile(char* uriString, int length, ref ParsingError err, ref Uri.Flags flags, ref UriParser syntax)
		{
			int num = 0;
			while (num < length && UriHelper.IsLWS(uriString[num]))
			{
				num++;
			}
			int num2 = num;
			while (num2 < length && uriString[num2] != ':')
			{
				num2++;
			}
			if (IntPtr.Size == 4)
			{
			}
			if (num + 2 >= length || num2 == num)
			{
				err = ParsingError.BadFormat;
				return 0;
			}
			char c;
			if ((c = uriString[num + 1]) == ':' || c == '|')
			{
				if (!UriHelper.IsAsciiLetter(uriString[num]))
				{
					if (c == ':')
					{
						err = ParsingError.BadScheme;
					}
					else
					{
						err = ParsingError.BadFormat;
					}
					return 0;
				}
				if ((c = uriString[num + 2]) == '\\' || c == '/')
				{
					flags |= (Uri.Flags.AuthorityFound | Uri.Flags.DosPath | Uri.Flags.ImplicitFile);
					syntax = UriParser.FileUri;
					return num;
				}
				err = ParsingError.MustRootedPath;
				return 0;
			}
			else if ((c = uriString[num]) == '/' || c == '\\')
			{
				if ((c = uriString[num + 1]) == '\\' || c == '/')
				{
					flags |= (Uri.Flags.AuthorityFound | Uri.Flags.UncPath | Uri.Flags.ImplicitFile);
					syntax = UriParser.FileUri;
					num += 2;
					while (num < length && ((c = uriString[num]) == '/' || c == '\\'))
					{
						num++;
					}
					return num;
				}
				err = ParsingError.BadFormat;
				return 0;
			}
			else
			{
				if (num2 == length)
				{
					err = ParsingError.BadFormat;
					return 0;
				}
				err = Uri.CheckSchemeSyntax(new ReadOnlySpan<char>((void*)(uriString + num), num2 - num), ref syntax);
				if (err != ParsingError.None)
				{
					return 0;
				}
				return num2 + 1;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00009ED8 File Offset: 0x000090D8
		private unsafe static ParsingError CheckSchemeSyntax(ReadOnlySpan<char> span, ref UriParser syntax)
		{
			if (span.Length == 0)
			{
				return ParsingError.BadScheme;
			}
			char c = (char)(*span[0]);
			if (c - 'A' <= '\u0019')
			{
				c |= ' ';
			}
			else if (c - 'a' > '\u0019')
			{
				return ParsingError.BadScheme;
			}
			switch (span.Length)
			{
			case 2:
				if ('睳' == (c << 8 | Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[1]))))
				{
					syntax = UriParser.WsUri;
					return ParsingError.None;
				}
				break;
			case 3:
			{
				int num = (int)((int)c << 16 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[1])) << 8 | Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[2])));
				if (num == 6714480)
				{
					syntax = UriParser.FtpUri;
					return ParsingError.None;
				}
				if (num == 7828339)
				{
					syntax = UriParser.WssUri;
					return ParsingError.None;
				}
				break;
			}
			case 4:
			{
				int num2 = (int)((int)c << 24 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[1])) << 16 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[2])) << 8 | Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[3])));
				if (num2 == 1718185061)
				{
					syntax = UriParser.FileUri;
					return ParsingError.None;
				}
				if (num2 == 1752462448)
				{
					syntax = UriParser.HttpUri;
					return ParsingError.None;
				}
				break;
			}
			case 5:
				if (1752462448 == (int)((int)c << 24 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[1])) << 16 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[2])) << 8 | Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[3]))) && Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[4])) == 's')
				{
					syntax = UriParser.HttpsUri;
					return ParsingError.None;
				}
				break;
			case 6:
				if (1835100524 == (int)((int)c << 24 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[1])) << 16 | (int)Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[2])) << 8 | Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[3]))) && Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[4])) == 't' && Uri.<CheckSchemeSyntax>g__ToLowerCaseAscii|151_0((char)(*span[5])) == 'o')
				{
					syntax = UriParser.MailToUri;
					return ParsingError.None;
				}
				break;
			}
			for (int i = 1; i < span.Length; i++)
			{
				char c2 = (char)(*span[i]);
				if (c2 - 'a' > '\u0019' && c2 - 'A' > '\u0019' && c2 - '0' > '\t' && c2 != '+' && c2 != '-' && c2 != '.')
				{
					return ParsingError.BadScheme;
				}
			}
			if (span.Length > 1024)
			{
				return ParsingError.SchemeLimit;
			}
			string lwrCaseScheme;
			fixed (char* pinnableReference = span.GetPinnableReference())
			{
				char* value = pinnableReference;
				lwrCaseScheme = string.Create<ValueTuple<IntPtr, int>>(span.Length, new ValueTuple<IntPtr, int>((IntPtr)((void*)value), span.Length), delegate(Span<char> buffer, [TupleElementNames(new string[]
				{
					"ip",
					"length"
				})] ValueTuple<IntPtr, int> state)
				{
					int num3 = new ReadOnlySpan<char>((void*)state.Item1, state.Item2).ToLowerInvariant(buffer);
				});
			}
			syntax = UriParser.FindOrFetchAsUnknownV1Syntax(lwrCaseScheme);
			return ParsingError.None;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000A190 File Offset: 0x00009390
		private unsafe int CheckAuthorityHelper(char* pString, int idx, int length, ref ParsingError err, ref Uri.Flags flags, UriParser syntax, ref string newHost)
		{
			int num = length;
			int num2 = idx;
			int i = idx;
			newHost = null;
			bool flag = false;
			bool flag2 = Uri.IriParsingStatic(syntax);
			bool flag3 = (flags & Uri.Flags.HasUnicode) > Uri.Flags.Zero;
			bool flag4 = flag3 && (flags & Uri.Flags.HostUnicodeNormalized) == Uri.Flags.Zero;
			UriSyntaxFlags flags2 = syntax.Flags;
			char c;
			if (idx == length || ((c = pString[idx]) == '/' || (c == '\\' && Uri.StaticIsFile(syntax))) || c == '#' || c == '?')
			{
				if (syntax.InFact(UriSyntaxFlags.AllowEmptyHost))
				{
					flags &= ~Uri.Flags.UncPath;
					if (Uri.StaticInFact(flags, Uri.Flags.ImplicitFile))
					{
						err = ParsingError.BadHostName;
					}
					else
					{
						flags |= Uri.Flags.BasicHostType;
					}
				}
				else
				{
					err = ParsingError.BadHostName;
				}
				if (flag4)
				{
					flags |= Uri.Flags.HostUnicodeNormalized;
				}
				return idx;
			}
			if (flag4)
			{
				newHost = this._originalUnicodeString.Substring(0, num2);
			}
			if ((flags2 & UriSyntaxFlags.MayHaveUserInfo) != UriSyntaxFlags.None)
			{
				while (i < num)
				{
					if (i == num - 1 || pString[i] == '?' || pString[i] == '#' || pString[i] == '\\' || pString[i] == '/')
					{
						i = idx;
						break;
					}
					if (pString[i] == '@')
					{
						flags |= Uri.Flags.HasUserInfo;
						if (flag2)
						{
							if (flag4)
							{
								string str = IriHelper.EscapeUnescapeIri(pString, num2, i + 1, UriComponents.UserInfo);
								newHost += str;
								if (newHost.Length > 65535)
								{
									err = ParsingError.SizeLimit;
									return idx;
								}
							}
							else
							{
								string str = new string(pString, num2, i - num2 + 1);
							}
						}
						i++;
						c = pString[i];
						break;
					}
					i++;
				}
			}
			bool flag5 = (flags2 & UriSyntaxFlags.SimpleUserSyntax) == UriSyntaxFlags.None;
			if (c == '[' && syntax.InFact(UriSyntaxFlags.AllowIPv6Host) && IPv6AddressHelper.IsValid(pString, i + 1, ref num))
			{
				flags |= Uri.Flags.IPv6HostType;
				if (flag4)
				{
					newHost += new string(pString, i, num - i);
					flags |= Uri.Flags.HostUnicodeNormalized;
					flag = true;
				}
			}
			else if (c <= '9' && c >= '0' && syntax.InFact(UriSyntaxFlags.AllowIPv4Host) && IPv4AddressHelper.IsValid(pString, i, ref num, false, Uri.StaticNotAny(flags, Uri.Flags.ImplicitFile), syntax.InFact(UriSyntaxFlags.V1_UnknownUri)))
			{
				flags |= Uri.Flags.IPv4HostType;
				if (flag4)
				{
					newHost += new string(pString, i, num - i);
					flags |= Uri.Flags.HostUnicodeNormalized;
					flag = true;
				}
			}
			else if ((flags2 & UriSyntaxFlags.AllowDnsHost) != UriSyntaxFlags.None && !flag2 && DomainNameHelper.IsValid(pString, i, ref num, ref flag5, Uri.StaticNotAny(flags, Uri.Flags.ImplicitFile)))
			{
				flags |= Uri.Flags.DnsHostType;
				if (!flag5)
				{
					flags |= Uri.Flags.CanonicalDnsHost;
				}
			}
			else if ((flags2 & UriSyntaxFlags.AllowDnsHost) != UriSyntaxFlags.None && (flag4 || syntax.InFact(UriSyntaxFlags.AllowIdn)) && DomainNameHelper.IsValidByIri(pString, i, ref num, ref flag5, Uri.StaticNotAny(flags, Uri.Flags.ImplicitFile)))
			{
				this.CheckAuthorityHelperHandleDnsIri(pString, i, num, flag3, ref flags, ref flag, ref newHost, ref err);
			}
			else if ((flags2 & UriSyntaxFlags.AllowUncHost) != UriSyntaxFlags.None && UncNameHelper.IsValid(pString, i, ref num, Uri.StaticNotAny(flags, Uri.Flags.ImplicitFile)) && num - i <= 256)
			{
				flags |= Uri.Flags.UncHostType;
				if (flag4)
				{
					newHost += new string(pString, i, num - i);
					flags |= Uri.Flags.HostUnicodeNormalized;
					flag = true;
				}
			}
			if (num < length && pString[num] == '\\' && (flags & Uri.Flags.HostTypeMask) != Uri.Flags.Zero && !Uri.StaticIsFile(syntax))
			{
				if (syntax.InFact(UriSyntaxFlags.V1_UnknownUri))
				{
					err = ParsingError.BadHostName;
					flags |= Uri.Flags.HostTypeMask;
					return num;
				}
				flags &= ~Uri.Flags.HostTypeMask;
			}
			else if (num < length && pString[num] == ':')
			{
				if (syntax.InFact(UriSyntaxFlags.MayHavePort))
				{
					int num3 = 0;
					int num4 = num;
					idx = num + 1;
					while (idx < length)
					{
						int num5 = (int)(pString[idx] - '0');
						if (num5 <= 9)
						{
							if ((num3 = num3 * 10 + num5) > 65535)
							{
								break;
							}
							idx++;
						}
						else
						{
							if (num5 == -1 || num5 == 15 || num5 == -13)
							{
								break;
							}
							if (syntax.InFact(UriSyntaxFlags.AllowAnyOtherHost) && syntax.NotAny(UriSyntaxFlags.V1_UnknownUri))
							{
								flags &= ~Uri.Flags.HostTypeMask;
								break;
							}
							err = ParsingError.BadPort;
							return idx;
						}
					}
					if (num3 > 65535)
					{
						if (!syntax.InFact(UriSyntaxFlags.AllowAnyOtherHost))
						{
							err = ParsingError.BadPort;
							return idx;
						}
						flags &= ~Uri.Flags.HostTypeMask;
					}
					if (flag3 && flag)
					{
						newHost += new string(pString, num4, idx - num4);
					}
				}
				else
				{
					flags &= ~Uri.Flags.HostTypeMask;
				}
			}
			if ((flags & Uri.Flags.HostTypeMask) == Uri.Flags.Zero)
			{
				flags &= ~Uri.Flags.HasUserInfo;
				if (syntax.InFact(UriSyntaxFlags.AllowAnyOtherHost))
				{
					flags |= Uri.Flags.BasicHostType;
					num = idx;
					while (num < length && pString[num] != '/' && pString[num] != '?' && pString[num] != '#')
					{
						num++;
					}
					if (flag4)
					{
						string text = new string(pString, num2, num - num2);
						try
						{
							newHost += text.Normalize(NormalizationForm.FormC);
						}
						catch (ArgumentException)
						{
							err = ParsingError.BadHostName;
						}
						flags |= Uri.Flags.HostUnicodeNormalized;
					}
				}
				else if (syntax.InFact(UriSyntaxFlags.V1_UnknownUri))
				{
					bool flag6 = false;
					int num6 = idx;
					num = idx;
					while (num < length && (!flag6 || (pString[num] != '/' && pString[num] != '?' && pString[num] != '#')))
					{
						if (num >= idx + 2 || pString[num] != '.')
						{
							err = ParsingError.BadHostName;
							flags |= Uri.Flags.HostTypeMask;
							return idx;
						}
						flag6 = true;
						num++;
					}
					flags |= Uri.Flags.BasicHostType;
					if (flag4)
					{
						string text2 = new string(pString, num6, num - num6);
						try
						{
							newHost += text2.Normalize(NormalizationForm.FormC);
						}
						catch (ArgumentException)
						{
							err = ParsingError.BadFormat;
							return idx;
						}
						flags |= Uri.Flags.HostUnicodeNormalized;
						return num;
					}
				}
				else if (syntax.InFact(UriSyntaxFlags.MustHaveAuthority) || syntax.InFact(UriSyntaxFlags.MailToLikeUri))
				{
					err = ParsingError.BadHostName;
					flags |= Uri.Flags.HostTypeMask;
					return idx;
				}
			}
			return num;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000A834 File Offset: 0x00009A34
		private unsafe void CheckAuthorityHelperHandleDnsIri(char* pString, int start, int end, bool hasUnicode, ref Uri.Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err)
		{
			flags |= Uri.Flags.DnsHostType;
			if (hasUnicode)
			{
				string text = UriHelper.StripBidiControlCharacters(new ReadOnlySpan<char>((void*)(pString + start), end - start), null);
				try
				{
					newHost += text.Normalize(NormalizationForm.FormC);
				}
				catch (ArgumentException)
				{
					err = ParsingError.BadHostName;
				}
				justNormalized = true;
			}
			flags |= Uri.Flags.HostUnicodeNormalized;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000A8A8 File Offset: 0x00009AA8
		private unsafe Uri.Check CheckCanonical(char* str, ref int idx, int end, char delim)
		{
			Uri.Check check = Uri.Check.None;
			bool flag = false;
			bool flag2 = false;
			bool iriParsing = this.IriParsing;
			int i;
			for (i = idx; i < end; i++)
			{
				char c = str[i];
				if (c <= '\u001f' || (c >= '\u007f' && c <= '\u009f'))
				{
					flag = true;
					flag2 = true;
					check |= Uri.Check.ReservedFound;
				}
				else if (c > '~')
				{
					if (iriParsing)
					{
						bool flag3 = false;
						check |= Uri.Check.FoundNonAscii;
						if (char.IsHighSurrogate(c))
						{
							if (i + 1 < end)
							{
								bool flag4;
								flag3 = IriHelper.CheckIriUnicodeRange(c, str[i + 1], out flag4, true);
							}
						}
						else
						{
							flag3 = IriHelper.CheckIriUnicodeRange(c, true);
						}
						if (!flag3)
						{
							check |= Uri.Check.NotIriCanonical;
						}
					}
					if (!flag)
					{
						flag = true;
					}
				}
				else
				{
					if (c == delim || (delim == '?' && c == '#' && this._syntax != null && this._syntax.InFact(UriSyntaxFlags.MayHaveFragment)))
					{
						break;
					}
					if (c == '?')
					{
						if (this.IsImplicitFile || (this._syntax != null && !this._syntax.InFact(UriSyntaxFlags.MayHaveQuery) && delim != '￾'))
						{
							check |= Uri.Check.ReservedFound;
							flag2 = true;
							flag = true;
						}
					}
					else if (c == '#')
					{
						flag = true;
						if (this.IsImplicitFile || (this._syntax != null && !this._syntax.InFact(UriSyntaxFlags.MayHaveFragment)))
						{
							check |= Uri.Check.ReservedFound;
							flag2 = true;
						}
					}
					else if (c == '/' || c == '\\')
					{
						if ((check & Uri.Check.BackslashInPath) == Uri.Check.None && c == '\\')
						{
							check |= Uri.Check.BackslashInPath;
						}
						if ((check & Uri.Check.DotSlashAttn) == Uri.Check.None && i + 1 != end && (str[i + 1] == '/' || str[i + 1] == '\\'))
						{
							check |= Uri.Check.DotSlashAttn;
						}
					}
					else if (c == '.')
					{
						if (((check & Uri.Check.DotSlashAttn) == Uri.Check.None && i + 1 == end) || str[i + 1] == '.' || str[i + 1] == '/' || str[i + 1] == '\\' || str[i + 1] == '?' || str[i + 1] == '#')
						{
							check |= Uri.Check.DotSlashAttn;
						}
					}
					else if ((c <= '"' && c != '!') || (c >= '[' && c <= '^') || c == '>' || c == '<' || c == '`')
					{
						if (!flag)
						{
							flag = true;
						}
						if ((this._flags & Uri.Flags.HasUnicode) != Uri.Flags.Zero)
						{
							check |= Uri.Check.NotIriCanonical;
						}
					}
					else if (c >= '{' && c <= '}')
					{
						flag = true;
					}
					else if (c == '%')
					{
						if (!flag2)
						{
							flag2 = true;
						}
						if (i + 2 < end && (c = UriHelper.DecodeHexChars((int)str[i + 1], (int)str[i + 2])) != '￿')
						{
							if (c == '.' || c == '/' || c == '\\')
							{
								check |= Uri.Check.DotSlashEscaped;
							}
							i += 2;
						}
						else if (!flag)
						{
							flag = true;
						}
					}
				}
			}
			if (flag2)
			{
				if (!flag)
				{
					check |= Uri.Check.EscapedCanonical;
				}
			}
			else
			{
				check |= Uri.Check.DisplayCanonical;
				if (!flag)
				{
					check |= Uri.Check.EscapedCanonical;
				}
			}
			idx = i;
			return check;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000AB98 File Offset: 0x00009D98
		private unsafe char[] GetCanonicalPath(char[] dest, ref int pos, UriFormat formatAs)
		{
			if (this.InFact(Uri.Flags.FirstSlashAbsent))
			{
				char[] array = dest;
				int num = pos;
				pos = num + 1;
				array[num] = 47;
			}
			if (this._info.Offset.Path == this._info.Offset.Query)
			{
				return dest;
			}
			int num2 = pos;
			int securedPathIndex = this.SecuredPathIndex;
			if (formatAs == UriFormat.UriEscaped)
			{
				if (this.InFact(Uri.Flags.ShouldBeCompressed))
				{
					this._string.CopyTo((int)this._info.Offset.Path, dest, num2, (int)(this._info.Offset.Query - this._info.Offset.Path));
					num2 += (int)(this._info.Offset.Query - this._info.Offset.Path);
					if (this._syntax.InFact(UriSyntaxFlags.UnEscapeDotsAndSlashes) && this.InFact(Uri.Flags.PathNotCanonical) && !this.IsImplicitFile)
					{
						char[] array2;
						char* pch;
						if ((array2 = dest) == null || array2.Length == 0)
						{
							pch = null;
						}
						else
						{
							pch = &array2[0];
						}
						Uri.UnescapeOnly(pch, pos, ref num2, '.', '/', this._syntax.InFact(UriSyntaxFlags.ConvertPathSlashes) ? '\\' : char.MaxValue);
						array2 = null;
					}
				}
				else if (this.InFact(Uri.Flags.E_PathNotCanonical) && this.NotAny(Uri.Flags.UserEscaped))
				{
					string text = this._string;
					if (securedPathIndex != 0 && text[securedPathIndex + (int)this._info.Offset.Path - 1] == '|')
					{
						text = text.Remove(securedPathIndex + (int)this._info.Offset.Path - 1, 1);
						text = text.Insert(securedPathIndex + (int)this._info.Offset.Path - 1, ":");
					}
					dest = UriHelper.EscapeString(text.AsSpan((int)this._info.Offset.Path, (int)(this._info.Offset.Query - this._info.Offset.Path)), dest, ref num2, !this.IsImplicitFile, '?', '#');
				}
				else
				{
					this._string.CopyTo((int)this._info.Offset.Path, dest, num2, (int)(this._info.Offset.Query - this._info.Offset.Path));
					num2 += (int)(this._info.Offset.Query - this._info.Offset.Path);
				}
			}
			else
			{
				this._string.CopyTo((int)this._info.Offset.Path, dest, num2, (int)(this._info.Offset.Query - this._info.Offset.Path));
				num2 += (int)(this._info.Offset.Query - this._info.Offset.Path);
				if (this.InFact(Uri.Flags.ShouldBeCompressed) && this._syntax.InFact(UriSyntaxFlags.UnEscapeDotsAndSlashes) && this.InFact(Uri.Flags.PathNotCanonical) && !this.IsImplicitFile)
				{
					char[] array2;
					char* pch2;
					if ((array2 = dest) == null || array2.Length == 0)
					{
						pch2 = null;
					}
					else
					{
						pch2 = &array2[0];
					}
					Uri.UnescapeOnly(pch2, pos, ref num2, '.', '/', this._syntax.InFact(UriSyntaxFlags.ConvertPathSlashes) ? '\\' : char.MaxValue);
					array2 = null;
				}
			}
			if (securedPathIndex != 0 && dest[securedPathIndex + pos - 1] == '|')
			{
				dest[securedPathIndex + pos - 1] = ':';
			}
			if (this.InFact(Uri.Flags.ShouldBeCompressed))
			{
				dest = Uri.Compress(dest, (int)((ushort)(pos + securedPathIndex)), ref num2, this._syntax);
				if (dest[pos] == '\\')
				{
					dest[pos] = '/';
				}
				if (formatAs == UriFormat.UriEscaped && this.NotAny(Uri.Flags.UserEscaped) && this.InFact(Uri.Flags.E_PathNotCanonical))
				{
					dest = UriHelper.EscapeString(new string(dest, pos, num2 - pos), dest, ref pos, !this.IsImplicitFile, '?', '#');
					num2 = pos;
				}
			}
			else if (this._syntax.InFact(UriSyntaxFlags.ConvertPathSlashes) && this.InFact(Uri.Flags.BackslashInPath))
			{
				for (int i = pos; i < num2; i++)
				{
					if (dest[i] == '\\')
					{
						dest[i] = '/';
					}
				}
			}
			if (formatAs != UriFormat.UriEscaped && this.InFact(Uri.Flags.PathNotCanonical))
			{
				UnescapeMode unescapeMode;
				if (this.InFact(Uri.Flags.PathNotCanonical))
				{
					if (formatAs != UriFormat.Unescaped)
					{
						if (formatAs == (UriFormat)32767)
						{
							unescapeMode = ((this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape) | UnescapeMode.V1ToStringFlag);
							if (this.IsImplicitFile)
							{
								unescapeMode &= ~UnescapeMode.Unescape;
							}
						}
						else
						{
							unescapeMode = (this.InFact(Uri.Flags.UserEscaped) ? UnescapeMode.Unescape : UnescapeMode.EscapeUnescape);
							if (this.IsImplicitFile)
							{
								unescapeMode &= ~UnescapeMode.Unescape;
							}
						}
					}
					else
					{
						unescapeMode = (this.IsImplicitFile ? UnescapeMode.CopyOnly : (UnescapeMode.Unescape | UnescapeMode.UnescapeAll));
					}
				}
				else
				{
					unescapeMode = UnescapeMode.CopyOnly;
				}
				char[] array3 = new char[dest.Length];
				Buffer.BlockCopy(dest, 0, array3, 0, num2 * 2);
				char[] array2;
				char* pStr;
				if ((array2 = array3) == null || array2.Length == 0)
				{
					pStr = null;
				}
				else
				{
					pStr = &array2[0];
				}
				dest = UriHelper.UnescapeString(pStr, pos, num2, dest, ref pos, '?', '#', char.MaxValue, unescapeMode, this._syntax, false);
				array2 = null;
			}
			else
			{
				pos = num2;
			}
			return dest;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000B0CC File Offset: 0x0000A2CC
		private unsafe static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3)
		{
			if (end - start < 3)
			{
				return;
			}
			char* ptr = pch + end - 2;
			pch += start;
			char* ptr2 = null;
			while (pch < ptr)
			{
				if (*(pch++) == '%')
				{
					char c = UriHelper.DecodeHexChars((int)(*(pch++)), (int)(*(pch++)));
					if (c == ch1 || c == ch2 || c == ch3)
					{
						ptr2 = pch - 2;
						*(ptr2 - 1) = c;
						while (pch < ptr)
						{
							if ((*(ptr2++) = *(pch++)) == '%')
							{
								c = UriHelper.DecodeHexChars((int)(*(ptr2++) = *(pch++)), (int)(*(ptr2++) = *(pch++)));
								if (c == ch1 || c == ch2 || c == ch3)
								{
									ptr2 -= 2;
									*(ptr2 - 1) = c;
								}
							}
						}
						break;
					}
				}
			}
			ptr += 2;
			if (ptr2 == null)
			{
				return;
			}
			if (pch == ptr)
			{
				end -= (int)((long)(pch - ptr2));
				return;
			}
			*(ptr2++) = *(pch++);
			if (pch == ptr)
			{
				end -= (int)((long)(pch - ptr2));
				return;
			}
			*(ptr2++) = *(pch++);
			end -= (int)((long)(pch - ptr2));
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000B1E8 File Offset: 0x0000A3E8
		private static char[] Compress(char[] dest, int start, ref int destLength, UriParser syntax)
		{
			ushort num = 0;
			ushort num2 = 0;
			ushort num3 = 0;
			ushort num4 = 0;
			ushort num5 = (ushort)destLength - 1;
			start = (int)((ushort)(start - 1));
			while ((int)num5 != start)
			{
				char c = dest[(int)num5];
				if (c == '\\' && syntax.InFact(UriSyntaxFlags.ConvertPathSlashes))
				{
					c = (dest[(int)num5] = '/');
				}
				if (c == '/')
				{
					num += 1;
				}
				else
				{
					if (num > 1)
					{
						num2 = num5 + 1;
					}
					num = 0;
				}
				if (c == '.')
				{
					num3 += 1;
				}
				else
				{
					if (num3 != 0)
					{
						if ((!syntax.NotAny(UriSyntaxFlags.CanonicalizeAsFilePath) || (num3 <= 2 && c == '/' && (int)num5 != start)) && c == '/' && (num2 == num5 + num3 + 1 || (num2 == 0 && (int)(num5 + num3 + 1) == destLength)) && num3 <= 2)
						{
							num2 = num5 + 1 + num3 + ((num2 == 0) ? 0 : 1);
							Buffer.BlockCopy(dest, (int)(num2 * 2), dest, (int)((num5 + 1) * 2), (destLength - (int)num2) * 2);
							destLength -= (int)(num2 - num5 - 1);
							num2 = num5;
							if (num3 == 2)
							{
								num4 += 1;
							}
							num3 = 0;
							goto IL_12E;
						}
						num3 = 0;
					}
					if (c == '/')
					{
						if (num4 != 0)
						{
							num4 -= 1;
							num2 += 1;
							Buffer.BlockCopy(dest, (int)(num2 * 2), dest, (int)((num5 + 1) * 2), (destLength - (int)num2) * 2);
							destLength -= (int)(num2 - num5 - 1);
						}
						num2 = num5;
					}
				}
				IL_12E:
				num5 -= 1;
			}
			start = (int)((ushort)start + 1);
			if ((int)((ushort)destLength) > start && syntax.InFact(UriSyntaxFlags.CanonicalizeAsFilePath) && num <= 1)
			{
				if (num4 != 0 && dest[start] != '/')
				{
					num2 += 1;
					Buffer.BlockCopy(dest, (int)(num2 * 2), dest, start * 2, (destLength - (int)num2) * 2);
					destLength -= (int)num2;
				}
				else if (num3 != 0 && (num2 == num3 + 1 || (num2 == 0 && (int)(num3 + 1) == destLength)))
				{
					num3 += ((num2 == 0) ? 0 : 1);
					Buffer.BlockCopy(dest, (int)(num3 * 2), dest, start * 2, (destLength - (int)num3) * 2);
					destLength -= (int)num3;
				}
			}
			return dest;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000B3B4 File Offset: 0x0000A5B4
		private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat)
		{
			char c = relativePart[0];
			if (basePart.IsDosPath && (c == '/' || c == '\\') && (relativePart.Length == 1 || (relativePart[1] != '/' && relativePart[1] != '\\')))
			{
				int num = basePart.OriginalString.IndexOf(':');
				if (basePart.IsImplicitFile)
				{
					return basePart.OriginalString.AsSpan(0, num + 1) + relativePart;
				}
				num = basePart.OriginalString.IndexOf(':', num + 1);
				return basePart.OriginalString.AsSpan(0, num + 1) + relativePart;
			}
			else if (Uri.StaticIsFile(basePart.Syntax) && (c == '\\' || c == '/'))
			{
				if (relativePart.Length >= 2 && (relativePart[1] == '\\' || relativePart[1] == '/'))
				{
					if (!basePart.IsImplicitFile)
					{
						return "file:" + relativePart;
					}
					return relativePart;
				}
				else
				{
					if (!basePart.IsUnc)
					{
						return "file://" + relativePart;
					}
					string text = basePart.GetParts(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.Unescaped);
					for (int i = 1; i < text.Length; i++)
					{
						if (text[i] == '/')
						{
							text = text.Substring(0, i);
							break;
						}
					}
					if (basePart.IsImplicitFile)
					{
						return "\\\\" + basePart.GetParts(UriComponents.Host, UriFormat.Unescaped) + text + relativePart;
					}
					return "file://" + basePart.GetParts(UriComponents.Host, uriFormat) + text + relativePart;
				}
			}
			else
			{
				bool flag = basePart.Syntax.InFact(UriSyntaxFlags.ConvertPathSlashes);
				string text2;
				if (c != '/' && (c != '\\' || !flag))
				{
					text2 = basePart.GetParts(UriComponents.Path | UriComponents.KeepDelimiter, basePart.IsImplicitFile ? UriFormat.Unescaped : uriFormat);
					int j = text2.Length;
					char[] array = new char[j + relativePart.Length];
					if (j > 0)
					{
						text2.CopyTo(0, array, 0, j);
						while (j > 0)
						{
							if (array[--j] == '/')
							{
								j++;
								break;
							}
						}
					}
					relativePart.CopyTo(0, array, j, relativePart.Length);
					c = (basePart.Syntax.InFact(UriSyntaxFlags.MayHaveQuery) ? '?' : char.MaxValue);
					char c2 = (!basePart.IsImplicitFile && basePart.Syntax.InFact(UriSyntaxFlags.MayHaveFragment)) ? '#' : char.MaxValue;
					ReadOnlySpan<char> readOnlySpan = string.Empty;
					if (c != '￿' || c2 != '￿')
					{
						int num2 = 0;
						while (num2 < relativePart.Length && array[j + num2] != c && array[j + num2] != c2)
						{
							num2++;
						}
						if (num2 == 0)
						{
							readOnlySpan = relativePart;
						}
						else if (num2 < relativePart.Length)
						{
							readOnlySpan = relativePart.AsSpan(num2);
						}
						j += num2;
					}
					else
					{
						j += relativePart.Length;
					}
					if (basePart.HostType == Uri.Flags.IPv6HostType)
					{
						if (basePart.IsImplicitFile)
						{
							text2 = "\\\\[" + basePart.DnsSafeHost + "]";
						}
						else
						{
							text2 = string.Concat(new string[]
							{
								basePart.GetParts(UriComponents.Scheme | UriComponents.UserInfo, uriFormat),
								"[",
								basePart.DnsSafeHost,
								"]",
								basePart.GetParts(UriComponents.Port | UriComponents.KeepDelimiter, uriFormat)
							});
						}
					}
					else if (basePart.IsImplicitFile)
					{
						if (basePart.IsDosPath)
						{
							array = Uri.Compress(array, 3, ref j, basePart.Syntax);
							return array.AsSpan(1, j - 1) + readOnlySpan;
						}
						text2 = "\\\\" + basePart.GetParts(UriComponents.Host, UriFormat.Unescaped);
					}
					else
					{
						text2 = basePart.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port, uriFormat);
					}
					array = Uri.Compress(array, basePart.SecuredPathIndex, ref j, basePart.Syntax);
					return text2 + array.AsSpan(0, j) + readOnlySpan;
				}
				if (relativePart.Length >= 2 && relativePart[1] == '/')
				{
					return basePart.Scheme + ":" + relativePart;
				}
				if (basePart.HostType == Uri.Flags.IPv6HostType)
				{
					text2 = string.Concat(new string[]
					{
						basePart.GetParts(UriComponents.Scheme | UriComponents.UserInfo, uriFormat),
						"[",
						basePart.DnsSafeHost,
						"]",
						basePart.GetParts(UriComponents.Port | UriComponents.KeepDelimiter, uriFormat)
					});
				}
				else
				{
					text2 = basePart.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port, uriFormat);
				}
				if (!flag || c != '\\')
				{
					return text2 + relativePart;
				}
				return text2 + "/" + relativePart.AsSpan(1);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000B824 File Offset: 0x0000AA24
		private static string PathDifference(string path1, string path2, bool compareCase)
		{
			int num = -1;
			int i = 0;
			while (i < path1.Length && i < path2.Length && (path1[i] == path2[i] || (!compareCase && char.ToLowerInvariant(path1[i]) == char.ToLowerInvariant(path2[i]))))
			{
				if (path1[i] == '/')
				{
					num = i;
				}
				i++;
			}
			if (i == 0)
			{
				return path2;
			}
			if (i == path1.Length && i == path2.Length)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (i < path1.Length)
			{
				if (path1[i] == '/')
				{
					stringBuilder.Append("../");
				}
				i++;
			}
			if (stringBuilder.Length == 0 && path2.Length - 1 == num)
			{
				return "./";
			}
			return stringBuilder.Append(path2.AsSpan(num + 1)).ToString();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000B900 File Offset: 0x0000AB00
		[Obsolete("The method has been deprecated. Please use MakeRelativeUri(Uri uri). https://go.microsoft.com/fwlink/?linkid=14202")]
		public string MakeRelative(Uri toUri)
		{
			if (toUri == null)
			{
				throw new ArgumentNullException("toUri");
			}
			if (this.IsNotAbsoluteUri || toUri.IsNotAbsoluteUri)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			if (this.Scheme == toUri.Scheme && this.Host == toUri.Host && this.Port == toUri.Port)
			{
				return Uri.PathDifference(this.AbsolutePath, toUri.AbsolutePath, !this.IsUncOrDosPath);
			}
			return toUri.ToString();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000B991 File Offset: 0x0000AB91
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void Canonicalize()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B991 File Offset: 0x0000AB91
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void Parse()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000B991 File Offset: 0x0000AB91
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void Escape()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000B994 File Offset: 0x0000AB94
		[Obsolete("The method has been deprecated. Please use GetComponents() or static UnescapeDataString() to unescape a Uri component or a string. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual string Unescape(string path)
		{
			char[] array = new char[path.Length];
			int length = 0;
			array = UriHelper.UnescapeString(path, 0, path.Length, array, ref length, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, null, false);
			return new string(array, 0, length);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000718A File Offset: 0x0000638A
		[Obsolete("The method has been deprecated. Please use GetComponents() or static EscapeUriString() to escape a Uri component or a string. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected static string EscapeString([Nullable(2)] string str)
		{
			if (str != null)
			{
				return UriHelper.EscapeString(str, true, UriHelper.UnreservedReservedTable, '?', '#');
			}
			return string.Empty;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B991 File Offset: 0x0000AB91
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void CheckSecurity()
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000B9DB File Offset: 0x0000ABDB
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual bool IsReservedCharacter(char character)
		{
			return character == ';' || character == '/' || character == ':' || character == '@' || character == '&' || character == '=' || character == '+' || character == '$' || character == ',';
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000BA0C File Offset: 0x0000AC0C
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected static bool IsExcludedCharacter(char character)
		{
			return character <= ' ' || character >= '\u007f' || character == '<' || character == '>' || character == '#' || character == '%' || character == '"' || character == '{' || character == '}' || character == '|' || character == '\\' || character == '^' || character == '[' || character == ']' || character == '`';
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000BA68 File Offset: 0x0000AC68
		[Obsolete("The method has been deprecated. It is not used by the system. https://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual bool IsBadFileSystemCharacter(char character)
		{
			return character < ' ' || character == ';' || character == '/' || character == '?' || character == ':' || character == '&' || character == '=' || character == ',' || character == '*' || character == '<' || character == '>' || character == '"' || character == '|' || character == '\\' || character == '^';
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000BAC2 File Offset: 0x0000ACC2
		internal bool HasAuthority
		{
			get
			{
				return this.InFact(Uri.Flags.AuthorityFound);
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000BAD0 File Offset: 0x0000ACD0
		private void CreateThis(string uri, bool dontEscape, UriKind uriKind)
		{
			if (uriKind < UriKind.RelativeOrAbsolute || uriKind > UriKind.Relative)
			{
				throw new ArgumentException(SR.Format(SR.net_uri_InvalidUriKind, uriKind));
			}
			this._string = (uri ?? string.Empty);
			if (dontEscape)
			{
				this._flags |= Uri.Flags.UserEscaped;
			}
			ParsingError err = Uri.ParseScheme(this._string, ref this._flags, ref this._syntax);
			UriFormatException ex;
			this.InitializeUri(err, uriKind, out ex);
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000BB48 File Offset: 0x0000AD48
		private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e)
		{
			if (err == ParsingError.None)
			{
				if (this.IsImplicitFile)
				{
					if (this.NotAny(Uri.Flags.DosPath) && uriKind != UriKind.Absolute && (uriKind == UriKind.Relative || (this._string.Length >= 2 && (this._string[0] != '\\' || this._string[1] != '\\'))))
					{
						this._syntax = null;
						this._flags &= Uri.Flags.UserEscaped;
						e = null;
						return;
					}
					if (uriKind == UriKind.Relative && this.InFact(Uri.Flags.DosPath))
					{
						this._syntax = null;
						this._flags &= Uri.Flags.UserEscaped;
						e = null;
						return;
					}
				}
			}
			else if (err > ParsingError.EmptyUriString)
			{
				this._string = null;
				e = Uri.GetException(err);
				return;
			}
			bool flag = false;
			if (this.IriParsing && Uri.CheckForUnicodeOrEscapedUnreserved(this._string))
			{
				this._flags |= Uri.Flags.HasUnicode;
				flag = true;
				this._originalUnicodeString = this._string;
			}
			if (this._syntax != null)
			{
				if (this._syntax.IsSimple)
				{
					if ((err = this.PrivateParseMinimal()) != ParsingError.None)
					{
						if (uriKind != UriKind.Absolute && err <= ParsingError.EmptyUriString)
						{
							this._syntax = null;
							e = null;
							this._flags &= Uri.Flags.UserEscaped;
							return;
						}
						e = Uri.GetException(err);
					}
					else if (uriKind == UriKind.Relative)
					{
						e = Uri.GetException(ParsingError.CannotCreateRelative);
					}
					else
					{
						e = null;
					}
					if (!flag)
					{
						return;
					}
					try
					{
						this.EnsureParseRemaining();
						return;
					}
					catch (UriFormatException ex)
					{
						e = ex;
						return;
					}
				}
				this._syntax = this._syntax.InternalOnNewUri();
				this._flags |= Uri.Flags.UserDrivenParsing;
				this._syntax.InternalValidate(this, out e);
				if (e != null)
				{
					if (uriKind != UriKind.Absolute && err != ParsingError.None && err <= ParsingError.EmptyUriString)
					{
						this._syntax = null;
						e = null;
						this._flags &= Uri.Flags.UserEscaped;
						return;
					}
					return;
				}
				else
				{
					if (err != ParsingError.None || this.InFact(Uri.Flags.ErrorOrParsingRecursion))
					{
						this._flags = (Uri.Flags.UserDrivenParsing | (this._flags & Uri.Flags.UserEscaped));
					}
					else if (uriKind == UriKind.Relative)
					{
						e = Uri.GetException(ParsingError.CannotCreateRelative);
					}
					if (!flag)
					{
						return;
					}
					try
					{
						this.EnsureParseRemaining();
						return;
					}
					catch (UriFormatException ex2)
					{
						e = ex2;
						return;
					}
				}
			}
			if (err != ParsingError.None && uriKind != UriKind.Absolute && err <= ParsingError.EmptyUriString)
			{
				e = null;
				this._flags &= (Uri.Flags.UserEscaped | Uri.Flags.HasUnicode);
				if (flag)
				{
					this._string = this.EscapeUnescapeIri(this._originalUnicodeString, 0, this._originalUnicodeString.Length, (UriComponents)0);
					if (this._string.Length > 65535)
					{
						err = ParsingError.SizeLimit;
						return;
					}
				}
			}
			else
			{
				this._string = null;
				e = Uri.GetException(err);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000BE00 File Offset: 0x0000B000
		private unsafe static bool CheckForUnicodeOrEscapedUnreserved(string data)
		{
			for (int i = 0; i < data.Length; i++)
			{
				char c = data[i];
				if (c == '%')
				{
					if (i + 2 < data.Length)
					{
						char c2 = UriHelper.DecodeHexChars((int)data[i + 1], (int)data[i + 2]);
						if ((int)c2 >= UriHelper.UnreservedTable.Length || *UriHelper.UnreservedTable[(int)c2] != 0)
						{
							return true;
						}
						i += 2;
					}
				}
				else if (c > '\u007f')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000BE80 File Offset: 0x0000B080
		[NullableContext(2)]
		public static bool TryCreate(string uriString, UriKind uriKind, [NotNullWhen(true)] out Uri result)
		{
			if (uriString == null)
			{
				result = null;
				return false;
			}
			UriFormatException ex = null;
			result = Uri.CreateHelper(uriString, false, uriKind, ref ex);
			return ex == null && result != null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000BEB0 File Offset: 0x0000B0B0
		[NullableContext(2)]
		public static bool TryCreate(Uri baseUri, string relativeUri, [NotNullWhen(true)] out Uri result)
		{
			Uri uri;
			if (!Uri.TryCreate(relativeUri, UriKind.RelativeOrAbsolute, out uri))
			{
				result = null;
				return false;
			}
			if (!uri.IsAbsoluteUri)
			{
				return Uri.TryCreate(baseUri, uri, out result);
			}
			result = uri;
			return true;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000BEE4 File Offset: 0x0000B0E4
		[NullableContext(2)]
		public static bool TryCreate(Uri baseUri, Uri relativeUri, [NotNullWhen(true)] out Uri result)
		{
			result = null;
			if (baseUri == null || relativeUri == null)
			{
				return false;
			}
			if (baseUri.IsNotAbsoluteUri)
			{
				return false;
			}
			UriFormatException ex = null;
			string uriString = null;
			bool dontEscape;
			if (baseUri.Syntax.IsSimple)
			{
				dontEscape = relativeUri.UserEscaped;
				result = Uri.ResolveHelper(baseUri, relativeUri, ref uriString, ref dontEscape);
			}
			else
			{
				dontEscape = false;
				uriString = baseUri.Syntax.InternalResolve(baseUri, relativeUri, out ex);
				if (ex != null)
				{
					return false;
				}
			}
			if (result == null)
			{
				result = Uri.CreateHelper(uriString, dontEscape, UriKind.Absolute, ref ex);
			}
			return ex == null && result != null && result.IsAbsoluteUri;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000BF6C File Offset: 0x0000B16C
		public string GetComponents(UriComponents components, UriFormat format)
		{
			if ((components & UriComponents.SerializationInfoString) != (UriComponents)0 && components != UriComponents.SerializationInfoString)
			{
				throw new ArgumentOutOfRangeException("components", components, SR.net_uri_NotJustSerialization);
			}
			if ((format & (UriFormat)(-4)) != (UriFormat)0)
			{
				throw new ArgumentOutOfRangeException("format");
			}
			if (this.IsNotAbsoluteUri)
			{
				if (components == UriComponents.SerializationInfoString)
				{
					return this.GetRelativeSerializationString(format);
				}
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			else
			{
				if (this.Syntax.IsSimple)
				{
					return this.GetComponentsHelper(components, format);
				}
				return this.Syntax.InternalGetComponents(this, components, format);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000BFF8 File Offset: 0x0000B1F8
		[NullableContext(2)]
		public static int Compare(Uri uri1, Uri uri2, UriComponents partsToCompare, UriFormat compareFormat, StringComparison comparisonType)
		{
			if (uri1 == null)
			{
				if (uri2 == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (uri2 == null)
				{
					return 1;
				}
				if (uri1.IsAbsoluteUri && uri2.IsAbsoluteUri)
				{
					return string.Compare(uri1.GetParts(partsToCompare, compareFormat), uri2.GetParts(partsToCompare, compareFormat), comparisonType);
				}
				if (uri1.IsAbsoluteUri)
				{
					return 1;
				}
				if (!uri2.IsAbsoluteUri)
				{
					return string.Compare(uri1.OriginalString, uri2.OriginalString, comparisonType);
				}
				return -1;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000C069 File Offset: 0x0000B269
		public bool IsWellFormedOriginalString()
		{
			if (this.IsNotAbsoluteUri || this.Syntax.IsSimple)
			{
				return this.InternalIsWellFormedOriginalString();
			}
			return this.Syntax.InternalIsWellFormedOriginalString(this);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000C094 File Offset: 0x0000B294
		[NullableContext(2)]
		public static bool IsWellFormedUriString([NotNullWhen(true)] string uriString, UriKind uriKind)
		{
			Uri uri;
			return Uri.TryCreate(uriString, uriKind, out uri) && uri.IsWellFormedOriginalString();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000C0B4 File Offset: 0x0000B2B4
		internal unsafe bool InternalIsWellFormedOriginalString()
		{
			if (this.UserDrivenParsing)
			{
				throw new InvalidOperationException(SR.Format(SR.net_uri_UserDrivenParsing, base.GetType()));
			}
			string @string = this._string;
			char* ptr;
			if (@string == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = @string.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			int num = 0;
			if (!this.IsAbsoluteUri)
			{
				return !Uri.CheckForColonInFirstPathSegment(this._string) && (this.CheckCanonical(ptr3, ref num, this._string.Length, '￾') & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath)) == Uri.Check.EscapedCanonical;
			}
			if (this.IsImplicitFile)
			{
				return false;
			}
			this.EnsureParseRemaining();
			Uri.Flags flags = this._flags & (Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.UserIriCanonical | Uri.Flags.PathIriCanonical | Uri.Flags.QueryIriCanonical | Uri.Flags.FragmentIriCanonical);
			if ((flags & Uri.Flags.IriCanonical) != Uri.Flags.Zero)
			{
				if ((flags & (Uri.Flags.E_UserNotCanonical | Uri.Flags.UserIriCanonical)) == (Uri.Flags.E_UserNotCanonical | Uri.Flags.UserIriCanonical))
				{
					flags &= ~(Uri.Flags.E_UserNotCanonical | Uri.Flags.UserIriCanonical);
				}
				if ((flags & (Uri.Flags.E_PathNotCanonical | Uri.Flags.PathIriCanonical)) == (Uri.Flags.E_PathNotCanonical | Uri.Flags.PathIriCanonical))
				{
					flags &= ~(Uri.Flags.E_PathNotCanonical | Uri.Flags.PathIriCanonical);
				}
				if ((flags & (Uri.Flags.E_QueryNotCanonical | Uri.Flags.QueryIriCanonical)) == (Uri.Flags.E_QueryNotCanonical | Uri.Flags.QueryIriCanonical))
				{
					flags &= ~(Uri.Flags.E_QueryNotCanonical | Uri.Flags.QueryIriCanonical);
				}
				if ((flags & (Uri.Flags.E_FragmentNotCanonical | Uri.Flags.FragmentIriCanonical)) == (Uri.Flags.E_FragmentNotCanonical | Uri.Flags.FragmentIriCanonical))
				{
					flags &= ~(Uri.Flags.E_FragmentNotCanonical | Uri.Flags.FragmentIriCanonical);
				}
			}
			if ((flags & Uri.Flags.E_CannotDisplayCanonical & (Uri.Flags.E_UserNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical)) != Uri.Flags.Zero)
			{
				return false;
			}
			if (this.InFact(Uri.Flags.AuthorityFound))
			{
				num = (int)this._info.Offset.Scheme + this._syntax.SchemeName.Length + 2;
				if (num >= (int)this._info.Offset.User || this._string[num - 1] == '\\' || this._string[num] == '\\')
				{
					return false;
				}
				if (this.InFact(Uri.Flags.DosPath | Uri.Flags.UncPath) && ++num < (int)this._info.Offset.User && (this._string[num] == '/' || this._string[num] == '\\'))
				{
					return false;
				}
			}
			if (this.InFact(Uri.Flags.FirstSlashAbsent) && this._info.Offset.Query > this._info.Offset.Path)
			{
				return false;
			}
			if (this.InFact(Uri.Flags.BackslashInPath))
			{
				return false;
			}
			if (this.IsDosPath && this._string[(int)this._info.Offset.Path + this.SecuredPathIndex - 1] == '|')
			{
				return false;
			}
			if ((this._flags & Uri.Flags.CanonicalDnsHost) == Uri.Flags.Zero && this.HostType != Uri.Flags.IPv6HostType)
			{
				num = (int)this._info.Offset.User;
				Uri.Check check = this.CheckCanonical(ptr3, ref num, (int)this._info.Offset.Path, '/');
				if ((check & (Uri.Check.EscapedCanonical | Uri.Check.BackslashInPath | Uri.Check.ReservedFound)) != Uri.Check.EscapedCanonical && (!this.IriParsing || (check & (Uri.Check.DisplayCanonical | Uri.Check.NotIriCanonical | Uri.Check.FoundNonAscii)) != (Uri.Check.DisplayCanonical | Uri.Check.FoundNonAscii)))
				{
					return false;
				}
			}
			if ((this._flags & (Uri.Flags.SchemeNotCanonical | Uri.Flags.AuthorityFound)) == (Uri.Flags.SchemeNotCanonical | Uri.Flags.AuthorityFound))
			{
				num = this._syntax.SchemeName.Length;
				while (ptr3[(IntPtr)(num++) * 2] != ':')
				{
				}
				if (num + 1 >= this._string.Length || ptr3[num] != '/' || ptr3[num + 1] != '/')
				{
					return false;
				}
			}
			char* ptr2 = null;
			return true;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000C3F0 File Offset: 0x0000B5F0
		public unsafe static string UnescapeDataString(string stringToUnescape)
		{
			if (stringToUnescape == null)
			{
				throw new ArgumentNullException("stringToUnescape");
			}
			if (stringToUnescape.Length == 0)
			{
				return string.Empty;
			}
			int num = stringToUnescape.IndexOf('%');
			if (num == -1)
			{
				return stringToUnescape;
			}
			Span<char> initialBuffer = new Span<char>(stackalloc byte[(UIntPtr)512], 256);
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialBuffer);
			valueStringBuilder.EnsureCapacity(stringToUnescape.Length);
			valueStringBuilder.Append(stringToUnescape.AsSpan(0, num));
			UriHelper.UnescapeString(stringToUnescape, num, stringToUnescape.Length, ref valueStringBuilder, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.Unescape | UnescapeMode.UnescapeAll, null, false);
			return valueStringBuilder.ToString();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000C48E File Offset: 0x0000B68E
		public static string EscapeUriString(string stringToEscape)
		{
			return UriHelper.EscapeString(stringToEscape, false, UriHelper.UnreservedReservedTable, '\0', '\0');
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000C49E File Offset: 0x0000B69E
		public static string EscapeDataString(string stringToEscape)
		{
			return UriHelper.EscapeString(stringToEscape, false, UriHelper.UnreservedTable, '\0', '\0');
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000C4B0 File Offset: 0x0000B6B0
		internal unsafe string EscapeUnescapeIri(string input, int start, int end, UriComponents component)
		{
			char* ptr;
			if (input == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = input.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* pInput = ptr;
			return IriHelper.EscapeUnescapeIri(pInput, start, end, component);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000C4D8 File Offset: 0x0000B6D8
		private Uri(Uri.Flags flags, UriParser uriParser, string uri)
		{
			this._flags = flags;
			this._syntax = uriParser;
			this._string = uri;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000C4F8 File Offset: 0x0000B6F8
		internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e)
		{
			if (uriKind < UriKind.RelativeOrAbsolute || uriKind > UriKind.Relative)
			{
				throw new ArgumentException(SR.Format(SR.net_uri_InvalidUriKind, uriKind));
			}
			UriParser uriParser = null;
			Uri.Flags flags = Uri.Flags.Zero;
			ParsingError parsingError = Uri.ParseScheme(uriString, ref flags, ref uriParser);
			if (dontEscape)
			{
				flags |= Uri.Flags.UserEscaped;
			}
			if (parsingError == ParsingError.None)
			{
				Uri uri = new Uri(flags, uriParser, uriString);
				Uri result;
				try
				{
					uri.InitializeUri(parsingError, uriKind, out e);
					if (e == null)
					{
						result = uri;
					}
					else
					{
						result = null;
					}
				}
				catch (UriFormatException ex)
				{
					e = ex;
					result = null;
				}
				return result;
			}
			if (uriKind != UriKind.Absolute && parsingError <= ParsingError.EmptyUriString)
			{
				return new Uri(flags & Uri.Flags.UserEscaped, null, uriString);
			}
			return null;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000C59C File Offset: 0x0000B79C
		internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped)
		{
			string text;
			if (relativeUri != null)
			{
				if (relativeUri.IsAbsoluteUri)
				{
					return relativeUri;
				}
				text = relativeUri.OriginalString;
				userEscaped = relativeUri.UserEscaped;
			}
			else
			{
				text = string.Empty;
			}
			if (text.Length > 0 && (UriHelper.IsLWS(text[0]) || UriHelper.IsLWS(text[text.Length - 1])))
			{
				text = text.Trim(UriHelper.s_WSchars);
			}
			if (text.Length == 0)
			{
				newUriString = baseUri.GetParts(UriComponents.AbsoluteUri, baseUri.UserEscaped ? UriFormat.UriEscaped : UriFormat.SafeUnescaped);
				return null;
			}
			if (text[0] == '#' && !baseUri.IsImplicitFile && baseUri.Syntax.InFact(UriSyntaxFlags.MayHaveFragment))
			{
				newUriString = baseUri.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query, UriFormat.UriEscaped) + text;
				return null;
			}
			if (text[0] == '?' && !baseUri.IsImplicitFile && baseUri.Syntax.InFact(UriSyntaxFlags.MayHaveQuery))
			{
				newUriString = baseUri.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path, UriFormat.UriEscaped) + text;
				return null;
			}
			if (text.Length >= 3 && (text[1] == ':' || text[1] == '|') && UriHelper.IsAsciiLetter(text[0]) && (text[2] == '\\' || text[2] == '/'))
			{
				if (baseUri.IsImplicitFile)
				{
					newUriString = text;
					return null;
				}
				if (baseUri.Syntax.InFact(UriSyntaxFlags.AllowDOSPath))
				{
					string str;
					if (baseUri.InFact(Uri.Flags.AuthorityFound))
					{
						str = (baseUri.Syntax.InFact(UriSyntaxFlags.PathIsRooted) ? ":///" : "://");
					}
					else
					{
						str = (baseUri.Syntax.InFact(UriSyntaxFlags.PathIsRooted) ? ":/" : ":");
					}
					newUriString = baseUri.Scheme + str + text;
					return null;
				}
			}
			Uri.GetCombinedString(baseUri, text, userEscaped, ref newUriString);
			if (newUriString == baseUri._string)
			{
				return baseUri;
			}
			return null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C770 File Offset: 0x0000B970
		private string GetRelativeSerializationString(UriFormat format)
		{
			if (format == UriFormat.UriEscaped)
			{
				return UriHelper.EscapeString(this._string, true, UriHelper.UnreservedReservedTable, '\0', '\0');
			}
			if (format == UriFormat.Unescaped)
			{
				return Uri.UnescapeDataString(this._string);
			}
			if (format != UriFormat.SafeUnescaped)
			{
				throw new ArgumentOutOfRangeException("format");
			}
			if (this._string.Length == 0)
			{
				return string.Empty;
			}
			char[] array = new char[this._string.Length];
			int length = 0;
			array = UriHelper.UnescapeString(this._string, 0, this._string.Length, array, ref length, char.MaxValue, char.MaxValue, char.MaxValue, UnescapeMode.EscapeUnescape, null, false);
			return new string(array, 0, length);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000C810 File Offset: 0x0000BA10
		internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat)
		{
			if (uriComponents == UriComponents.Scheme)
			{
				return this._syntax.SchemeName;
			}
			if ((uriComponents & UriComponents.SerializationInfoString) != (UriComponents)0)
			{
				uriComponents |= UriComponents.AbsoluteUri;
			}
			this.EnsureParseRemaining();
			if ((uriComponents & UriComponents.NormalizedHost) != (UriComponents)0)
			{
				uriComponents |= UriComponents.Host;
			}
			if ((uriComponents & UriComponents.Host) != (UriComponents)0)
			{
				this.EnsureHostString(true);
			}
			if (uriComponents == UriComponents.Port || uriComponents == UriComponents.StrongPort)
			{
				if ((this._flags & Uri.Flags.NotDefaultPort) != Uri.Flags.Zero || (uriComponents == UriComponents.StrongPort && this._syntax.DefaultPort != -1))
				{
					return this._info.Offset.PortValue.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			}
			else
			{
				if ((uriComponents & UriComponents.StrongPort) != (UriComponents)0)
				{
					uriComponents |= UriComponents.Port;
				}
				if (uriComponents == UriComponents.Host && (uriFormat == UriFormat.UriEscaped || (this._flags & (Uri.Flags.HostNotCanonical | Uri.Flags.E_HostNotCanonical)) == Uri.Flags.Zero))
				{
					this.EnsureHostString(false);
					return this._info.Host;
				}
				if (uriFormat == UriFormat.UriEscaped)
				{
					return this.GetEscapedParts(uriComponents);
				}
				if (uriFormat - UriFormat.Unescaped > 1 && uriFormat != (UriFormat)32767)
				{
					throw new ArgumentOutOfRangeException("uriFormat");
				}
				return this.GetUnescapedParts(uriComponents, uriFormat);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000C915 File Offset: 0x0000BB15
		public bool IsBaseOf(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!this.IsAbsoluteUri)
			{
				return false;
			}
			if (this.Syntax.IsSimple)
			{
				return this.IsBaseOfHelper(uri);
			}
			return this.Syntax.InternalIsBaseOf(this, uri);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000C954 File Offset: 0x0000BB54
		internal unsafe bool IsBaseOfHelper(Uri uriLink)
		{
			if (!this.IsAbsoluteUri || this.UserDrivenParsing)
			{
				return false;
			}
			if (!uriLink.IsAbsoluteUri)
			{
				string uriString = null;
				bool dontEscape = false;
				uriLink = Uri.ResolveHelper(this, uriLink, ref uriString, ref dontEscape);
				if (uriLink == null)
				{
					UriFormatException ex = null;
					uriLink = Uri.CreateHelper(uriString, dontEscape, UriKind.Absolute, ref ex);
					if (ex != null)
					{
						return false;
					}
				}
			}
			if (this.Syntax.SchemeName != uriLink.Syntax.SchemeName)
			{
				return false;
			}
			string parts = this.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query, UriFormat.SafeUnescaped);
			string parts2 = uriLink.GetParts(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query, UriFormat.SafeUnescaped);
			char* ptr;
			if (parts == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = parts.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* selfPtr = ptr;
			char* ptr2;
			if (parts2 == null)
			{
				ptr2 = null;
			}
			else
			{
				fixed (char* pinnableReference2 = parts2.GetPinnableReference())
				{
					ptr2 = pinnableReference2;
				}
			}
			char* otherPtr = ptr2;
			return UriHelper.TestForSubPath(selfPtr, parts.Length, otherPtr, parts2.Length, this.IsUncOrDosPath || uriLink.IsUncOrDosPath);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000CA28 File Offset: 0x0000BC28
		private void CreateThisFromUri(Uri otherUri)
		{
			this._info = null;
			this._flags = otherUri._flags;
			if (this.InFact(Uri.Flags.MinimalUriInfoSet))
			{
				this._flags &= ~(Uri.Flags.SchemeNotCanonical | Uri.Flags.UserNotCanonical | Uri.Flags.HostNotCanonical | Uri.Flags.PortNotCanonical | Uri.Flags.PathNotCanonical | Uri.Flags.QueryNotCanonical | Uri.Flags.FragmentNotCanonical | Uri.Flags.E_UserNotCanonical | Uri.Flags.E_HostNotCanonical | Uri.Flags.E_PortNotCanonical | Uri.Flags.E_PathNotCanonical | Uri.Flags.E_QueryNotCanonical | Uri.Flags.E_FragmentNotCanonical | Uri.Flags.ShouldBeCompressed | Uri.Flags.FirstSlashAbsent | Uri.Flags.BackslashInPath | Uri.Flags.MinimalUriInfoSet | Uri.Flags.AllUriInfoSet);
				int num = (int)otherUri._info.Offset.Path;
				if (this.InFact(Uri.Flags.NotDefaultPort))
				{
					while (otherUri._string[num] != ':' && num > (int)otherUri._info.Offset.Host)
					{
						num--;
					}
					if (otherUri._string[num] != ':')
					{
						num = (int)otherUri._info.Offset.Path;
					}
				}
				this._flags |= (Uri.Flags)((long)num);
			}
			this._syntax = otherUri._syntax;
			this._string = otherUri._string;
			this._originalUnicodeString = otherUri._originalUnicodeString;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000CBED File Offset: 0x0000BDED
		[CompilerGenerated]
		internal static char <CheckSchemeSyntax>g__ToLowerCaseAscii|151_0(char c)
		{
			if (c - 'A' > '\u0019')
			{
				return c;
			}
			return c | ' ';
		}

		// Token: 0x04000016 RID: 22
		public static readonly string UriSchemeFile = UriParser.FileUri.SchemeName;

		// Token: 0x04000017 RID: 23
		public static readonly string UriSchemeFtp = UriParser.FtpUri.SchemeName;

		// Token: 0x04000018 RID: 24
		public static readonly string UriSchemeGopher = UriParser.GopherUri.SchemeName;

		// Token: 0x04000019 RID: 25
		public static readonly string UriSchemeHttp = UriParser.HttpUri.SchemeName;

		// Token: 0x0400001A RID: 26
		public static readonly string UriSchemeHttps = UriParser.HttpsUri.SchemeName;

		// Token: 0x0400001B RID: 27
		internal static readonly string UriSchemeWs = UriParser.WsUri.SchemeName;

		// Token: 0x0400001C RID: 28
		internal static readonly string UriSchemeWss = UriParser.WssUri.SchemeName;

		// Token: 0x0400001D RID: 29
		public static readonly string UriSchemeMailto = UriParser.MailToUri.SchemeName;

		// Token: 0x0400001E RID: 30
		public static readonly string UriSchemeNews = UriParser.NewsUri.SchemeName;

		// Token: 0x0400001F RID: 31
		public static readonly string UriSchemeNntp = UriParser.NntpUri.SchemeName;

		// Token: 0x04000020 RID: 32
		public static readonly string UriSchemeNetTcp = UriParser.NetTcpUri.SchemeName;

		// Token: 0x04000021 RID: 33
		public static readonly string UriSchemeNetPipe = UriParser.NetPipeUri.SchemeName;

		// Token: 0x04000022 RID: 34
		public static readonly string SchemeDelimiter = "://";

		// Token: 0x04000023 RID: 35
		private string _string;

		// Token: 0x04000024 RID: 36
		private string _originalUnicodeString;

		// Token: 0x04000025 RID: 37
		internal UriParser _syntax;

		// Token: 0x04000026 RID: 38
		internal Uri.Flags _flags;

		// Token: 0x04000027 RID: 39
		private Uri.UriInfo _info;

		// Token: 0x04000028 RID: 40
		private static readonly char[] s_pathDelims = new char[]
		{
			':',
			'\\',
			'/',
			'?',
			'#'
		};

		// Token: 0x02000011 RID: 17
		[Flags]
		internal enum Flags : ulong
		{
			// Token: 0x0400002A RID: 42
			Zero = 0UL,
			// Token: 0x0400002B RID: 43
			SchemeNotCanonical = 1UL,
			// Token: 0x0400002C RID: 44
			UserNotCanonical = 2UL,
			// Token: 0x0400002D RID: 45
			HostNotCanonical = 4UL,
			// Token: 0x0400002E RID: 46
			PortNotCanonical = 8UL,
			// Token: 0x0400002F RID: 47
			PathNotCanonical = 16UL,
			// Token: 0x04000030 RID: 48
			QueryNotCanonical = 32UL,
			// Token: 0x04000031 RID: 49
			FragmentNotCanonical = 64UL,
			// Token: 0x04000032 RID: 50
			CannotDisplayCanonical = 127UL,
			// Token: 0x04000033 RID: 51
			E_UserNotCanonical = 128UL,
			// Token: 0x04000034 RID: 52
			E_HostNotCanonical = 256UL,
			// Token: 0x04000035 RID: 53
			E_PortNotCanonical = 512UL,
			// Token: 0x04000036 RID: 54
			E_PathNotCanonical = 1024UL,
			// Token: 0x04000037 RID: 55
			E_QueryNotCanonical = 2048UL,
			// Token: 0x04000038 RID: 56
			E_FragmentNotCanonical = 4096UL,
			// Token: 0x04000039 RID: 57
			E_CannotDisplayCanonical = 8064UL,
			// Token: 0x0400003A RID: 58
			ShouldBeCompressed = 8192UL,
			// Token: 0x0400003B RID: 59
			FirstSlashAbsent = 16384UL,
			// Token: 0x0400003C RID: 60
			BackslashInPath = 32768UL,
			// Token: 0x0400003D RID: 61
			IndexMask = 65535UL,
			// Token: 0x0400003E RID: 62
			HostTypeMask = 458752UL,
			// Token: 0x0400003F RID: 63
			HostNotParsed = 0UL,
			// Token: 0x04000040 RID: 64
			IPv6HostType = 65536UL,
			// Token: 0x04000041 RID: 65
			IPv4HostType = 131072UL,
			// Token: 0x04000042 RID: 66
			DnsHostType = 196608UL,
			// Token: 0x04000043 RID: 67
			UncHostType = 262144UL,
			// Token: 0x04000044 RID: 68
			BasicHostType = 327680UL,
			// Token: 0x04000045 RID: 69
			UnusedHostType = 393216UL,
			// Token: 0x04000046 RID: 70
			UnknownHostType = 458752UL,
			// Token: 0x04000047 RID: 71
			UserEscaped = 524288UL,
			// Token: 0x04000048 RID: 72
			AuthorityFound = 1048576UL,
			// Token: 0x04000049 RID: 73
			HasUserInfo = 2097152UL,
			// Token: 0x0400004A RID: 74
			LoopbackHost = 4194304UL,
			// Token: 0x0400004B RID: 75
			NotDefaultPort = 8388608UL,
			// Token: 0x0400004C RID: 76
			UserDrivenParsing = 16777216UL,
			// Token: 0x0400004D RID: 77
			CanonicalDnsHost = 33554432UL,
			// Token: 0x0400004E RID: 78
			ErrorOrParsingRecursion = 67108864UL,
			// Token: 0x0400004F RID: 79
			DosPath = 134217728UL,
			// Token: 0x04000050 RID: 80
			UncPath = 268435456UL,
			// Token: 0x04000051 RID: 81
			ImplicitFile = 536870912UL,
			// Token: 0x04000052 RID: 82
			MinimalUriInfoSet = 1073741824UL,
			// Token: 0x04000053 RID: 83
			AllUriInfoSet = 2147483648UL,
			// Token: 0x04000054 RID: 84
			IdnHost = 4294967296UL,
			// Token: 0x04000055 RID: 85
			HasUnicode = 8589934592UL,
			// Token: 0x04000056 RID: 86
			HostUnicodeNormalized = 17179869184UL,
			// Token: 0x04000057 RID: 87
			RestUnicodeNormalized = 34359738368UL,
			// Token: 0x04000058 RID: 88
			UnicodeHost = 68719476736UL,
			// Token: 0x04000059 RID: 89
			IntranetUri = 137438953472UL,
			// Token: 0x0400005A RID: 90
			UserIriCanonical = 549755813888UL,
			// Token: 0x0400005B RID: 91
			PathIriCanonical = 1099511627776UL,
			// Token: 0x0400005C RID: 92
			QueryIriCanonical = 2199023255552UL,
			// Token: 0x0400005D RID: 93
			FragmentIriCanonical = 4398046511104UL,
			// Token: 0x0400005E RID: 94
			IriCanonical = 8246337208320UL,
			// Token: 0x0400005F RID: 95
			UnixPath = 17592186044416UL,
			// Token: 0x04000060 RID: 96
			CustomParser_ParseMinimalAlreadyCalled = 4611686018427387904UL,
			// Token: 0x04000061 RID: 97
			Debug_LeftConstructor = 9223372036854775808UL
		}

		// Token: 0x02000012 RID: 18
		private class UriInfo
		{
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000AD RID: 173 RVA: 0x0000CBFE File Offset: 0x0000BDFE
			public Uri.MoreInfo MoreInfo
			{
				get
				{
					if (this._moreInfo == null)
					{
						Interlocked.CompareExchange<Uri.MoreInfo>(ref this._moreInfo, new Uri.MoreInfo(), null);
					}
					return this._moreInfo;
				}
			}

			// Token: 0x04000062 RID: 98
			public Uri.Offset Offset;

			// Token: 0x04000063 RID: 99
			public string String;

			// Token: 0x04000064 RID: 100
			public string Host;

			// Token: 0x04000065 RID: 101
			public string IdnHost;

			// Token: 0x04000066 RID: 102
			public string PathAndQuery;

			// Token: 0x04000067 RID: 103
			public string ScopeId;

			// Token: 0x04000068 RID: 104
			private Uri.MoreInfo _moreInfo;
		}

		// Token: 0x02000013 RID: 19
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct Offset
		{
			// Token: 0x04000069 RID: 105
			public ushort Scheme;

			// Token: 0x0400006A RID: 106
			public ushort User;

			// Token: 0x0400006B RID: 107
			public ushort Host;

			// Token: 0x0400006C RID: 108
			public ushort PortValue;

			// Token: 0x0400006D RID: 109
			public ushort Path;

			// Token: 0x0400006E RID: 110
			public ushort Query;

			// Token: 0x0400006F RID: 111
			public ushort Fragment;

			// Token: 0x04000070 RID: 112
			public ushort End;
		}

		// Token: 0x02000014 RID: 20
		private class MoreInfo
		{
			// Token: 0x04000071 RID: 113
			public string Path;

			// Token: 0x04000072 RID: 114
			public string Query;

			// Token: 0x04000073 RID: 115
			public string Fragment;

			// Token: 0x04000074 RID: 116
			public string AbsoluteUri;

			// Token: 0x04000075 RID: 117
			public string RemoteUrl;
		}

		// Token: 0x02000015 RID: 21
		[Flags]
		private enum Check
		{
			// Token: 0x04000077 RID: 119
			None = 0,
			// Token: 0x04000078 RID: 120
			EscapedCanonical = 1,
			// Token: 0x04000079 RID: 121
			DisplayCanonical = 2,
			// Token: 0x0400007A RID: 122
			DotSlashAttn = 4,
			// Token: 0x0400007B RID: 123
			DotSlashEscaped = 128,
			// Token: 0x0400007C RID: 124
			BackslashInPath = 16,
			// Token: 0x0400007D RID: 125
			ReservedFound = 32,
			// Token: 0x0400007E RID: 126
			NotIriCanonical = 64,
			// Token: 0x0400007F RID: 127
			FoundNonAscii = 8
		}
	}
}
