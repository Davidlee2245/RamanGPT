using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000017 RID: 23
	[Nullable(0)]
	[NullableContext(1)]
	public class UriBuilder
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x0000CC78 File Offset: 0x0000BE78
		public UriBuilder()
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000CCF4 File Offset: 0x0000BEF4
		public UriBuilder(string uri)
		{
			Uri uri2 = new Uri(uri, UriKind.RelativeOrAbsolute);
			if (uri2.IsAbsoluteUri)
			{
				this.Init(uri2);
				return;
			}
			uri = Uri.UriSchemeHttp + Uri.SchemeDelimiter + uri;
			this.Init(new Uri(uri));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000CDA4 File Offset: 0x0000BFA4
		public UriBuilder(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.Init(uri);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000CE34 File Offset: 0x0000C034
		private void Init(Uri uri)
		{
			this._fragment = uri.Fragment;
			this._query = uri.Query;
			this._host = uri.Host;
			this._path = uri.AbsolutePath;
			this._port = uri.Port;
			this._scheme = uri.Scheme;
			this._schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (!string.IsNullOrEmpty(userInfo))
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this._password = userInfo.Substring(num + 1);
					this._username = userInfo.Substring(0, num);
				}
				else
				{
					this._username = userInfo;
				}
			}
			this.SetFieldsFromUri(uri);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000CEEC File Offset: 0x0000C0EC
		[NullableContext(2)]
		public UriBuilder(string schemeName, string hostName)
		{
			this.Scheme = schemeName;
			this.Host = hostName;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000CF73 File Offset: 0x0000C173
		[NullableContext(2)]
		public UriBuilder(string scheme, string host, int portNumber) : this(scheme, host)
		{
			this.Port = portNumber;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000CF84 File Offset: 0x0000C184
		[NullableContext(2)]
		public UriBuilder(string scheme, string host, int port, string pathValue) : this(scheme, host, port)
		{
			this.Path = pathValue;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000CF98 File Offset: 0x0000C198
		[NullableContext(2)]
		public UriBuilder(string scheme, string host, int port, string path, string extraValue) : this(scheme, host, port, path)
		{
			try
			{
				this.Extra = extraValue;
			}
			catch (Exception ex)
			{
				if (ex is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException(SR.Argument_ExtraNotValid, "extraValue");
			}
		}

		// Token: 0x17000025 RID: 37
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000CFE8 File Offset: 0x0000C1E8
		[Nullable(2)]
		private string Extra
		{
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length <= 0)
				{
					this.Fragment = string.Empty;
					this.Query = string.Empty;
					return;
				}
				if (value[0] == '#')
				{
					this.Fragment = value.Substring(1);
					return;
				}
				if (value[0] == '?')
				{
					int num = value.IndexOf('#');
					if (num == -1)
					{
						num = value.Length;
					}
					else
					{
						this.Fragment = value.Substring(num + 1);
					}
					this.Query = value.Substring(1, num - 1);
					return;
				}
				throw new ArgumentException(SR.Argument_ExtraNotValid, "value");
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000D088 File Offset: 0x0000C288
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000D090 File Offset: 0x0000C290
		public string Fragment
		{
			get
			{
				return this._fragment;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0 && value[0] != '#')
				{
					value = "#" + value;
				}
				this._fragment = value;
				this._changed = true;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000D0CB File Offset: 0x0000C2CB
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000D0D4 File Offset: 0x0000C2D4
		public string Host
		{
			get
			{
				return this._host;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._host = value;
				if (this._host.Contains(':') && this._host[0] != '[')
				{
					this._host = "[" + this._host + "]";
				}
				this._changed = true;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000D133 File Offset: 0x0000C333
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000D13B File Offset: 0x0000C33B
		public string Password
		{
			get
			{
				return this._password;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._password = value;
				this._changed = true;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000D155 File Offset: 0x0000C355
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000D15D File Offset: 0x0000C35D
		public string Path
		{
			get
			{
				return this._path;
			}
			[param: AllowNull]
			set
			{
				this._path = (string.IsNullOrEmpty(value) ? "/" : Uri.InternalEscapeString(value.Replace('\\', '/')));
				this._changed = true;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000D18A File Offset: 0x0000C38A
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000D192 File Offset: 0x0000C392
		public int Port
		{
			get
			{
				return this._port;
			}
			set
			{
				if (value < -1 || value > 65535)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._port = value;
				this._changed = true;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000D1B9 File Offset: 0x0000C3B9
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000D1C1 File Offset: 0x0000C3C1
		public string Query
		{
			get
			{
				return this._query;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0 && value[0] != '?')
				{
					value = "?" + value;
				}
				this._query = value;
				this._changed = true;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000D1FC File Offset: 0x0000C3FC
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000D204 File Offset: 0x0000C404
		public string Scheme
		{
			get
			{
				return this._scheme;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				int num = value.IndexOf(':');
				if (num != -1)
				{
					value = value.Substring(0, num);
				}
				if (value.Length != 0)
				{
					if (!Uri.CheckSchemeName(value))
					{
						throw new ArgumentException(SR.net_uri_BadScheme, "value");
					}
					value = value.ToLowerInvariant();
				}
				this._scheme = value;
				this._changed = true;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000D268 File Offset: 0x0000C468
		public Uri Uri
		{
			get
			{
				if (this._changed)
				{
					this._uri = new Uri(this.ToString());
					this.SetFieldsFromUri(this._uri);
					this._changed = false;
				}
				return this._uri;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000D29C File Offset: 0x0000C49C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x0000D2A4 File Offset: 0x0000C4A4
		public string UserName
		{
			get
			{
				return this._username;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._username = value;
				this._changed = true;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000D2BE File Offset: 0x0000C4BE
		[NullableContext(2)]
		public override bool Equals(object rparam)
		{
			return rparam != null && this.Uri.Equals(rparam.ToString());
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000D2D6 File Offset: 0x0000C4D6
		public override int GetHashCode()
		{
			return this.Uri.GetHashCode();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000D2E4 File Offset: 0x0000C4E4
		private void SetFieldsFromUri(Uri uri)
		{
			this._fragment = uri.Fragment;
			this._query = uri.Query;
			this._host = uri.Host;
			this._path = uri.AbsolutePath;
			this._port = uri.Port;
			this._scheme = uri.Scheme;
			this._schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (userInfo.Length > 0)
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this._password = userInfo.Substring(num + 1);
					this._username = userInfo.Substring(0, num);
					return;
				}
				this._username = userInfo;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000D398 File Offset: 0x0000C598
		public override string ToString()
		{
			if (this._username.Length == 0 && this._password.Length > 0)
			{
				throw new UriFormatException(SR.net_uri_BadUserPassword);
			}
			if (this._scheme.Length != 0)
			{
				UriParser syntax = UriParser.GetSyntax(this._scheme);
				if (syntax != null)
				{
					this._schemeDelimiter = ((syntax.InFact(UriSyntaxFlags.MustHaveAuthority) || (this._host.Length != 0 && syntax.NotAny(UriSyntaxFlags.MailToLikeUri) && syntax.InFact(UriSyntaxFlags.OptionalAuthority))) ? Uri.SchemeDelimiter : ":");
				}
				else
				{
					this._schemeDelimiter = ((this._host.Length != 0) ? Uri.SchemeDelimiter : ":");
				}
			}
			string text = (this._scheme.Length != 0) ? (this._scheme + this._schemeDelimiter) : string.Empty;
			return string.Concat(new string[]
			{
				text,
				this._username,
				(this._password.Length > 0) ? (":" + this._password) : string.Empty,
				(this._username.Length > 0) ? "@" : string.Empty,
				this._host,
				(this._port != -1 && this._host.Length > 0) ? (":" + this._port.ToString()) : string.Empty,
				(this._host.Length > 0 && this._path.Length != 0 && this._path[0] != '/') ? "/" : string.Empty,
				this._path,
				this._query,
				this._fragment
			});
		}

		// Token: 0x04000083 RID: 131
		private bool _changed = true;

		// Token: 0x04000084 RID: 132
		private string _fragment = string.Empty;

		// Token: 0x04000085 RID: 133
		private string _host = "localhost";

		// Token: 0x04000086 RID: 134
		private string _password = string.Empty;

		// Token: 0x04000087 RID: 135
		private string _path = "/";

		// Token: 0x04000088 RID: 136
		private int _port = -1;

		// Token: 0x04000089 RID: 137
		private string _query = string.Empty;

		// Token: 0x0400008A RID: 138
		private string _scheme = "http";

		// Token: 0x0400008B RID: 139
		private string _schemeDelimiter = Uri.SchemeDelimiter;

		// Token: 0x0400008C RID: 140
		private Uri _uri;

		// Token: 0x0400008D RID: 141
		private string _username = string.Empty;
	}
}
