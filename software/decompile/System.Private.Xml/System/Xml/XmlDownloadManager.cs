using System;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000F1 RID: 241
	internal class XmlDownloadManager
	{
		// Token: 0x06000BFB RID: 3067 RVA: 0x0009D858 File Offset: 0x0009C458
		internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy)
		{
			if (uri.Scheme == "file")
			{
				return new FileStream(uri.LocalPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1);
			}
			return this.GetNonFileStreamAsync(uri, credentials, proxy).GetAwaiter().GetResult();
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0009D8A0 File Offset: 0x0009C4A0
		internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy)
		{
			if (uri.Scheme == "file")
			{
				Uri fileUri = uri;
				return Task.Run<Stream>(() => new FileStream(fileUri.LocalPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1, true));
			}
			return this.GetNonFileStreamAsync(uri, credentials, proxy);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0009D8E8 File Offset: 0x0009C4E8
		private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy)
		{
			XmlDownloadManager.<GetNonFileStreamAsync>d__2 <GetNonFileStreamAsync>d__;
			<GetNonFileStreamAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Stream>.Create();
			<GetNonFileStreamAsync>d__.uri = uri;
			<GetNonFileStreamAsync>d__.credentials = credentials;
			<GetNonFileStreamAsync>d__.proxy = proxy;
			<GetNonFileStreamAsync>d__.<>1__state = -1;
			<GetNonFileStreamAsync>d__.<>t__builder.Start<XmlDownloadManager.<GetNonFileStreamAsync>d__2>(ref <GetNonFileStreamAsync>d__);
			return <GetNonFileStreamAsync>d__.<>t__builder.Task;
		}
	}
}
