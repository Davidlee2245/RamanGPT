using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;

namespace System.Xml.Schema
{
	// Token: 0x0200034B RID: 843
	internal sealed class XdrBuilder : SchemaBuilder
	{
		// Token: 0x060021F7 RID: 8695 RVA: 0x0011FFB4 File Offset: 0x0011EBB4
		internal XdrBuilder(XmlReader reader, XmlNamespaceManager curmgr, SchemaInfo sinfo, string targetNamspace, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
		{
			this._SchemaInfo = sinfo;
			this._TargetNamespace = targetNamspace;
			this._reader = reader;
			this._CurNsMgr = curmgr;
			this._validationEventHandler = eventhandler;
			this._StateHistory = new HWStack(10);
			this._ElementDef = new XdrBuilder.ElementContent();
			this._AttributeDef = new XdrBuilder.AttributeContent();
			this._GroupStack = new HWStack(10);
			this._GroupDef = new XdrBuilder.GroupContent();
			this._NameTable = nameTable;
			this._SchemaNames = schemaNames;
			this._CurState = XdrBuilder.s_schemaEntries[0];
			this._positionInfo = PositionInfo.GetPositionInfo(this._reader);
			this._xmlResolver = null;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x00120068 File Offset: 0x0011EC68
		internal override bool ProcessElement(string prefix, string name, string ns)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, XmlSchemaDatatype.XdrCanonizeUri(ns, this._NameTable, this._SchemaNames));
			if (this.GetNextState(xmlQualifiedName))
			{
				this.Push();
				if (this._CurState._InitFunc != null)
				{
					this._CurState._InitFunc(this, xmlQualifiedName);
				}
				return true;
			}
			if (!this.IsSkipableElement(xmlQualifiedName))
			{
				this.SendValidationEvent(SR.Sch_UnsupportedElement, XmlQualifiedName.ToString(name, prefix));
			}
			return false;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x001200DC File Offset: 0x0011ECDC
		internal override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, XmlSchemaDatatype.XdrCanonizeUri(ns, this._NameTable, this._SchemaNames));
			int i = 0;
			while (i < this._CurState._Attributes.Length)
			{
				XdrBuilder.XdrAttributeEntry xdrAttributeEntry = this._CurState._Attributes[i];
				if (this._SchemaNames.TokenToQName[(int)xdrAttributeEntry._Attribute].Equals(xmlQualifiedName))
				{
					XdrBuilder.XdrBuildFunction buildFunc = xdrAttributeEntry._BuildFunc;
					if (xdrAttributeEntry._Datatype.TokenizedType == XmlTokenizedType.QName)
					{
						string text;
						XmlQualifiedName xmlQualifiedName2 = XmlQualifiedName.Parse(value, this._CurNsMgr, out text);
						xmlQualifiedName2.Atomize(this._NameTable);
						if (text.Length != 0)
						{
							if (xdrAttributeEntry._Attribute != SchemaNames.Token.SchemaType)
							{
								throw new XmlException(SR.Xml_UnexpectedToken, "NAME");
							}
						}
						else if (this.IsGlobal(xdrAttributeEntry._SchemaFlags))
						{
							xmlQualifiedName2 = new XmlQualifiedName(xmlQualifiedName2.Name, this._TargetNamespace);
						}
						else
						{
							xmlQualifiedName2 = new XmlQualifiedName(xmlQualifiedName2.Name);
						}
						buildFunc(this, xmlQualifiedName2, text);
						return;
					}
					buildFunc(this, xdrAttributeEntry._Datatype.ParseValue(value, this._NameTable, this._CurNsMgr), string.Empty);
					return;
				}
				else
				{
					i++;
				}
			}
			if (ns == this._SchemaNames.NsXmlNs && XdrBuilder.IsXdrSchema(value))
			{
				this.LoadSchema(value);
				return;
			}
			if (!this.IsSkipableAttribute(xmlQualifiedName))
			{
				this.SendValidationEvent(SR.Sch_UnsupportedAttribute, XmlQualifiedName.ToString(xmlQualifiedName.Name, prefix));
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (set) Token: 0x060021FA RID: 8698 RVA: 0x00120246 File Offset: 0x0011EE46
		internal XmlResolver XmlResolver
		{
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x00120250 File Offset: 0x0011EE50
		private bool LoadSchema(string uri)
		{
			if (this._xmlResolver == null)
			{
				return false;
			}
			uri = this._NameTable.Add(uri);
			if (this._SchemaInfo.TargetNamespaces.ContainsKey(uri))
			{
				return false;
			}
			SchemaInfo schemaInfo = null;
			Uri baseUri = this._xmlResolver.ResolveUri(null, this._reader.BaseURI);
			XmlReader xmlReader = null;
			try
			{
				Uri uri2 = this._xmlResolver.ResolveUri(baseUri, uri.Substring("x-schema:".Length));
				Stream input = (Stream)this._xmlResolver.GetEntity(uri2, null, null);
				xmlReader = new XmlTextReader(uri2.ToString(), input, this._NameTable);
				schemaInfo = new SchemaInfo();
				Parser parser = new Parser(SchemaType.XDR, this._NameTable, this._SchemaNames, this._validationEventHandler);
				parser.XmlResolver = this._xmlResolver;
				parser.Parse(xmlReader, uri);
				schemaInfo = parser.XdrSchema;
			}
			catch (XmlException ex)
			{
				this.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
				{
					uri,
					ex.Message
				}, XmlSeverityType.Warning);
				schemaInfo = null;
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
			if (schemaInfo != null && schemaInfo.ErrorCount == 0)
			{
				this._SchemaInfo.Add(schemaInfo, this._validationEventHandler);
				return true;
			}
			return false;
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x0012039C File Offset: 0x0011EF9C
		internal static bool IsXdrSchema(string uri)
		{
			return uri.Length >= "x-schema:".Length && string.Compare(uri, 0, "x-schema:", 0, "x-schema:".Length, StringComparison.Ordinal) == 0 && !uri.StartsWith("x-schema:#", StringComparison.Ordinal);
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContentParsed()
		{
			return true;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000877AA File Offset: 0x000863AA
		internal override void ProcessMarkup(XmlNode[] markup)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x001203DB File Offset: 0x0011EFDB
		internal override void ProcessCData(string value)
		{
			if (this._CurState._AllowText)
			{
				this._Text = value;
				return;
			}
			this.SendValidationEvent(SR.Sch_TextNotAllowed, value);
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x001203FE File Offset: 0x0011EFFE
		internal override void StartChildren()
		{
			if (this._CurState._BeginChildFunc != null)
			{
				this._CurState._BeginChildFunc(this);
			}
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0012041E File Offset: 0x0011F01E
		internal override void EndChildren()
		{
			if (this._CurState._EndChildFunc != null)
			{
				this._CurState._EndChildFunc(this);
			}
			this.Pop();
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x00120444 File Offset: 0x0011F044
		private void Push()
		{
			this._StateHistory.Push();
			this._StateHistory[this._StateHistory.Length - 1] = this._CurState;
			this._CurState = this._NextState;
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0012047C File Offset: 0x0011F07C
		private void Pop()
		{
			this._CurState = (XdrBuilder.XdrEntry)this._StateHistory.Pop();
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00120494 File Offset: 0x0011F094
		private void PushGroupInfo()
		{
			this._GroupStack.Push();
			this._GroupStack[this._GroupStack.Length - 1] = XdrBuilder.GroupContent.Copy(this._GroupDef);
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x001204C5 File Offset: 0x0011F0C5
		private void PopGroupInfo()
		{
			this._GroupDef = (XdrBuilder.GroupContent)this._GroupStack.Pop();
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x001204DD File Offset: 0x0011F0DD
		private static void XDR_InitRoot(XdrBuilder builder, object obj)
		{
			builder._SchemaInfo.SchemaType = SchemaType.XDR;
			builder._ElementDef._ElementDecl = null;
			builder._ElementDef._AttDefList = null;
			builder._AttributeDef._AttDef = null;
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0012050F File Offset: 0x0011F10F
		private static void XDR_BuildRoot_Name(XdrBuilder builder, object obj, string prefix)
		{
			builder._XdrName = (string)obj;
			builder._XdrPrefix = prefix;
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x00070D8A File Offset: 0x0006F98A
		private static void XDR_BuildRoot_ID(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x00120524 File Offset: 0x0011F124
		private static void XDR_BeginRoot(XdrBuilder builder)
		{
			if (builder._TargetNamespace == null)
			{
				if (builder._XdrName != null)
				{
					builder._TargetNamespace = builder._NameTable.Add("x-schema:#" + builder._XdrName);
				}
				else
				{
					builder._TargetNamespace = string.Empty;
				}
			}
			builder._SchemaInfo.TargetNamespaces.Add(builder._TargetNamespace, true);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x00120588 File Offset: 0x0011F188
		private static void XDR_EndRoot(XdrBuilder builder)
		{
			while (builder._UndefinedAttributeTypes != null)
			{
				XmlQualifiedName xmlQualifiedName = builder._UndefinedAttributeTypes._TypeName;
				if (xmlQualifiedName.Namespace.Length == 0)
				{
					xmlQualifiedName = new XmlQualifiedName(xmlQualifiedName.Name, builder._TargetNamespace);
				}
				SchemaAttDef schemaAttDef;
				if (builder._SchemaInfo.AttributeDecls.TryGetValue(xmlQualifiedName, out schemaAttDef))
				{
					builder._UndefinedAttributeTypes._Attdef = schemaAttDef.Clone();
					builder._UndefinedAttributeTypes._Attdef.Name = xmlQualifiedName;
					builder.XDR_CheckAttributeDefault(builder._UndefinedAttributeTypes, builder._UndefinedAttributeTypes._Attdef);
				}
				else
				{
					builder.SendValidationEvent(SR.Sch_UndeclaredAttribute, xmlQualifiedName.Name);
				}
				builder._UndefinedAttributeTypes = builder._UndefinedAttributeTypes._Next;
			}
			foreach (object obj in builder._UndeclaredElements.Values)
			{
				SchemaElementDecl schemaElementDecl = (SchemaElementDecl)obj;
				builder.SendValidationEvent(SR.Sch_UndeclaredElement, XmlQualifiedName.ToString(schemaElementDecl.Name.Name, schemaElementDecl.Prefix));
			}
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x001206B0 File Offset: 0x0011F2B0
		private static void XDR_InitElementType(XdrBuilder builder, object obj)
		{
			builder._ElementDef._ElementDecl = new SchemaElementDecl();
			builder._contentValidator = new ParticleContentValidator(XmlSchemaContentType.Mixed);
			builder._contentValidator.IsOpen = true;
			builder._ElementDef._ContentAttr = 0;
			builder._ElementDef._OrderAttr = 0;
			builder._ElementDef._MasterGroupRequired = false;
			builder._ElementDef._ExistTerminal = false;
			builder._ElementDef._AllowDataType = true;
			builder._ElementDef._HasDataType = false;
			builder._ElementDef._EnumerationRequired = false;
			builder._ElementDef._AttDefList = new Hashtable();
			builder._ElementDef._MaxLength = uint.MaxValue;
			builder._ElementDef._MinLength = uint.MaxValue;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x00120764 File Offset: 0x0011F364
		private static void XDR_BuildElementType_Name(XdrBuilder builder, object obj, string prefix)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
			if (builder._SchemaInfo.ElementDecls.ContainsKey(xmlQualifiedName))
			{
				builder.SendValidationEvent(SR.Sch_DupElementDecl, XmlQualifiedName.ToString(xmlQualifiedName.Name, prefix));
			}
			builder._ElementDef._ElementDecl.Name = xmlQualifiedName;
			builder._ElementDef._ElementDecl.Prefix = prefix;
			builder._SchemaInfo.ElementDecls.Add(xmlQualifiedName, builder._ElementDef._ElementDecl);
			if (builder._UndeclaredElements[xmlQualifiedName] != null)
			{
				builder._UndeclaredElements.Remove(xmlQualifiedName);
			}
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x001207FA File Offset: 0x0011F3FA
		private static void XDR_BuildElementType_Content(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._ContentAttr = builder.GetContent((XmlQualifiedName)obj);
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x00120813 File Offset: 0x0011F413
		private static void XDR_BuildElementType_Model(XdrBuilder builder, object obj, string prefix)
		{
			builder._contentValidator.IsOpen = builder.GetModel((XmlQualifiedName)obj);
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x0012082C File Offset: 0x0011F42C
		private static void XDR_BuildElementType_Order(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._OrderAttr = (builder._GroupDef._Order = builder.GetOrder((XmlQualifiedName)obj));
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x00120860 File Offset: 0x0011F460
		private static void XDR_BuildElementType_DtType(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._HasDataType = true;
			string text = ((string)obj).Trim();
			if (text.Length == 0)
			{
				builder.SendValidationEvent(SR.Sch_MissDtvalue);
				return;
			}
			XmlSchemaDatatype xmlSchemaDatatype = XmlSchemaDatatype.FromXdrName(text);
			if (xmlSchemaDatatype == null)
			{
				builder.SendValidationEvent(SR.Sch_UnknownDtType, text);
			}
			builder._ElementDef._ElementDecl.Datatype = xmlSchemaDatatype;
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x001208C0 File Offset: 0x0011F4C0
		private static void XDR_BuildElementType_DtValues(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._EnumerationRequired = true;
			builder._ElementDef._ElementDecl.Values = new List<string>((string[])obj);
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x001208E9 File Offset: 0x0011F4E9
		private static void XDR_BuildElementType_DtMaxLength(XdrBuilder builder, object obj, string prefix)
		{
			XdrBuilder.ParseDtMaxLength(ref builder._ElementDef._MaxLength, obj, builder);
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x001208FD File Offset: 0x0011F4FD
		private static void XDR_BuildElementType_DtMinLength(XdrBuilder builder, object obj, string prefix)
		{
			XdrBuilder.ParseDtMinLength(ref builder._ElementDef._MinLength, obj, builder);
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x00120914 File Offset: 0x0011F514
		private static void XDR_BeginElementType(XdrBuilder builder)
		{
			string text = null;
			string msg = null;
			if (builder._ElementDef._ElementDecl.Name.IsEmpty)
			{
				text = SR.Sch_MissAttribute;
				msg = "name";
			}
			else
			{
				if (builder._ElementDef._HasDataType)
				{
					if (!builder._ElementDef._AllowDataType)
					{
						text = SR.Sch_DataTypeTextOnly;
						goto IL_1F4;
					}
					builder._ElementDef._ContentAttr = 2;
				}
				else if (builder._ElementDef._ContentAttr == 0)
				{
					switch (builder._ElementDef._OrderAttr)
					{
					case 0:
						builder._ElementDef._ContentAttr = 3;
						builder._ElementDef._OrderAttr = 1;
						break;
					case 1:
						builder._ElementDef._ContentAttr = 3;
						break;
					case 2:
						builder._ElementDef._ContentAttr = 4;
						break;
					case 3:
						builder._ElementDef._ContentAttr = 4;
						break;
					}
				}
				bool isOpen = builder._contentValidator.IsOpen;
				XdrBuilder.ElementContent elementDef = builder._ElementDef;
				switch (builder._ElementDef._ContentAttr)
				{
				case 1:
					builder._ElementDef._ElementDecl.ContentValidator = ContentValidator.Empty;
					builder._contentValidator = null;
					break;
				case 2:
					builder._ElementDef._ElementDecl.ContentValidator = ContentValidator.TextOnly;
					builder._GroupDef._Order = 1;
					builder._contentValidator = null;
					break;
				case 3:
					if (elementDef._OrderAttr != 0 && elementDef._OrderAttr != 1)
					{
						text = SR.Sch_MixedMany;
						goto IL_1F4;
					}
					builder._GroupDef._Order = 1;
					elementDef._MasterGroupRequired = true;
					builder._contentValidator.IsOpen = isOpen;
					break;
				case 4:
					builder._contentValidator = new ParticleContentValidator(XmlSchemaContentType.ElementOnly);
					if (elementDef._OrderAttr == 0)
					{
						builder._GroupDef._Order = 2;
					}
					elementDef._MasterGroupRequired = true;
					builder._contentValidator.IsOpen = isOpen;
					break;
				}
				if (elementDef._ContentAttr == 3 || elementDef._ContentAttr == 4)
				{
					builder._contentValidator.Start();
					builder._contentValidator.OpenGroup();
				}
			}
			IL_1F4:
			if (text != null)
			{
				builder.SendValidationEvent(text, msg);
			}
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x00120B20 File Offset: 0x0011F720
		private static void XDR_EndElementType(XdrBuilder builder)
		{
			SchemaElementDecl elementDecl = builder._ElementDef._ElementDecl;
			if (builder._UndefinedAttributeTypes != null && builder._ElementDef._AttDefList != null)
			{
				XdrBuilder.DeclBaseInfo declBaseInfo = builder._UndefinedAttributeTypes;
				XdrBuilder.DeclBaseInfo declBaseInfo2 = declBaseInfo;
				while (declBaseInfo != null)
				{
					SchemaAttDef schemaAttDef = null;
					if (declBaseInfo._ElementDecl == elementDecl)
					{
						XmlQualifiedName typeName = declBaseInfo._TypeName;
						schemaAttDef = (SchemaAttDef)builder._ElementDef._AttDefList[typeName];
						if (schemaAttDef != null)
						{
							declBaseInfo._Attdef = schemaAttDef.Clone();
							declBaseInfo._Attdef.Name = typeName;
							builder.XDR_CheckAttributeDefault(declBaseInfo, schemaAttDef);
							if (declBaseInfo == builder._UndefinedAttributeTypes)
							{
								declBaseInfo = (builder._UndefinedAttributeTypes = declBaseInfo._Next);
								declBaseInfo2 = declBaseInfo;
							}
							else
							{
								declBaseInfo2._Next = declBaseInfo._Next;
								declBaseInfo = declBaseInfo2._Next;
							}
						}
					}
					if (schemaAttDef == null)
					{
						if (declBaseInfo != builder._UndefinedAttributeTypes)
						{
							declBaseInfo2 = declBaseInfo2._Next;
						}
						declBaseInfo = declBaseInfo._Next;
					}
				}
			}
			if (builder._ElementDef._MasterGroupRequired)
			{
				builder._contentValidator.CloseGroup();
				if (!builder._ElementDef._ExistTerminal)
				{
					if (builder._contentValidator.IsOpen)
					{
						builder._ElementDef._ElementDecl.ContentValidator = ContentValidator.Any;
						builder._contentValidator = null;
					}
					else if (builder._ElementDef._ContentAttr != 3)
					{
						builder.SendValidationEvent(SR.Sch_ElementMissing);
					}
				}
				else if (builder._GroupDef._Order == 1)
				{
					builder._contentValidator.AddStar();
				}
			}
			if (elementDecl.Datatype != null)
			{
				XmlTokenizedType tokenizedType = elementDecl.Datatype.TokenizedType;
				if (tokenizedType == XmlTokenizedType.ENUMERATION && !builder._ElementDef._EnumerationRequired)
				{
					builder.SendValidationEvent(SR.Sch_MissDtvaluesAttribute);
				}
				if (tokenizedType != XmlTokenizedType.ENUMERATION && builder._ElementDef._EnumerationRequired)
				{
					builder.SendValidationEvent(SR.Sch_RequireEnumeration);
				}
			}
			XdrBuilder.CompareMinMaxLength(builder._ElementDef._MinLength, builder._ElementDef._MaxLength, builder);
			elementDecl.MaxLength = (long)((ulong)builder._ElementDef._MaxLength);
			elementDecl.MinLength = (long)((ulong)builder._ElementDef._MinLength);
			if (builder._contentValidator != null)
			{
				builder._ElementDef._ElementDecl.ContentValidator = builder._contentValidator.Finish(true);
				builder._contentValidator = null;
			}
			builder._ElementDef._ElementDecl = null;
			builder._ElementDef._AttDefList = null;
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x00120D5C File Offset: 0x0011F95C
		private static void XDR_InitAttributeType(XdrBuilder builder, object obj)
		{
			XdrBuilder.AttributeContent attributeDef = builder._AttributeDef;
			attributeDef._AttDef = new SchemaAttDef(XmlQualifiedName.Empty, null);
			attributeDef._Required = false;
			attributeDef._Prefix = null;
			attributeDef._Default = null;
			attributeDef._MinVal = 0U;
			attributeDef._MaxVal = 1U;
			attributeDef._EnumerationRequired = false;
			attributeDef._HasDataType = false;
			attributeDef._Global = (builder._StateHistory.Length == 2);
			attributeDef._MaxLength = uint.MaxValue;
			attributeDef._MinLength = uint.MaxValue;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00120DD4 File Offset: 0x0011F9D4
		private static void XDR_BuildAttributeType_Name(XdrBuilder builder, object obj, string prefix)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
			builder._AttributeDef._Name = xmlQualifiedName;
			builder._AttributeDef._Prefix = prefix;
			builder._AttributeDef._AttDef.Name = xmlQualifiedName;
			if (builder._ElementDef._ElementDecl != null)
			{
				if (builder._ElementDef._AttDefList[xmlQualifiedName] == null)
				{
					builder._ElementDef._AttDefList.Add(xmlQualifiedName, builder._AttributeDef._AttDef);
					return;
				}
				builder.SendValidationEvent(SR.Sch_DupAttribute, XmlQualifiedName.ToString(xmlQualifiedName.Name, prefix));
				return;
			}
			else
			{
				xmlQualifiedName = new XmlQualifiedName(xmlQualifiedName.Name, builder._TargetNamespace);
				builder._AttributeDef._AttDef.Name = xmlQualifiedName;
				if (!builder._SchemaInfo.AttributeDecls.ContainsKey(xmlQualifiedName))
				{
					builder._SchemaInfo.AttributeDecls.Add(xmlQualifiedName, builder._AttributeDef._AttDef);
					return;
				}
				builder.SendValidationEvent(SR.Sch_DupAttribute, XmlQualifiedName.ToString(xmlQualifiedName.Name, prefix));
				return;
			}
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x00120ED0 File Offset: 0x0011FAD0
		private static void XDR_BuildAttributeType_Required(XdrBuilder builder, object obj, string prefix)
		{
			builder._AttributeDef._Required = XdrBuilder.IsYes(obj, builder);
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x00120EE4 File Offset: 0x0011FAE4
		private static void XDR_BuildAttributeType_Default(XdrBuilder builder, object obj, string prefix)
		{
			builder._AttributeDef._Default = obj;
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x00120EF4 File Offset: 0x0011FAF4
		private static void XDR_BuildAttributeType_DtType(XdrBuilder builder, object obj, string prefix)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
			builder._AttributeDef._HasDataType = true;
			builder._AttributeDef._AttDef.Datatype = builder.CheckDatatype(xmlQualifiedName.Name);
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x00120F30 File Offset: 0x0011FB30
		private static void XDR_BuildAttributeType_DtValues(XdrBuilder builder, object obj, string prefix)
		{
			builder._AttributeDef._EnumerationRequired = true;
			builder._AttributeDef._AttDef.Values = new List<string>((string[])obj);
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x00120F59 File Offset: 0x0011FB59
		private static void XDR_BuildAttributeType_DtMaxLength(XdrBuilder builder, object obj, string prefix)
		{
			XdrBuilder.ParseDtMaxLength(ref builder._AttributeDef._MaxLength, obj, builder);
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x00120F6D File Offset: 0x0011FB6D
		private static void XDR_BuildAttributeType_DtMinLength(XdrBuilder builder, object obj, string prefix)
		{
			XdrBuilder.ParseDtMinLength(ref builder._AttributeDef._MinLength, obj, builder);
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x00120F81 File Offset: 0x0011FB81
		private static void XDR_BeginAttributeType(XdrBuilder builder)
		{
			if (builder._AttributeDef._Name.IsEmpty)
			{
				builder.SendValidationEvent(SR.Sch_MissAttribute);
			}
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x00120FA0 File Offset: 0x0011FBA0
		private static void XDR_EndAttributeType(XdrBuilder builder)
		{
			string text = null;
			if (builder._AttributeDef._HasDataType && builder._AttributeDef._AttDef.Datatype != null)
			{
				XmlTokenizedType tokenizedType = builder._AttributeDef._AttDef.Datatype.TokenizedType;
				if (tokenizedType == XmlTokenizedType.ENUMERATION && !builder._AttributeDef._EnumerationRequired)
				{
					text = SR.Sch_MissDtvaluesAttribute;
					goto IL_164;
				}
				if (tokenizedType != XmlTokenizedType.ENUMERATION && builder._AttributeDef._EnumerationRequired)
				{
					text = SR.Sch_RequireEnumeration;
					goto IL_164;
				}
				if (builder._AttributeDef._Default != null && tokenizedType == XmlTokenizedType.ID)
				{
					text = SR.Sch_DefaultIdValue;
					goto IL_164;
				}
			}
			else
			{
				builder._AttributeDef._AttDef.Datatype = XmlSchemaDatatype.FromXmlTokenizedType(XmlTokenizedType.CDATA);
			}
			XdrBuilder.CompareMinMaxLength(builder._AttributeDef._MinLength, builder._AttributeDef._MaxLength, builder);
			builder._AttributeDef._AttDef.MaxLength = (long)((ulong)builder._AttributeDef._MaxLength);
			builder._AttributeDef._AttDef.MinLength = (long)((ulong)builder._AttributeDef._MinLength);
			if (builder._AttributeDef._Default != null)
			{
				builder._AttributeDef._AttDef.DefaultValueRaw = (builder._AttributeDef._AttDef.DefaultValueExpanded = (string)builder._AttributeDef._Default);
				builder.CheckDefaultAttValue(builder._AttributeDef._AttDef);
			}
			builder.SetAttributePresence(builder._AttributeDef._AttDef, builder._AttributeDef._Required);
			IL_164:
			if (text != null)
			{
				builder.SendValidationEvent(text);
			}
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x0012111C File Offset: 0x0011FD1C
		private static void XDR_InitElement(XdrBuilder builder, object obj)
		{
			if (builder._ElementDef._HasDataType || builder._ElementDef._ContentAttr == 1 || builder._ElementDef._ContentAttr == 2)
			{
				builder.SendValidationEvent(SR.Sch_ElementNotAllowed);
			}
			builder._ElementDef._AllowDataType = false;
			builder._ElementDef._HasType = false;
			builder._ElementDef._MinVal = 1U;
			builder._ElementDef._MaxVal = 1U;
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x00121190 File Offset: 0x0011FD90
		private static void XDR_BuildElement_Type(XdrBuilder builder, object obj, string prefix)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
			if (!builder._SchemaInfo.ElementDecls.ContainsKey(xmlQualifiedName) && (SchemaElementDecl)builder._UndeclaredElements[xmlQualifiedName] == null)
			{
				SchemaElementDecl value = new SchemaElementDecl(xmlQualifiedName, prefix);
				builder._UndeclaredElements.Add(xmlQualifiedName, value);
			}
			builder._ElementDef._HasType = true;
			if (builder._ElementDef._ExistTerminal)
			{
				builder.AddOrder();
			}
			else
			{
				builder._ElementDef._ExistTerminal = true;
			}
			builder._contentValidator.AddName(xmlQualifiedName, null);
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0012121B File Offset: 0x0011FE1B
		private static void XDR_BuildElement_MinOccurs(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._MinVal = XdrBuilder.ParseMinOccurs(obj, builder);
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0012122F File Offset: 0x0011FE2F
		private static void XDR_BuildElement_MaxOccurs(XdrBuilder builder, object obj, string prefix)
		{
			builder._ElementDef._MaxVal = XdrBuilder.ParseMaxOccurs(obj, builder);
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x00121243 File Offset: 0x0011FE43
		private static void XDR_EndElement(XdrBuilder builder)
		{
			if (builder._ElementDef._HasType)
			{
				XdrBuilder.HandleMinMax(builder._contentValidator, builder._ElementDef._MinVal, builder._ElementDef._MaxVal);
				return;
			}
			builder.SendValidationEvent(SR.Sch_MissAttribute);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0012127F File Offset: 0x0011FE7F
		private static void XDR_InitAttribute(XdrBuilder builder, object obj)
		{
			if (builder._BaseDecl == null)
			{
				builder._BaseDecl = new XdrBuilder.DeclBaseInfo();
			}
			builder._BaseDecl._MinOccurs = 0U;
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x001212A0 File Offset: 0x0011FEA0
		private static void XDR_BuildAttribute_Type(XdrBuilder builder, object obj, string prefix)
		{
			builder._BaseDecl._TypeName = (XmlQualifiedName)obj;
			builder._BaseDecl._Prefix = prefix;
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x001212BF File Offset: 0x0011FEBF
		private static void XDR_BuildAttribute_Required(XdrBuilder builder, object obj, string prefix)
		{
			if (XdrBuilder.IsYes(obj, builder))
			{
				builder._BaseDecl._MinOccurs = 1U;
			}
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x001212D6 File Offset: 0x0011FED6
		private static void XDR_BuildAttribute_Default(XdrBuilder builder, object obj, string prefix)
		{
			builder._BaseDecl._Default = obj;
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x001212E4 File Offset: 0x0011FEE4
		private static void XDR_BeginAttribute(XdrBuilder builder)
		{
			if (builder._BaseDecl._TypeName.IsEmpty)
			{
				builder.SendValidationEvent(SR.Sch_MissAttribute);
			}
			SchemaAttDef schemaAttDef = null;
			XmlQualifiedName typeName = builder._BaseDecl._TypeName;
			string prefix = builder._BaseDecl._Prefix;
			if (builder._ElementDef._AttDefList != null)
			{
				schemaAttDef = (SchemaAttDef)builder._ElementDef._AttDefList[typeName];
			}
			if (schemaAttDef == null)
			{
				XmlQualifiedName key = typeName;
				if (prefix.Length == 0)
				{
					key = new XmlQualifiedName(typeName.Name, builder._TargetNamespace);
				}
				SchemaAttDef schemaAttDef2;
				if (builder._SchemaInfo.AttributeDecls.TryGetValue(key, out schemaAttDef2))
				{
					schemaAttDef = schemaAttDef2.Clone();
					schemaAttDef.Name = typeName;
				}
				else if (prefix.Length != 0)
				{
					builder.SendValidationEvent(SR.Sch_UndeclaredAttribute, XmlQualifiedName.ToString(typeName.Name, prefix));
				}
			}
			if (schemaAttDef != null)
			{
				builder.XDR_CheckAttributeDefault(builder._BaseDecl, schemaAttDef);
			}
			else
			{
				schemaAttDef = new SchemaAttDef(typeName, prefix);
				builder._UndefinedAttributeTypes = new XdrBuilder.DeclBaseInfo
				{
					_Checking = true,
					_Attdef = schemaAttDef,
					_TypeName = builder._BaseDecl._TypeName,
					_ElementDecl = builder._ElementDef._ElementDecl,
					_MinOccurs = builder._BaseDecl._MinOccurs,
					_Default = builder._BaseDecl._Default,
					_Next = builder._UndefinedAttributeTypes
				};
			}
			builder._ElementDef._ElementDecl.AddAttDef(schemaAttDef);
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0012144F File Offset: 0x0012004F
		private static void XDR_EndAttribute(XdrBuilder builder)
		{
			builder._BaseDecl.Reset();
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0012145C File Offset: 0x0012005C
		private static void XDR_InitGroup(XdrBuilder builder, object obj)
		{
			if (builder._ElementDef._ContentAttr == 1 || builder._ElementDef._ContentAttr == 2)
			{
				builder.SendValidationEvent(SR.Sch_GroupDisabled);
			}
			builder.PushGroupInfo();
			builder._GroupDef._MinVal = 1U;
			builder._GroupDef._MaxVal = 1U;
			builder._GroupDef._HasMaxAttr = false;
			builder._GroupDef._HasMinAttr = false;
			if (builder._ElementDef._ExistTerminal)
			{
				builder.AddOrder();
			}
			builder._ElementDef._ExistTerminal = false;
			builder._contentValidator.OpenGroup();
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x001214F0 File Offset: 0x001200F0
		private static void XDR_BuildGroup_Order(XdrBuilder builder, object obj, string prefix)
		{
			builder._GroupDef._Order = builder.GetOrder((XmlQualifiedName)obj);
			if (builder._ElementDef._ContentAttr == 3 && builder._GroupDef._Order != 1)
			{
				builder.SendValidationEvent(SR.Sch_MixedMany);
			}
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x00121530 File Offset: 0x00120130
		private static void XDR_BuildGroup_MinOccurs(XdrBuilder builder, object obj, string prefix)
		{
			builder._GroupDef._MinVal = XdrBuilder.ParseMinOccurs(obj, builder);
			builder._GroupDef._HasMinAttr = true;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00121550 File Offset: 0x00120150
		private static void XDR_BuildGroup_MaxOccurs(XdrBuilder builder, object obj, string prefix)
		{
			builder._GroupDef._MaxVal = XdrBuilder.ParseMaxOccurs(obj, builder);
			builder._GroupDef._HasMaxAttr = true;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x00121570 File Offset: 0x00120170
		private static void XDR_EndGroup(XdrBuilder builder)
		{
			if (!builder._ElementDef._ExistTerminal)
			{
				builder.SendValidationEvent(SR.Sch_ElementMissing);
			}
			builder._contentValidator.CloseGroup();
			if (builder._GroupDef._Order == 1)
			{
				builder._contentValidator.AddStar();
			}
			if (1 == builder._GroupDef._Order && builder._GroupDef._HasMaxAttr && builder._GroupDef._MaxVal != 4294967295U)
			{
				builder.SendValidationEvent(SR.Sch_ManyMaxOccurs);
			}
			XdrBuilder.HandleMinMax(builder._contentValidator, builder._GroupDef._MinVal, builder._GroupDef._MaxVal);
			builder.PopGroupInfo();
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x00121614 File Offset: 0x00120214
		private static void XDR_InitElementDtType(XdrBuilder builder, object obj)
		{
			if (builder._ElementDef._HasDataType)
			{
				builder.SendValidationEvent(SR.Sch_DupDtType);
			}
			if (!builder._ElementDef._AllowDataType)
			{
				builder.SendValidationEvent(SR.Sch_DataTypeTextOnly);
			}
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x00121648 File Offset: 0x00120248
		private static void XDR_EndElementDtType(XdrBuilder builder)
		{
			if (!builder._ElementDef._HasDataType)
			{
				builder.SendValidationEvent(SR.Sch_MissAttribute);
			}
			builder._ElementDef._ElementDecl.ContentValidator = ContentValidator.TextOnly;
			builder._ElementDef._ContentAttr = 2;
			builder._ElementDef._MasterGroupRequired = false;
			builder._contentValidator = null;
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x001216A1 File Offset: 0x001202A1
		private static void XDR_InitAttributeDtType(XdrBuilder builder, object obj)
		{
			if (builder._AttributeDef._HasDataType)
			{
				builder.SendValidationEvent(SR.Sch_DupDtType);
			}
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x001216BC File Offset: 0x001202BC
		private static void XDR_EndAttributeDtType(XdrBuilder builder)
		{
			string text = null;
			if (!builder._AttributeDef._HasDataType)
			{
				text = SR.Sch_MissAttribute;
			}
			else if (builder._AttributeDef._AttDef.Datatype != null)
			{
				XmlTokenizedType tokenizedType = builder._AttributeDef._AttDef.Datatype.TokenizedType;
				if (tokenizedType == XmlTokenizedType.ENUMERATION && !builder._AttributeDef._EnumerationRequired)
				{
					text = SR.Sch_MissDtvaluesAttribute;
				}
				else if (tokenizedType != XmlTokenizedType.ENUMERATION && builder._AttributeDef._EnumerationRequired)
				{
					text = SR.Sch_RequireEnumeration;
				}
			}
			if (text != null)
			{
				builder.SendValidationEvent(text);
			}
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00121744 File Offset: 0x00120344
		private bool GetNextState(XmlQualifiedName qname)
		{
			if (this._CurState._NextStates != null)
			{
				for (int i = 0; i < this._CurState._NextStates.Length; i++)
				{
					if (this._SchemaNames.TokenToQName[(int)XdrBuilder.s_schemaEntries[this._CurState._NextStates[i]]._Name].Equals(qname))
					{
						this._NextState = XdrBuilder.s_schemaEntries[this._CurState._NextStates[i]];
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x001217C0 File Offset: 0x001203C0
		private bool IsSkipableElement(XmlQualifiedName qname)
		{
			string @namespace = qname.Namespace;
			return (@namespace != null && !Ref.Equal(@namespace, this._SchemaNames.NsXdr)) || (this._SchemaNames.TokenToQName[38].Equals(qname) || this._SchemaNames.TokenToQName[39].Equals(qname));
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0012181C File Offset: 0x0012041C
		private bool IsSkipableAttribute(XmlQualifiedName qname)
		{
			string @namespace = qname.Namespace;
			return (@namespace.Length != 0 && !Ref.Equal(@namespace, this._SchemaNames.NsXdr) && !Ref.Equal(@namespace, this._SchemaNames.NsDataType)) || (Ref.Equal(@namespace, this._SchemaNames.NsDataType) && this._CurState._Name == SchemaNames.Token.XdrDatatype && (this._SchemaNames.QnDtMax.Equals(qname) || this._SchemaNames.QnDtMin.Equals(qname) || this._SchemaNames.QnDtMaxExclusive.Equals(qname) || this._SchemaNames.QnDtMinExclusive.Equals(qname)));
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x001218D4 File Offset: 0x001204D4
		private int GetOrder(XmlQualifiedName qname)
		{
			int result = 0;
			if (this._SchemaNames.TokenToQName[15].Equals(qname))
			{
				result = 2;
			}
			else if (this._SchemaNames.TokenToQName[16].Equals(qname))
			{
				result = 3;
			}
			else if (this._SchemaNames.TokenToQName[17].Equals(qname))
			{
				result = 1;
			}
			else
			{
				this.SendValidationEvent(SR.Sch_UnknownOrder, qname.Name);
			}
			return result;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x00121944 File Offset: 0x00120544
		private void AddOrder()
		{
			switch (this._GroupDef._Order)
			{
			case 1:
			case 3:
				this._contentValidator.AddChoice();
				return;
			case 2:
				this._contentValidator.AddSequence();
				return;
			}
			throw new XmlException(SR.Xml_UnexpectedToken, "NAME");
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x001219A0 File Offset: 0x001205A0
		private static bool IsYes(object obj, XdrBuilder builder)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
			bool result = false;
			if (xmlQualifiedName.Name == "yes")
			{
				result = true;
			}
			else if (xmlQualifiedName.Name != "no")
			{
				builder.SendValidationEvent(SR.Sch_UnknownRequired);
			}
			return result;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x001219EC File Offset: 0x001205EC
		private static uint ParseMinOccurs(object obj, XdrBuilder builder)
		{
			uint num = 1U;
			if (!XdrBuilder.ParseInteger((string)obj, ref num) || (num != 0U && num != 1U))
			{
				builder.SendValidationEvent(SR.Sch_MinOccursInvalid);
			}
			return num;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x00121A20 File Offset: 0x00120620
		private static uint ParseMaxOccurs(object obj, XdrBuilder builder)
		{
			uint maxValue = uint.MaxValue;
			string text = (string)obj;
			if (!text.Equals("*") && (!XdrBuilder.ParseInteger(text, ref maxValue) || (maxValue != 4294967295U && maxValue != 1U)))
			{
				builder.SendValidationEvent(SR.Sch_MaxOccursInvalid);
			}
			return maxValue;
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x00121A61 File Offset: 0x00120661
		private static void HandleMinMax(ParticleContentValidator pContent, uint cMin, uint cMax)
		{
			if (pContent != null)
			{
				if (cMax == 4294967295U)
				{
					if (cMin == 0U)
					{
						pContent.AddStar();
						return;
					}
					pContent.AddPlus();
					return;
				}
				else if (cMin == 0U)
				{
					pContent.AddQMark();
				}
			}
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x00121A84 File Offset: 0x00120684
		private static void ParseDtMaxLength(ref uint cVal, object obj, XdrBuilder builder)
		{
			if (4294967295U != cVal)
			{
				builder.SendValidationEvent(SR.Sch_DupDtMaxLength);
			}
			if (!XdrBuilder.ParseInteger((string)obj, ref cVal) || cVal < 0U)
			{
				builder.SendValidationEvent(SR.Sch_DtMaxLengthInvalid, obj.ToString());
			}
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x00121ABA File Offset: 0x001206BA
		private static void ParseDtMinLength(ref uint cVal, object obj, XdrBuilder builder)
		{
			if (4294967295U != cVal)
			{
				builder.SendValidationEvent(SR.Sch_DupDtMinLength);
			}
			if (!XdrBuilder.ParseInteger((string)obj, ref cVal) || cVal < 0U)
			{
				builder.SendValidationEvent(SR.Sch_DtMinLengthInvalid, obj.ToString());
			}
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x00121AF0 File Offset: 0x001206F0
		private static void CompareMinMaxLength(uint cMin, uint cMax, XdrBuilder builder)
		{
			if (cMin != 4294967295U && cMax != 4294967295U && cMin > cMax)
			{
				builder.SendValidationEvent(SR.Sch_DtMinMaxLength);
			}
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x00121B09 File Offset: 0x00120709
		private static bool ParseInteger(string str, ref uint n)
		{
			return uint.TryParse(str, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo, out n);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x00121B18 File Offset: 0x00120718
		private void XDR_CheckAttributeDefault(XdrBuilder.DeclBaseInfo decl, SchemaAttDef pAttdef)
		{
			if ((decl._Default != null || pAttdef.DefaultValueTyped != null) && decl._Default != null)
			{
				pAttdef.DefaultValueRaw = (pAttdef.DefaultValueExpanded = (string)decl._Default);
				this.CheckDefaultAttValue(pAttdef);
			}
			this.SetAttributePresence(pAttdef, 1U == decl._MinOccurs);
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x00121B70 File Offset: 0x00120770
		private void SetAttributePresence(SchemaAttDef pAttdef, bool fRequired)
		{
			if (SchemaDeclBase.Use.Fixed != pAttdef.Presence)
			{
				if (fRequired || SchemaDeclBase.Use.Required == pAttdef.Presence)
				{
					if (pAttdef.DefaultValueTyped != null)
					{
						pAttdef.Presence = SchemaDeclBase.Use.Fixed;
						return;
					}
					pAttdef.Presence = SchemaDeclBase.Use.Required;
					return;
				}
				else
				{
					if (pAttdef.DefaultValueTyped != null)
					{
						pAttdef.Presence = SchemaDeclBase.Use.Default;
						return;
					}
					pAttdef.Presence = SchemaDeclBase.Use.Implied;
				}
			}
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x00121BC4 File Offset: 0x001207C4
		private int GetContent(XmlQualifiedName qname)
		{
			int result = 0;
			if (this._SchemaNames.TokenToQName[11].Equals(qname))
			{
				result = 1;
				this._ElementDef._AllowDataType = false;
			}
			else if (this._SchemaNames.TokenToQName[12].Equals(qname))
			{
				result = 4;
				this._ElementDef._AllowDataType = false;
			}
			else if (this._SchemaNames.TokenToQName[10].Equals(qname))
			{
				result = 3;
				this._ElementDef._AllowDataType = false;
			}
			else if (this._SchemaNames.TokenToQName[13].Equals(qname))
			{
				result = 2;
			}
			else
			{
				this.SendValidationEvent(SR.Sch_UnknownContent, qname.Name);
			}
			return result;
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00121C74 File Offset: 0x00120874
		private bool GetModel(XmlQualifiedName qname)
		{
			bool result = false;
			if (this._SchemaNames.TokenToQName[7].Equals(qname))
			{
				result = true;
			}
			else if (this._SchemaNames.TokenToQName[8].Equals(qname))
			{
				result = false;
			}
			else
			{
				this.SendValidationEvent(SR.Sch_UnknownModel, qname.Name);
			}
			return result;
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00121CC8 File Offset: 0x001208C8
		private XmlSchemaDatatype CheckDatatype(string str)
		{
			XmlSchemaDatatype xmlSchemaDatatype = XmlSchemaDatatype.FromXdrName(str);
			if (xmlSchemaDatatype == null)
			{
				this.SendValidationEvent(SR.Sch_UnknownDtType, str);
			}
			else if (xmlSchemaDatatype.TokenizedType == XmlTokenizedType.ID && !this._AttributeDef._Global)
			{
				if (this._ElementDef._ElementDecl.IsIdDeclared)
				{
					this.SendValidationEvent(SR.Sch_IdAttrDeclared, XmlQualifiedName.ToString(this._ElementDef._ElementDecl.Name.Name, this._ElementDef._ElementDecl.Prefix));
				}
				this._ElementDef._ElementDecl.IsIdDeclared = true;
			}
			return xmlSchemaDatatype;
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x00121D5C File Offset: 0x0012095C
		private void CheckDefaultAttValue(SchemaAttDef attDef)
		{
			string value = attDef.DefaultValueRaw.Trim();
			XdrValidator.CheckDefaultValue(value, attDef, this._SchemaInfo, this._CurNsMgr, this._NameTable, null, this._validationEventHandler, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition);
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x00121DB6 File Offset: 0x001209B6
		private bool IsGlobal(int flags)
		{
			return flags == 256;
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x00121DC0 File Offset: 0x001209C0
		private void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x00121DF1 File Offset: 0x001209F1
		private void SendValidationEvent(string code)
		{
			this.SendValidationEvent(code, string.Empty);
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x00121DFF File Offset: 0x001209FF
		private void SendValidationEvent(string code, string msg)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition), XmlSeverityType.Error);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x00121E30 File Offset: 0x00120A30
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			SchemaInfo schemaInfo = this._SchemaInfo;
			int errorCount = schemaInfo.ErrorCount;
			schemaInfo.ErrorCount = errorCount + 1;
			if (this._validationEventHandler != null)
			{
				this._validationEventHandler(this, new ValidationEventArgs(e, severity));
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x040012D0 RID: 4816
		private static readonly int[] s_XDR_Root_Element = new int[]
		{
			1
		};

		// Token: 0x040012D1 RID: 4817
		private static readonly int[] s_XDR_Root_SubElements = new int[]
		{
			2,
			3
		};

		// Token: 0x040012D2 RID: 4818
		private static readonly int[] s_XDR_ElementType_SubElements = new int[]
		{
			4,
			6,
			3,
			5,
			7
		};

		// Token: 0x040012D3 RID: 4819
		private static readonly int[] s_XDR_AttributeType_SubElements = new int[]
		{
			8
		};

		// Token: 0x040012D4 RID: 4820
		private static readonly int[] s_XDR_Group_SubElements = new int[]
		{
			4,
			6
		};

		// Token: 0x040012D5 RID: 4821
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_Root_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaName, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildRoot_Name)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaId, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildRoot_ID))
		};

		// Token: 0x040012D6 RID: 4822
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_ElementType_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaName, XmlTokenizedType.QName, 256, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_Name)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaContent, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_Content)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaModel, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_Model)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaOrder, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_Order)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtType, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtType)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtValues, XmlTokenizedType.NMTOKENS, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtValues)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMaxLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtMaxLength)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMinLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtMinLength))
		};

		// Token: 0x040012D7 RID: 4823
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_AttributeType_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaName, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_Name)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaRequired, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_Required)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDefault, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_Default)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtType, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtType)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtValues, XmlTokenizedType.NMTOKENS, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtValues)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMaxLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtMaxLength)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMinLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtMinLength))
		};

		// Token: 0x040012D8 RID: 4824
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_Element_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaType, XmlTokenizedType.QName, 256, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElement_Type)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaMinOccurs, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElement_MinOccurs)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElement_MaxOccurs))
		};

		// Token: 0x040012D9 RID: 4825
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_Attribute_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaType, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttribute_Type)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaRequired, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttribute_Required)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDefault, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttribute_Default))
		};

		// Token: 0x040012DA RID: 4826
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_Group_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaOrder, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildGroup_Order)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaMinOccurs, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildGroup_MinOccurs)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildGroup_MaxOccurs))
		};

		// Token: 0x040012DB RID: 4827
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_ElementDataType_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtType, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtType)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtValues, XmlTokenizedType.NMTOKENS, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtValues)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMaxLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtMaxLength)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMinLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildElementType_DtMinLength))
		};

		// Token: 0x040012DC RID: 4828
		private static readonly XdrBuilder.XdrAttributeEntry[] s_XDR_AttributeDataType_Attributes = new XdrBuilder.XdrAttributeEntry[]
		{
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtType, XmlTokenizedType.QName, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtType)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtValues, XmlTokenizedType.NMTOKENS, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtValues)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMaxLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtMaxLength)),
			new XdrBuilder.XdrAttributeEntry(SchemaNames.Token.SchemaDtMinLength, XmlTokenizedType.CDATA, new XdrBuilder.XdrBuildFunction(XdrBuilder.XDR_BuildAttributeType_DtMinLength))
		};

		// Token: 0x040012DD RID: 4829
		private static readonly XdrBuilder.XdrEntry[] s_schemaEntries = new XdrBuilder.XdrEntry[]
		{
			new XdrBuilder.XdrEntry(SchemaNames.Token.Empty, XdrBuilder.s_XDR_Root_Element, null, null, null, null, false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrRoot, XdrBuilder.s_XDR_Root_SubElements, XdrBuilder.s_XDR_Root_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitRoot), new XdrBuilder.XdrBeginChildFunction(XdrBuilder.XDR_BeginRoot), new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndRoot), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrElementType, XdrBuilder.s_XDR_ElementType_SubElements, XdrBuilder.s_XDR_ElementType_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitElementType), new XdrBuilder.XdrBeginChildFunction(XdrBuilder.XDR_BeginElementType), new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndElementType), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrAttributeType, XdrBuilder.s_XDR_AttributeType_SubElements, XdrBuilder.s_XDR_AttributeType_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitAttributeType), new XdrBuilder.XdrBeginChildFunction(XdrBuilder.XDR_BeginAttributeType), new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndAttributeType), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrElement, null, XdrBuilder.s_XDR_Element_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitElement), null, new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndElement), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrAttribute, null, XdrBuilder.s_XDR_Attribute_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitAttribute), new XdrBuilder.XdrBeginChildFunction(XdrBuilder.XDR_BeginAttribute), new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndAttribute), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrGroup, XdrBuilder.s_XDR_Group_SubElements, XdrBuilder.s_XDR_Group_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitGroup), null, new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndGroup), false),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrDatatype, null, XdrBuilder.s_XDR_ElementDataType_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitElementDtType), null, new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndElementDtType), true),
			new XdrBuilder.XdrEntry(SchemaNames.Token.XdrDatatype, null, XdrBuilder.s_XDR_AttributeDataType_Attributes, new XdrBuilder.XdrInitFunction(XdrBuilder.XDR_InitAttributeDtType), null, new XdrBuilder.XdrEndChildFunction(XdrBuilder.XDR_EndAttributeDtType), true)
		};

		// Token: 0x040012DE RID: 4830
		private readonly SchemaInfo _SchemaInfo;

		// Token: 0x040012DF RID: 4831
		private string _TargetNamespace;

		// Token: 0x040012E0 RID: 4832
		private readonly XmlReader _reader;

		// Token: 0x040012E1 RID: 4833
		private readonly PositionInfo _positionInfo;

		// Token: 0x040012E2 RID: 4834
		private ParticleContentValidator _contentValidator;

		// Token: 0x040012E3 RID: 4835
		private XdrBuilder.XdrEntry _CurState;

		// Token: 0x040012E4 RID: 4836
		private XdrBuilder.XdrEntry _NextState;

		// Token: 0x040012E5 RID: 4837
		private readonly HWStack _StateHistory;

		// Token: 0x040012E6 RID: 4838
		private readonly HWStack _GroupStack;

		// Token: 0x040012E7 RID: 4839
		private string _XdrName;

		// Token: 0x040012E8 RID: 4840
		private string _XdrPrefix;

		// Token: 0x040012E9 RID: 4841
		private readonly XdrBuilder.ElementContent _ElementDef;

		// Token: 0x040012EA RID: 4842
		private XdrBuilder.GroupContent _GroupDef;

		// Token: 0x040012EB RID: 4843
		private readonly XdrBuilder.AttributeContent _AttributeDef;

		// Token: 0x040012EC RID: 4844
		private XdrBuilder.DeclBaseInfo _UndefinedAttributeTypes;

		// Token: 0x040012ED RID: 4845
		private XdrBuilder.DeclBaseInfo _BaseDecl;

		// Token: 0x040012EE RID: 4846
		private readonly XmlNameTable _NameTable;

		// Token: 0x040012EF RID: 4847
		private readonly SchemaNames _SchemaNames;

		// Token: 0x040012F0 RID: 4848
		private readonly XmlNamespaceManager _CurNsMgr;

		// Token: 0x040012F1 RID: 4849
		private string _Text;

		// Token: 0x040012F2 RID: 4850
		private readonly ValidationEventHandler _validationEventHandler;

		// Token: 0x040012F3 RID: 4851
		private readonly Hashtable _UndeclaredElements = new Hashtable();

		// Token: 0x040012F4 RID: 4852
		private XmlResolver _xmlResolver;

		// Token: 0x0200034C RID: 844
		private sealed class DeclBaseInfo
		{
			// Token: 0x0600224D RID: 8781 RVA: 0x001223F9 File Offset: 0x00120FF9
			internal DeclBaseInfo()
			{
				this.Reset();
			}

			// Token: 0x0600224E RID: 8782 RVA: 0x00122408 File Offset: 0x00121008
			[MemberNotNull("_Name")]
			[MemberNotNull("_TypeName")]
			internal void Reset()
			{
				this._Name = XmlQualifiedName.Empty;
				this._Prefix = null;
				this._TypeName = XmlQualifiedName.Empty;
				this._TypePrefix = null;
				this._Default = null;
				this._Revises = null;
				this._MaxOccurs = 1U;
				this._MinOccurs = 1U;
				this._Checking = false;
				this._ElementDecl = null;
				this._Next = null;
				this._Attdef = null;
			}

			// Token: 0x040012F5 RID: 4853
			internal XmlQualifiedName _Name;

			// Token: 0x040012F6 RID: 4854
			internal string _Prefix;

			// Token: 0x040012F7 RID: 4855
			internal XmlQualifiedName _TypeName;

			// Token: 0x040012F8 RID: 4856
			internal string _TypePrefix;

			// Token: 0x040012F9 RID: 4857
			internal object _Default;

			// Token: 0x040012FA RID: 4858
			internal object _Revises;

			// Token: 0x040012FB RID: 4859
			internal uint _MaxOccurs;

			// Token: 0x040012FC RID: 4860
			internal uint _MinOccurs;

			// Token: 0x040012FD RID: 4861
			internal bool _Checking;

			// Token: 0x040012FE RID: 4862
			internal SchemaElementDecl _ElementDecl;

			// Token: 0x040012FF RID: 4863
			internal SchemaAttDef _Attdef;

			// Token: 0x04001300 RID: 4864
			internal XdrBuilder.DeclBaseInfo _Next;
		}

		// Token: 0x0200034D RID: 845
		private sealed class GroupContent
		{
			// Token: 0x0600224F RID: 8783 RVA: 0x00122471 File Offset: 0x00121071
			internal static void Copy(XdrBuilder.GroupContent from, XdrBuilder.GroupContent to)
			{
				to._MinVal = from._MinVal;
				to._MaxVal = from._MaxVal;
				to._Order = from._Order;
			}

			// Token: 0x06002250 RID: 8784 RVA: 0x00122498 File Offset: 0x00121098
			internal static XdrBuilder.GroupContent Copy(XdrBuilder.GroupContent other)
			{
				XdrBuilder.GroupContent groupContent = new XdrBuilder.GroupContent();
				XdrBuilder.GroupContent.Copy(other, groupContent);
				return groupContent;
			}

			// Token: 0x04001301 RID: 4865
			internal uint _MinVal;

			// Token: 0x04001302 RID: 4866
			internal uint _MaxVal;

			// Token: 0x04001303 RID: 4867
			internal bool _HasMaxAttr;

			// Token: 0x04001304 RID: 4868
			internal bool _HasMinAttr;

			// Token: 0x04001305 RID: 4869
			internal int _Order;
		}

		// Token: 0x0200034E RID: 846
		private sealed class ElementContent
		{
			// Token: 0x04001306 RID: 4870
			internal SchemaElementDecl _ElementDecl;

			// Token: 0x04001307 RID: 4871
			internal int _ContentAttr;

			// Token: 0x04001308 RID: 4872
			internal int _OrderAttr;

			// Token: 0x04001309 RID: 4873
			internal bool _MasterGroupRequired;

			// Token: 0x0400130A RID: 4874
			internal bool _ExistTerminal;

			// Token: 0x0400130B RID: 4875
			internal bool _AllowDataType;

			// Token: 0x0400130C RID: 4876
			internal bool _HasDataType;

			// Token: 0x0400130D RID: 4877
			internal bool _HasType;

			// Token: 0x0400130E RID: 4878
			internal bool _EnumerationRequired;

			// Token: 0x0400130F RID: 4879
			internal uint _MinVal;

			// Token: 0x04001310 RID: 4880
			internal uint _MaxVal;

			// Token: 0x04001311 RID: 4881
			internal uint _MaxLength;

			// Token: 0x04001312 RID: 4882
			internal uint _MinLength;

			// Token: 0x04001313 RID: 4883
			internal Hashtable _AttDefList;
		}

		// Token: 0x0200034F RID: 847
		private sealed class AttributeContent
		{
			// Token: 0x04001314 RID: 4884
			internal SchemaAttDef _AttDef;

			// Token: 0x04001315 RID: 4885
			internal XmlQualifiedName _Name;

			// Token: 0x04001316 RID: 4886
			internal string _Prefix;

			// Token: 0x04001317 RID: 4887
			internal bool _Required;

			// Token: 0x04001318 RID: 4888
			internal uint _MinVal;

			// Token: 0x04001319 RID: 4889
			internal uint _MaxVal;

			// Token: 0x0400131A RID: 4890
			internal uint _MaxLength;

			// Token: 0x0400131B RID: 4891
			internal uint _MinLength;

			// Token: 0x0400131C RID: 4892
			internal bool _EnumerationRequired;

			// Token: 0x0400131D RID: 4893
			internal bool _HasDataType;

			// Token: 0x0400131E RID: 4894
			internal bool _Global;

			// Token: 0x0400131F RID: 4895
			internal object _Default;
		}

		// Token: 0x02000350 RID: 848
		// (Invoke) Token: 0x06002255 RID: 8789
		private delegate void XdrBuildFunction(XdrBuilder builder, object obj, string prefix);

		// Token: 0x02000351 RID: 849
		// (Invoke) Token: 0x06002257 RID: 8791
		private delegate void XdrInitFunction(XdrBuilder builder, object obj);

		// Token: 0x02000352 RID: 850
		// (Invoke) Token: 0x06002259 RID: 8793
		private delegate void XdrBeginChildFunction(XdrBuilder builder);

		// Token: 0x02000353 RID: 851
		// (Invoke) Token: 0x0600225B RID: 8795
		private delegate void XdrEndChildFunction(XdrBuilder builder);

		// Token: 0x02000354 RID: 852
		private sealed class XdrAttributeEntry
		{
			// Token: 0x0600225C RID: 8796 RVA: 0x001224B3 File Offset: 0x001210B3
			internal XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, XdrBuilder.XdrBuildFunction build)
			{
				this._Attribute = a;
				this._Datatype = XmlSchemaDatatype.FromXmlTokenizedType(ttype);
				this._SchemaFlags = 0;
				this._BuildFunc = build;
			}

			// Token: 0x0600225D RID: 8797 RVA: 0x001224DC File Offset: 0x001210DC
			internal XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, int schemaFlags, XdrBuilder.XdrBuildFunction build)
			{
				this._Attribute = a;
				this._Datatype = XmlSchemaDatatype.FromXmlTokenizedType(ttype);
				this._SchemaFlags = schemaFlags;
				this._BuildFunc = build;
			}

			// Token: 0x04001320 RID: 4896
			internal SchemaNames.Token _Attribute;

			// Token: 0x04001321 RID: 4897
			internal int _SchemaFlags;

			// Token: 0x04001322 RID: 4898
			internal XmlSchemaDatatype _Datatype;

			// Token: 0x04001323 RID: 4899
			internal XdrBuilder.XdrBuildFunction _BuildFunc;
		}

		// Token: 0x02000355 RID: 853
		private sealed class XdrEntry
		{
			// Token: 0x0600225E RID: 8798 RVA: 0x00122506 File Offset: 0x00121106
			internal XdrEntry(SchemaNames.Token n, int[] states, XdrBuilder.XdrAttributeEntry[] attributes, XdrBuilder.XdrInitFunction init, XdrBuilder.XdrBeginChildFunction begin, XdrBuilder.XdrEndChildFunction end, bool fText)
			{
				this._Name = n;
				this._NextStates = states;
				this._Attributes = attributes;
				this._InitFunc = init;
				this._BeginChildFunc = begin;
				this._EndChildFunc = end;
				this._AllowText = fText;
			}

			// Token: 0x04001324 RID: 4900
			internal SchemaNames.Token _Name;

			// Token: 0x04001325 RID: 4901
			internal int[] _NextStates;

			// Token: 0x04001326 RID: 4902
			internal XdrBuilder.XdrAttributeEntry[] _Attributes;

			// Token: 0x04001327 RID: 4903
			internal XdrBuilder.XdrInitFunction _InitFunc;

			// Token: 0x04001328 RID: 4904
			internal XdrBuilder.XdrBeginChildFunction _BeginChildFunc;

			// Token: 0x04001329 RID: 4905
			internal XdrBuilder.XdrEndChildFunction _EndChildFunc;

			// Token: 0x0400132A RID: 4906
			internal bool _AllowText;
		}
	}
}
