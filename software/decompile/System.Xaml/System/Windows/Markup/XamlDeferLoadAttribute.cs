using System;

namespace System.Windows.Markup
{
	// Token: 0x020000B2 RID: 178
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class XamlDeferLoadAttribute : Attribute
	{
		// Token: 0x0600076F RID: 1903 RVA: 0x00033424 File Offset: 0x00032224
		public XamlDeferLoadAttribute(Type loaderType, Type contentType)
		{
			if (loaderType == null)
			{
				throw new ArgumentNullException("loaderType");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this._loaderTypeName = loaderType.AssemblyQualifiedName;
			this._contentTypeName = contentType.AssemblyQualifiedName;
			this.LoaderType = loaderType;
			this.ContentType = contentType;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00033485 File Offset: 0x00032285
		public XamlDeferLoadAttribute(string loaderType, string contentType)
		{
			if (loaderType == null)
			{
				throw new ArgumentNullException("loaderType");
			}
			this._loaderTypeName = loaderType;
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this._contentTypeName = contentType;
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x000334B9 File Offset: 0x000322B9
		public string LoaderTypeName
		{
			get
			{
				return this._loaderTypeName;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000334C1 File Offset: 0x000322C1
		public string ContentTypeName
		{
			get
			{
				return this._contentTypeName;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x000334C9 File Offset: 0x000322C9
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x000334D1 File Offset: 0x000322D1
		public Type LoaderType { get; private set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000334DA File Offset: 0x000322DA
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x000334E2 File Offset: 0x000322E2
		public Type ContentType { get; private set; }

		// Token: 0x040003C3 RID: 963
		private string _contentTypeName;

		// Token: 0x040003C4 RID: 964
		private string _loaderTypeName;
	}
}
