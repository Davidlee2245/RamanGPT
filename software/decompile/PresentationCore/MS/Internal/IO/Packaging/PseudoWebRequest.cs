using System;
using System.IO;
using System.IO.Packaging;
using System.Net;
using System.Net.Cache;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x02000322 RID: 802
	internal class PseudoWebRequest : WebRequest
	{
		// Token: 0x06002173 RID: 8563 RVA: 0x000ECF76 File Offset: 0x000EB576
		internal PseudoWebRequest(Uri uri, Uri packageUri, Uri partUri, Package cacheEntry)
		{
			this._uri = uri;
			this._innerUri = packageUri;
			this._partName = partUri;
			this._cacheEntry = cacheEntry;
			this.SetDefaults();
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x00087AF7 File Offset: 0x000860F7
		public override Stream GetRequestStream()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000ECFA1 File Offset: 0x000EB5A1
		public override WebResponse GetResponse()
		{
			Invariant.Assert(false, "PackWebRequest must handle this method.");
			return null;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x000ECFA1 File Offset: 0x000EB5A1
		// (set) Token: 0x06002177 RID: 8567 RVA: 0x000ECFAF File Offset: 0x000EB5AF
		public override RequestCachePolicy CachePolicy
		{
			get
			{
				Invariant.Assert(false, "PackWebRequest must handle this method.");
				return null;
			}
			set
			{
				Invariant.Assert(false, "PackWebRequest must handle this method.");
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x000ECFBC File Offset: 0x000EB5BC
		// (set) Token: 0x06002179 RID: 8569 RVA: 0x000ECFC4 File Offset: 0x000EB5C4
		public override string ConnectionGroupName
		{
			get
			{
				return this._connectionGroupName;
			}
			set
			{
				this._connectionGroupName = value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x000ECFCD File Offset: 0x000EB5CD
		// (set) Token: 0x0600217B RID: 8571 RVA: 0x00087AF7 File Offset: 0x000860F7
		public override long ContentLength
		{
			get
			{
				return (long)this._contentLength;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x000ECFD6 File Offset: 0x000EB5D6
		// (set) Token: 0x0600217D RID: 8573 RVA: 0x000ECFDE File Offset: 0x000EB5DE
		public override string ContentType
		{
			get
			{
				return this._contentType;
			}
			set
			{
				this._contentType = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x000ECFE7 File Offset: 0x000EB5E7
		// (set) Token: 0x0600217F RID: 8575 RVA: 0x000ECFEF File Offset: 0x000EB5EF
		public override ICredentials Credentials
		{
			get
			{
				return this._credentials;
			}
			set
			{
				this._credentials = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x000ECFF8 File Offset: 0x000EB5F8
		// (set) Token: 0x06002181 RID: 8577 RVA: 0x000ED013 File Offset: 0x000EB613
		public override WebHeaderCollection Headers
		{
			get
			{
				if (this._headers == null)
				{
					this._headers = new WebHeaderCollection();
				}
				return this._headers;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._headers = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x000ED02A File Offset: 0x000EB62A
		// (set) Token: 0x06002183 RID: 8579 RVA: 0x000ED032 File Offset: 0x000EB632
		public override string Method
		{
			get
			{
				return this._method;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._method = value;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000ED049 File Offset: 0x000EB649
		// (set) Token: 0x06002185 RID: 8581 RVA: 0x000ED051 File Offset: 0x000EB651
		public override bool PreAuthenticate
		{
			get
			{
				return this._preAuthenticate;
			}
			set
			{
				this._preAuthenticate = value;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x000ED05A File Offset: 0x000EB65A
		// (set) Token: 0x06002187 RID: 8583 RVA: 0x000ED075 File Offset: 0x000EB675
		public override IWebProxy Proxy
		{
			get
			{
				if (this._proxy == null)
				{
					this._proxy = WebRequest.DefaultWebProxy;
				}
				return this._proxy;
			}
			set
			{
				this._proxy = value;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002188 RID: 8584 RVA: 0x000ED07E File Offset: 0x000EB67E
		// (set) Token: 0x06002189 RID: 8585 RVA: 0x000ED086 File Offset: 0x000EB686
		public override int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (value < 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._timeout = value;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x000ED0A2 File Offset: 0x000EB6A2
		// (set) Token: 0x0600218B RID: 8587 RVA: 0x000ED0BD File Offset: 0x000EB6BD
		public override bool UseDefaultCredentials
		{
			get
			{
				if (this.IsScheme(Uri.UriSchemeFtp))
				{
					throw new NotSupportedException();
				}
				return this._useDefaultCredentials;
			}
			set
			{
				if (this.IsScheme(Uri.UriSchemeFtp))
				{
					throw new NotSupportedException();
				}
				this._useDefaultCredentials = value;
			}
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000ED0D9 File Offset: 0x000EB6D9
		private bool IsScheme(string schemeName)
		{
			return string.CompareOrdinal(this._innerUri.Scheme, schemeName) == 0;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000ED0F0 File Offset: 0x000EB6F0
		private void SetDefaults()
		{
			this._connectionGroupName = string.Empty;
			this._contentType = null;
			this._credentials = null;
			this._headers = null;
			this._preAuthenticate = false;
			this._proxy = null;
			if (this.IsScheme(Uri.UriSchemeHttp))
			{
				this._timeout = 100000;
				this._method = "GET";
			}
			else
			{
				this._timeout = -1;
			}
			if (this.IsScheme(Uri.UriSchemeFtp))
			{
				this._method = "RETR";
			}
			this._useDefaultCredentials = false;
			this._contentLength = -1;
		}

		// Token: 0x040015DB RID: 5595
		private Uri _uri;

		// Token: 0x040015DC RID: 5596
		private Uri _innerUri;

		// Token: 0x040015DD RID: 5597
		private Uri _partName;

		// Token: 0x040015DE RID: 5598
		private Package _cacheEntry;

		// Token: 0x040015DF RID: 5599
		private string _connectionGroupName;

		// Token: 0x040015E0 RID: 5600
		private string _contentType;

		// Token: 0x040015E1 RID: 5601
		private int _contentLength;

		// Token: 0x040015E2 RID: 5602
		private string _method;

		// Token: 0x040015E3 RID: 5603
		private ICredentials _credentials;

		// Token: 0x040015E4 RID: 5604
		private WebHeaderCollection _headers;

		// Token: 0x040015E5 RID: 5605
		private bool _preAuthenticate;

		// Token: 0x040015E6 RID: 5606
		private IWebProxy _proxy;

		// Token: 0x040015E7 RID: 5607
		private int _timeout;

		// Token: 0x040015E8 RID: 5608
		private bool _useDefaultCredentials;
	}
}
