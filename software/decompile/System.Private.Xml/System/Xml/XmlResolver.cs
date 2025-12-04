using System;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000109 RID: 265
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XmlResolver
	{
		// Token: 0x06000C87 RID: 3207
		[NullableContext(2)]
		public abstract object GetEntity([Nullable(1)] Uri absoluteUri, string role, Type ofObjectToReturn);

		// Token: 0x06000C88 RID: 3208 RVA: 0x0009F340 File Offset: 0x0009DF40
		[NullableContext(2)]
		[return: Nullable(1)]
		public virtual Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			if (baseUri == null || (!baseUri.IsAbsoluteUri && baseUri.OriginalString.Length == 0))
			{
				Uri uri = new Uri(relativeUri, UriKind.RelativeOrAbsolute);
				if (!uri.IsAbsoluteUri && uri.OriginalString.Length > 0)
				{
					uri = new Uri(Path.GetFullPath(relativeUri));
				}
				return uri;
			}
			if (relativeUri == null || relativeUri.Length == 0)
			{
				return baseUri;
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new NotSupportedException(SR.Xml_RelativeUriNotSupported);
			}
			return new Uri(baseUri, relativeUri);
		}

		// Token: 0x17000556 RID: 1366
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual ICredentials Credentials
		{
			set
			{
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0009F3BE File Offset: 0x0009DFBE
		public virtual bool SupportsType(Uri absoluteUri, [Nullable(2)] Type type)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			return type == null || type == typeof(Stream);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00077CEF File Offset: 0x000768EF
		public virtual Task<object> GetEntityAsync(Uri absoluteUri, [Nullable(2)] string role, [Nullable(2)] Type ofObjectToReturn)
		{
			throw new NotImplementedException();
		}
	}
}
