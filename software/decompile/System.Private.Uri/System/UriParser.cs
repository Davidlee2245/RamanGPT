using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using Internal.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200002A RID: 42
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class UriParser
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000E2BE File Offset: 0x0000D4BE
		internal string SchemeName
		{
			get
			{
				return this._scheme;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000E2C6 File Offset: 0x0000D4C6
		internal int DefaultPort
		{
			get
			{
				return this._port;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000E2CE File Offset: 0x0000D4CE
		protected UriParser() : this(UriSyntaxFlags.MayHavePath)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000E2D8 File Offset: 0x0000D4D8
		protected virtual UriParser OnNewUri()
		{
			return this;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000B991 File Offset: 0x0000AB91
		protected virtual void OnRegister(string schemeName, int defaultPort)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000E2DC File Offset: 0x0000D4DC
		protected virtual void InitializeAndValidate(Uri uri, [Nullable(2)] out UriFormatException parsingError)
		{
			if (uri._syntax == null)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			if (uri._syntax != this)
			{
				throw new InvalidOperationException(SR.Format(SR.net_uri_UserDrivenParsing, uri._syntax.GetType()));
			}
			ulong num = Interlocked.Or(Unsafe.As<Uri.Flags, ulong>(ref uri._flags), 4611686018427387904UL);
			if ((num & 4611686018427387904UL) != 0UL)
			{
				throw new InvalidOperationException(SR.net_uri_InitializeCalledAlreadyOrTooLate);
			}
			parsingError = uri.ParseMinimal();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000E35C File Offset: 0x0000D55C
		[NullableContext(2)]
		protected virtual string Resolve([Nullable(1)] Uri baseUri, Uri relativeUri, out UriFormatException parsingError)
		{
			if (baseUri.UserDrivenParsing)
			{
				throw new InvalidOperationException(SR.Format(SR.net_uri_UserDrivenParsing, base.GetType()));
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			string result = null;
			bool flag = false;
			parsingError = null;
			Uri uri = Uri.ResolveHelper(baseUri, relativeUri, ref result, ref flag);
			if (uri != null)
			{
				return uri.OriginalString;
			}
			return result;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000E3BE File Offset: 0x0000D5BE
		protected virtual bool IsBaseOf(Uri baseUri, Uri relativeUri)
		{
			return baseUri.IsBaseOfHelper(relativeUri);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000E3C8 File Offset: 0x0000D5C8
		protected virtual string GetComponents(Uri uri, UriComponents components, UriFormat format)
		{
			if ((components & UriComponents.SerializationInfoString) != (UriComponents)0 && components != UriComponents.SerializationInfoString)
			{
				throw new ArgumentOutOfRangeException("components", components, SR.net_uri_NotJustSerialization);
			}
			if ((format & (UriFormat)(-4)) != (UriFormat)0)
			{
				throw new ArgumentOutOfRangeException("format");
			}
			if (uri.UserDrivenParsing)
			{
				throw new InvalidOperationException(SR.Format(SR.net_uri_UserDrivenParsing, base.GetType()));
			}
			if (!uri.IsAbsoluteUri)
			{
				throw new InvalidOperationException(SR.net_uri_NotAbsolute);
			}
			return uri.GetComponentsHelper(components, format);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000E446 File Offset: 0x0000D646
		protected virtual bool IsWellFormedOriginalString(Uri uri)
		{
			return uri.InternalIsWellFormedOriginalString();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000E450 File Offset: 0x0000D650
		public static void Register(UriParser uriParser, string schemeName, int defaultPort)
		{
			if (uriParser == null)
			{
				throw new ArgumentNullException("uriParser");
			}
			if (schemeName == null)
			{
				throw new ArgumentNullException("schemeName");
			}
			if (schemeName.Length == 1)
			{
				throw new ArgumentOutOfRangeException("schemeName");
			}
			if (!Uri.CheckSchemeName(schemeName))
			{
				throw new ArgumentOutOfRangeException("schemeName");
			}
			if ((defaultPort >= 65535 || defaultPort < 0) && defaultPort != -1)
			{
				throw new ArgumentOutOfRangeException("defaultPort");
			}
			schemeName = schemeName.ToLowerInvariant();
			UriParser.FetchSyntax(uriParser, schemeName, defaultPort);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000E4CC File Offset: 0x0000D6CC
		public static bool IsKnownScheme(string schemeName)
		{
			if (schemeName == null)
			{
				throw new ArgumentNullException("schemeName");
			}
			if (!Uri.CheckSchemeName(schemeName))
			{
				throw new ArgumentOutOfRangeException("schemeName");
			}
			UriParser syntax = UriParser.GetSyntax(schemeName.ToLowerInvariant());
			return syntax != null && syntax.NotAny(UriSyntaxFlags.V1_UnknownUri);
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000E516 File Offset: 0x0000D716
		internal UriSyntaxFlags Flags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000E51E File Offset: 0x0000D71E
		internal bool NotAny(UriSyntaxFlags flags)
		{
			return this.IsFullMatch(flags, UriSyntaxFlags.None);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000E528 File Offset: 0x0000D728
		internal bool InFact(UriSyntaxFlags flags)
		{
			return !this.IsFullMatch(flags, UriSyntaxFlags.None);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000E535 File Offset: 0x0000D735
		internal bool IsAllSet(UriSyntaxFlags flags)
		{
			return this.IsFullMatch(flags, flags);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000E53F File Offset: 0x0000D73F
		private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected)
		{
			return (this._flags & flags) == expected;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000E54C File Offset: 0x0000D74C
		internal UriParser(UriSyntaxFlags flags)
		{
			this._flags = flags;
			this._scheme = string.Empty;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000E568 File Offset: 0x0000D768
		private static void FetchSyntax(UriParser syntax, string lwrCaseSchemeName, int defaultPort)
		{
			if (syntax.SchemeName.Length != 0)
			{
				throw new InvalidOperationException(SR.Format(SR.net_uri_NeedFreshParser, syntax.SchemeName));
			}
			Hashtable obj = UriParser.s_table;
			lock (obj)
			{
				syntax._flags &= ~UriSyntaxFlags.V1_UnknownUri;
				UriParser uriParser = (UriParser)UriParser.s_table[lwrCaseSchemeName];
				if (uriParser != null)
				{
					throw new InvalidOperationException(SR.Format(SR.net_uri_AlreadyRegistered, uriParser.SchemeName));
				}
				uriParser = (UriParser)UriParser.s_tempTable[syntax.SchemeName];
				if (uriParser != null)
				{
					lwrCaseSchemeName = uriParser._scheme;
					UriParser.s_tempTable.Remove(lwrCaseSchemeName);
				}
				syntax.OnRegister(lwrCaseSchemeName, defaultPort);
				syntax._scheme = lwrCaseSchemeName;
				syntax.CheckSetIsSimpleFlag();
				syntax._port = defaultPort;
				UriParser.s_table[syntax.SchemeName] = syntax;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000E65C File Offset: 0x0000D85C
		internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme)
		{
			UriParser uriParser = (UriParser)UriParser.s_table[lwrCaseScheme];
			if (uriParser != null)
			{
				return uriParser;
			}
			uriParser = (UriParser)UriParser.s_tempTable[lwrCaseScheme];
			if (uriParser != null)
			{
				return uriParser;
			}
			Hashtable obj = UriParser.s_table;
			UriParser result;
			lock (obj)
			{
				if (UriParser.s_tempTable.Count >= 512)
				{
					UriParser.s_tempTable = new Hashtable(25);
				}
				uriParser = new UriParser.BuiltInUriParser(lwrCaseScheme, -1, UriSyntaxFlags.OptionalAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.V1_UnknownUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);
				UriParser.s_tempTable[lwrCaseScheme] = uriParser;
				result = uriParser;
			}
			return result;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000E6FC File Offset: 0x0000D8FC
		internal static UriParser GetSyntax(string lwrCaseScheme)
		{
			return (UriParser)(UriParser.s_table[lwrCaseScheme] ?? UriParser.s_tempTable[lwrCaseScheme]);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000E71D File Offset: 0x0000D91D
		internal bool IsSimple
		{
			get
			{
				return this.InFact(UriSyntaxFlags.SimpleUserSyntax);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000E72C File Offset: 0x0000D92C
		internal void CheckSetIsSimpleFlag()
		{
			Type type = base.GetType();
			if (type == typeof(GenericUriParser) || type == typeof(HttpStyleUriParser) || type == typeof(FtpStyleUriParser) || type == typeof(FileStyleUriParser) || type == typeof(NewsStyleUriParser) || type == typeof(GopherStyleUriParser) || type == typeof(NetPipeStyleUriParser) || type == typeof(NetTcpStyleUriParser) || type == typeof(LdapStyleUriParser))
			{
				this._flags |= UriSyntaxFlags.SimpleUserSyntax;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000E7F8 File Offset: 0x0000D9F8
		internal UriParser InternalOnNewUri()
		{
			UriParser uriParser = this.OnNewUri();
			if (this != uriParser)
			{
				uriParser._scheme = this._scheme;
				uriParser._port = this._port;
				uriParser._flags = this._flags;
			}
			return uriParser;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000E835 File Offset: 0x0000DA35
		internal void InternalValidate(Uri thisUri, out UriFormatException parsingError)
		{
			this.InitializeAndValidate(thisUri, out parsingError);
			Interlocked.Or(Unsafe.As<Uri.Flags, ulong>(ref thisUri._flags), 4611686018427387904UL);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000E859 File Offset: 0x0000DA59
		internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError)
		{
			return this.Resolve(thisBaseUri, uriLink, out parsingError);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000E864 File Offset: 0x0000DA64
		internal bool InternalIsBaseOf(Uri thisBaseUri, Uri uriLink)
		{
			return this.IsBaseOf(thisBaseUri, uriLink);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000E86E File Offset: 0x0000DA6E
		internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat)
		{
			return this.GetComponents(thisUri, uriComponents, uriFormat);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000E879 File Offset: 0x0000DA79
		internal bool InternalIsWellFormedOriginalString(Uri thisUri)
		{
			return this.IsWellFormedOriginalString(thisUri);
		}

		// Token: 0x040000CE RID: 206
		internal static readonly UriParser HttpUri = new UriParser.BuiltInUriParser("http", 80, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000CF RID: 207
		internal static readonly UriParser HttpsUri = new UriParser.BuiltInUriParser("https", 443, UriParser.HttpUri._flags);

		// Token: 0x040000D0 RID: 208
		internal static readonly UriParser WsUri = new UriParser.BuiltInUriParser("ws", 80, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D1 RID: 209
		internal static readonly UriParser WssUri = new UriParser.BuiltInUriParser("wss", 443, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D2 RID: 210
		internal static readonly UriParser FtpUri = new UriParser.BuiltInUriParser("ftp", 21, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D3 RID: 211
		internal static readonly UriParser FileUri = new UriParser.BuiltInUriParser("file", -1, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.FileLikeUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D4 RID: 212
		internal static readonly UriParser UnixFileUri = new UriParser.BuiltInUriParser("file", -1, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.FileLikeUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D5 RID: 213
		internal static readonly UriParser GopherUri = new UriParser.BuiltInUriParser("gopher", 70, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D6 RID: 214
		internal static readonly UriParser NntpUri = new UriParser.BuiltInUriParser("nntp", 119, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D7 RID: 215
		internal static readonly UriParser NewsUri = new UriParser.BuiltInUriParser("news", -1, UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D8 RID: 216
		internal static readonly UriParser MailToUri = new UriParser.BuiltInUriParser("mailto", 25, UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.MailToLikeUri | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000D9 RID: 217
		internal static readonly UriParser UuidUri = new UriParser.BuiltInUriParser("uuid", -1, UriParser.NewsUri._flags);

		// Token: 0x040000DA RID: 218
		internal static readonly UriParser TelnetUri = new UriParser.BuiltInUriParser("telnet", 23, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000DB RID: 219
		internal static readonly UriParser LdapUri = new UriParser.BuiltInUriParser("ldap", 389, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000DC RID: 220
		internal static readonly UriParser NetTcpUri = new UriParser.BuiltInUriParser("net.tcp", 808, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000DD RID: 221
		internal static readonly UriParser NetPipeUri = new UriParser.BuiltInUriParser("net.pipe", -1, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000DE RID: 222
		internal static readonly UriParser VsMacrosUri = new UriParser.BuiltInUriParser("vsmacros", -1, UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.FileLikeUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing);

		// Token: 0x040000DF RID: 223
		private static readonly Hashtable s_table = new Hashtable(16)
		{
			{
				UriParser.HttpUri.SchemeName,
				UriParser.HttpUri
			},
			{
				UriParser.HttpsUri.SchemeName,
				UriParser.HttpsUri
			},
			{
				UriParser.WsUri.SchemeName,
				UriParser.WsUri
			},
			{
				UriParser.WssUri.SchemeName,
				UriParser.WssUri
			},
			{
				UriParser.FtpUri.SchemeName,
				UriParser.FtpUri
			},
			{
				UriParser.FileUri.SchemeName,
				UriParser.FileUri
			},
			{
				UriParser.GopherUri.SchemeName,
				UriParser.GopherUri
			},
			{
				UriParser.NntpUri.SchemeName,
				UriParser.NntpUri
			},
			{
				UriParser.NewsUri.SchemeName,
				UriParser.NewsUri
			},
			{
				UriParser.MailToUri.SchemeName,
				UriParser.MailToUri
			},
			{
				UriParser.UuidUri.SchemeName,
				UriParser.UuidUri
			},
			{
				UriParser.TelnetUri.SchemeName,
				UriParser.TelnetUri
			},
			{
				UriParser.LdapUri.SchemeName,
				UriParser.LdapUri
			},
			{
				UriParser.NetTcpUri.SchemeName,
				UriParser.NetTcpUri
			},
			{
				UriParser.NetPipeUri.SchemeName,
				UriParser.NetPipeUri
			},
			{
				UriParser.VsMacrosUri.SchemeName,
				UriParser.VsMacrosUri
			}
		};

		// Token: 0x040000E0 RID: 224
		private static Hashtable s_tempTable = new Hashtable(25);

		// Token: 0x040000E1 RID: 225
		private UriSyntaxFlags _flags;

		// Token: 0x040000E2 RID: 226
		private int _port;

		// Token: 0x040000E3 RID: 227
		private string _scheme;

		// Token: 0x0200002B RID: 43
		private class BuiltInUriParser : UriParser
		{
			// Token: 0x06000117 RID: 279 RVA: 0x0000EB7F File Offset: 0x0000DD7F
			internal BuiltInUriParser(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags) : base(syntaxFlags | UriSyntaxFlags.SimpleUserSyntax | UriSyntaxFlags.BuiltInSyntax)
			{
				this._scheme = lwrCaseScheme;
				this._port = defaultPort;
			}
		}
	}
}
