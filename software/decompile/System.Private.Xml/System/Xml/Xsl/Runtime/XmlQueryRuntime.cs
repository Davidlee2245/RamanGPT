using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Xml.Schema;
using System.Xml.XPath;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000513 RID: 1299
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlQueryRuntime
	{
		// Token: 0x06003325 RID: 13093 RVA: 0x001726D8 File Offset: 0x001712D8
		internal XmlQueryRuntime(XmlQueryStaticData data, object defaultDataSource, XmlResolver dataSources, XsltArgumentList argList, XmlSequenceWriter seqWrt)
		{
			string[] names = data.Names;
			Int32Pair[] filters = data.Filters;
			WhitespaceRuleLookup wsRules = (data.WhitespaceRules != null && data.WhitespaceRules.Count != 0) ? new WhitespaceRuleLookup(data.WhitespaceRules) : null;
			this._ctxt = new XmlQueryContext(this, defaultDataSource, dataSources, argList, wsRules);
			this._xsltLib = null;
			this._earlyInfo = data.EarlyBound;
			this._earlyObjects = ((this._earlyInfo != null) ? new object[this._earlyInfo.Length] : null);
			this._globalNames = data.GlobalNames;
			this._globalValues = ((this._globalNames != null) ? new object[this._globalNames.Length] : null);
			this._nameTableQuery = this._ctxt.QueryNameTable;
			this._atomizedNames = null;
			if (names != null)
			{
				XmlNameTable defaultNameTable = this._ctxt.DefaultNameTable;
				this._atomizedNames = new string[names.Length];
				if (defaultNameTable != this._nameTableQuery && defaultNameTable != null)
				{
					for (int i = 0; i < names.Length; i++)
					{
						string text = defaultNameTable.Get(names[i]);
						this._atomizedNames[i] = this._nameTableQuery.Add(text ?? names[i]);
					}
				}
				else
				{
					for (int i = 0; i < names.Length; i++)
					{
						this._atomizedNames[i] = this._nameTableQuery.Add(names[i]);
					}
				}
			}
			this._filters = null;
			if (filters != null)
			{
				this._filters = new XmlNavigatorFilter[filters.Length];
				for (int i = 0; i < filters.Length; i++)
				{
					this._filters[i] = XmlNavNameFilter.Create(this._atomizedNames[filters[i].Left], this._atomizedNames[filters[i].Right]);
				}
			}
			this._prefixMappingsList = data.PrefixMappingsList;
			this._types = data.Types;
			this._collations = data.Collations;
			this._docOrderCmp = new DocumentOrderComparer();
			this._indexes = null;
			this._stkOutput = new Stack<XmlQueryOutput>(16);
			this._output = new XmlQueryOutput(this, seqWrt);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x001728D6 File Offset: 0x001714D6
		public string[] DebugGetGlobalNames()
		{
			return this._globalNames;
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x001728E0 File Offset: 0x001714E0
		public IList DebugGetGlobalValue(string name)
		{
			for (int i = 0; i < this._globalNames.Length; i++)
			{
				if (this._globalNames[i] == name)
				{
					return (IList)this._globalValues[i];
				}
			}
			return null;
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x00172920 File Offset: 0x00171520
		public void DebugSetGlobalValue(string name, object value)
		{
			for (int i = 0; i < this._globalNames.Length; i++)
			{
				if (this._globalNames[i] == name)
				{
					this._globalValues[i] = (IList<XPathItem>)XmlAnyListConverter.ItemList.ChangeType(value, typeof(XPathItem[]), null);
					return;
				}
			}
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x00172974 File Offset: 0x00171574
		public object DebugGetXsltValue(IList seq)
		{
			if (seq != null && seq.Count == 1)
			{
				XPathItem xpathItem = seq[0] as XPathItem;
				if (xpathItem != null && !xpathItem.IsNode)
				{
					return xpathItem.TypedValue;
				}
				if (xpathItem is RtfNavigator)
				{
					return ((RtfNavigator)xpathItem).ToNavigator();
				}
			}
			return seq;
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x0600332A RID: 13098 RVA: 0x001729C1 File Offset: 0x001715C1
		public XmlQueryContext ExternalContext
		{
			get
			{
				return this._ctxt;
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x001729C9 File Offset: 0x001715C9
		public XsltLibrary XsltFunctions
		{
			get
			{
				if (this._xsltLib == null)
				{
					this._xsltLib = new XsltLibrary(this);
				}
				return this._xsltLib;
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x001729E8 File Offset: 0x001715E8
		public object GetEarlyBoundObject(int index)
		{
			object obj = this._earlyObjects[index];
			if (obj == null)
			{
				obj = this._earlyInfo[index].CreateObject();
				this._earlyObjects[index] = obj;
			}
			return obj;
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x00172A1C File Offset: 0x0017161C
		public bool EarlyBoundFunctionExists(string name, string namespaceUri)
		{
			if (this._earlyInfo == null)
			{
				return false;
			}
			for (int i = 0; i < this._earlyInfo.Length; i++)
			{
				if (namespaceUri == this._earlyInfo[i].NamespaceUri)
				{
					return new XmlExtensionFunction(name, namespaceUri, -1, this._earlyInfo[i].EarlyBoundType, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public).CanBind();
				}
			}
			return false;
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x00172A79 File Offset: 0x00171679
		public bool IsGlobalComputed(int index)
		{
			return this._globalValues[index] != null;
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x00172A86 File Offset: 0x00171686
		public object GetGlobalValue(int index)
		{
			return this._globalValues[index];
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x00172A90 File Offset: 0x00171690
		public void SetGlobalValue(int index, object value)
		{
			this._globalValues[index] = value;
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003331 RID: 13105 RVA: 0x00172A9B File Offset: 0x0017169B
		public XmlNameTable NameTable
		{
			get
			{
				return this._nameTableQuery;
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00172AA3 File Offset: 0x001716A3
		public string GetAtomizedName(int index)
		{
			return this._atomizedNames[index];
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x00172AAD File Offset: 0x001716AD
		public XmlNavigatorFilter GetNameFilter(int index)
		{
			return this._filters[index];
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x00172AB7 File Offset: 0x001716B7
		public XmlNavigatorFilter GetTypeFilter(XPathNodeType nodeType)
		{
			if (nodeType == XPathNodeType.All)
			{
				return XmlNavNeverFilter.Create();
			}
			if (nodeType == XPathNodeType.Attribute)
			{
				return XmlNavAttrFilter.Create();
			}
			return XmlNavTypeFilter.Create(nodeType);
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x00172AD4 File Offset: 0x001716D4
		public XmlQualifiedName ParseTagName(string tagName, int indexPrefixMappings)
		{
			string text;
			string name;
			string ns;
			this.ParseTagName(tagName, indexPrefixMappings, out text, out name, out ns);
			return new XmlQualifiedName(name, ns);
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x00172AF8 File Offset: 0x001716F8
		public XmlQualifiedName ParseTagName(string tagName, string ns)
		{
			string text;
			string name;
			ValidateNames.ParseQNameThrow(tagName, out text, out name);
			return new XmlQualifiedName(name, ns);
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x00172B18 File Offset: 0x00171718
		internal void ParseTagName(string tagName, int idxPrefixMappings, out string prefix, out string localName, out string ns)
		{
			ValidateNames.ParseQNameThrow(tagName, out prefix, out localName);
			ns = null;
			foreach (StringPair stringPair in this._prefixMappingsList[idxPrefixMappings])
			{
				if (prefix == stringPair.Left)
				{
					ns = stringPair.Right;
					break;
				}
			}
			if (ns != null)
			{
				return;
			}
			if (prefix.Length == 0)
			{
				ns = "";
				return;
			}
			if (prefix.Equals("xml"))
			{
				ns = "http://www.w3.org/XML/1998/namespace";
				return;
			}
			if (prefix.Equals("xmlns"))
			{
				ns = "http://www.w3.org/2000/xmlns/";
				return;
			}
			throw new XslTransformException(SR.Xslt_InvalidPrefix, new string[]
			{
				prefix
			});
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x00172BC8 File Offset: 0x001717C8
		public bool IsQNameEqual(XPathNavigator n1, XPathNavigator n2)
		{
			if (n1.NameTable == n2.NameTable)
			{
				return n1.LocalName == n2.LocalName && n1.NamespaceURI == n2.NamespaceURI;
			}
			return n1.LocalName == n2.LocalName && n1.NamespaceURI == n2.NamespaceURI;
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x00172C28 File Offset: 0x00171828
		public bool IsQNameEqual(XPathNavigator navigator, int indexLocalName, int indexNamespaceUri)
		{
			if (navigator.NameTable == this._nameTableQuery)
			{
				return this.GetAtomizedName(indexLocalName) == navigator.LocalName && this.GetAtomizedName(indexNamespaceUri) == navigator.NamespaceURI;
			}
			return this.GetAtomizedName(indexLocalName) == navigator.LocalName && this.GetAtomizedName(indexNamespaceUri) == navigator.NamespaceURI;
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x00172C8C File Offset: 0x0017188C
		internal XmlQueryType GetXmlType(int idxType)
		{
			return this._types[idxType];
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x00172C96 File Offset: 0x00171896
		public object ChangeTypeXsltArgument(int indexType, object value, Type destinationType)
		{
			return this.ChangeTypeXsltArgument(this.GetXmlType(indexType), value, destinationType);
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x00172CA8 File Offset: 0x001718A8
		internal object ChangeTypeXsltArgument(XmlQueryType xmlType, object value, Type destinationType)
		{
			XmlTypeCode typeCode = xmlType.TypeCode;
			if (typeCode <= XmlTypeCode.Node)
			{
				if (typeCode != XmlTypeCode.Item)
				{
					if (typeCode == XmlTypeCode.Node)
					{
						if (destinationType == XsltConvert.XPathNodeIteratorType)
						{
							value = new XPathArrayIterator((IList)value);
						}
						else if (destinationType == XsltConvert.XPathNavigatorArrayType)
						{
							IList<XPathNavigator> list = (IList<XPathNavigator>)value;
							XPathNavigator[] array = new XPathNavigator[list.Count];
							for (int i = 0; i < list.Count; i++)
							{
								array[i] = list[i];
							}
							value = array;
						}
					}
				}
				else
				{
					if (destinationType != XsltConvert.ObjectType)
					{
						throw new XslTransformException(SR.Xslt_UnsupportedClrType, new string[]
						{
							destinationType.Name
						});
					}
					IList<XPathItem> list2 = (IList<XPathItem>)value;
					if (list2.Count == 1)
					{
						XPathItem xpathItem = list2[0];
						if (xpathItem.IsNode)
						{
							RtfNavigator rtfNavigator = xpathItem as RtfNavigator;
							if (rtfNavigator != null)
							{
								value = rtfNavigator.ToNavigator();
							}
							else
							{
								value = new XPathArrayIterator((IList)value);
							}
						}
						else
						{
							value = xpathItem.TypedValue;
						}
					}
					else
					{
						value = new XPathArrayIterator((IList)value);
					}
				}
			}
			else if (typeCode != XmlTypeCode.String)
			{
				if (typeCode == XmlTypeCode.Double)
				{
					if (destinationType != XsltConvert.DoubleType)
					{
						value = Convert.ChangeType(value, destinationType, CultureInfo.InvariantCulture);
					}
				}
			}
			else if (destinationType == XsltConvert.DateTimeType)
			{
				value = XsltConvert.ToDateTime((string)value);
			}
			return value;
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x00172E1A File Offset: 0x00171A1A
		public object ChangeTypeXsltResult(int indexType, object value)
		{
			return this.ChangeTypeXsltResult(this.GetXmlType(indexType), value);
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x00172E2C File Offset: 0x00171A2C
		internal object ChangeTypeXsltResult(XmlQueryType xmlType, object value)
		{
			if (value == null)
			{
				throw new XslTransformException(SR.Xslt_ItemNull, new string[]
				{
					string.Empty
				});
			}
			XmlTypeCode typeCode = xmlType.TypeCode;
			if (typeCode <= XmlTypeCode.Node)
			{
				if (typeCode != XmlTypeCode.Item)
				{
					if (typeCode == XmlTypeCode.Node)
					{
						if (!xmlType.IsSingleton)
						{
							XPathArrayIterator xpathArrayIterator = value as XPathArrayIterator;
							if (xpathArrayIterator != null && xpathArrayIterator.AsList is XmlQueryNodeSequence)
							{
								value = (xpathArrayIterator.AsList as XmlQueryNodeSequence);
							}
							else
							{
								XmlQueryNodeSequence xmlQueryNodeSequence = new XmlQueryNodeSequence();
								IList list = value as IList;
								if (list != null)
								{
									for (int i = 0; i < list.Count; i++)
									{
										xmlQueryNodeSequence.Add(XmlQueryRuntime.EnsureNavigator(list[i]));
									}
								}
								else
								{
									foreach (object value2 in ((IEnumerable)value))
									{
										xmlQueryNodeSequence.Add(XmlQueryRuntime.EnsureNavigator(value2));
									}
								}
								value = xmlQueryNodeSequence;
							}
							value = ((XmlQueryNodeSequence)value).DocOrderDistinct(this._docOrderCmp);
						}
					}
				}
				else
				{
					Type type = value.GetType();
					XmlTypeCode typeCode2 = XsltConvert.InferXsltType(type).TypeCode;
					if (typeCode2 != XmlTypeCode.Item)
					{
						if (typeCode2 != XmlTypeCode.Node)
						{
							switch (typeCode2)
							{
							case XmlTypeCode.String:
								if (type == XsltConvert.DateTimeType)
								{
									value = new XmlQueryItemSequence(new XmlAtomicValue(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String), XsltConvert.ToString((DateTime)value)));
								}
								else
								{
									value = new XmlQueryItemSequence(new XmlAtomicValue(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String), value));
								}
								break;
							case XmlTypeCode.Boolean:
								value = new XmlQueryItemSequence(new XmlAtomicValue(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.Boolean), value));
								break;
							case XmlTypeCode.Double:
								value = new XmlQueryItemSequence(new XmlAtomicValue(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.Double), ((IConvertible)value).ToDouble(null)));
								break;
							}
						}
						else
						{
							value = this.ChangeTypeXsltResult(XmlQueryTypeFactory.NodeS, value);
						}
					}
					else if (value is XPathNodeIterator)
					{
						value = this.ChangeTypeXsltResult(XmlQueryTypeFactory.NodeS, value);
					}
					else
					{
						IXPathNavigable ixpathNavigable = value as IXPathNavigable;
						if (ixpathNavigable == null)
						{
							throw new XslTransformException(SR.Xslt_UnsupportedClrType, new string[]
							{
								type.Name
							});
						}
						if (value is XPathNavigator)
						{
							value = new XmlQueryNodeSequence((XPathNavigator)value);
						}
						else
						{
							value = new XmlQueryNodeSequence(ixpathNavigable.CreateNavigator());
						}
					}
				}
			}
			else if (typeCode != XmlTypeCode.String)
			{
				if (typeCode == XmlTypeCode.Double)
				{
					if (value.GetType() != XsltConvert.DoubleType)
					{
						value = ((IConvertible)value).ToDouble(null);
					}
				}
			}
			else if (value.GetType() == XsltConvert.DateTimeType)
			{
				value = XsltConvert.ToString((DateTime)value);
			}
			return value;
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x001730F8 File Offset: 0x00171CF8
		private static XPathNavigator EnsureNavigator(object value)
		{
			XPathNavigator xpathNavigator = value as XPathNavigator;
			if (xpathNavigator == null)
			{
				throw new XslTransformException(SR.Xslt_ItemNull, new string[]
				{
					string.Empty
				});
			}
			return xpathNavigator;
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0017312C File Offset: 0x00171D2C
		public bool MatchesXmlType(IList<XPathItem> seq, int indexType)
		{
			XmlQueryType xmlQueryType = this.GetXmlType(indexType);
			int count = seq.Count;
			XmlQueryCardinality xmlQueryCardinality;
			if (count != 0)
			{
				if (count != 1)
				{
					xmlQueryCardinality = XmlQueryCardinality.More;
				}
				else
				{
					xmlQueryCardinality = XmlQueryCardinality.One;
				}
			}
			else
			{
				xmlQueryCardinality = XmlQueryCardinality.Zero;
			}
			XmlQueryCardinality left = xmlQueryCardinality;
			if (!(left <= xmlQueryType.Cardinality))
			{
				return false;
			}
			xmlQueryType = xmlQueryType.Prime;
			for (int i = 0; i < seq.Count; i++)
			{
				if (!this.CreateXmlType(seq[0]).IsSubtypeOf(xmlQueryType))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x001731AD File Offset: 0x00171DAD
		public bool MatchesXmlType(XPathItem item, int indexType)
		{
			return this.CreateXmlType(item).IsSubtypeOf(this.GetXmlType(indexType));
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x001731C2 File Offset: 0x00171DC2
		public bool MatchesXmlType(IList<XPathItem> seq, XmlTypeCode code)
		{
			return seq.Count == 1 && this.MatchesXmlType(seq[0], code);
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x001731E0 File Offset: 0x00171DE0
		public bool MatchesXmlType(XPathItem item, XmlTypeCode code)
		{
			if (code > XmlTypeCode.AnyAtomicType)
			{
				return !item.IsNode && item.XmlType.TypeCode == code;
			}
			if (code == XmlTypeCode.Item)
			{
				return true;
			}
			if (code == XmlTypeCode.Node)
			{
				return item.IsNode;
			}
			if (code == XmlTypeCode.AnyAtomicType)
			{
				return !item.IsNode;
			}
			if (!item.IsNode)
			{
				return false;
			}
			switch (((XPathNavigator)item).NodeType)
			{
			case XPathNodeType.Root:
				return code == XmlTypeCode.Document;
			case XPathNodeType.Element:
				return code == XmlTypeCode.Element;
			case XPathNodeType.Attribute:
				return code == XmlTypeCode.Attribute;
			case XPathNodeType.Namespace:
				return code == XmlTypeCode.Namespace;
			case XPathNodeType.Text:
				return code == XmlTypeCode.Text;
			case XPathNodeType.SignificantWhitespace:
				return code == XmlTypeCode.Text;
			case XPathNodeType.Whitespace:
				return code == XmlTypeCode.Text;
			case XPathNodeType.ProcessingInstruction:
				return code == XmlTypeCode.ProcessingInstruction;
			case XPathNodeType.Comment:
				return code == XmlTypeCode.Comment;
			default:
				return false;
			}
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x001732A0 File Offset: 0x00171EA0
		private XmlQueryType CreateXmlType(XPathItem item)
		{
			if (!item.IsNode)
			{
				return XmlQueryTypeFactory.Type((XmlSchemaSimpleType)item.XmlType, true);
			}
			RtfNavigator rtfNavigator = item as RtfNavigator;
			if (rtfNavigator != null)
			{
				return XmlQueryTypeFactory.Node;
			}
			XPathNavigator xpathNavigator = (XPathNavigator)item;
			XPathNodeType nodeType = xpathNavigator.NodeType;
			if (nodeType > XPathNodeType.Element)
			{
				if (nodeType != XPathNodeType.Attribute)
				{
					return XmlQueryTypeFactory.Type(xpathNavigator.NodeType, XmlQualifiedNameTest.Wildcard, XmlSchemaComplexType.AnyType, false);
				}
				if (xpathNavigator.XmlType == null)
				{
					return XmlQueryTypeFactory.Type(xpathNavigator.NodeType, XmlQualifiedNameTest.New(xpathNavigator.LocalName, xpathNavigator.NamespaceURI), DatatypeImplementation.UntypedAtomicType, false);
				}
				return XmlQueryTypeFactory.Type(xpathNavigator.NodeType, XmlQualifiedNameTest.New(xpathNavigator.LocalName, xpathNavigator.NamespaceURI), xpathNavigator.XmlType, false);
			}
			else
			{
				if (xpathNavigator.XmlType == null)
				{
					return XmlQueryTypeFactory.Type(xpathNavigator.NodeType, XmlQualifiedNameTest.New(xpathNavigator.LocalName, xpathNavigator.NamespaceURI), XmlSchemaComplexType.UntypedAnyType, false);
				}
				return XmlQueryTypeFactory.Type(xpathNavigator.NodeType, XmlQualifiedNameTest.New(xpathNavigator.LocalName, xpathNavigator.NamespaceURI), xpathNavigator.XmlType, xpathNavigator.SchemaInfo.SchemaElement.IsNillable);
			}
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x001733B8 File Offset: 0x00171FB8
		public XmlCollation GetCollation(int index)
		{
			return this._collations[index];
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x001733C2 File Offset: 0x00171FC2
		public XmlCollation CreateCollation(string collation)
		{
			return XmlCollation.Create(collation);
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x001733CA File Offset: 0x00171FCA
		public int ComparePosition(XPathNavigator navigatorThis, XPathNavigator navigatorThat)
		{
			return this._docOrderCmp.Compare(navigatorThis, navigatorThat);
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x001733DC File Offset: 0x00171FDC
		public IList<XPathNavigator> DocOrderDistinct(IList<XPathNavigator> seq)
		{
			if (seq.Count <= 1)
			{
				return seq;
			}
			XmlQueryNodeSequence xmlQueryNodeSequence = (XmlQueryNodeSequence)seq;
			if (xmlQueryNodeSequence == null)
			{
				xmlQueryNodeSequence = new XmlQueryNodeSequence(seq);
			}
			return xmlQueryNodeSequence.DocOrderDistinct(this._docOrderCmp);
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x00173414 File Offset: 0x00172014
		public string GenerateId(XPathNavigator navigator)
		{
			return "ID" + this._docOrderCmp.GetDocumentIndex(navigator).ToString(CultureInfo.InvariantCulture) + navigator.UniqueId;
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0017344C File Offset: 0x0017204C
		public bool FindIndex(XPathNavigator context, int indexId, out XmlILIndex index)
		{
			XPathNavigator xpathNavigator = context.Clone();
			xpathNavigator.MoveToRoot();
			if (this._indexes != null && indexId < this._indexes.Length)
			{
				ArrayList arrayList = this._indexes[indexId];
				if (arrayList != null)
				{
					for (int i = 0; i < arrayList.Count; i += 2)
					{
						if (((XPathNavigator)arrayList[i]).IsSamePosition(xpathNavigator))
						{
							index = (XmlILIndex)arrayList[i + 1];
							return true;
						}
					}
				}
			}
			index = new XmlILIndex();
			return false;
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x001734C4 File Offset: 0x001720C4
		public void AddNewIndex(XPathNavigator context, int indexId, XmlILIndex index)
		{
			XPathNavigator xpathNavigator = context.Clone();
			xpathNavigator.MoveToRoot();
			if (this._indexes == null)
			{
				this._indexes = new ArrayList[indexId + 4];
			}
			else if (indexId >= this._indexes.Length)
			{
				ArrayList[] array = new ArrayList[indexId + 4];
				Array.Copy(this._indexes, array, this._indexes.Length);
				this._indexes = array;
			}
			ArrayList arrayList = this._indexes[indexId];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this._indexes[indexId] = arrayList;
			}
			arrayList.Add(xpathNavigator);
			arrayList.Add(index);
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x00173550 File Offset: 0x00172150
		public XmlQueryOutput Output
		{
			get
			{
				return this._output;
			}
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x00173558 File Offset: 0x00172158
		public void StartSequenceConstruction(out XmlQueryOutput output)
		{
			this._stkOutput.Push(this._output);
			output = (this._output = new XmlQueryOutput(this, new XmlCachedSequenceWriter()));
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x0017358C File Offset: 0x0017218C
		public IList<XPathItem> EndSequenceConstruction(out XmlQueryOutput output)
		{
			IList<XPathItem> resultSequence = ((XmlCachedSequenceWriter)this._output.SequenceWriter).ResultSequence;
			output = (this._output = this._stkOutput.Pop());
			return resultSequence;
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x001735C8 File Offset: 0x001721C8
		public void StartRtfConstruction(string baseUri, out XmlQueryOutput output)
		{
			this._stkOutput.Push(this._output);
			output = (this._output = new XmlQueryOutput(this, new XmlEventCache(baseUri, true)));
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x00173600 File Offset: 0x00172200
		public XPathNavigator EndRtfConstruction(out XmlQueryOutput output)
		{
			XmlEventCache xmlEventCache = (XmlEventCache)this._output.Writer;
			output = (this._output = this._stkOutput.Pop());
			xmlEventCache.EndEvents();
			return new RtfTreeNavigator(xmlEventCache, this._nameTableQuery);
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x00173646 File Offset: 0x00172246
		public XPathNavigator TextRtfConstruction(string text, string baseUri)
		{
			return new RtfTextNavigator(text, baseUri);
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x0017364F File Offset: 0x0017224F
		public void SendMessage(string message)
		{
			this._ctxt.OnXsltMessageEncountered(message);
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x0017365D File Offset: 0x0017225D
		public void ThrowException(string text)
		{
			throw new XslTransformException(text);
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x00173665 File Offset: 0x00172265
		internal static XPathNavigator SyncToNavigator(XPathNavigator navigatorThis, XPathNavigator navigatorThat)
		{
			if (navigatorThis == null || !navigatorThis.MoveTo(navigatorThat))
			{
				return navigatorThat.Clone();
			}
			return navigatorThis;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x0017367C File Offset: 0x0017227C
		public static int OnCurrentNodeChanged(XPathNavigator currentNode)
		{
			IXmlLineInfo xmlLineInfo = currentNode as IXmlLineInfo;
			if (xmlLineInfo != null && (currentNode.NodeType != XPathNodeType.Namespace || !XmlQueryRuntime.IsInheritedNamespace(currentNode)))
			{
				XmlQueryRuntime.OnCurrentNodeChanged2(currentNode.BaseURI, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition);
			}
			return 0;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x001736BC File Offset: 0x001722BC
		private static bool IsInheritedNamespace(XPathNavigator node)
		{
			XPathNavigator xpathNavigator = node.Clone();
			if (xpathNavigator.MoveToParent() && xpathNavigator.MoveToFirstNamespace(XPathNamespaceScope.Local))
			{
				while (xpathNavigator.LocalName != node.LocalName)
				{
					if (!xpathNavigator.MoveToNextNamespace(XPathNamespaceScope.Local))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x00070D8A File Offset: 0x0006F98A
		private static void OnCurrentNodeChanged2(string baseUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x04001CE6 RID: 7398
		private readonly XmlQueryContext _ctxt;

		// Token: 0x04001CE7 RID: 7399
		private XsltLibrary _xsltLib;

		// Token: 0x04001CE8 RID: 7400
		private readonly EarlyBoundInfo[] _earlyInfo;

		// Token: 0x04001CE9 RID: 7401
		private readonly object[] _earlyObjects;

		// Token: 0x04001CEA RID: 7402
		private readonly string[] _globalNames;

		// Token: 0x04001CEB RID: 7403
		private readonly object[] _globalValues;

		// Token: 0x04001CEC RID: 7404
		private readonly XmlNameTable _nameTableQuery;

		// Token: 0x04001CED RID: 7405
		private readonly string[] _atomizedNames;

		// Token: 0x04001CEE RID: 7406
		private readonly XmlNavigatorFilter[] _filters;

		// Token: 0x04001CEF RID: 7407
		private readonly StringPair[][] _prefixMappingsList;

		// Token: 0x04001CF0 RID: 7408
		private readonly XmlQueryType[] _types;

		// Token: 0x04001CF1 RID: 7409
		private readonly XmlCollation[] _collations;

		// Token: 0x04001CF2 RID: 7410
		private readonly DocumentOrderComparer _docOrderCmp;

		// Token: 0x04001CF3 RID: 7411
		private ArrayList[] _indexes;

		// Token: 0x04001CF4 RID: 7412
		private XmlQueryOutput _output;

		// Token: 0x04001CF5 RID: 7413
		private readonly Stack<XmlQueryOutput> _stkOutput;
	}
}
