using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x0200010A RID: 266
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSecureResolver : XmlResolver
	{
		// Token: 0x06000C8D RID: 3213 RVA: 0x0009F3F2 File Offset: 0x0009DFF2
		public XmlSecureResolver(XmlResolver resolver, [Nullable(2)] string securityUrl)
		{
			this._resolver = resolver;
		}

		// Token: 0x17000557 RID: 1367
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x0009F401 File Offset: 0x0009E001
		public override ICredentials Credentials
		{
			set
			{
				this._resolver.Credentials = value;
			}
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0009F40F File Offset: 0x0009E00F
		[NullableContext(2)]
		public override object GetEntity([Nullable(1)] Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			return this._resolver.GetEntity(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0009F41F File Offset: 0x0009E01F
		[NullableContext(2)]
		[return: Nullable(1)]
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return this._resolver.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0009F42E File Offset: 0x0009E02E
		public override Task<object> GetEntityAsync(Uri absoluteUri, [Nullable(2)] string role, [Nullable(2)] Type ofObjectToReturn)
		{
			return this._resolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x04000510 RID: 1296
		private readonly XmlResolver _resolver;
	}
}
