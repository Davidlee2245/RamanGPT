using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A7 RID: 1191
	internal class XsltCompileContext : XsltContext
	{
		// Token: 0x06003065 RID: 12389 RVA: 0x00167F59 File Offset: 0x00166B59
		internal XsltCompileContext(InputScopeManager manager, Processor processor) : base(false)
		{
			this._manager = manager;
			this._processor = processor;
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x00167F70 File Offset: 0x00166B70
		internal XsltCompileContext() : base(false)
		{
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x00167F79 File Offset: 0x00166B79
		internal void Reinitialize(InputScopeManager manager, Processor processor)
		{
			this._manager = manager;
			this._processor = processor;
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x00167F89 File Offset: 0x00166B89
		public override int CompareDocument(string baseUri, string nextbaseUri)
		{
			return string.Compare(baseUri, nextbaseUri, StringComparison.Ordinal);
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string DefaultNamespace
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x00167F93 File Offset: 0x00166B93
		public override string LookupNamespace(string prefix)
		{
			return this._manager.ResolveXPathNamespace(prefix);
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x00167FA4 File Offset: 0x00166BA4
		public override IXsltContextVariable ResolveVariable(string prefix, string name)
		{
			string ns = this.LookupNamespace(prefix);
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, ns);
			IXsltContextVariable xsltContextVariable = this._manager.VariableScope.ResolveVariable(xmlQualifiedName);
			if (xsltContextVariable == null)
			{
				throw XsltException.Create(SR.Xslt_InvalidVariable, new string[]
				{
					xmlQualifiedName.ToString()
				});
			}
			return xsltContextVariable;
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x00167FF4 File Offset: 0x00166BF4
		internal object EvaluateVariable(VariableAction variable)
		{
			object variableValue = this._processor.GetVariableValue(variable);
			if (variableValue == null && !variable.IsGlobal)
			{
				VariableAction variableAction = this._manager.VariableScope.ResolveGlobalVariable(variable.Name);
				if (variableAction != null)
				{
					variableValue = this._processor.GetVariableValue(variableAction);
				}
			}
			if (variableValue == null)
			{
				throw XsltException.Create(SR.Xslt_InvalidVariable, new string[]
				{
					variable.Name.ToString()
				});
			}
			return variableValue;
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x00168063 File Offset: 0x00166C63
		public override bool Whitespace
		{
			get
			{
				return this._processor.Stylesheet.Whitespace;
			}
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x00168075 File Offset: 0x00166C75
		public override bool PreserveWhitespace(XPathNavigator node)
		{
			node = node.Clone();
			node.MoveToParent();
			return this._processor.Stylesheet.PreserveWhiteSpace(this._processor, node);
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x001680A0 File Offset: 0x00166CA0
		private MethodInfo FindBestMethod(MethodInfo[] methods, bool ignoreCase, bool publicOnly, string name, XPathResultType[] argTypes)
		{
			int num = methods.Length;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (string.Equals(name, methods[i].Name, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) && (!publicOnly || methods[i].GetBaseDefinition().IsPublic))
				{
					methods[num2++] = methods[i];
				}
			}
			num = num2;
			if (num == 0)
			{
				return null;
			}
			if (argTypes == null)
			{
				return methods[0];
			}
			num2 = 0;
			for (int j = 0; j < num; j++)
			{
				if (methods[j].GetParameters().Length == argTypes.Length)
				{
					methods[num2++] = methods[j];
				}
			}
			num = num2;
			if (num <= 1)
			{
				return methods[0];
			}
			num2 = 0;
			for (int k = 0; k < num; k++)
			{
				bool flag = true;
				ParameterInfo[] parameters = methods[k].GetParameters();
				for (int l = 0; l < parameters.Length; l++)
				{
					XPathResultType xpathResultType = argTypes[l];
					if (xpathResultType != XPathResultType.Any)
					{
						XPathResultType xpathType = XsltCompileContext.GetXPathType(parameters[l].ParameterType);
						if (xpathType != xpathResultType && xpathType != XPathResultType.Any)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					methods[num2++] = methods[k];
				}
			}
			return methods[0];
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x001681A8 File Offset: 0x00166DA8
		private IXsltContextFunction GetExtentionMethod(string ns, string name, XPathResultType[] argTypes, out object extension)
		{
			XsltCompileContext.FuncExtension result = null;
			extension = this._processor.GetScriptObject(ns);
			if (extension != null)
			{
				MethodInfo methodInfo = this.FindBestMethod(extension.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic), true, false, name, argTypes);
				if (methodInfo != null)
				{
					result = new XsltCompileContext.FuncExtension(extension, methodInfo);
				}
				return result;
			}
			extension = this._processor.GetExtensionObject(ns);
			if (extension != null)
			{
				MethodInfo methodInfo2 = this.FindBestMethod(extension.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic), false, true, name, argTypes);
				if (methodInfo2 != null)
				{
					result = new XsltCompileContext.FuncExtension(extension, methodInfo2);
				}
				return result;
			}
			return null;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x00168240 File Offset: 0x00166E40
		public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] argTypes)
		{
			IXsltContextFunction xsltContextFunction;
			if (prefix.Length == 0)
			{
				xsltContextFunction = (XsltCompileContext.s_FunctionTable[name] as IXsltContextFunction);
			}
			else
			{
				string text = this.LookupNamespace(prefix);
				if (text == "urn:schemas-microsoft-com:xslt" && name == "node-set")
				{
					xsltContextFunction = XsltCompileContext.s_FuncNodeSet;
				}
				else
				{
					object obj;
					xsltContextFunction = this.GetExtentionMethod(text, name, argTypes, out obj);
					if (obj == null)
					{
						throw XsltException.Create(SR.Xslt_ScriptInvalidPrefix, new string[]
						{
							prefix
						});
					}
				}
			}
			if (xsltContextFunction == null)
			{
				throw XsltException.Create(SR.Xslt_UnknownXsltFunction, new string[]
				{
					name
				});
			}
			if (argTypes.Length < xsltContextFunction.Minargs || xsltContextFunction.Maxargs < argTypes.Length)
			{
				throw XsltException.Create(SR.Xslt_WrongNumberArgs, new string[]
				{
					name,
					argTypes.Length.ToString(CultureInfo.InvariantCulture)
				});
			}
			return xsltContextFunction;
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x00168310 File Offset: 0x00166F10
		private Uri ComposeUri(string thisUri, string baseUri)
		{
			XmlResolver resolver = this._processor.Resolver;
			Uri baseUri2 = null;
			if (baseUri.Length != 0)
			{
				baseUri2 = resolver.ResolveUri(null, baseUri);
			}
			return resolver.ResolveUri(baseUri2, thisUri);
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x00168344 File Offset: 0x00166F44
		private XPathNodeIterator Document(object arg0, string baseUri)
		{
			XPathNodeIterator xpathNodeIterator = arg0 as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				ArrayList arrayList = new ArrayList();
				Hashtable hashtable = new Hashtable();
				while (xpathNodeIterator.MoveNext())
				{
					Uri uri = this.ComposeUri(xpathNodeIterator.Current.Value, baseUri ?? xpathNodeIterator.Current.BaseURI);
					if (!hashtable.ContainsKey(uri))
					{
						hashtable.Add(uri, null);
						arrayList.Add(this._processor.GetNavigator(uri));
					}
				}
				return new XPathArrayIterator(arrayList);
			}
			return new XPathSingletonIterator(this._processor.GetNavigator(this.ComposeUri(XmlConvert.ToXPathString(arg0), baseUri ?? this._manager.Navigator.BaseURI)));
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x001683F0 File Offset: 0x00166FF0
		private Hashtable BuildKeyTable(Key key, XPathNavigator root)
		{
			Hashtable hashtable = new Hashtable();
			string queryExpression = this._processor.GetQueryExpression(key.MatchKey);
			Query compiledQuery = this._processor.GetCompiledQuery(key.MatchKey);
			Query compiledQuery2 = this._processor.GetCompiledQuery(key.UseKey);
			XPathNodeIterator xpathNodeIterator = root.SelectDescendants(XPathNodeType.All, false);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = xpathNodeIterator.Current;
				XsltCompileContext.EvaluateKey(xpathNavigator, compiledQuery, queryExpression, compiledQuery2, hashtable);
				if (xpathNavigator.MoveToFirstAttribute())
				{
					do
					{
						XsltCompileContext.EvaluateKey(xpathNavigator, compiledQuery, queryExpression, compiledQuery2, hashtable);
					}
					while (xpathNavigator.MoveToNextAttribute());
					xpathNavigator.MoveToParent();
				}
			}
			return hashtable;
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x0016848C File Offset: 0x0016708C
		private static void AddKeyValue(Hashtable keyTable, string key, XPathNavigator value, bool checkDuplicates)
		{
			ArrayList arrayList = (ArrayList)keyTable[key];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				keyTable.Add(key, arrayList);
			}
			else if (checkDuplicates && value.ComparePosition((XPathNavigator)arrayList[arrayList.Count - 1]) == XmlNodeOrder.Same)
			{
				return;
			}
			arrayList.Add(value.Clone());
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x001684E8 File Offset: 0x001670E8
		private static void EvaluateKey(XPathNavigator node, Query matchExpr, string matchStr, Query useExpr, Hashtable keyTable)
		{
			try
			{
				if (matchExpr.MatchNode(node) == null)
				{
					return;
				}
			}
			catch (XPathException)
			{
				throw XsltException.Create(SR.Xslt_InvalidPattern, new string[]
				{
					matchStr
				});
			}
			object obj = useExpr.Evaluate(new XPathSingletonIterator(node, true));
			XPathNodeIterator xpathNodeIterator = obj as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				bool checkDuplicates = false;
				while (xpathNodeIterator.MoveNext())
				{
					XPathNavigator xpathNavigator = xpathNodeIterator.Current;
					XsltCompileContext.AddKeyValue(keyTable, xpathNavigator.Value, node, checkDuplicates);
					checkDuplicates = true;
				}
				return;
			}
			string key = XmlConvert.ToXPathString(obj);
			XsltCompileContext.AddKeyValue(keyTable, key, node, false);
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x00168574 File Offset: 0x00167174
		private DecimalFormat ResolveFormatName(string formatName)
		{
			string ns = string.Empty;
			string empty = string.Empty;
			if (formatName != null)
			{
				string prefix;
				PrefixQName.ParseQualifiedName(formatName, out prefix, out empty);
				ns = this.LookupNamespace(prefix);
			}
			DecimalFormat decimalFormat = this._processor.RootAction.GetDecimalFormat(new XmlQualifiedName(empty, ns));
			if (decimalFormat == null)
			{
				if (formatName != null)
				{
					throw XsltException.Create(SR.Xslt_NoDecimalFormat, new string[]
					{
						formatName
					});
				}
				decimalFormat = new DecimalFormat(new NumberFormatInfo(), '#', '0', ';');
			}
			return decimalFormat;
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x001685E8 File Offset: 0x001671E8
		private bool ElementAvailable(string qname)
		{
			string prefix;
			string a;
			PrefixQName.ParseQualifiedName(qname, out prefix, out a);
			string a2 = this._manager.ResolveXmlNamespace(prefix);
			return a2 == "http://www.w3.org/1999/XSL/Transform" && (a == "apply-imports" || a == "apply-templates" || a == "attribute" || a == "call-template" || a == "choose" || a == "comment" || a == "copy" || a == "copy-of" || a == "element" || a == "fallback" || a == "for-each" || a == "if" || a == "message" || a == "number" || a == "processing-instruction" || a == "text" || a == "value-of" || a == "variable");
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x00168720 File Offset: 0x00167320
		private bool FunctionAvailable(string qname)
		{
			string prefix;
			string text;
			PrefixQName.ParseQualifiedName(qname, out prefix, out text);
			string text2 = this.LookupNamespace(prefix);
			if (text2 == "urn:schemas-microsoft-com:xslt")
			{
				return text == "node-set";
			}
			if (text2.Length == 0)
			{
				return text == "last" || text == "position" || text == "name" || text == "namespace-uri" || text == "local-name" || text == "count" || text == "id" || text == "string" || text == "concat" || text == "starts-with" || text == "contains" || text == "substring-before" || text == "substring-after" || text == "substring" || text == "string-length" || text == "normalize-space" || text == "translate" || text == "boolean" || text == "not" || text == "true" || text == "false" || text == "lang" || text == "number" || text == "sum" || text == "floor" || text == "ceiling" || text == "round" || (XsltCompileContext.s_FunctionTable[text] != null && text != "unparsed-entity-uri");
			}
			object obj;
			return this.GetExtentionMethod(text2, text, null, out obj) != null;
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x00168928 File Offset: 0x00167528
		private XPathNodeIterator Current()
		{
			XPathNavigator xpathNavigator = this._processor.Current;
			if (xpathNavigator != null)
			{
				return new XPathSingletonIterator(xpathNavigator.Clone());
			}
			return XPathEmptyIterator.Instance;
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x00168958 File Offset: 0x00167558
		private string SystemProperty(string qname)
		{
			string result = string.Empty;
			string text;
			string a;
			PrefixQName.ParseQualifiedName(qname, out text, out a);
			string text2 = this.LookupNamespace(text);
			if (text2 == "http://www.w3.org/1999/XSL/Transform")
			{
				if (a == "version")
				{
					result = "1";
				}
				else if (a == "vendor")
				{
					result = "Microsoft";
				}
				else if (a == "vendor-url")
				{
					result = "http://www.microsoft.com";
				}
				return result;
			}
			if (text2 == null && text != null)
			{
				throw XsltException.Create(SR.Xslt_InvalidPrefix, new string[]
				{
					text
				});
			}
			return string.Empty;
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x001689EC File Offset: 0x001675EC
		public static XPathResultType GetXPathType(Type type)
		{
			TypeCode typeCode = Type.GetTypeCode(type);
			if (typeCode <= TypeCode.Boolean)
			{
				if (typeCode != TypeCode.Object)
				{
					if (typeCode == TypeCode.Boolean)
					{
						return XPathResultType.Boolean;
					}
				}
				else
				{
					if (typeof(XPathNavigator).IsAssignableFrom(type) || typeof(IXPathNavigable).IsAssignableFrom(type))
					{
						return XPathResultType.String;
					}
					if (typeof(XPathNodeIterator).IsAssignableFrom(type))
					{
						return XPathResultType.NodeSet;
					}
					return XPathResultType.Any;
				}
			}
			else
			{
				if (typeCode == TypeCode.DateTime)
				{
					return XPathResultType.Error;
				}
				if (typeCode == TypeCode.String)
				{
					return XPathResultType.String;
				}
			}
			return XPathResultType.Number;
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x00168A5C File Offset: 0x0016765C
		private static Hashtable CreateFunctionTable()
		{
			Hashtable hashtable = new Hashtable(10);
			hashtable["current"] = new XsltCompileContext.FuncCurrent();
			hashtable["unparsed-entity-uri"] = new XsltCompileContext.FuncUnEntityUri();
			hashtable["generate-id"] = new XsltCompileContext.FuncGenerateId();
			hashtable["system-property"] = new XsltCompileContext.FuncSystemProp();
			hashtable["element-available"] = new XsltCompileContext.FuncElementAvailable();
			hashtable["function-available"] = new XsltCompileContext.FuncFunctionAvailable();
			hashtable["document"] = new XsltCompileContext.FuncDocument();
			hashtable["key"] = new XsltCompileContext.FuncKey();
			hashtable["format-number"] = new XsltCompileContext.FuncFormatNumber();
			return hashtable;
		}

		// Token: 0x04001ADD RID: 6877
		private InputScopeManager _manager;

		// Token: 0x04001ADE RID: 6878
		private Processor _processor;

		// Token: 0x04001ADF RID: 6879
		private static readonly Hashtable s_FunctionTable = XsltCompileContext.CreateFunctionTable();

		// Token: 0x04001AE0 RID: 6880
		private static readonly IXsltContextFunction s_FuncNodeSet = new XsltCompileContext.FuncNodeSet();

		// Token: 0x020004A8 RID: 1192
		private abstract class XsltFunctionImpl : IXsltContextFunction
		{
			// Token: 0x0600307F RID: 12415 RVA: 0x000700C8 File Offset: 0x0006ECC8
			public XsltFunctionImpl()
			{
			}

			// Token: 0x06003080 RID: 12416 RVA: 0x00168B18 File Offset: 0x00167718
			public XsltFunctionImpl(int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argTypes)
			{
				this.Init(minArgs, maxArgs, returnType, argTypes);
			}

			// Token: 0x06003081 RID: 12417 RVA: 0x00168B2B File Offset: 0x0016772B
			protected void Init(int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argTypes)
			{
				this._minargs = minArgs;
				this._maxargs = maxArgs;
				this._returnType = returnType;
				this._argTypes = argTypes;
			}

			// Token: 0x17000D35 RID: 3381
			// (get) Token: 0x06003082 RID: 12418 RVA: 0x00168B4A File Offset: 0x0016774A
			public int Minargs
			{
				get
				{
					return this._minargs;
				}
			}

			// Token: 0x17000D36 RID: 3382
			// (get) Token: 0x06003083 RID: 12419 RVA: 0x00168B52 File Offset: 0x00167752
			public int Maxargs
			{
				get
				{
					return this._maxargs;
				}
			}

			// Token: 0x17000D37 RID: 3383
			// (get) Token: 0x06003084 RID: 12420 RVA: 0x00168B5A File Offset: 0x0016775A
			public XPathResultType ReturnType
			{
				get
				{
					return this._returnType;
				}
			}

			// Token: 0x17000D38 RID: 3384
			// (get) Token: 0x06003085 RID: 12421 RVA: 0x00168B62 File Offset: 0x00167762
			public XPathResultType[] ArgTypes
			{
				get
				{
					return this._argTypes;
				}
			}

			// Token: 0x06003086 RID: 12422
			public abstract object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext);

			// Token: 0x06003087 RID: 12423 RVA: 0x00168B6C File Offset: 0x0016776C
			public static XPathNodeIterator ToIterator(object argument)
			{
				XPathNodeIterator xpathNodeIterator = argument as XPathNodeIterator;
				if (xpathNodeIterator == null)
				{
					throw XsltException.Create(SR.Xslt_NoNodeSetConversion, Array.Empty<string>());
				}
				return xpathNodeIterator;
			}

			// Token: 0x06003088 RID: 12424 RVA: 0x00168B94 File Offset: 0x00167794
			public static XPathNavigator ToNavigator(object argument)
			{
				XPathNavigator xpathNavigator = argument as XPathNavigator;
				if (xpathNavigator == null)
				{
					throw XsltException.Create(SR.Xslt_NoNavigatorConversion, Array.Empty<string>());
				}
				return xpathNavigator;
			}

			// Token: 0x06003089 RID: 12425 RVA: 0x00168BBC File Offset: 0x001677BC
			private static string IteratorToString(XPathNodeIterator it)
			{
				if (it.MoveNext())
				{
					return it.Current.Value;
				}
				return string.Empty;
			}

			// Token: 0x0600308A RID: 12426 RVA: 0x00168BD8 File Offset: 0x001677D8
			[return: NotNullIfNotNull("argument")]
			public static string ToString(object argument)
			{
				XPathNodeIterator xpathNodeIterator = argument as XPathNodeIterator;
				if (xpathNodeIterator != null)
				{
					return XsltCompileContext.XsltFunctionImpl.IteratorToString(xpathNodeIterator);
				}
				return XmlConvert.ToXPathString(argument);
			}

			// Token: 0x0600308B RID: 12427 RVA: 0x00168BFC File Offset: 0x001677FC
			public static bool ToBoolean(object argument)
			{
				XPathNodeIterator xpathNodeIterator = argument as XPathNodeIterator;
				if (xpathNodeIterator != null)
				{
					return Convert.ToBoolean(XsltCompileContext.XsltFunctionImpl.IteratorToString(xpathNodeIterator), CultureInfo.InvariantCulture);
				}
				XPathNavigator xpathNavigator = argument as XPathNavigator;
				if (xpathNavigator != null)
				{
					return Convert.ToBoolean(xpathNavigator.ToString(), CultureInfo.InvariantCulture);
				}
				return Convert.ToBoolean(argument, CultureInfo.InvariantCulture);
			}

			// Token: 0x0600308C RID: 12428 RVA: 0x00168C4C File Offset: 0x0016784C
			public static double ToNumber(object argument)
			{
				XPathNodeIterator xpathNodeIterator = argument as XPathNodeIterator;
				if (xpathNodeIterator != null)
				{
					return XmlConvert.ToXPathDouble(XsltCompileContext.XsltFunctionImpl.IteratorToString(xpathNodeIterator));
				}
				XPathNavigator xpathNavigator = argument as XPathNavigator;
				if (xpathNavigator != null)
				{
					return XmlConvert.ToXPathDouble(xpathNavigator.ToString());
				}
				return XmlConvert.ToXPathDouble(argument);
			}

			// Token: 0x0600308D RID: 12429 RVA: 0x00168C8B File Offset: 0x0016788B
			private static object ToNumeric(object argument, Type type)
			{
				return Convert.ChangeType(XsltCompileContext.XsltFunctionImpl.ToNumber(argument), type, CultureInfo.InvariantCulture);
			}

			// Token: 0x0600308E RID: 12430 RVA: 0x00168CA4 File Offset: 0x001678A4
			public static object ConvertToXPathType(object val, XPathResultType xt, Type type)
			{
				switch (xt)
				{
				case XPathResultType.Number:
					return XsltCompileContext.XsltFunctionImpl.ToNumeric(val, type);
				case XPathResultType.String:
					if (type == typeof(string))
					{
						return XsltCompileContext.XsltFunctionImpl.ToString(val);
					}
					return XsltCompileContext.XsltFunctionImpl.ToNavigator(val);
				case XPathResultType.Boolean:
					return XsltCompileContext.XsltFunctionImpl.ToBoolean(val);
				case XPathResultType.NodeSet:
					return XsltCompileContext.XsltFunctionImpl.ToIterator(val);
				case XPathResultType.Any:
				case XPathResultType.Error:
					return val;
				}
				return val;
			}

			// Token: 0x04001AE1 RID: 6881
			private int _minargs;

			// Token: 0x04001AE2 RID: 6882
			private int _maxargs;

			// Token: 0x04001AE3 RID: 6883
			private XPathResultType _returnType;

			// Token: 0x04001AE4 RID: 6884
			private XPathResultType[] _argTypes;
		}

		// Token: 0x020004A9 RID: 1193
		private class FuncCurrent : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x0600308F RID: 12431 RVA: 0x00168D13 File Offset: 0x00167913
			public FuncCurrent() : base(0, 0, XPathResultType.NodeSet, Array.Empty<XPathResultType>())
			{
			}

			// Token: 0x06003090 RID: 12432 RVA: 0x00168D23 File Offset: 0x00167923
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				return ((XsltCompileContext)xsltContext).Current();
			}
		}

		// Token: 0x020004AA RID: 1194
		private class FuncUnEntityUri : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x06003091 RID: 12433 RVA: 0x00168D30 File Offset: 0x00167930
			public FuncUnEntityUri() : base(1, 1, XPathResultType.String, new XPathResultType[]
			{
				XPathResultType.String
			})
			{
			}

			// Token: 0x06003092 RID: 12434 RVA: 0x00168D45 File Offset: 0x00167945
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				throw XsltException.Create(SR.Xslt_UnsuppFunction, new string[]
				{
					"unparsed-entity-uri"
				});
			}
		}

		// Token: 0x020004AB RID: 1195
		private class FuncGenerateId : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x06003093 RID: 12435 RVA: 0x00168D5F File Offset: 0x0016795F
			public FuncGenerateId() : base(0, 1, XPathResultType.String, new XPathResultType[]
			{
				XPathResultType.NodeSet
			})
			{
			}

			// Token: 0x06003094 RID: 12436 RVA: 0x00168D74 File Offset: 0x00167974
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				if (args.Length == 0)
				{
					return docContext.UniqueId;
				}
				XPathNodeIterator xpathNodeIterator = XsltCompileContext.XsltFunctionImpl.ToIterator(args[0]);
				if (xpathNodeIterator.MoveNext())
				{
					return xpathNodeIterator.Current.UniqueId;
				}
				return string.Empty;
			}
		}

		// Token: 0x020004AC RID: 1196
		private class FuncSystemProp : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x06003095 RID: 12437 RVA: 0x00168D30 File Offset: 0x00167930
			public FuncSystemProp() : base(1, 1, XPathResultType.String, new XPathResultType[]
			{
				XPathResultType.String
			})
			{
			}

			// Token: 0x06003096 RID: 12438 RVA: 0x00168DAE File Offset: 0x001679AE
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				return ((XsltCompileContext)xsltContext).SystemProperty(XsltCompileContext.XsltFunctionImpl.ToString(args[0]));
			}
		}

		// Token: 0x020004AD RID: 1197
		private class FuncElementAvailable : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x06003097 RID: 12439 RVA: 0x00168DC3 File Offset: 0x001679C3
			public FuncElementAvailable() : base(1, 1, XPathResultType.Boolean, new XPathResultType[]
			{
				XPathResultType.String
			})
			{
			}

			// Token: 0x06003098 RID: 12440 RVA: 0x00168DD8 File Offset: 0x001679D8
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				return ((XsltCompileContext)xsltContext).ElementAvailable(XsltCompileContext.XsltFunctionImpl.ToString(args[0]));
			}
		}

		// Token: 0x020004AE RID: 1198
		private class FuncFunctionAvailable : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x06003099 RID: 12441 RVA: 0x00168DC3 File Offset: 0x001679C3
			public FuncFunctionAvailable() : base(1, 1, XPathResultType.Boolean, new XPathResultType[]
			{
				XPathResultType.String
			})
			{
			}

			// Token: 0x0600309A RID: 12442 RVA: 0x00168DF2 File Offset: 0x001679F2
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				return ((XsltCompileContext)xsltContext).FunctionAvailable(XsltCompileContext.XsltFunctionImpl.ToString(args[0]));
			}
		}

		// Token: 0x020004AF RID: 1199
		private class FuncDocument : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x0600309B RID: 12443 RVA: 0x00168E0C File Offset: 0x00167A0C
			public FuncDocument() : base(1, 2, XPathResultType.NodeSet, new XPathResultType[]
			{
				XPathResultType.Any,
				XPathResultType.NodeSet
			})
			{
			}

			// Token: 0x0600309C RID: 12444 RVA: 0x00168E28 File Offset: 0x00167A28
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				string baseUri = null;
				if (args.Length == 2)
				{
					XPathNodeIterator xpathNodeIterator = XsltCompileContext.XsltFunctionImpl.ToIterator(args[1]);
					if (xpathNodeIterator.MoveNext())
					{
						baseUri = xpathNodeIterator.Current.BaseURI;
					}
					else
					{
						baseUri = string.Empty;
					}
				}
				object result;
				try
				{
					result = ((XsltCompileContext)xsltContext).Document(args[0], baseUri);
				}
				catch (Exception e)
				{
					if (!XmlException.IsCatchableException(e))
					{
						throw;
					}
					result = XPathEmptyIterator.Instance;
				}
				return result;
			}
		}

		// Token: 0x020004B0 RID: 1200
		private class FuncKey : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x0600309D RID: 12445 RVA: 0x00168E9C File Offset: 0x00167A9C
			public FuncKey() : base(2, 2, XPathResultType.NodeSet, new XPathResultType[]
			{
				XPathResultType.String,
				XPathResultType.Any
			})
			{
			}

			// Token: 0x0600309E RID: 12446 RVA: 0x00168EB8 File Offset: 0x00167AB8
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				XsltCompileContext xsltCompileContext = (XsltCompileContext)xsltContext;
				string prefix;
				string name;
				PrefixQName.ParseQualifiedName(XsltCompileContext.XsltFunctionImpl.ToString(args[0]), out prefix, out name);
				string ns = xsltContext.LookupNamespace(prefix);
				XmlQualifiedName b = new XmlQualifiedName(name, ns);
				XPathNavigator xpathNavigator = docContext.Clone();
				xpathNavigator.MoveToRoot();
				ArrayList arrayList = null;
				foreach (Key key in xsltCompileContext._processor.KeyList)
				{
					if (key.Name == b)
					{
						Hashtable hashtable = key.GetKeys(xpathNavigator);
						if (hashtable == null)
						{
							hashtable = xsltCompileContext.BuildKeyTable(key, xpathNavigator);
							key.AddKey(xpathNavigator, hashtable);
						}
						XPathNodeIterator xpathNodeIterator = args[1] as XPathNodeIterator;
						if (xpathNodeIterator != null)
						{
							xpathNodeIterator = xpathNodeIterator.Clone();
							while (xpathNodeIterator.MoveNext())
							{
								XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
								arrayList = XsltCompileContext.FuncKey.AddToList(arrayList, (ArrayList)hashtable[xpathNavigator2.Value]);
							}
						}
						else
						{
							arrayList = XsltCompileContext.FuncKey.AddToList(arrayList, (ArrayList)hashtable[XsltCompileContext.XsltFunctionImpl.ToString(args[1])]);
						}
					}
				}
				if (arrayList == null)
				{
					return XPathEmptyIterator.Instance;
				}
				if (arrayList[0] is XPathNavigator)
				{
					return new XPathArrayIterator(arrayList);
				}
				return new XPathMultyIterator(arrayList);
			}

			// Token: 0x0600309F RID: 12447 RVA: 0x00168FF0 File Offset: 0x00167BF0
			private static ArrayList AddToList(ArrayList resultCollection, ArrayList newList)
			{
				if (newList == null)
				{
					return resultCollection;
				}
				if (resultCollection == null)
				{
					return newList;
				}
				if (!(resultCollection[0] is ArrayList))
				{
					ArrayList value = resultCollection;
					resultCollection = new ArrayList();
					resultCollection.Add(value);
				}
				resultCollection.Add(newList);
				return resultCollection;
			}
		}

		// Token: 0x020004B1 RID: 1201
		private class FuncFormatNumber : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x060030A0 RID: 12448 RVA: 0x0016902F File Offset: 0x00167C2F
			public FuncFormatNumber() : base(2, 3, XPathResultType.String, new XPathResultType[]
			{
				XPathResultType.Number,
				XPathResultType.String,
				XPathResultType.String
			})
			{
			}

			// Token: 0x060030A1 RID: 12449 RVA: 0x00169048 File Offset: 0x00167C48
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				DecimalFormat decimalFormat = ((XsltCompileContext)xsltContext).ResolveFormatName((args.Length == 3) ? XsltCompileContext.XsltFunctionImpl.ToString(args[2]) : null);
				return DecimalFormatter.Format(XsltCompileContext.XsltFunctionImpl.ToNumber(args[0]), XsltCompileContext.XsltFunctionImpl.ToString(args[1]), decimalFormat);
			}
		}

		// Token: 0x020004B2 RID: 1202
		private class FuncNodeSet : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x060030A2 RID: 12450 RVA: 0x00169088 File Offset: 0x00167C88
			public FuncNodeSet() : base(1, 1, XPathResultType.NodeSet, new XPathResultType[]
			{
				XPathResultType.String
			})
			{
			}

			// Token: 0x060030A3 RID: 12451 RVA: 0x0016909D File Offset: 0x00167C9D
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				return new XPathSingletonIterator(XsltCompileContext.XsltFunctionImpl.ToNavigator(args[0]));
			}
		}

		// Token: 0x020004B3 RID: 1203
		private class FuncExtension : XsltCompileContext.XsltFunctionImpl
		{
			// Token: 0x060030A4 RID: 12452 RVA: 0x001690AC File Offset: 0x00167CAC
			public FuncExtension(object extension, MethodInfo method)
			{
				this._extension = extension;
				this._method = method;
				XPathResultType xpathType = XsltCompileContext.GetXPathType(method.ReturnType);
				ParameterInfo[] parameters = method.GetParameters();
				int num = parameters.Length;
				int maxArgs = parameters.Length;
				this._types = new Type[parameters.Length];
				XPathResultType[] array = new XPathResultType[parameters.Length];
				bool flag = true;
				int num2 = parameters.Length - 1;
				while (0 <= num2)
				{
					this._types[num2] = parameters[num2].ParameterType;
					array[num2] = XsltCompileContext.GetXPathType(parameters[num2].ParameterType);
					if (flag)
					{
						if (parameters[num2].IsOptional)
						{
							num--;
						}
						else
						{
							flag = false;
						}
					}
					num2--;
				}
				base.Init(num, maxArgs, xpathType, array);
			}

			// Token: 0x060030A5 RID: 12453 RVA: 0x00169160 File Offset: 0x00167D60
			public override object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
			{
				int num = args.Length - 1;
				while (0 <= num)
				{
					args[num] = XsltCompileContext.XsltFunctionImpl.ConvertToXPathType(args[num], base.ArgTypes[num], this._types[num]);
					num--;
				}
				return this._method.Invoke(this._extension, args);
			}

			// Token: 0x04001AE5 RID: 6885
			private readonly object _extension;

			// Token: 0x04001AE6 RID: 6886
			private readonly MethodInfo _method;

			// Token: 0x04001AE7 RID: 6887
			private readonly Type[] _types;
		}
	}
}
