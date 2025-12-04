using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050F RID: 1295
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlQueryContext
	{
		// Token: 0x060032BB RID: 12987 RVA: 0x00171134 File Offset: 0x0016FD34
		internal XmlQueryContext(XmlQueryRuntime runtime, object defaultDataSource, XmlResolver dataSources, XsltArgumentList argList, WhitespaceRuleLookup wsRules)
		{
			this._runtime = runtime;
			this._dataSources = dataSources;
			this._dataSourceCache = new Hashtable();
			this._argList = argList;
			this._wsRules = wsRules;
			if (defaultDataSource is XmlReader)
			{
				this._readerSettings = new QueryReaderSettings((XmlReader)defaultDataSource);
			}
			else
			{
				this._readerSettings = new QueryReaderSettings(new NameTable());
			}
			if (defaultDataSource is string)
			{
				this._defaultDataSource = this.GetDataSource(defaultDataSource as string, null);
				if (this._defaultDataSource == null)
				{
					throw new XslTransformException(SR.XmlIl_UnknownDocument, new string[]
					{
						defaultDataSource as string
					});
				}
			}
			else if (defaultDataSource != null)
			{
				this._defaultDataSource = this.ConstructDocument(defaultDataSource, null, null);
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x001711EA File Offset: 0x0016FDEA
		public XmlNameTable QueryNameTable
		{
			get
			{
				return this._readerSettings.NameTable;
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x001711F7 File Offset: 0x0016FDF7
		public XmlNameTable DefaultNameTable
		{
			get
			{
				if (this._defaultDataSource == null)
				{
					return null;
				}
				return this._defaultDataSource.NameTable;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x060032BE RID: 12990 RVA: 0x0017120E File Offset: 0x0016FE0E
		public XPathNavigator DefaultDataSource
		{
			get
			{
				if (this._defaultDataSource == null)
				{
					throw new XslTransformException(SR.XmlIl_NoDefaultDocument, new string[]
					{
						string.Empty
					});
				}
				return this._defaultDataSource;
			}
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x00171238 File Offset: 0x0016FE38
		public XPathNavigator GetDataSource(string uriRelative, string uriBase)
		{
			XPathNavigator xpathNavigator = null;
			try
			{
				Uri baseUri = (uriBase != null) ? this._dataSources.ResolveUri(null, uriBase) : null;
				Uri uri = this._dataSources.ResolveUri(baseUri, uriRelative);
				if (uri != null)
				{
					xpathNavigator = (this._dataSourceCache[uri] as XPathNavigator);
				}
				if (xpathNavigator == null)
				{
					object entity = this._dataSources.GetEntity(uri, null, null);
					if (entity != null)
					{
						xpathNavigator = this.ConstructDocument(entity, uriRelative, uri);
						this._dataSourceCache.Add(uri, xpathNavigator);
					}
				}
			}
			catch (XslTransformException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (!XmlException.IsCatchableException(ex))
				{
					throw;
				}
				throw new XslTransformException(ex, SR.XmlIl_DocumentLoadError, new string[]
				{
					uriRelative
				});
			}
			return xpathNavigator;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x001712F8 File Offset: 0x0016FEF8
		private XPathNavigator ConstructDocument(object dataSource, string uriRelative, Uri uriResolved)
		{
			Stream stream = dataSource as Stream;
			if (stream != null)
			{
				XmlReader xmlReader = this._readerSettings.CreateReader(stream, (uriResolved != null) ? uriResolved.ToString() : null);
				try
				{
					return new XPathDocument(WhitespaceRuleReader.CreateReader(xmlReader, this._wsRules), XmlSpace.Preserve).CreateNavigator();
				}
				finally
				{
					xmlReader.Close();
				}
			}
			if (dataSource is XmlReader)
			{
				return new XPathDocument(WhitespaceRuleReader.CreateReader(dataSource as XmlReader, this._wsRules), XmlSpace.Preserve).CreateNavigator();
			}
			if (!(dataSource is IXPathNavigable))
			{
				throw new XslTransformException(SR.XmlIl_CantResolveEntity, new string[]
				{
					uriRelative,
					dataSource.GetType().ToString()
				});
			}
			if (this._wsRules != null)
			{
				throw new XslTransformException(SR.XmlIl_CantStripNav, new string[]
				{
					string.Empty
				});
			}
			return (dataSource as IXPathNavigable).CreateNavigator();
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x001713E0 File Offset: 0x0016FFE0
		public object GetParameter(string localName, string namespaceUri)
		{
			if (this._argList == null)
			{
				return null;
			}
			return this._argList.GetParam(localName, namespaceUri);
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x001713F9 File Offset: 0x0016FFF9
		public object GetLateBoundObject(string namespaceUri)
		{
			if (this._argList == null)
			{
				return null;
			}
			return this._argList.GetExtensionObject(namespaceUri);
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x00171414 File Offset: 0x00170014
		public bool LateBoundFunctionExists(string name, string namespaceUri)
		{
			if (this._argList == null)
			{
				return false;
			}
			object extensionObject = this._argList.GetExtensionObject(namespaceUri);
			return extensionObject != null && new XmlExtensionFunction(name, namespaceUri, -1, extensionObject.GetType(), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public).CanBind();
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x00171454 File Offset: 0x00170054
		public IList<XPathItem> InvokeXsltLateBoundFunction(string name, string namespaceUri, IList<XPathItem>[] args)
		{
			object obj = (this._argList != null) ? this._argList.GetExtensionObject(namespaceUri) : null;
			if (obj == null)
			{
				throw new XslTransformException(SR.XmlIl_UnknownExtObj, new string[]
				{
					namespaceUri
				});
			}
			if (this._extFuncsLate == null)
			{
				this._extFuncsLate = new XmlExtensionFunctionTable();
			}
			XmlExtensionFunction xmlExtensionFunction = this._extFuncsLate.Bind(name, namespaceUri, args.Length, obj.GetType(), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			object[] array = new object[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				XmlQueryType xmlArgumentType = xmlExtensionFunction.GetXmlArgumentType(i);
				XmlTypeCode typeCode = xmlArgumentType.TypeCode;
				if (typeCode != XmlTypeCode.Item)
				{
					if (typeCode != XmlTypeCode.Node)
					{
						switch (typeCode)
						{
						case XmlTypeCode.String:
							array[i] = XsltConvert.ToString(args[i]);
							break;
						case XmlTypeCode.Boolean:
							array[i] = XsltConvert.ToBoolean(args[i]);
							break;
						case XmlTypeCode.Double:
							array[i] = XsltConvert.ToDouble(args[i]);
							break;
						}
					}
					else if (xmlArgumentType.IsSingleton)
					{
						array[i] = XsltConvert.ToNode(args[i]);
					}
					else
					{
						array[i] = XsltConvert.ToNodeSet(args[i]);
					}
				}
				else
				{
					array[i] = args[i];
				}
				Type clrArgumentType = xmlExtensionFunction.GetClrArgumentType(i);
				if (xmlArgumentType.TypeCode == XmlTypeCode.Item || !clrArgumentType.IsAssignableFrom(array[i].GetType()))
				{
					array[i] = this._runtime.ChangeTypeXsltArgument(xmlArgumentType, array[i], clrArgumentType);
				}
			}
			object obj2 = xmlExtensionFunction.Invoke(obj, array);
			if (obj2 == null && xmlExtensionFunction.ClrReturnType == XsltConvert.VoidType)
			{
				return XmlQueryNodeSequence.Empty;
			}
			return (IList<XPathItem>)this._runtime.ChangeTypeXsltResult(XmlQueryTypeFactory.ItemS, obj2);
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x001715FC File Offset: 0x001701FC
		public void OnXsltMessageEncountered(string message)
		{
			XsltMessageEncounteredEventHandler xsltMessageEncounteredEventHandler = (this._argList != null) ? this._argList.xsltMessageEncountered : null;
			if (xsltMessageEncounteredEventHandler != null)
			{
				xsltMessageEncounteredEventHandler(this, new XmlILQueryEventArgs(message));
			}
		}

		// Token: 0x04001CC6 RID: 7366
		private readonly XmlQueryRuntime _runtime;

		// Token: 0x04001CC7 RID: 7367
		private readonly XPathNavigator _defaultDataSource;

		// Token: 0x04001CC8 RID: 7368
		private readonly XmlResolver _dataSources;

		// Token: 0x04001CC9 RID: 7369
		private readonly Hashtable _dataSourceCache;

		// Token: 0x04001CCA RID: 7370
		private readonly XsltArgumentList _argList;

		// Token: 0x04001CCB RID: 7371
		private XmlExtensionFunctionTable _extFuncsLate;

		// Token: 0x04001CCC RID: 7372
		private readonly WhitespaceRuleLookup _wsRules;

		// Token: 0x04001CCD RID: 7373
		private readonly QueryReaderSettings _readerSettings;
	}
}
