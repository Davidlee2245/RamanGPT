using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x0200010B RID: 267
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlUrlResolver : XmlResolver
	{
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0009F43E File Offset: 0x0009E03E
		[Nullable(1)]
		private static XmlDownloadManager DownloadManager
		{
			get
			{
				XmlDownloadManager result;
				if ((result = XmlUrlResolver.s_downloadManager) == null)
				{
					result = (Interlocked.CompareExchange<XmlDownloadManager>(ref XmlUrlResolver.s_downloadManager, new XmlDownloadManager(), null) ?? XmlUrlResolver.s_downloadManager);
				}
				return result;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0009F462 File Offset: 0x0009E062
		public override ICredentials Credentials
		{
			set
			{
				this._credentials = value;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x0009F46B File Offset: 0x0009E06B
		public IWebProxy Proxy
		{
			set
			{
				this._proxy = value;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x00070D8A File Offset: 0x0006F98A
		[Nullable(1)]
		public RequestCachePolicy CachePolicy
		{
			[NullableContext(1)]
			set
			{
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0009F474 File Offset: 0x0009E074
		public override object GetEntity([Nullable(1)] Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
			{
				return XmlUrlResolver.DownloadManager.GetStream(absoluteUri, this._credentials, this._proxy);
			}
			throw new XmlException(SR.Xml_UnsupportedClass, string.Empty);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0009F4CF File Offset: 0x0009E0CF
		[return: Nullable(1)]
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return base.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0009F4DC File Offset: 0x0009E0DC
		[NullableContext(1)]
		public override Task<object> GetEntityAsync(Uri absoluteUri, [Nullable(2)] string role, [Nullable(2)] Type ofObjectToReturn)
		{
			XmlUrlResolver.<GetEntityAsync>d__14 <GetEntityAsync>d__;
			<GetEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<GetEntityAsync>d__.<>4__this = this;
			<GetEntityAsync>d__.absoluteUri = absoluteUri;
			<GetEntityAsync>d__.ofObjectToReturn = ofObjectToReturn;
			<GetEntityAsync>d__.<>1__state = -1;
			<GetEntityAsync>d__.<>t__builder.Start<XmlUrlResolver.<GetEntityAsync>d__14>(ref <GetEntityAsync>d__);
			return <GetEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000511 RID: 1297
		private static XmlDownloadManager s_downloadManager;

		// Token: 0x04000512 RID: 1298
		private ICredentials _credentials;

		// Token: 0x04000513 RID: 1299
		private IWebProxy _proxy;
	}
}
