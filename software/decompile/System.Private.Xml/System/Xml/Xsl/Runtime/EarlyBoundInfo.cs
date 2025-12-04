using System;
using System.Reflection;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D4 RID: 1236
	internal sealed class EarlyBoundInfo
	{
		// Token: 0x06003179 RID: 12665 RVA: 0x0016DE1D File Offset: 0x0016CA1D
		public EarlyBoundInfo(string namespaceUri, Type ebType)
		{
			this._namespaceUri = namespaceUri;
			this._constrInfo = ebType.GetConstructor(Type.EmptyTypes);
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x0600317A RID: 12666 RVA: 0x0016DE3D File Offset: 0x0016CA3D
		public string NamespaceUri
		{
			get
			{
				return this._namespaceUri;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600317B RID: 12667 RVA: 0x0016DE45 File Offset: 0x0016CA45
		public Type EarlyBoundType
		{
			get
			{
				return this._constrInfo.DeclaringType;
			}
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x0016DE52 File Offset: 0x0016CA52
		public object CreateObject()
		{
			return this._constrInfo.Invoke(Array.Empty<object>());
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x0016DE64 File Offset: 0x0016CA64
		public override bool Equals(object obj)
		{
			EarlyBoundInfo earlyBoundInfo = obj as EarlyBoundInfo;
			return earlyBoundInfo != null && this._namespaceUri == earlyBoundInfo._namespaceUri && this._constrInfo == earlyBoundInfo._constrInfo;
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x0016DEA3 File Offset: 0x0016CAA3
		public override int GetHashCode()
		{
			return this._namespaceUri.GetHashCode();
		}

		// Token: 0x04001BE3 RID: 7139
		private readonly string _namespaceUri;

		// Token: 0x04001BE4 RID: 7140
		private readonly ConstructorInfo _constrInfo;
	}
}
