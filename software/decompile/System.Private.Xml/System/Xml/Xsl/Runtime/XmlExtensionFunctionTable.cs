using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000503 RID: 1283
	internal class XmlExtensionFunctionTable
	{
		// Token: 0x06003263 RID: 12899 RVA: 0x0017063F File Offset: 0x0016F23F
		public XmlExtensionFunctionTable()
		{
			this._table = new Dictionary<XmlExtensionFunction, XmlExtensionFunction>();
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x00170654 File Offset: 0x0016F254
		public XmlExtensionFunction Bind(string name, string namespaceUri, int numArgs, Type objectType, BindingFlags flags)
		{
			if (this._funcCached == null)
			{
				this._funcCached = new XmlExtensionFunction();
			}
			this._funcCached.Init(name, namespaceUri, numArgs, objectType, flags);
			XmlExtensionFunction funcCached;
			if (!this._table.TryGetValue(this._funcCached, out funcCached))
			{
				funcCached = this._funcCached;
				this._funcCached = null;
				funcCached.Bind();
				this._table.Add(funcCached, funcCached);
			}
			return funcCached;
		}

		// Token: 0x04001CA8 RID: 7336
		private readonly Dictionary<XmlExtensionFunction, XmlExtensionFunction> _table;

		// Token: 0x04001CA9 RID: 7337
		private XmlExtensionFunction _funcCached;
	}
}
