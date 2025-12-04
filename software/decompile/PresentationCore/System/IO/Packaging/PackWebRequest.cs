using System;
using System.Net;
using System.Net.Cache;
using System.Windows.Navigation;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.PresentationCore;

namespace System.IO.Packaging
{
	// Token: 0x02000399 RID: 921
	public sealed class PackWebRequest : WebRequest
	{
		// Token: 0x06002618 RID: 9752 RVA: 0x00109FDC File Offset: 0x001085DC
		internal PackWebRequest(Uri uri, Uri packageUri, Uri partUri) : this(uri, packageUri, partUri, null, false, false)
		{
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00109FEA File Offset: 0x001085EA
		internal PackWebRequest(Uri uri, Uri packageUri, Uri partUri, Package cacheEntry, bool respectCachePolicy, bool cachedPackageIsThreadSafe)
		{
			this._uri = uri;
			this._innerUri = packageUri;
			this._partName = partUri;
			this._cacheEntry = cacheEntry;
			this._respectCachePolicy = respectCachePolicy;
			this._cachedPackageIsThreadSafe = cachedPackageIsThreadSafe;
			this._cachePolicy = PackWebRequest._defaultCachePolicy;
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00087AF7 File Offset: 0x000860F7
		public override Stream GetRequestStream()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x0010A02C File Offset: 0x0010862C
		public override WebResponse GetResponse()
		{
			bool flag = this.IsCachedPackage;
			if (!flag || (flag && this._respectCachePolicy))
			{
				RequestCacheLevel level = this._cachePolicy.Level;
				if (level == RequestCacheLevel.Default)
				{
					level = PackWebRequest._defaultCachePolicy.Level;
				}
				switch (level)
				{
				case RequestCacheLevel.BypassCache:
					flag = false;
					break;
				case RequestCacheLevel.CacheOnly:
					if (!flag)
					{
						throw new WebException(SR.Get("ResourceNotFoundUnderCacheOnlyPolicy"));
					}
					break;
				case RequestCacheLevel.CacheIfAvailable:
					break;
				default:
					throw new WebException(SR.Get("PackWebRequestCachePolicyIllegal"));
				}
			}
			if (flag)
			{
				return new PackWebResponse(this._uri, this._innerUri, this._partName, this._cacheEntry, this._cachedPackageIsThreadSafe);
			}
			WebRequest request = this.GetRequest(false);
			if (this._webRequest == null || this._webRequest is PseudoWebRequest)
			{
				throw new InvalidOperationException(SR.Get("SchemaInvalidForTransport"));
			}
			return new PackWebResponse(this._uri, this._innerUri, this._partName, request);
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x0010A111 File Offset: 0x00108711
		// (set) Token: 0x0600261D RID: 9757 RVA: 0x0010A11C File Offset: 0x0010871C
		public override RequestCachePolicy CachePolicy
		{
			get
			{
				return this._cachePolicy;
			}
			set
			{
				if (value == null)
				{
					this._cachePolicy = PackWebRequest._defaultCachePolicy;
					return;
				}
				switch (value.Level)
				{
				case RequestCacheLevel.BypassCache:
				case RequestCacheLevel.CacheOnly:
				case RequestCacheLevel.CacheIfAvailable:
					this._cachePolicy = value;
					return;
				default:
					throw new WebException(SR.Get("PackWebRequestCachePolicyIllegal"));
				}
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x0010A16A File Offset: 0x0010876A
		// (set) Token: 0x0600261F RID: 9759 RVA: 0x0010A177 File Offset: 0x00108777
		public override string ConnectionGroupName
		{
			get
			{
				return this.GetRequest().ConnectionGroupName;
			}
			set
			{
				this.GetRequest().ConnectionGroupName = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x0010A185 File Offset: 0x00108785
		// (set) Token: 0x06002621 RID: 9761 RVA: 0x00087AF7 File Offset: 0x000860F7
		public override long ContentLength
		{
			get
			{
				return this.GetRequest().ContentLength;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002622 RID: 9762 RVA: 0x0010A194 File Offset: 0x00108794
		// (set) Token: 0x06002623 RID: 9763 RVA: 0x0010A1BD File Offset: 0x001087BD
		public override string ContentType
		{
			get
			{
				string contentType = this.GetRequest().ContentType;
				if (contentType == null)
				{
					return contentType;
				}
				return new ContentType(contentType).ToString();
			}
			set
			{
				this.GetRequest().ContentType = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x0010A1CB File Offset: 0x001087CB
		// (set) Token: 0x06002625 RID: 9765 RVA: 0x0010A1D8 File Offset: 0x001087D8
		public override ICredentials Credentials
		{
			get
			{
				return this.GetRequest().Credentials;
			}
			set
			{
				this.GetRequest().Credentials = value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x0010A1E6 File Offset: 0x001087E6
		// (set) Token: 0x06002627 RID: 9767 RVA: 0x0010A1F3 File Offset: 0x001087F3
		public override WebHeaderCollection Headers
		{
			get
			{
				return this.GetRequest().Headers;
			}
			set
			{
				this.GetRequest().Headers = value;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x0010A201 File Offset: 0x00108801
		// (set) Token: 0x06002629 RID: 9769 RVA: 0x0010A20E File Offset: 0x0010880E
		public override string Method
		{
			get
			{
				return this.GetRequest().Method;
			}
			set
			{
				this.GetRequest().Method = value;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x0010A21C File Offset: 0x0010881C
		// (set) Token: 0x0600262B RID: 9771 RVA: 0x0010A229 File Offset: 0x00108829
		public override bool PreAuthenticate
		{
			get
			{
				return this.GetRequest().PreAuthenticate;
			}
			set
			{
				this.GetRequest().PreAuthenticate = value;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x0010A237 File Offset: 0x00108837
		// (set) Token: 0x0600262D RID: 9773 RVA: 0x0010A244 File Offset: 0x00108844
		public override IWebProxy Proxy
		{
			get
			{
				return this.GetRequest().Proxy;
			}
			set
			{
				this.GetRequest().Proxy = value;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x0010A252 File Offset: 0x00108852
		public override Uri RequestUri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x0010A25A File Offset: 0x0010885A
		// (set) Token: 0x06002630 RID: 9776 RVA: 0x0010A267 File Offset: 0x00108867
		public override int Timeout
		{
			get
			{
				return this.GetRequest().Timeout;
			}
			set
			{
				if (value < 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.GetRequest().Timeout = value;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0010A288 File Offset: 0x00108888
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x0010A295 File Offset: 0x00108895
		public override bool UseDefaultCredentials
		{
			get
			{
				return this.GetRequest().UseDefaultCredentials;
			}
			set
			{
				this.GetRequest().UseDefaultCredentials = value;
			}
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x0010A2A4 File Offset: 0x001088A4
		public WebRequest GetInnerRequest()
		{
			WebRequest request = this.GetRequest(false);
			if (request == null || request is PseudoWebRequest)
			{
				return null;
			}
			return request;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x0010A2C7 File Offset: 0x001088C7
		private WebRequest GetRequest()
		{
			return this.GetRequest(true);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x0010A2D0 File Offset: 0x001088D0
		private WebRequest GetRequest(bool allowPseudoRequest)
		{
			if (this._webRequest == null)
			{
				if (!this.IsPreloadedPackage)
				{
					try
					{
						this._webRequest = WpfWebRequestHelper.CreateRequest(this._innerUri);
						FtpWebRequest ftpWebRequest = this._webRequest as FtpWebRequest;
						if (ftpWebRequest != null)
						{
							ftpWebRequest.UsePassive = false;
						}
					}
					catch (NotSupportedException)
					{
						if (!this.IsCachedPackage)
						{
							throw;
						}
					}
				}
				if (this._webRequest == null && allowPseudoRequest)
				{
					this._webRequest = new PseudoWebRequest(this._uri, this._innerUri, this._partName, this._cacheEntry);
				}
			}
			return this._webRequest;
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x0010A36C File Offset: 0x0010896C
		private bool IsCachedPackage
		{
			get
			{
				return this._cacheEntry != null;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x0010A377 File Offset: 0x00108977
		private bool IsPreloadedPackage
		{
			get
			{
				return this._cacheEntry != null && !this._respectCachePolicy;
			}
		}

		// Token: 0x04001BD2 RID: 7122
		private Uri _uri;

		// Token: 0x04001BD3 RID: 7123
		private Uri _innerUri;

		// Token: 0x04001BD4 RID: 7124
		private Uri _partName;

		// Token: 0x04001BD5 RID: 7125
		private WebRequest _webRequest;

		// Token: 0x04001BD6 RID: 7126
		private Package _cacheEntry;

		// Token: 0x04001BD7 RID: 7127
		private bool _respectCachePolicy;

		// Token: 0x04001BD8 RID: 7128
		private bool _cachedPackageIsThreadSafe;

		// Token: 0x04001BD9 RID: 7129
		private RequestCachePolicy _cachePolicy;

		// Token: 0x04001BDA RID: 7130
		private static RequestCachePolicy _defaultCachePolicy = new RequestCachePolicy(RequestCacheLevel.CacheIfAvailable);

		// Token: 0x04001BDB RID: 7131
		private static Uri _siteOfOriginUri = PackUriHelper.GetPackageUri(BaseUriHelper.SiteOfOriginBaseUri);

		// Token: 0x04001BDC RID: 7132
		private static Uri _appBaseUri = PackUriHelper.GetPackageUri(BaseUriHelper.PackAppBaseUri);
	}
}
