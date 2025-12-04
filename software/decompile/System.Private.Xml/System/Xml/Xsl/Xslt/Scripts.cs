using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000426 RID: 1062
	internal class Scripts
	{
		// Token: 0x06002B93 RID: 11155 RVA: 0x001505AB File Offset: 0x0014F1AB
		public Scripts(Compiler compiler)
		{
			this._compiler = compiler;
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x001505D0 File Offset: 0x0014F1D0
		public Dictionary<string, Type> ScriptClasses
		{
			get
			{
				return this._nsToType;
			}
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x001505D8 File Offset: 0x0014F1D8
		public XmlExtensionFunction ResolveFunction(string name, string ns, int numArgs, IErrorHelper errorHelper)
		{
			Type objectType;
			if (this._nsToType.TryGetValue(ns, out objectType))
			{
				try
				{
					return this._extFuncs.Bind(name, ns, numArgs, objectType, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
				}
				catch (XslTransformException ex)
				{
					errorHelper.ReportError(ex.Message, Array.Empty<string>());
				}
			}
			return null;
		}

		// Token: 0x04001880 RID: 6272
		private readonly Compiler _compiler;

		// Token: 0x04001881 RID: 6273
		private readonly Dictionary<string, Type> _nsToType = new Dictionary<string, Type>();

		// Token: 0x04001882 RID: 6274
		private readonly XmlExtensionFunctionTable _extFuncs = new XmlExtensionFunctionTable();
	}
}
