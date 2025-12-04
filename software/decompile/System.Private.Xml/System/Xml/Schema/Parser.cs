using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml.Schema
{
	// Token: 0x02000330 RID: 816
	internal sealed class Parser
	{
		// Token: 0x0600207E RID: 8318 RVA: 0x00112194 File Offset: 0x00110D94
		public Parser(SchemaType schemaType, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler)
		{
			this._schemaType = schemaType;
			this._nameTable = nameTable;
			this._schemaNames = schemaNames;
			this._eventHandler = eventHandler;
			this._xmlResolver = null;
			this._processMarkup = true;
			this._dummyDocument = new XmlDocument();
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x001121E8 File Offset: 0x00110DE8
		public SchemaType Parse(XmlReader reader, string targetNamespace)
		{
			this.StartParsing(reader, targetNamespace);
			while (this.ParseReaderNode() && reader.Read())
			{
			}
			return this.FinishParsing();
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x00112208 File Offset: 0x00110E08
		public void StartParsing(XmlReader reader, string targetNamespace)
		{
			this._reader = reader;
			this._positionInfo = PositionInfo.GetPositionInfo(reader);
			this._namespaceManager = reader.NamespaceManager;
			if (this._namespaceManager == null)
			{
				this._namespaceManager = new XmlNamespaceManager(this._nameTable);
				this._isProcessNamespaces = true;
			}
			else
			{
				this._isProcessNamespaces = false;
			}
			while (reader.NodeType != XmlNodeType.Element && reader.Read())
			{
			}
			this._markupDepth = int.MaxValue;
			this._schemaXmlDepth = reader.Depth;
			SchemaType rootType = this._schemaNames.SchemaTypeFromRoot(reader.LocalName, reader.NamespaceURI);
			string res;
			if (!this.CheckSchemaRoot(rootType, out res))
			{
				throw new XmlSchemaException(res, reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition);
			}
			if (this._schemaType == SchemaType.XSD)
			{
				this._schema = new XmlSchema();
				this._schema.BaseUri = new Uri(reader.BaseURI, UriKind.RelativeOrAbsolute);
				this._builder = new XsdBuilder(reader, this._namespaceManager, this._schema, this._nameTable, this._schemaNames, this._eventHandler);
				return;
			}
			this._xdrSchema = new SchemaInfo();
			this._xdrSchema.SchemaType = SchemaType.XDR;
			this._builder = new XdrBuilder(reader, this._namespaceManager, this._xdrSchema, targetNamespace, this._nameTable, this._schemaNames, this._eventHandler);
			((XdrBuilder)this._builder).XmlResolver = this._xmlResolver;
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0011237C File Offset: 0x00110F7C
		private bool CheckSchemaRoot(SchemaType rootType, [NotNullWhen(false)] out string code)
		{
			code = null;
			if (this._schemaType == SchemaType.None)
			{
				this._schemaType = rootType;
			}
			switch (rootType)
			{
			case SchemaType.None:
			case SchemaType.DTD:
				code = SR.Sch_SchemaRootExpected;
				if (this._schemaType == SchemaType.XSD)
				{
					code = SR.Sch_XSDSchemaRootExpected;
				}
				return false;
			case SchemaType.XDR:
				if (this._schemaType == SchemaType.XSD)
				{
					code = SR.Sch_XSDSchemaOnly;
					return false;
				}
				if (this._schemaType != SchemaType.XDR)
				{
					code = SR.Sch_MixSchemaTypes;
					return false;
				}
				break;
			case SchemaType.XSD:
				if (this._schemaType != SchemaType.XSD)
				{
					code = SR.Sch_MixSchemaTypes;
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x00112403 File Offset: 0x00111003
		public SchemaType FinishParsing()
		{
			return this._schemaType;
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x0011240B File Offset: 0x0011100B
		public XmlSchema XmlSchema
		{
			get
			{
				return this._schema;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x00112413 File Offset: 0x00111013
		internal XmlResolver XmlResolver
		{
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x0011241C File Offset: 0x0011101C
		public SchemaInfo XdrSchema
		{
			get
			{
				return this._xdrSchema;
			}
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x00112424 File Offset: 0x00111024
		public bool ParseReaderNode()
		{
			if (this._reader.Depth > this._markupDepth)
			{
				if (this._processMarkup)
				{
					this.ProcessAppInfoDocMarkup(false);
				}
				return true;
			}
			if (this._reader.NodeType == XmlNodeType.Element)
			{
				if (this._builder.ProcessElement(this._reader.Prefix, this._reader.LocalName, this._reader.NamespaceURI))
				{
					this._namespaceManager.PushScope();
					if (this._reader.MoveToFirstAttribute())
					{
						do
						{
							this._builder.ProcessAttribute(this._reader.Prefix, this._reader.LocalName, this._reader.NamespaceURI, this._reader.Value);
							if (Ref.Equal(this._reader.NamespaceURI, this._schemaNames.NsXmlNs) && this._isProcessNamespaces)
							{
								this._namespaceManager.AddNamespace((this._reader.Prefix.Length == 0) ? string.Empty : this._reader.LocalName, this._reader.Value);
							}
						}
						while (this._reader.MoveToNextAttribute());
						this._reader.MoveToElement();
					}
					this._builder.StartChildren();
					if (this._reader.IsEmptyElement)
					{
						this._namespaceManager.PopScope();
						this._builder.EndChildren();
						if (this._reader.Depth == this._schemaXmlDepth)
						{
							return false;
						}
					}
					else if (!this._builder.IsContentParsed())
					{
						this._markupDepth = this._reader.Depth;
						this._processMarkup = true;
						if (this._annotationNSManager == null)
						{
							this._annotationNSManager = new XmlNamespaceManager(this._nameTable);
							this._xmlns = this._nameTable.Add("xmlns");
						}
						this.ProcessAppInfoDocMarkup(true);
					}
				}
				else if (!this._reader.IsEmptyElement)
				{
					this._markupDepth = this._reader.Depth;
					this._processMarkup = false;
				}
			}
			else if (this._reader.NodeType == XmlNodeType.Text)
			{
				if (!this._xmlCharType.IsOnlyWhitespace(this._reader.Value))
				{
					this._builder.ProcessCData(this._reader.Value);
				}
			}
			else if (this._reader.NodeType == XmlNodeType.EntityReference || this._reader.NodeType == XmlNodeType.SignificantWhitespace || this._reader.NodeType == XmlNodeType.CDATA)
			{
				this._builder.ProcessCData(this._reader.Value);
			}
			else if (this._reader.NodeType == XmlNodeType.EndElement)
			{
				if (this._reader.Depth == this._markupDepth)
				{
					if (this._processMarkup)
					{
						XmlNodeList childNodes = this._parentNode.ChildNodes;
						XmlNode[] array = new XmlNode[childNodes.Count];
						for (int i = 0; i < childNodes.Count; i++)
						{
							array[i] = childNodes[i];
						}
						this._builder.ProcessMarkup(array);
						this._namespaceManager.PopScope();
						this._builder.EndChildren();
					}
					this._markupDepth = int.MaxValue;
				}
				else
				{
					this._namespaceManager.PopScope();
					this._builder.EndChildren();
				}
				if (this._reader.Depth == this._schemaXmlDepth)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x00112784 File Offset: 0x00111384
		private void ProcessAppInfoDocMarkup(bool root)
		{
			XmlNode newChild = null;
			switch (this._reader.NodeType)
			{
			case XmlNodeType.Element:
				this._annotationNSManager.PushScope();
				newChild = this.LoadElementNode(root);
				return;
			case XmlNodeType.Text:
				newChild = this._dummyDocument.CreateTextNode(this._reader.Value);
				break;
			case XmlNodeType.CDATA:
				newChild = this._dummyDocument.CreateCDataSection(this._reader.Value);
				break;
			case XmlNodeType.EntityReference:
				newChild = this._dummyDocument.CreateEntityReference(this._reader.Name);
				break;
			case XmlNodeType.ProcessingInstruction:
				newChild = this._dummyDocument.CreateProcessingInstruction(this._reader.Name, this._reader.Value);
				break;
			case XmlNodeType.Comment:
				newChild = this._dummyDocument.CreateComment(this._reader.Value);
				break;
			case XmlNodeType.Whitespace:
			case XmlNodeType.EndEntity:
				return;
			case XmlNodeType.SignificantWhitespace:
				newChild = this._dummyDocument.CreateSignificantWhitespace(this._reader.Value);
				break;
			case XmlNodeType.EndElement:
				this._annotationNSManager.PopScope();
				this._parentNode = this._parentNode.ParentNode;
				return;
			}
			this._parentNode.AppendChild(newChild);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x001128D4 File Offset: 0x001114D4
		private XmlElement LoadElementNode(bool root)
		{
			XmlReader reader = this._reader;
			bool isEmptyElement = reader.IsEmptyElement;
			XmlElement xmlElement = this._dummyDocument.CreateElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
			xmlElement.IsEmpty = isEmptyElement;
			if (root)
			{
				this._parentNode = xmlElement;
			}
			else
			{
				XmlAttributeCollection attributes = xmlElement.Attributes;
				if (reader.MoveToFirstAttribute())
				{
					do
					{
						if (Ref.Equal(reader.NamespaceURI, this._schemaNames.NsXmlNs))
						{
							this._annotationNSManager.AddNamespace((reader.Prefix.Length == 0) ? string.Empty : this._reader.LocalName, this._reader.Value);
						}
						XmlAttribute node = this.LoadAttributeNode();
						attributes.Append(node);
					}
					while (reader.MoveToNextAttribute());
				}
				reader.MoveToElement();
				string text = this._annotationNSManager.LookupNamespace(reader.Prefix);
				if (text == null)
				{
					XmlAttribute node2 = this.CreateXmlNsAttribute(reader.Prefix, this._namespaceManager.LookupNamespace(reader.Prefix));
					attributes.Append(node2);
				}
				else if (text.Length == 0)
				{
					string text2 = this._namespaceManager.LookupNamespace(reader.Prefix);
					if (text2 != string.Empty)
					{
						XmlAttribute node3 = this.CreateXmlNsAttribute(reader.Prefix, text2);
						attributes.Append(node3);
					}
				}
				while (reader.MoveToNextAttribute())
				{
					if (reader.Prefix.Length != 0 && this._annotationNSManager.LookupNamespace(reader.Prefix) == null)
					{
						XmlAttribute node4 = this.CreateXmlNsAttribute(reader.Prefix, this._namespaceManager.LookupNamespace(reader.Prefix));
						attributes.Append(node4);
					}
				}
				reader.MoveToElement();
				this._parentNode.AppendChild(xmlElement);
				if (!reader.IsEmptyElement)
				{
					this._parentNode = xmlElement;
				}
			}
			return xmlElement;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x00112AA4 File Offset: 0x001116A4
		private XmlAttribute CreateXmlNsAttribute(string prefix, string value)
		{
			XmlAttribute xmlAttribute;
			if (prefix.Length == 0)
			{
				xmlAttribute = this._dummyDocument.CreateAttribute(string.Empty, this._xmlns, "http://www.w3.org/2000/xmlns/");
			}
			else
			{
				xmlAttribute = this._dummyDocument.CreateAttribute(this._xmlns, prefix, "http://www.w3.org/2000/xmlns/");
			}
			xmlAttribute.AppendChild(this._dummyDocument.CreateTextNode(value));
			this._annotationNSManager.AddNamespace(prefix, value);
			return xmlAttribute;
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x00112B10 File Offset: 0x00111710
		private XmlAttribute LoadAttributeNode()
		{
			XmlReader reader = this._reader;
			XmlAttribute xmlAttribute = this._dummyDocument.CreateAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI);
			while (reader.ReadAttributeValue())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Text)
				{
					if (nodeType != XmlNodeType.EntityReference)
					{
						throw XmlLoader.UnexpectedNodeType(reader.NodeType);
					}
					xmlAttribute.AppendChild(this.LoadEntityReferenceInAttribute());
				}
				else
				{
					xmlAttribute.AppendChild(this._dummyDocument.CreateTextNode(reader.Value));
				}
			}
			return xmlAttribute;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x00112B94 File Offset: 0x00111794
		private XmlEntityReference LoadEntityReferenceInAttribute()
		{
			XmlEntityReference xmlEntityReference = this._dummyDocument.CreateEntityReference(this._reader.LocalName);
			if (!this._reader.CanResolveEntity)
			{
				return xmlEntityReference;
			}
			this._reader.ResolveEntity();
			while (this._reader.ReadAttributeValue())
			{
				XmlNodeType nodeType = this._reader.NodeType;
				if (nodeType != XmlNodeType.Text)
				{
					if (nodeType != XmlNodeType.EntityReference)
					{
						if (nodeType != XmlNodeType.EndEntity)
						{
							throw XmlLoader.UnexpectedNodeType(this._reader.NodeType);
						}
						if (xmlEntityReference.ChildNodes.Count == 0)
						{
							xmlEntityReference.AppendChild(this._dummyDocument.CreateTextNode(string.Empty));
						}
						return xmlEntityReference;
					}
					else
					{
						xmlEntityReference.AppendChild(this.LoadEntityReferenceInAttribute());
					}
				}
				else
				{
					xmlEntityReference.AppendChild(this._dummyDocument.CreateTextNode(this._reader.Value));
				}
			}
			return xmlEntityReference;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x00112C68 File Offset: 0x00111868
		public Task StartParsingAsync(XmlReader reader, string targetNamespace)
		{
			Parser.<StartParsingAsync>d__37 <StartParsingAsync>d__;
			<StartParsingAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<StartParsingAsync>d__.<>4__this = this;
			<StartParsingAsync>d__.reader = reader;
			<StartParsingAsync>d__.targetNamespace = targetNamespace;
			<StartParsingAsync>d__.<>1__state = -1;
			<StartParsingAsync>d__.<>t__builder.Start<Parser.<StartParsingAsync>d__37>(ref <StartParsingAsync>d__);
			return <StartParsingAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04001108 RID: 4360
		private SchemaType _schemaType;

		// Token: 0x04001109 RID: 4361
		private readonly XmlNameTable _nameTable;

		// Token: 0x0400110A RID: 4362
		private readonly SchemaNames _schemaNames;

		// Token: 0x0400110B RID: 4363
		private readonly ValidationEventHandler _eventHandler;

		// Token: 0x0400110C RID: 4364
		private XmlNamespaceManager _namespaceManager;

		// Token: 0x0400110D RID: 4365
		private XmlReader _reader;

		// Token: 0x0400110E RID: 4366
		private PositionInfo _positionInfo;

		// Token: 0x0400110F RID: 4367
		private bool _isProcessNamespaces;

		// Token: 0x04001110 RID: 4368
		private int _schemaXmlDepth;

		// Token: 0x04001111 RID: 4369
		private int _markupDepth;

		// Token: 0x04001112 RID: 4370
		private SchemaBuilder _builder;

		// Token: 0x04001113 RID: 4371
		private XmlSchema _schema;

		// Token: 0x04001114 RID: 4372
		private SchemaInfo _xdrSchema;

		// Token: 0x04001115 RID: 4373
		private XmlResolver _xmlResolver;

		// Token: 0x04001116 RID: 4374
		private readonly XmlDocument _dummyDocument;

		// Token: 0x04001117 RID: 4375
		private bool _processMarkup;

		// Token: 0x04001118 RID: 4376
		private XmlNode _parentNode;

		// Token: 0x04001119 RID: 4377
		private XmlNamespaceManager _annotationNSManager;

		// Token: 0x0400111A RID: 4378
		private string _xmlns;

		// Token: 0x0400111B RID: 4379
		private XmlCharType _xmlCharType = XmlCharType.Instance;
	}
}
