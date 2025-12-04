using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020001E1 RID: 481
	internal class XmlWellFormedWriter : XmlWriter
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x000D0C88 File Offset: 0x000CF888
		internal XmlWellFormedWriter(XmlWriter writer, XmlWriterSettings settings)
		{
			this._writer = writer;
			this._rawWriter = (writer as XmlRawWriter);
			this._predefinedNamespaces = (writer as IXmlNamespaceResolver);
			if (this._rawWriter != null)
			{
				this._rawWriter.NamespaceResolver = new XmlWellFormedWriter.NamespaceResolverProxy(this);
			}
			this._checkCharacters = settings.CheckCharacters;
			this._omitDuplNamespaces = ((settings.NamespaceHandling & NamespaceHandling.OmitDuplicates) > NamespaceHandling.Default);
			this._writeEndDocumentOnClose = settings.WriteEndDocumentOnClose;
			this._conformanceLevel = settings.ConformanceLevel;
			this._stateTable = ((this._conformanceLevel == ConformanceLevel.Document) ? XmlWellFormedWriter.s_stateTableDocument : XmlWellFormedWriter.s_stateTableAuto);
			this._currentState = XmlWellFormedWriter.State.Start;
			this._nsStack = new XmlWellFormedWriter.Namespace[8];
			this._nsStack[0].Set("xmlns", "http://www.w3.org/2000/xmlns/", XmlWellFormedWriter.NamespaceKind.Special);
			this._nsStack[1].Set("xml", "http://www.w3.org/XML/1998/namespace", XmlWellFormedWriter.NamespaceKind.Special);
			if (this._predefinedNamespaces == null)
			{
				this._nsStack[2].Set(string.Empty, string.Empty, XmlWellFormedWriter.NamespaceKind.Implied);
			}
			else
			{
				string text = this._predefinedNamespaces.LookupNamespace(string.Empty);
				this._nsStack[2].Set(string.Empty, (text == null) ? string.Empty : text, XmlWellFormedWriter.NamespaceKind.Implied);
			}
			this._nsTop = 2;
			this._elemScopeStack = new XmlWellFormedWriter.ElementScope[8];
			this._elemScopeStack[0].Set(string.Empty, string.Empty, string.Empty, this._nsTop);
			this._elemScopeStack[0].xmlSpace = XmlSpace.None;
			this._elemScopeStack[0].xmlLang = null;
			this._elemTop = 0;
			this._attrStack = new XmlWellFormedWriter.AttrName[8];
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x000D0E42 File Offset: 0x000CFA42
		public override WriteState WriteState
		{
			get
			{
				if (this._currentState <= XmlWellFormedWriter.State.Error)
				{
					return XmlWellFormedWriter.s_state2WriteState[(int)this._currentState];
				}
				return WriteState.Error;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x000D0E5C File Offset: 0x000CFA5C
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings settings = this._writer.Settings;
				settings.ReadOnly = false;
				settings.ConformanceLevel = this._conformanceLevel;
				if (this._omitDuplNamespaces)
				{
					settings.NamespaceHandling |= NamespaceHandling.OmitDuplicates;
				}
				settings.WriteEndDocumentOnClose = this._writeEndDocumentOnClose;
				settings.ReadOnly = true;
				return settings;
			}
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x000D0EB2 File Offset: 0x000CFAB2
		public override void WriteStartDocument()
		{
			this.WriteStartDocumentImpl(XmlStandalone.Omit);
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x000D0EBB File Offset: 0x000CFABB
		public override void WriteStartDocument(bool standalone)
		{
			this.WriteStartDocumentImpl(standalone ? XmlStandalone.Yes : XmlStandalone.No);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x000D0ECC File Offset: 0x000CFACC
		public override void WriteEndDocument()
		{
			try
			{
				while (this._elemTop > 0)
				{
					this.WriteEndElement();
				}
				XmlWellFormedWriter.State currentState = this._currentState;
				this.AdvanceState(XmlWellFormedWriter.Token.EndDocument);
				if (currentState != XmlWellFormedWriter.State.AfterRootEle)
				{
					throw new ArgumentException(SR.Xml_NoRoot);
				}
				if (this._rawWriter == null)
				{
					this._writer.WriteEndDocument();
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x000D0F38 File Offset: 0x000CFB38
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			try
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				XmlConvert.VerifyQName(name, ExceptionType.XmlException);
				if (this._conformanceLevel == ConformanceLevel.Fragment)
				{
					throw new InvalidOperationException(SR.Xml_DtdNotAllowedInFragment);
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Dtd);
				if (this._dtdWritten)
				{
					this._currentState = XmlWellFormedWriter.State.Error;
					throw new InvalidOperationException(SR.Xml_DtdAlreadyWritten);
				}
				if (this._conformanceLevel == ConformanceLevel.Auto)
				{
					this._conformanceLevel = ConformanceLevel.Document;
					this._stateTable = XmlWellFormedWriter.s_stateTableDocument;
				}
				if (this._checkCharacters)
				{
					int invCharIndex;
					if (pubid != null && (invCharIndex = this._xmlCharType.IsPublicId(pubid)) >= 0)
					{
						string xml_InvalidCharacter = SR.Xml_InvalidCharacter;
						object[] args = XmlException.BuildCharExceptionArgs(pubid, invCharIndex);
						throw new ArgumentException(SR.Format(xml_InvalidCharacter, args), "pubid");
					}
					if (sysid != null && (invCharIndex = this._xmlCharType.IsOnlyCharData(sysid)) >= 0)
					{
						string xml_InvalidCharacter2 = SR.Xml_InvalidCharacter;
						object[] args = XmlException.BuildCharExceptionArgs(sysid, invCharIndex);
						throw new ArgumentException(SR.Format(xml_InvalidCharacter2, args), "sysid");
					}
					if (subset != null && (invCharIndex = this._xmlCharType.IsOnlyCharData(subset)) >= 0)
					{
						string xml_InvalidCharacter3 = SR.Xml_InvalidCharacter;
						object[] args = XmlException.BuildCharExceptionArgs(subset, invCharIndex);
						throw new ArgumentException(SR.Format(xml_InvalidCharacter3, args), "subset");
					}
				}
				this._writer.WriteDocType(name, pubid, sysid, subset);
				this._dtdWritten = true;
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x000D1098 File Offset: 0x000CFC98
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			try
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.CheckNCName(localName);
				this.AdvanceState(XmlWellFormedWriter.Token.StartElement);
				if (prefix == null)
				{
					if (ns != null)
					{
						prefix = this.LookupPrefix(ns);
					}
					if (prefix == null)
					{
						prefix = string.Empty;
					}
				}
				else if (prefix.Length > 0)
				{
					this.CheckNCName(prefix);
					if (ns == null)
					{
						ns = this.LookupNamespace(prefix);
					}
					if (ns == null || (ns != null && ns.Length == 0))
					{
						throw new ArgumentException(SR.Xml_PrefixForEmptyNs);
					}
				}
				if (ns == null)
				{
					ns = this.LookupNamespace(prefix);
					if (ns == null)
					{
						ns = string.Empty;
					}
				}
				if (this._elemTop == 0 && this._rawWriter != null)
				{
					this._rawWriter.OnRootElement(this._conformanceLevel);
				}
				this._writer.WriteStartElement(prefix, localName, ns);
				int num = this._elemTop + 1;
				this._elemTop = num;
				int num2 = num;
				if (num2 == this._elemScopeStack.Length)
				{
					XmlWellFormedWriter.ElementScope[] array = new XmlWellFormedWriter.ElementScope[num2 * 2];
					Array.Copy(this._elemScopeStack, array, num2);
					this._elemScopeStack = array;
				}
				this._elemScopeStack[num2].Set(prefix, localName, ns, this._nsTop);
				this.PushNamespaceImplicit(prefix, ns);
				if (this._attrCount >= 14)
				{
					this._attrHashTable.Clear();
				}
				this._attrCount = 0;
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000D1200 File Offset: 0x000CFE00
		public override void WriteEndElement()
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.EndElement);
				int elemTop = this._elemTop;
				if (elemTop == 0)
				{
					throw new XmlException(SR.Xml_NoStartTag, string.Empty);
				}
				if (this._rawWriter != null)
				{
					this._elemScopeStack[elemTop].WriteEndElement(this._rawWriter);
				}
				else
				{
					this._writer.WriteEndElement();
				}
				int prevNSTop = this._elemScopeStack[elemTop].prevNSTop;
				if (this._useNsHashtable && prevNSTop < this._nsTop)
				{
					this.PopNamespaces(prevNSTop + 1, this._nsTop);
				}
				this._nsTop = prevNSTop;
				if ((this._elemTop = elemTop - 1) == 0)
				{
					if (this._conformanceLevel == ConformanceLevel.Document)
					{
						this._currentState = XmlWellFormedWriter.State.AfterRootEle;
					}
					else
					{
						this._currentState = XmlWellFormedWriter.State.TopLevel;
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000D12D8 File Offset: 0x000CFED8
		public override void WriteFullEndElement()
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.EndElement);
				int elemTop = this._elemTop;
				if (elemTop == 0)
				{
					throw new XmlException(SR.Xml_NoStartTag, string.Empty);
				}
				if (this._rawWriter != null)
				{
					this._elemScopeStack[elemTop].WriteFullEndElement(this._rawWriter);
				}
				else
				{
					this._writer.WriteFullEndElement();
				}
				int prevNSTop = this._elemScopeStack[elemTop].prevNSTop;
				if (this._useNsHashtable && prevNSTop < this._nsTop)
				{
					this.PopNamespaces(prevNSTop + 1, this._nsTop);
				}
				this._nsTop = prevNSTop;
				if ((this._elemTop = elemTop - 1) == 0)
				{
					if (this._conformanceLevel == ConformanceLevel.Document)
					{
						this._currentState = XmlWellFormedWriter.State.AfterRootEle;
					}
					else
					{
						this._currentState = XmlWellFormedWriter.State.TopLevel;
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000D13B0 File Offset: 0x000CFFB0
		public override void WriteStartAttribute(string prefix, string localName, string namespaceName)
		{
			try
			{
				if (localName == null || localName.Length == 0)
				{
					if (!(prefix == "xmlns"))
					{
						throw new ArgumentException(SR.Xml_EmptyLocalName);
					}
					localName = "xmlns";
					prefix = string.Empty;
				}
				this.CheckNCName(localName);
				this.AdvanceState(XmlWellFormedWriter.Token.StartAttribute);
				if (prefix == null)
				{
					if (namespaceName != null && (!(localName == "xmlns") || !(namespaceName == "http://www.w3.org/2000/xmlns/")))
					{
						prefix = this.LookupPrefix(namespaceName);
					}
					if (prefix == null)
					{
						prefix = string.Empty;
					}
				}
				if (namespaceName == null)
				{
					if (prefix.Length > 0)
					{
						namespaceName = this.LookupNamespace(prefix);
					}
					if (namespaceName == null)
					{
						namespaceName = string.Empty;
					}
				}
				if (prefix.Length == 0)
				{
					if (localName[0] == 'x' && localName == "xmlns")
					{
						if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/2000/xmlns/")
						{
							throw new ArgumentException(SR.Xml_XmlnsPrefix);
						}
						this._curDeclPrefix = string.Empty;
						this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.DefaultXmlns);
						goto IL_20D;
					}
					else if (namespaceName.Length > 0)
					{
						prefix = this.LookupPrefix(namespaceName);
						if (prefix == null || prefix.Length == 0)
						{
							prefix = this.GeneratePrefix();
						}
					}
				}
				else
				{
					if (prefix[0] == 'x')
					{
						if (prefix == "xmlns")
						{
							if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/2000/xmlns/")
							{
								throw new ArgumentException(SR.Xml_XmlnsPrefix);
							}
							this._curDeclPrefix = localName;
							this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.PrefixedXmlns);
							goto IL_20D;
						}
						else if (prefix == "xml")
						{
							if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/XML/1998/namespace")
							{
								throw new ArgumentException(SR.Xml_XmlPrefix);
							}
							if (localName == "space")
							{
								this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.XmlSpace);
								goto IL_20D;
							}
							if (localName == "lang")
							{
								this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.XmlLang);
								goto IL_20D;
							}
						}
					}
					this.CheckNCName(prefix);
					if (namespaceName.Length == 0)
					{
						prefix = string.Empty;
					}
					else
					{
						string text = this.LookupLocalNamespace(prefix);
						if (text != null && text != namespaceName)
						{
							prefix = this.GeneratePrefix();
						}
					}
				}
				if (prefix.Length != 0)
				{
					this.PushNamespaceImplicit(prefix, namespaceName);
				}
				IL_20D:
				this.AddAttribute(prefix, localName, namespaceName);
				if (this._specAttr == XmlWellFormedWriter.SpecialAttribute.No)
				{
					this._writer.WriteStartAttribute(prefix, localName, namespaceName);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000D1614 File Offset: 0x000D0214
		public override void WriteEndAttribute()
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.EndAttribute);
				if (this._specAttr != XmlWellFormedWriter.SpecialAttribute.No)
				{
					switch (this._specAttr)
					{
					case XmlWellFormedWriter.SpecialAttribute.DefaultXmlns:
					{
						string stringValue = this._attrValueCache.StringValue;
						if (this.PushNamespaceExplicit(string.Empty, stringValue))
						{
							if (this._rawWriter != null)
							{
								if (this._rawWriter.SupportsNamespaceDeclarationInChunks)
								{
									this._rawWriter.WriteStartNamespaceDeclaration(string.Empty);
									this._attrValueCache.Replay(this._rawWriter);
									this._rawWriter.WriteEndNamespaceDeclaration();
								}
								else
								{
									this._rawWriter.WriteNamespaceDeclaration(string.Empty, stringValue);
								}
							}
							else
							{
								this._writer.WriteStartAttribute(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/");
								this._attrValueCache.Replay(this._writer);
								this._writer.WriteEndAttribute();
							}
						}
						this._curDeclPrefix = null;
						break;
					}
					case XmlWellFormedWriter.SpecialAttribute.PrefixedXmlns:
					{
						string stringValue = this._attrValueCache.StringValue;
						if (stringValue.Length == 0)
						{
							throw new ArgumentException(SR.Xml_PrefixForEmptyNs);
						}
						if (stringValue == "http://www.w3.org/2000/xmlns/" || (stringValue == "http://www.w3.org/XML/1998/namespace" && this._curDeclPrefix != "xml"))
						{
							throw new ArgumentException(SR.Xml_CanNotBindToReservedNamespace);
						}
						if (this.PushNamespaceExplicit(this._curDeclPrefix, stringValue))
						{
							if (this._rawWriter != null)
							{
								if (this._rawWriter.SupportsNamespaceDeclarationInChunks)
								{
									this._rawWriter.WriteStartNamespaceDeclaration(this._curDeclPrefix);
									this._attrValueCache.Replay(this._rawWriter);
									this._rawWriter.WriteEndNamespaceDeclaration();
								}
								else
								{
									this._rawWriter.WriteNamespaceDeclaration(this._curDeclPrefix, stringValue);
								}
							}
							else
							{
								this._writer.WriteStartAttribute("xmlns", this._curDeclPrefix, "http://www.w3.org/2000/xmlns/");
								this._attrValueCache.Replay(this._writer);
								this._writer.WriteEndAttribute();
							}
						}
						this._curDeclPrefix = null;
						break;
					}
					case XmlWellFormedWriter.SpecialAttribute.XmlSpace:
					{
						this._attrValueCache.Trim();
						string stringValue = this._attrValueCache.StringValue;
						if (stringValue == "default")
						{
							this._elemScopeStack[this._elemTop].xmlSpace = XmlSpace.Default;
						}
						else
						{
							if (!(stringValue == "preserve"))
							{
								throw new ArgumentException(SR.Format(SR.Xml_InvalidXmlSpace, stringValue));
							}
							this._elemScopeStack[this._elemTop].xmlSpace = XmlSpace.Preserve;
						}
						this._writer.WriteStartAttribute("xml", "space", "http://www.w3.org/XML/1998/namespace");
						this._attrValueCache.Replay(this._writer);
						this._writer.WriteEndAttribute();
						break;
					}
					case XmlWellFormedWriter.SpecialAttribute.XmlLang:
					{
						string stringValue = this._attrValueCache.StringValue;
						this._elemScopeStack[this._elemTop].xmlLang = stringValue;
						this._writer.WriteStartAttribute("xml", "lang", "http://www.w3.org/XML/1998/namespace");
						this._attrValueCache.Replay(this._writer);
						this._writer.WriteEndAttribute();
						break;
					}
					}
					this._specAttr = XmlWellFormedWriter.SpecialAttribute.No;
					this._attrValueCache.Clear();
				}
				else
				{
					this._writer.WriteEndAttribute();
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x000D195C File Offset: 0x000D055C
		public override void WriteCData(string text)
		{
			try
			{
				if (text == null)
				{
					text = string.Empty;
				}
				this.AdvanceState(XmlWellFormedWriter.Token.CData);
				this._writer.WriteCData(text);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x000D19A4 File Offset: 0x000D05A4
		public override void WriteComment(string text)
		{
			try
			{
				if (text == null)
				{
					text = string.Empty;
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Comment);
				this._writer.WriteComment(text);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x000D19EC File Offset: 0x000D05EC
		public override void WriteProcessingInstruction(string name, string text)
		{
			try
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				this.CheckNCName(name);
				if (text == null)
				{
					text = string.Empty;
				}
				if (name.Length == 3 && string.Equals(name, "xml", StringComparison.OrdinalIgnoreCase))
				{
					if (this._currentState != XmlWellFormedWriter.State.Start)
					{
						throw new ArgumentException((this._conformanceLevel == ConformanceLevel.Document) ? SR.Xml_DupXmlDecl : SR.Xml_CannotWriteXmlDecl);
					}
					this._xmlDeclFollows = true;
					this.AdvanceState(XmlWellFormedWriter.Token.PI);
					if (this._rawWriter != null)
					{
						this._rawWriter.WriteXmlDeclaration(text);
					}
					else
					{
						this._writer.WriteProcessingInstruction(name, text);
					}
				}
				else
				{
					this.AdvanceState(XmlWellFormedWriter.Token.PI);
					this._writer.WriteProcessingInstruction(name, text);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x000D1AC0 File Offset: 0x000D06C0
		public override void WriteEntityRef(string name)
		{
			try
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				this.CheckNCName(name);
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteEntityRef(name);
				}
				else
				{
					this._writer.WriteEntityRef(name);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x000D1B34 File Offset: 0x000D0734
		public override void WriteCharEntity(char ch)
		{
			try
			{
				if (char.IsSurrogate(ch))
				{
					throw new ArgumentException(SR.Xml_InvalidSurrogateMissingLowChar);
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteCharEntity(ch);
				}
				else
				{
					this._writer.WriteCharEntity(ch);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x000D1B9C File Offset: 0x000D079C
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			try
			{
				if (!char.IsSurrogatePair(highChar, lowChar))
				{
					throw XmlConvert.CreateInvalidSurrogatePairException(lowChar, highChar);
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteSurrogateCharEntity(lowChar, highChar);
				}
				else
				{
					this._writer.WriteSurrogateCharEntity(lowChar, highChar);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x000D1C04 File Offset: 0x000D0804
		public override void WriteWhitespace(string ws)
		{
			try
			{
				if (ws == null)
				{
					ws = string.Empty;
				}
				if (!XmlCharType.Instance.IsOnlyWhitespace(ws))
				{
					throw new ArgumentException(SR.Xml_NonWhitespace);
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Whitespace);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteWhitespace(ws);
				}
				else
				{
					this._writer.WriteWhitespace(ws);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x000D1C80 File Offset: 0x000D0880
		public override void WriteString(string text)
		{
			try
			{
				if (text != null)
				{
					this.AdvanceState(XmlWellFormedWriter.Token.Text);
					if (this.SaveAttrValue)
					{
						this._attrValueCache.WriteString(text);
					}
					else
					{
						this._writer.WriteString(text);
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000D1CDC File Offset: 0x000D08DC
		public override void WriteChars(char[] buffer, int index, int count)
		{
			try
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (count < 0)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				if (count > buffer.Length - index)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteChars(buffer, index, count);
				}
				else
				{
					this._writer.WriteChars(buffer, index, count);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000D1D74 File Offset: 0x000D0974
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			try
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (count < 0)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				if (count > buffer.Length - index)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				this.AdvanceState(XmlWellFormedWriter.Token.RawData);
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteRaw(buffer, index, count);
				}
				else
				{
					this._writer.WriteRaw(buffer, index, count);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000D1E0C File Offset: 0x000D0A0C
		public override void WriteRaw(string data)
		{
			try
			{
				if (data != null)
				{
					this.AdvanceState(XmlWellFormedWriter.Token.RawData);
					if (this.SaveAttrValue)
					{
						this._attrValueCache.WriteRaw(data);
					}
					else
					{
						this._writer.WriteRaw(data);
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000D1E68 File Offset: 0x000D0A68
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			try
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (count < 0)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				if (count > buffer.Length - index)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				this.AdvanceState(XmlWellFormedWriter.Token.Base64);
				this._writer.WriteBase64(buffer, index, count);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000D1EE8 File Offset: 0x000D0AE8
		public override void Close()
		{
			if (this._currentState != XmlWellFormedWriter.State.Closed)
			{
				try
				{
					if (this._writeEndDocumentOnClose)
					{
						while (this._currentState != XmlWellFormedWriter.State.Error)
						{
							if (this._elemTop <= 0)
							{
								break;
							}
							this.WriteEndElement();
						}
					}
					else if (this._currentState != XmlWellFormedWriter.State.Error && this._elemTop > 0)
					{
						try
						{
							this.AdvanceState(XmlWellFormedWriter.Token.EndElement);
						}
						catch
						{
							this._currentState = XmlWellFormedWriter.State.Error;
							throw;
						}
					}
					if (this.InBase64 && this._rawWriter != null)
					{
						this._rawWriter.WriteEndBase64();
					}
					this._writer.Flush();
				}
				finally
				{
					try
					{
						if (this._rawWriter != null)
						{
							this._rawWriter.Close(this.WriteState);
						}
						else
						{
							this._writer.Close();
						}
					}
					finally
					{
						this._currentState = XmlWellFormedWriter.State.Closed;
					}
				}
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000D1FD4 File Offset: 0x000D0BD4
		public override void Flush()
		{
			try
			{
				this._writer.Flush();
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x000D200C File Offset: 0x000D0C0C
		public override string LookupPrefix(string ns)
		{
			string result;
			try
			{
				if (ns == null)
				{
					throw new ArgumentNullException("ns");
				}
				for (int i = this._nsTop; i >= 0; i--)
				{
					if (this._nsStack[i].namespaceUri == ns)
					{
						string prefix = this._nsStack[i].prefix;
						for (i++; i <= this._nsTop; i++)
						{
							if (this._nsStack[i].prefix == prefix)
							{
								return null;
							}
						}
						return prefix;
					}
				}
				result = ((this._predefinedNamespaces != null) ? this._predefinedNamespaces.LookupPrefix(ns) : null);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x000D20D0 File Offset: 0x000D0CD0
		public override XmlSpace XmlSpace
		{
			get
			{
				int num = this._elemTop;
				while (num >= 0 && this._elemScopeStack[num].xmlSpace == (XmlSpace)(-1))
				{
					num--;
				}
				return this._elemScopeStack[num].xmlSpace;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x000D2114 File Offset: 0x000D0D14
		public override string XmlLang
		{
			get
			{
				int num = this._elemTop;
				while (num > 0 && this._elemScopeStack[num].xmlLang == null)
				{
					num--;
				}
				return this._elemScopeStack[num].xmlLang;
			}
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x000D2158 File Offset: 0x000D0D58
		public override void WriteQualifiedName(string localName, string ns)
		{
			try
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.CheckNCName(localName);
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				string text = string.Empty;
				if (ns != null && ns.Length != 0)
				{
					text = this.LookupPrefix(ns);
					if (text == null)
					{
						if (this._currentState != XmlWellFormedWriter.State.Attribute)
						{
							throw new ArgumentException(SR.Format(SR.Xml_UndefNamespace, ns));
						}
						text = this.GeneratePrefix();
						this.PushNamespaceImplicit(text, ns);
					}
				}
				if (this.SaveAttrValue || this._rawWriter == null)
				{
					if (text.Length != 0)
					{
						this.WriteString(text);
						this.WriteString(":");
					}
					this.WriteString(localName);
				}
				else
				{
					this._rawWriter.WriteQualifiedName(text, localName, ns);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x000D2230 File Offset: 0x000D0E30
		public override void WriteValue(bool value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x000D2270 File Offset: 0x000D0E70
		public override void WriteValue(DateTime value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x000D22B0 File Offset: 0x000D0EB0
		public override void WriteValue(DateTimeOffset value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x000D22F0 File Offset: 0x000D0EF0
		public override void WriteValue(double value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x000D2330 File Offset: 0x000D0F30
		public override void WriteValue(float value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x000D2370 File Offset: 0x000D0F70
		public override void WriteValue(decimal value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x000D23B0 File Offset: 0x000D0FB0
		public override void WriteValue(int value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x000D23F0 File Offset: 0x000D0FF0
		public override void WriteValue(long value)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
				this._writer.WriteValue(value);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x000D2430 File Offset: 0x000D1030
		public override void WriteValue(string value)
		{
			try
			{
				if (value != null)
				{
					if (this.SaveAttrValue)
					{
						this.AdvanceState(XmlWellFormedWriter.Token.Text);
						this._attrValueCache.WriteValue(value);
					}
					else
					{
						this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
						this._writer.WriteValue(value);
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x000D2494 File Offset: 0x000D1094
		public override void WriteValue(object value)
		{
			try
			{
				if (this.SaveAttrValue && value is string)
				{
					this.AdvanceState(XmlWellFormedWriter.Token.Text);
					this._attrValueCache.WriteValue((string)value);
				}
				else
				{
					this.AdvanceState(XmlWellFormedWriter.Token.AtomicValue);
					this._writer.WriteValue(value);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x000D2500 File Offset: 0x000D1100
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			if (this.IsClosedOrErrorState)
			{
				throw new InvalidOperationException(SR.Xml_ClosedOrError);
			}
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.Text);
				base.WriteBinHex(buffer, index, count);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x000D2550 File Offset: 0x000D1150
		internal XmlRawWriter RawWriter
		{
			get
			{
				return this._rawWriter;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x000D2558 File Offset: 0x000D1158
		private bool SaveAttrValue
		{
			get
			{
				return this._specAttr > XmlWellFormedWriter.SpecialAttribute.No;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x000D2563 File Offset: 0x000D1163
		private bool InBase64
		{
			get
			{
				return this._currentState == XmlWellFormedWriter.State.B64Content || this._currentState == XmlWellFormedWriter.State.B64Attribute || this._currentState == XmlWellFormedWriter.State.RootLevelB64Attr;
			}
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x000D2584 File Offset: 0x000D1184
		private void SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute special)
		{
			this._specAttr = special;
			if (XmlWellFormedWriter.State.Attribute == this._currentState)
			{
				this._currentState = XmlWellFormedWriter.State.SpecialAttr;
			}
			else if (XmlWellFormedWriter.State.RootLevelAttr == this._currentState)
			{
				this._currentState = XmlWellFormedWriter.State.RootLevelSpecAttr;
			}
			if (this._attrValueCache == null)
			{
				this._attrValueCache = new XmlWellFormedWriter.AttributeValueCache();
			}
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x000D25D0 File Offset: 0x000D11D0
		private void WriteStartDocumentImpl(XmlStandalone standalone)
		{
			try
			{
				this.AdvanceState(XmlWellFormedWriter.Token.StartDocument);
				if (this._conformanceLevel == ConformanceLevel.Auto)
				{
					this._conformanceLevel = ConformanceLevel.Document;
					this._stateTable = XmlWellFormedWriter.s_stateTableDocument;
				}
				else if (this._conformanceLevel == ConformanceLevel.Fragment)
				{
					throw new InvalidOperationException(SR.Xml_CannotStartDocumentOnFragment);
				}
				if (this._rawWriter != null)
				{
					if (!this._xmlDeclFollows)
					{
						this._rawWriter.WriteXmlDeclaration(standalone);
					}
				}
				else
				{
					this._writer.WriteStartDocument();
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x000D265C File Offset: 0x000D125C
		private void StartFragment()
		{
			this._conformanceLevel = ConformanceLevel.Fragment;
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x000D2668 File Offset: 0x000D1268
		private void PushNamespaceImplicit(string prefix, string ns)
		{
			int num = this.LookupNamespaceIndex(prefix);
			XmlWellFormedWriter.NamespaceKind kind;
			if (num != -1)
			{
				if (num > this._elemScopeStack[this._elemTop].prevNSTop)
				{
					if (this._nsStack[num].namespaceUri != ns)
					{
						throw new XmlException(SR.Xml_RedefinePrefix, new string[]
						{
							prefix,
							this._nsStack[num].namespaceUri,
							ns
						});
					}
					return;
				}
				else if (this._nsStack[num].kind == XmlWellFormedWriter.NamespaceKind.Special)
				{
					if (!(prefix == "xml"))
					{
						throw new ArgumentException(SR.Xml_XmlnsPrefix);
					}
					if (ns != this._nsStack[num].namespaceUri)
					{
						throw new ArgumentException(SR.Xml_XmlPrefix);
					}
					kind = XmlWellFormedWriter.NamespaceKind.Implied;
				}
				else
				{
					kind = ((this._nsStack[num].namespaceUri == ns) ? XmlWellFormedWriter.NamespaceKind.Implied : XmlWellFormedWriter.NamespaceKind.NeedToWrite);
				}
			}
			else
			{
				if ((ns == "http://www.w3.org/XML/1998/namespace" && prefix != "xml") || (ns == "http://www.w3.org/2000/xmlns/" && prefix != "xmlns"))
				{
					throw new ArgumentException(SR.Format(SR.Xml_NamespaceDeclXmlXmlns, prefix));
				}
				if (this._predefinedNamespaces != null)
				{
					string a = this._predefinedNamespaces.LookupNamespace(prefix);
					kind = ((a == ns) ? XmlWellFormedWriter.NamespaceKind.Implied : XmlWellFormedWriter.NamespaceKind.NeedToWrite);
				}
				else
				{
					kind = XmlWellFormedWriter.NamespaceKind.NeedToWrite;
				}
			}
			this.AddNamespace(prefix, ns, kind);
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x000D27D0 File Offset: 0x000D13D0
		private bool PushNamespaceExplicit(string prefix, string ns)
		{
			bool result = true;
			int num = this.LookupNamespaceIndex(prefix);
			if (num != -1)
			{
				if (num > this._elemScopeStack[this._elemTop].prevNSTop)
				{
					if (this._nsStack[num].namespaceUri != ns)
					{
						throw new XmlException(SR.Xml_RedefinePrefix, new string[]
						{
							prefix,
							this._nsStack[num].namespaceUri,
							ns
						});
					}
					XmlWellFormedWriter.NamespaceKind kind = this._nsStack[num].kind;
					if (kind == XmlWellFormedWriter.NamespaceKind.Written)
					{
						throw XmlWellFormedWriter.DupAttrException((prefix.Length == 0) ? string.Empty : "xmlns", (prefix.Length == 0) ? "xmlns" : prefix);
					}
					if (this._omitDuplNamespaces && kind != XmlWellFormedWriter.NamespaceKind.NeedToWrite)
					{
						result = false;
					}
					this._nsStack[num].kind = XmlWellFormedWriter.NamespaceKind.Written;
					return result;
				}
				else if (this._nsStack[num].namespaceUri == ns && this._omitDuplNamespaces)
				{
					result = false;
				}
			}
			else if (this._predefinedNamespaces != null)
			{
				string a = this._predefinedNamespaces.LookupNamespace(prefix);
				if (a == ns && this._omitDuplNamespaces)
				{
					result = false;
				}
			}
			if ((ns == "http://www.w3.org/XML/1998/namespace" && prefix != "xml") || (ns == "http://www.w3.org/2000/xmlns/" && prefix != "xmlns"))
			{
				throw new ArgumentException(SR.Format(SR.Xml_NamespaceDeclXmlXmlns, prefix));
			}
			if (prefix.Length > 0 && prefix[0] == 'x')
			{
				if (prefix == "xml")
				{
					if (ns != "http://www.w3.org/XML/1998/namespace")
					{
						throw new ArgumentException(SR.Xml_XmlPrefix);
					}
				}
				else if (prefix == "xmlns")
				{
					throw new ArgumentException(SR.Xml_XmlnsPrefix);
				}
			}
			this.AddNamespace(prefix, ns, XmlWellFormedWriter.NamespaceKind.Written);
			return result;
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x000D29A0 File Offset: 0x000D15A0
		private void AddNamespace(string prefix, string ns, XmlWellFormedWriter.NamespaceKind kind)
		{
			int num = this._nsTop + 1;
			this._nsTop = num;
			int num2 = num;
			if (num2 == this._nsStack.Length)
			{
				XmlWellFormedWriter.Namespace[] array = new XmlWellFormedWriter.Namespace[num2 * 2];
				Array.Copy(this._nsStack, array, num2);
				this._nsStack = array;
			}
			this._nsStack[num2].Set(prefix, ns, kind);
			if (this._useNsHashtable)
			{
				this.AddToNamespaceHashtable(this._nsTop);
				return;
			}
			if (this._nsTop == 16)
			{
				this._nsHashtable = new Dictionary<string, int>();
				for (int i = 0; i <= this._nsTop; i++)
				{
					this.AddToNamespaceHashtable(i);
				}
				this._useNsHashtable = true;
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x000D2A44 File Offset: 0x000D1644
		private void AddToNamespaceHashtable(int namespaceIndex)
		{
			string prefix = this._nsStack[namespaceIndex].prefix;
			int prevNsIndex;
			if (this._nsHashtable.TryGetValue(prefix, out prevNsIndex))
			{
				this._nsStack[namespaceIndex].prevNsIndex = prevNsIndex;
			}
			this._nsHashtable[prefix] = namespaceIndex;
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x000D2A94 File Offset: 0x000D1694
		private int LookupNamespaceIndex(string prefix)
		{
			if (this._useNsHashtable)
			{
				int result;
				if (this._nsHashtable.TryGetValue(prefix, out result))
				{
					return result;
				}
			}
			else
			{
				for (int i = this._nsTop; i >= 0; i--)
				{
					if (this._nsStack[i].prefix == prefix)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x000D2AE8 File Offset: 0x000D16E8
		private void PopNamespaces(int indexFrom, int indexTo)
		{
			for (int i = indexTo; i >= indexFrom; i--)
			{
				if (this._nsStack[i].prevNsIndex == -1)
				{
					this._nsHashtable.Remove(this._nsStack[i].prefix);
				}
				else
				{
					this._nsHashtable[this._nsStack[i].prefix] = this._nsStack[i].prevNsIndex;
				}
			}
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000D2B64 File Offset: 0x000D1764
		private static XmlException DupAttrException(string prefix, string localName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (prefix.Length > 0)
			{
				stringBuilder.Append(prefix);
				stringBuilder.Append(':');
			}
			stringBuilder.Append(localName);
			return new XmlException(SR.Xml_DupAttributeName, stringBuilder.ToString());
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000D2BAC File Offset: 0x000D17AC
		private void AdvanceState(XmlWellFormedWriter.Token token)
		{
			if (this._currentState < XmlWellFormedWriter.State.Closed)
			{
				XmlWellFormedWriter.State state;
				for (;;)
				{
					state = this._stateTable[(int)(((int)token << 4) + (int)this._currentState)];
					if (state < XmlWellFormedWriter.State.Error)
					{
						break;
					}
					if (state != XmlWellFormedWriter.State.Error)
					{
						switch (state)
						{
						case XmlWellFormedWriter.State.StartContent:
							goto IL_D2;
						case XmlWellFormedWriter.State.StartContentEle:
							goto IL_DF;
						case XmlWellFormedWriter.State.StartContentB64:
							goto IL_EC;
						case XmlWellFormedWriter.State.StartDoc:
							goto IL_F9;
						case XmlWellFormedWriter.State.StartDocEle:
							goto IL_106;
						case XmlWellFormedWriter.State.EndAttrSEle:
							goto IL_113;
						case XmlWellFormedWriter.State.EndAttrEEle:
							goto IL_126;
						case XmlWellFormedWriter.State.EndAttrSCont:
							goto IL_139;
						case XmlWellFormedWriter.State.EndAttrSAttr:
							goto IL_14C;
						case XmlWellFormedWriter.State.PostB64Cont:
							if (this._rawWriter != null)
							{
								this._rawWriter.WriteEndBase64();
							}
							this._currentState = XmlWellFormedWriter.State.Content;
							continue;
						case XmlWellFormedWriter.State.PostB64Attr:
							if (this._rawWriter != null)
							{
								this._rawWriter.WriteEndBase64();
							}
							this._currentState = XmlWellFormedWriter.State.Attribute;
							continue;
						case XmlWellFormedWriter.State.PostB64RootAttr:
							if (this._rawWriter != null)
							{
								this._rawWriter.WriteEndBase64();
							}
							this._currentState = XmlWellFormedWriter.State.RootLevelAttr;
							continue;
						case XmlWellFormedWriter.State.StartFragEle:
							goto IL_1B7;
						case XmlWellFormedWriter.State.StartFragCont:
							goto IL_1C1;
						case XmlWellFormedWriter.State.StartFragB64:
							goto IL_1CB;
						case XmlWellFormedWriter.State.StartRootLevelAttr:
							goto IL_1D5;
						}
						break;
					}
					goto IL_C0;
				}
				goto IL_1DE;
				IL_C0:
				this.ThrowInvalidStateTransition(token, this._currentState);
				goto IL_1DE;
				IL_D2:
				this.StartElementContent();
				state = XmlWellFormedWriter.State.Content;
				goto IL_1DE;
				IL_DF:
				this.StartElementContent();
				state = XmlWellFormedWriter.State.Element;
				goto IL_1DE;
				IL_EC:
				this.StartElementContent();
				state = XmlWellFormedWriter.State.B64Content;
				goto IL_1DE;
				IL_F9:
				this.WriteStartDocument();
				state = XmlWellFormedWriter.State.Document;
				goto IL_1DE;
				IL_106:
				this.WriteStartDocument();
				state = XmlWellFormedWriter.State.Element;
				goto IL_1DE;
				IL_113:
				this.WriteEndAttribute();
				this.StartElementContent();
				state = XmlWellFormedWriter.State.Element;
				goto IL_1DE;
				IL_126:
				this.WriteEndAttribute();
				this.StartElementContent();
				state = XmlWellFormedWriter.State.Content;
				goto IL_1DE;
				IL_139:
				this.WriteEndAttribute();
				this.StartElementContent();
				state = XmlWellFormedWriter.State.Content;
				goto IL_1DE;
				IL_14C:
				this.WriteEndAttribute();
				state = XmlWellFormedWriter.State.Attribute;
				goto IL_1DE;
				IL_1B7:
				this.StartFragment();
				state = XmlWellFormedWriter.State.Element;
				goto IL_1DE;
				IL_1C1:
				this.StartFragment();
				state = XmlWellFormedWriter.State.Content;
				goto IL_1DE;
				IL_1CB:
				this.StartFragment();
				state = XmlWellFormedWriter.State.B64Content;
				goto IL_1DE;
				IL_1D5:
				this.WriteEndAttribute();
				state = XmlWellFormedWriter.State.RootLevelAttr;
				IL_1DE:
				this._currentState = state;
				return;
			}
			if (this._currentState == XmlWellFormedWriter.State.Closed || this._currentState == XmlWellFormedWriter.State.Error)
			{
				throw new InvalidOperationException(SR.Xml_ClosedOrError);
			}
			throw new InvalidOperationException(SR.Format(SR.Xml_WrongToken, XmlWellFormedWriter.tokenName[(int)token], XmlWellFormedWriter.GetStateName(this._currentState)));
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x000D2DA0 File Offset: 0x000D19A0
		private void StartElementContent()
		{
			int prevNSTop = this._elemScopeStack[this._elemTop].prevNSTop;
			for (int i = this._nsTop; i > prevNSTop; i--)
			{
				if (this._nsStack[i].kind == XmlWellFormedWriter.NamespaceKind.NeedToWrite)
				{
					this._nsStack[i].WriteDecl(this._writer, this._rawWriter);
				}
			}
			if (this._rawWriter != null)
			{
				this._rawWriter.StartElementContent();
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x000D2E19 File Offset: 0x000D1A19
		private static string GetStateName(XmlWellFormedWriter.State state)
		{
			if (state >= XmlWellFormedWriter.State.Error)
			{
				return "Error";
			}
			return XmlWellFormedWriter.stateName[(int)state];
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000D2E30 File Offset: 0x000D1A30
		internal string LookupNamespace(string prefix)
		{
			for (int i = this._nsTop; i >= 0; i--)
			{
				if (this._nsStack[i].prefix == prefix)
				{
					return this._nsStack[i].namespaceUri;
				}
			}
			if (this._predefinedNamespaces == null)
			{
				return null;
			}
			return this._predefinedNamespaces.LookupNamespace(prefix);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x000D2E90 File Offset: 0x000D1A90
		private string LookupLocalNamespace(string prefix)
		{
			for (int i = this._nsTop; i > this._elemScopeStack[this._elemTop].prevNSTop; i--)
			{
				if (this._nsStack[i].prefix == prefix)
				{
					return this._nsStack[i].namespaceUri;
				}
			}
			return null;
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x000D2EF0 File Offset: 0x000D1AF0
		private string GeneratePrefix()
		{
			string text = "p" + (this._nsTop - 2).ToString("d", CultureInfo.InvariantCulture);
			if (this.LookupNamespace(text) == null)
			{
				return text;
			}
			int num = 0;
			string text2;
			do
			{
				text2 = text + num.ToString(CultureInfo.InvariantCulture);
				num++;
			}
			while (this.LookupNamespace(text2) != null);
			return text2;
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x000D2F50 File Offset: 0x000D1B50
		private void CheckNCName(string ncname)
		{
			int length = ncname.Length;
			if (this._xmlCharType.IsStartNCNameSingleChar(ncname[0]))
			{
				for (int i = 1; i < length; i++)
				{
					if (!this._xmlCharType.IsNCNameSingleChar(ncname[i]))
					{
						throw XmlWellFormedWriter.InvalidCharsException(ncname, i);
					}
				}
				return;
			}
			throw XmlWellFormedWriter.InvalidCharsException(ncname, 0);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x000D2FAC File Offset: 0x000D1BAC
		private static Exception InvalidCharsException(string name, int badCharIndex)
		{
			string[] array = XmlException.BuildCharExceptionArgs(name, badCharIndex);
			string[] array2 = new string[]
			{
				name,
				array[0],
				array[1]
			};
			string xml_InvalidNameCharsDetail = SR.Xml_InvalidNameCharsDetail;
			object[] args = array2;
			return new ArgumentException(SR.Format(xml_InvalidNameCharsDetail, args));
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000D2FEC File Offset: 0x000D1BEC
		private void ThrowInvalidStateTransition(XmlWellFormedWriter.Token token, XmlWellFormedWriter.State currentState)
		{
			string text = SR.Format(SR.Xml_WrongToken, XmlWellFormedWriter.tokenName[(int)token], XmlWellFormedWriter.GetStateName(currentState));
			if ((currentState == XmlWellFormedWriter.State.Start || currentState == XmlWellFormedWriter.State.AfterRootEle) && this._conformanceLevel == ConformanceLevel.Document)
			{
				throw new InvalidOperationException(text + " " + SR.Xml_ConformanceLevelFragment);
			}
			throw new InvalidOperationException(text);
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x000D303D File Offset: 0x000D1C3D
		private bool IsClosedOrErrorState
		{
			get
			{
				return this._currentState >= XmlWellFormedWriter.State.Closed;
			}
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x000D304C File Offset: 0x000D1C4C
		private void AddAttribute(string prefix, string localName, string namespaceName)
		{
			int attrCount = this._attrCount;
			this._attrCount = attrCount + 1;
			int num = attrCount;
			if (num == this._attrStack.Length)
			{
				XmlWellFormedWriter.AttrName[] array = new XmlWellFormedWriter.AttrName[num * 2];
				Array.Copy(this._attrStack, array, num);
				this._attrStack = array;
			}
			this._attrStack[num].Set(prefix, localName, namespaceName);
			if (this._attrCount < 14)
			{
				for (int i = 0; i < num; i++)
				{
					if (this._attrStack[i].IsDuplicate(prefix, localName, namespaceName))
					{
						throw XmlWellFormedWriter.DupAttrException(prefix, localName);
					}
				}
				return;
			}
			if (this._attrCount == 14)
			{
				if (this._attrHashTable == null)
				{
					this._attrHashTable = new Dictionary<string, int>();
				}
				for (int j = 0; j < num; j++)
				{
					this.AddToAttrHashTable(j);
				}
			}
			this.AddToAttrHashTable(num);
			for (int k = this._attrStack[num].prev; k > 0; k = this._attrStack[k].prev)
			{
				k--;
				if (this._attrStack[k].IsDuplicate(prefix, localName, namespaceName))
				{
					throw XmlWellFormedWriter.DupAttrException(prefix, localName);
				}
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000D316C File Offset: 0x000D1D6C
		private void AddToAttrHashTable(int attributeIndex)
		{
			string localName = this._attrStack[attributeIndex].localName;
			int count = this._attrHashTable.Count;
			this._attrHashTable[localName] = 0;
			if (count != this._attrHashTable.Count)
			{
				return;
			}
			int num = attributeIndex - 1;
			while (num >= 0 && !(this._attrStack[num].localName == localName))
			{
				num--;
			}
			this._attrStack[attributeIndex].prev = num + 1;
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000D31EE File Offset: 0x000D1DEE
		public override Task WriteStartDocumentAsync()
		{
			return this.WriteStartDocumentImplAsync(XmlStandalone.Omit);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000D31F7 File Offset: 0x000D1DF7
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			return this.WriteStartDocumentImplAsync(standalone ? XmlStandalone.Yes : XmlStandalone.No);
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x000D3208 File Offset: 0x000D1E08
		public override Task WriteEndDocumentAsync()
		{
			XmlWellFormedWriter.<WriteEndDocumentAsync>d__112 <WriteEndDocumentAsync>d__;
			<WriteEndDocumentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEndDocumentAsync>d__.<>4__this = this;
			<WriteEndDocumentAsync>d__.<>1__state = -1;
			<WriteEndDocumentAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteEndDocumentAsync>d__112>(ref <WriteEndDocumentAsync>d__);
			return <WriteEndDocumentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x000D324C File Offset: 0x000D1E4C
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			XmlWellFormedWriter.<WriteDocTypeAsync>d__113 <WriteDocTypeAsync>d__;
			<WriteDocTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteDocTypeAsync>d__.<>4__this = this;
			<WriteDocTypeAsync>d__.name = name;
			<WriteDocTypeAsync>d__.pubid = pubid;
			<WriteDocTypeAsync>d__.sysid = sysid;
			<WriteDocTypeAsync>d__.subset = subset;
			<WriteDocTypeAsync>d__.<>1__state = -1;
			<WriteDocTypeAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteDocTypeAsync>d__113>(ref <WriteDocTypeAsync>d__);
			return <WriteDocTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x000D32B0 File Offset: 0x000D1EB0
		private Task TryReturnTask(Task task)
		{
			if (task.IsSuccess())
			{
				return Task.CompletedTask;
			}
			return this._TryReturnTask(task);
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x000D32C8 File Offset: 0x000D1EC8
		private Task _TryReturnTask(Task task)
		{
			XmlWellFormedWriter.<_TryReturnTask>d__115 <_TryReturnTask>d__;
			<_TryReturnTask>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_TryReturnTask>d__.<>4__this = this;
			<_TryReturnTask>d__.task = task;
			<_TryReturnTask>d__.<>1__state = -1;
			<_TryReturnTask>d__.<>t__builder.Start<XmlWellFormedWriter.<_TryReturnTask>d__115>(ref <_TryReturnTask>d__);
			return <_TryReturnTask>d__.<>t__builder.Task;
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x000D3313 File Offset: 0x000D1F13
		private Task SequenceRun<TArg>(Task task, Func<TArg, Task> nextTaskFun, TArg arg)
		{
			if (task.IsSuccess())
			{
				return this.TryReturnTask(nextTaskFun(arg));
			}
			return this._SequenceRun<TArg>(task, nextTaskFun, arg);
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000D3334 File Offset: 0x000D1F34
		private Task _SequenceRun<TArg>(Task task, Func<TArg, Task> nextTaskFun, TArg arg)
		{
			XmlWellFormedWriter.<_SequenceRun>d__117<TArg> <_SequenceRun>d__;
			<_SequenceRun>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_SequenceRun>d__.<>4__this = this;
			<_SequenceRun>d__.task = task;
			<_SequenceRun>d__.nextTaskFun = nextTaskFun;
			<_SequenceRun>d__.arg = arg;
			<_SequenceRun>d__.<>1__state = -1;
			<_SequenceRun>d__.<>t__builder.Start<XmlWellFormedWriter.<_SequenceRun>d__117<TArg>>(ref <_SequenceRun>d__);
			return <_SequenceRun>d__.<>t__builder.Task;
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000D3390 File Offset: 0x000D1F90
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			Task result;
			try
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.CheckNCName(localName);
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.StartElement);
				if (task.IsSuccess())
				{
					result = this.WriteStartElementAsync_NoAdvanceState(prefix, localName, ns);
				}
				else
				{
					result = this.WriteStartElementAsync_NoAdvanceState(task, prefix, localName, ns);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000D3400 File Offset: 0x000D2000
		private Task WriteStartElementAsync_NoAdvanceState(string prefix, string localName, string ns)
		{
			Task result;
			try
			{
				if (prefix == null)
				{
					if (ns != null)
					{
						prefix = this.LookupPrefix(ns);
					}
					if (prefix == null)
					{
						prefix = string.Empty;
					}
				}
				else if (prefix.Length > 0)
				{
					this.CheckNCName(prefix);
					if (ns == null)
					{
						ns = this.LookupNamespace(prefix);
					}
					if (ns == null || (ns != null && ns.Length == 0))
					{
						throw new ArgumentException(SR.Xml_PrefixForEmptyNs);
					}
				}
				if (ns == null)
				{
					ns = this.LookupNamespace(prefix);
					if (ns == null)
					{
						ns = string.Empty;
					}
				}
				if (this._elemTop == 0 && this._rawWriter != null)
				{
					this._rawWriter.OnRootElement(this._conformanceLevel);
				}
				Task task = this._writer.WriteStartElementAsync(prefix, localName, ns);
				if (task.IsSuccess())
				{
					this.WriteStartElementAsync_FinishWrite(prefix, localName, ns);
					result = Task.CompletedTask;
				}
				else
				{
					result = this.WriteStartElementAsync_FinishWrite(task, prefix, localName, ns);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x000D34E8 File Offset: 0x000D20E8
		private Task WriteStartElementAsync_NoAdvanceState(Task task, string prefix, string localName, string ns)
		{
			XmlWellFormedWriter.<WriteStartElementAsync_NoAdvanceState>d__120 <WriteStartElementAsync_NoAdvanceState>d__;
			<WriteStartElementAsync_NoAdvanceState>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartElementAsync_NoAdvanceState>d__.<>4__this = this;
			<WriteStartElementAsync_NoAdvanceState>d__.task = task;
			<WriteStartElementAsync_NoAdvanceState>d__.prefix = prefix;
			<WriteStartElementAsync_NoAdvanceState>d__.localName = localName;
			<WriteStartElementAsync_NoAdvanceState>d__.ns = ns;
			<WriteStartElementAsync_NoAdvanceState>d__.<>1__state = -1;
			<WriteStartElementAsync_NoAdvanceState>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteStartElementAsync_NoAdvanceState>d__120>(ref <WriteStartElementAsync_NoAdvanceState>d__);
			return <WriteStartElementAsync_NoAdvanceState>d__.<>t__builder.Task;
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x000D354C File Offset: 0x000D214C
		private void WriteStartElementAsync_FinishWrite(string prefix, string localName, string ns)
		{
			try
			{
				int num = this._elemTop + 1;
				this._elemTop = num;
				int num2 = num;
				if (num2 == this._elemScopeStack.Length)
				{
					XmlWellFormedWriter.ElementScope[] array = new XmlWellFormedWriter.ElementScope[num2 * 2];
					Array.Copy(this._elemScopeStack, array, num2);
					this._elemScopeStack = array;
				}
				this._elemScopeStack[num2].Set(prefix, localName, ns, this._nsTop);
				this.PushNamespaceImplicit(prefix, ns);
				if (this._attrCount >= 14)
				{
					this._attrHashTable.Clear();
				}
				this._attrCount = 0;
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000D35F0 File Offset: 0x000D21F0
		private Task WriteStartElementAsync_FinishWrite(Task t, string prefix, string localName, string ns)
		{
			XmlWellFormedWriter.<WriteStartElementAsync_FinishWrite>d__122 <WriteStartElementAsync_FinishWrite>d__;
			<WriteStartElementAsync_FinishWrite>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartElementAsync_FinishWrite>d__.<>4__this = this;
			<WriteStartElementAsync_FinishWrite>d__.t = t;
			<WriteStartElementAsync_FinishWrite>d__.prefix = prefix;
			<WriteStartElementAsync_FinishWrite>d__.localName = localName;
			<WriteStartElementAsync_FinishWrite>d__.ns = ns;
			<WriteStartElementAsync_FinishWrite>d__.<>1__state = -1;
			<WriteStartElementAsync_FinishWrite>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteStartElementAsync_FinishWrite>d__122>(ref <WriteStartElementAsync_FinishWrite>d__);
			return <WriteStartElementAsync_FinishWrite>d__.<>t__builder.Task;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000D3654 File Offset: 0x000D2254
		public override Task WriteEndElementAsync()
		{
			Task result;
			try
			{
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.EndElement);
				result = this.SequenceRun<XmlWellFormedWriter>(task, (XmlWellFormedWriter thisRef) => thisRef.WriteEndElementAsync_NoAdvanceState(), this);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x000D36B0 File Offset: 0x000D22B0
		private Task WriteEndElementAsync_NoAdvanceState()
		{
			Task result;
			try
			{
				int elemTop = this._elemTop;
				if (elemTop == 0)
				{
					throw new XmlException(SR.Xml_NoStartTag, string.Empty);
				}
				Task task;
				if (this._rawWriter != null)
				{
					task = this._elemScopeStack[elemTop].WriteEndElementAsync(this._rawWriter);
				}
				else
				{
					task = this._writer.WriteEndElementAsync();
				}
				result = this.SequenceRun<XmlWellFormedWriter>(task, (XmlWellFormedWriter thisRef) => thisRef.WriteEndElementAsync_FinishWrite(), this);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000D374C File Offset: 0x000D234C
		private Task WriteEndElementAsync_FinishWrite()
		{
			try
			{
				int elemTop = this._elemTop;
				int prevNSTop = this._elemScopeStack[elemTop].prevNSTop;
				if (this._useNsHashtable && prevNSTop < this._nsTop)
				{
					this.PopNamespaces(prevNSTop + 1, this._nsTop);
				}
				this._nsTop = prevNSTop;
				if ((this._elemTop = elemTop - 1) == 0)
				{
					if (this._conformanceLevel == ConformanceLevel.Document)
					{
						this._currentState = XmlWellFormedWriter.State.AfterRootEle;
					}
					else
					{
						this._currentState = XmlWellFormedWriter.State.TopLevel;
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return Task.CompletedTask;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000D37E4 File Offset: 0x000D23E4
		public override Task WriteFullEndElementAsync()
		{
			Task result;
			try
			{
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.EndElement);
				result = this.SequenceRun<XmlWellFormedWriter>(task, (XmlWellFormedWriter thisRef) => thisRef.WriteFullEndElementAsync_NoAdvanceState(), this);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000D3840 File Offset: 0x000D2440
		private Task WriteFullEndElementAsync_NoAdvanceState()
		{
			Task result;
			try
			{
				int elemTop = this._elemTop;
				if (elemTop == 0)
				{
					throw new XmlException(SR.Xml_NoStartTag, string.Empty);
				}
				Task task;
				if (this._rawWriter != null)
				{
					task = this._elemScopeStack[elemTop].WriteFullEndElementAsync(this._rawWriter);
				}
				else
				{
					task = this._writer.WriteFullEndElementAsync();
				}
				result = this.SequenceRun<XmlWellFormedWriter>(task, (XmlWellFormedWriter thisRef) => thisRef.WriteEndElementAsync_FinishWrite(), this);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x000D38DC File Offset: 0x000D24DC
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string namespaceName)
		{
			Task result;
			try
			{
				if (localName == null || localName.Length == 0)
				{
					if (!(prefix == "xmlns"))
					{
						throw new ArgumentException(SR.Xml_EmptyLocalName);
					}
					localName = "xmlns";
					prefix = string.Empty;
				}
				this.CheckNCName(localName);
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.StartAttribute);
				if (task.IsSuccess())
				{
					result = this.WriteStartAttributeAsync_NoAdvanceState(prefix, localName, namespaceName);
				}
				else
				{
					result = this.WriteStartAttributeAsync_NoAdvanceState(task, prefix, localName, namespaceName);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x000D3968 File Offset: 0x000D2568
		private Task WriteStartAttributeAsync_NoAdvanceState(string prefix, string localName, string namespaceName)
		{
			Task result;
			try
			{
				if (prefix == null)
				{
					if (namespaceName != null && (!(localName == "xmlns") || !(namespaceName == "http://www.w3.org/2000/xmlns/")))
					{
						prefix = this.LookupPrefix(namespaceName);
					}
					if (prefix == null)
					{
						prefix = string.Empty;
					}
				}
				if (namespaceName == null)
				{
					if (prefix.Length > 0)
					{
						namespaceName = this.LookupNamespace(prefix);
					}
					if (namespaceName == null)
					{
						namespaceName = string.Empty;
					}
				}
				if (prefix.Length == 0)
				{
					if (localName[0] == 'x' && localName == "xmlns")
					{
						if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/2000/xmlns/")
						{
							throw new ArgumentException(SR.Xml_XmlnsPrefix);
						}
						this._curDeclPrefix = string.Empty;
						this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.DefaultXmlns);
						goto IL_1CC;
					}
					else if (namespaceName.Length > 0)
					{
						prefix = this.LookupPrefix(namespaceName);
						if (prefix == null || prefix.Length == 0)
						{
							prefix = this.GeneratePrefix();
						}
					}
				}
				else
				{
					if (prefix[0] == 'x')
					{
						if (prefix == "xmlns")
						{
							if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/2000/xmlns/")
							{
								throw new ArgumentException(SR.Xml_XmlnsPrefix);
							}
							this._curDeclPrefix = localName;
							this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.PrefixedXmlns);
							goto IL_1CC;
						}
						else if (prefix == "xml")
						{
							if (namespaceName.Length > 0 && namespaceName != "http://www.w3.org/XML/1998/namespace")
							{
								throw new ArgumentException(SR.Xml_XmlPrefix);
							}
							if (localName == "space")
							{
								this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.XmlSpace);
								goto IL_1CC;
							}
							if (localName == "lang")
							{
								this.SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute.XmlLang);
								goto IL_1CC;
							}
						}
					}
					this.CheckNCName(prefix);
					if (namespaceName.Length == 0)
					{
						prefix = string.Empty;
					}
					else
					{
						string text = this.LookupLocalNamespace(prefix);
						if (text != null && text != namespaceName)
						{
							prefix = this.GeneratePrefix();
						}
					}
				}
				if (prefix.Length != 0)
				{
					this.PushNamespaceImplicit(prefix, namespaceName);
				}
				IL_1CC:
				this.AddAttribute(prefix, localName, namespaceName);
				if (this._specAttr == XmlWellFormedWriter.SpecialAttribute.No)
				{
					result = this.TryReturnTask(this._writer.WriteStartAttributeAsync(prefix, localName, namespaceName));
				}
				else
				{
					result = Task.CompletedTask;
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000D3B9C File Offset: 0x000D279C
		private Task WriteStartAttributeAsync_NoAdvanceState(Task task, string prefix, string localName, string namespaceName)
		{
			XmlWellFormedWriter.<WriteStartAttributeAsync_NoAdvanceState>d__130 <WriteStartAttributeAsync_NoAdvanceState>d__;
			<WriteStartAttributeAsync_NoAdvanceState>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartAttributeAsync_NoAdvanceState>d__.<>4__this = this;
			<WriteStartAttributeAsync_NoAdvanceState>d__.task = task;
			<WriteStartAttributeAsync_NoAdvanceState>d__.prefix = prefix;
			<WriteStartAttributeAsync_NoAdvanceState>d__.localName = localName;
			<WriteStartAttributeAsync_NoAdvanceState>d__.namespaceName = namespaceName;
			<WriteStartAttributeAsync_NoAdvanceState>d__.<>1__state = -1;
			<WriteStartAttributeAsync_NoAdvanceState>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteStartAttributeAsync_NoAdvanceState>d__130>(ref <WriteStartAttributeAsync_NoAdvanceState>d__);
			return <WriteStartAttributeAsync_NoAdvanceState>d__.<>t__builder.Task;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x000D3C00 File Offset: 0x000D2800
		protected internal override Task WriteEndAttributeAsync()
		{
			Task result;
			try
			{
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.EndAttribute);
				result = this.SequenceRun<XmlWellFormedWriter>(task, (XmlWellFormedWriter thisRef) => thisRef.WriteEndAttributeAsync_NoAdvance(), this);
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x000D3C5C File Offset: 0x000D285C
		private Task WriteEndAttributeAsync_NoAdvance()
		{
			Task result;
			try
			{
				if (this._specAttr != XmlWellFormedWriter.SpecialAttribute.No)
				{
					result = this.WriteEndAttributeAsync_SepcialAtt();
				}
				else
				{
					result = this.TryReturnTask(this._writer.WriteEndAttributeAsync());
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000D3CAC File Offset: 0x000D28AC
		private Task WriteEndAttributeAsync_SepcialAtt()
		{
			XmlWellFormedWriter.<WriteEndAttributeAsync_SepcialAtt>d__133 <WriteEndAttributeAsync_SepcialAtt>d__;
			<WriteEndAttributeAsync_SepcialAtt>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEndAttributeAsync_SepcialAtt>d__.<>4__this = this;
			<WriteEndAttributeAsync_SepcialAtt>d__.<>1__state = -1;
			<WriteEndAttributeAsync_SepcialAtt>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteEndAttributeAsync_SepcialAtt>d__133>(ref <WriteEndAttributeAsync_SepcialAtt>d__);
			return <WriteEndAttributeAsync_SepcialAtt>d__.<>t__builder.Task;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x000D3CF0 File Offset: 0x000D28F0
		public override Task WriteCDataAsync(string text)
		{
			XmlWellFormedWriter.<WriteCDataAsync>d__134 <WriteCDataAsync>d__;
			<WriteCDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataAsync>d__.<>4__this = this;
			<WriteCDataAsync>d__.text = text;
			<WriteCDataAsync>d__.<>1__state = -1;
			<WriteCDataAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteCDataAsync>d__134>(ref <WriteCDataAsync>d__);
			return <WriteCDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x000D3D3C File Offset: 0x000D293C
		public override Task WriteCommentAsync(string text)
		{
			XmlWellFormedWriter.<WriteCommentAsync>d__135 <WriteCommentAsync>d__;
			<WriteCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentAsync>d__.<>4__this = this;
			<WriteCommentAsync>d__.text = text;
			<WriteCommentAsync>d__.<>1__state = -1;
			<WriteCommentAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteCommentAsync>d__135>(ref <WriteCommentAsync>d__);
			return <WriteCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000D3D88 File Offset: 0x000D2988
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			XmlWellFormedWriter.<WriteProcessingInstructionAsync>d__136 <WriteProcessingInstructionAsync>d__;
			<WriteProcessingInstructionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteProcessingInstructionAsync>d__.<>4__this = this;
			<WriteProcessingInstructionAsync>d__.name = name;
			<WriteProcessingInstructionAsync>d__.text = text;
			<WriteProcessingInstructionAsync>d__.<>1__state = -1;
			<WriteProcessingInstructionAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteProcessingInstructionAsync>d__136>(ref <WriteProcessingInstructionAsync>d__);
			return <WriteProcessingInstructionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x000D3DDC File Offset: 0x000D29DC
		public override Task WriteEntityRefAsync(string name)
		{
			XmlWellFormedWriter.<WriteEntityRefAsync>d__137 <WriteEntityRefAsync>d__;
			<WriteEntityRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEntityRefAsync>d__.<>4__this = this;
			<WriteEntityRefAsync>d__.name = name;
			<WriteEntityRefAsync>d__.<>1__state = -1;
			<WriteEntityRefAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteEntityRefAsync>d__137>(ref <WriteEntityRefAsync>d__);
			return <WriteEntityRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x000D3E28 File Offset: 0x000D2A28
		public override Task WriteCharEntityAsync(char ch)
		{
			XmlWellFormedWriter.<WriteCharEntityAsync>d__138 <WriteCharEntityAsync>d__;
			<WriteCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCharEntityAsync>d__.<>4__this = this;
			<WriteCharEntityAsync>d__.ch = ch;
			<WriteCharEntityAsync>d__.<>1__state = -1;
			<WriteCharEntityAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteCharEntityAsync>d__138>(ref <WriteCharEntityAsync>d__);
			return <WriteCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x000D3E74 File Offset: 0x000D2A74
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			XmlWellFormedWriter.<WriteSurrogateCharEntityAsync>d__139 <WriteSurrogateCharEntityAsync>d__;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteSurrogateCharEntityAsync>d__.<>4__this = this;
			<WriteSurrogateCharEntityAsync>d__.lowChar = lowChar;
			<WriteSurrogateCharEntityAsync>d__.highChar = highChar;
			<WriteSurrogateCharEntityAsync>d__.<>1__state = -1;
			<WriteSurrogateCharEntityAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteSurrogateCharEntityAsync>d__139>(ref <WriteSurrogateCharEntityAsync>d__);
			return <WriteSurrogateCharEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x000D3EC8 File Offset: 0x000D2AC8
		public override Task WriteWhitespaceAsync(string ws)
		{
			XmlWellFormedWriter.<WriteWhitespaceAsync>d__140 <WriteWhitespaceAsync>d__;
			<WriteWhitespaceAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteWhitespaceAsync>d__.<>4__this = this;
			<WriteWhitespaceAsync>d__.ws = ws;
			<WriteWhitespaceAsync>d__.<>1__state = -1;
			<WriteWhitespaceAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteWhitespaceAsync>d__140>(ref <WriteWhitespaceAsync>d__);
			return <WriteWhitespaceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x000D3F14 File Offset: 0x000D2B14
		public override Task WriteStringAsync(string text)
		{
			Task result;
			try
			{
				if (text == null)
				{
					result = Task.CompletedTask;
				}
				else
				{
					Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.Text);
					if (task.IsSuccess())
					{
						result = this.WriteStringAsync_NoAdvanceState(text);
					}
					else
					{
						result = this.WriteStringAsync_NoAdvanceState(task, text);
					}
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000D3F70 File Offset: 0x000D2B70
		private Task WriteStringAsync_NoAdvanceState(string text)
		{
			Task result;
			try
			{
				if (this.SaveAttrValue)
				{
					this._attrValueCache.WriteString(text);
					result = Task.CompletedTask;
				}
				else
				{
					result = this.TryReturnTask(this._writer.WriteStringAsync(text));
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000D3FCC File Offset: 0x000D2BCC
		private Task WriteStringAsync_NoAdvanceState(Task task, string text)
		{
			XmlWellFormedWriter.<WriteStringAsync_NoAdvanceState>d__143 <WriteStringAsync_NoAdvanceState>d__;
			<WriteStringAsync_NoAdvanceState>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStringAsync_NoAdvanceState>d__.<>4__this = this;
			<WriteStringAsync_NoAdvanceState>d__.task = task;
			<WriteStringAsync_NoAdvanceState>d__.text = text;
			<WriteStringAsync_NoAdvanceState>d__.<>1__state = -1;
			<WriteStringAsync_NoAdvanceState>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteStringAsync_NoAdvanceState>d__143>(ref <WriteStringAsync_NoAdvanceState>d__);
			return <WriteStringAsync_NoAdvanceState>d__.<>t__builder.Task;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000D4020 File Offset: 0x000D2C20
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			XmlWellFormedWriter.<WriteCharsAsync>d__144 <WriteCharsAsync>d__;
			<WriteCharsAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCharsAsync>d__.<>4__this = this;
			<WriteCharsAsync>d__.buffer = buffer;
			<WriteCharsAsync>d__.index = index;
			<WriteCharsAsync>d__.count = count;
			<WriteCharsAsync>d__.<>1__state = -1;
			<WriteCharsAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteCharsAsync>d__144>(ref <WriteCharsAsync>d__);
			return <WriteCharsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000D407C File Offset: 0x000D2C7C
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			XmlWellFormedWriter.<WriteRawAsync>d__145 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.buffer = buffer;
			<WriteRawAsync>d__.index = index;
			<WriteRawAsync>d__.count = count;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteRawAsync>d__145>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000D40D8 File Offset: 0x000D2CD8
		public override Task WriteRawAsync(string data)
		{
			XmlWellFormedWriter.<WriteRawAsync>d__146 <WriteRawAsync>d__;
			<WriteRawAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteRawAsync>d__.<>4__this = this;
			<WriteRawAsync>d__.data = data;
			<WriteRawAsync>d__.<>1__state = -1;
			<WriteRawAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteRawAsync>d__146>(ref <WriteRawAsync>d__);
			return <WriteRawAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000D4124 File Offset: 0x000D2D24
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			Task result;
			try
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (count < 0)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				if (count > buffer.Length - index)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				Task task = this.AdvanceStateAsync(XmlWellFormedWriter.Token.Base64);
				if (task.IsSuccess())
				{
					result = this.TryReturnTask(this._writer.WriteBase64Async(buffer, index, count));
				}
				else
				{
					result = this.WriteBase64Async_NoAdvanceState(task, buffer, index, count);
				}
			}
			catch
			{
				this._currentState = XmlWellFormedWriter.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x000D41C4 File Offset: 0x000D2DC4
		private Task WriteBase64Async_NoAdvanceState(Task task, byte[] buffer, int index, int count)
		{
			XmlWellFormedWriter.<WriteBase64Async_NoAdvanceState>d__148 <WriteBase64Async_NoAdvanceState>d__;
			<WriteBase64Async_NoAdvanceState>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteBase64Async_NoAdvanceState>d__.<>4__this = this;
			<WriteBase64Async_NoAdvanceState>d__.task = task;
			<WriteBase64Async_NoAdvanceState>d__.buffer = buffer;
			<WriteBase64Async_NoAdvanceState>d__.index = index;
			<WriteBase64Async_NoAdvanceState>d__.count = count;
			<WriteBase64Async_NoAdvanceState>d__.<>1__state = -1;
			<WriteBase64Async_NoAdvanceState>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteBase64Async_NoAdvanceState>d__148>(ref <WriteBase64Async_NoAdvanceState>d__);
			return <WriteBase64Async_NoAdvanceState>d__.<>t__builder.Task;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000D4228 File Offset: 0x000D2E28
		public override Task FlushAsync()
		{
			XmlWellFormedWriter.<FlushAsync>d__149 <FlushAsync>d__;
			<FlushAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FlushAsync>d__.<>4__this = this;
			<FlushAsync>d__.<>1__state = -1;
			<FlushAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<FlushAsync>d__149>(ref <FlushAsync>d__);
			return <FlushAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x000D426C File Offset: 0x000D2E6C
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			XmlWellFormedWriter.<WriteQualifiedNameAsync>d__150 <WriteQualifiedNameAsync>d__;
			<WriteQualifiedNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteQualifiedNameAsync>d__.<>4__this = this;
			<WriteQualifiedNameAsync>d__.localName = localName;
			<WriteQualifiedNameAsync>d__.ns = ns;
			<WriteQualifiedNameAsync>d__.<>1__state = -1;
			<WriteQualifiedNameAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteQualifiedNameAsync>d__150>(ref <WriteQualifiedNameAsync>d__);
			return <WriteQualifiedNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000D42C0 File Offset: 0x000D2EC0
		public override Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlWellFormedWriter.<WriteBinHexAsync>d__151 <WriteBinHexAsync>d__;
			<WriteBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteBinHexAsync>d__.<>4__this = this;
			<WriteBinHexAsync>d__.buffer = buffer;
			<WriteBinHexAsync>d__.index = index;
			<WriteBinHexAsync>d__.count = count;
			<WriteBinHexAsync>d__.<>1__state = -1;
			<WriteBinHexAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteBinHexAsync>d__151>(ref <WriteBinHexAsync>d__);
			return <WriteBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000D431C File Offset: 0x000D2F1C
		private Task WriteStartDocumentImplAsync(XmlStandalone standalone)
		{
			XmlWellFormedWriter.<WriteStartDocumentImplAsync>d__152 <WriteStartDocumentImplAsync>d__;
			<WriteStartDocumentImplAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartDocumentImplAsync>d__.<>4__this = this;
			<WriteStartDocumentImplAsync>d__.standalone = standalone;
			<WriteStartDocumentImplAsync>d__.<>1__state = -1;
			<WriteStartDocumentImplAsync>d__.<>t__builder.Start<XmlWellFormedWriter.<WriteStartDocumentImplAsync>d__152>(ref <WriteStartDocumentImplAsync>d__);
			return <WriteStartDocumentImplAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000D4367 File Offset: 0x000D2F67
		private Task AdvanceStateAsync_ReturnWhenFinish(Task task, XmlWellFormedWriter.State newState)
		{
			if (task.IsSuccess())
			{
				this._currentState = newState;
				return Task.CompletedTask;
			}
			return this._AdvanceStateAsync_ReturnWhenFinish(task, newState);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000D4388 File Offset: 0x000D2F88
		private Task _AdvanceStateAsync_ReturnWhenFinish(Task task, XmlWellFormedWriter.State newState)
		{
			XmlWellFormedWriter.<_AdvanceStateAsync_ReturnWhenFinish>d__154 <_AdvanceStateAsync_ReturnWhenFinish>d__;
			<_AdvanceStateAsync_ReturnWhenFinish>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_AdvanceStateAsync_ReturnWhenFinish>d__.<>4__this = this;
			<_AdvanceStateAsync_ReturnWhenFinish>d__.task = task;
			<_AdvanceStateAsync_ReturnWhenFinish>d__.newState = newState;
			<_AdvanceStateAsync_ReturnWhenFinish>d__.<>1__state = -1;
			<_AdvanceStateAsync_ReturnWhenFinish>d__.<>t__builder.Start<XmlWellFormedWriter.<_AdvanceStateAsync_ReturnWhenFinish>d__154>(ref <_AdvanceStateAsync_ReturnWhenFinish>d__);
			return <_AdvanceStateAsync_ReturnWhenFinish>d__.<>t__builder.Task;
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000D43DB File Offset: 0x000D2FDB
		private Task AdvanceStateAsync_ContinueWhenFinish(Task task, XmlWellFormedWriter.State newState, XmlWellFormedWriter.Token token)
		{
			if (task.IsSuccess())
			{
				this._currentState = newState;
				return this.AdvanceStateAsync(token);
			}
			return this._AdvanceStateAsync_ContinueWhenFinish(task, newState, token);
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000D4400 File Offset: 0x000D3000
		private Task _AdvanceStateAsync_ContinueWhenFinish(Task task, XmlWellFormedWriter.State newState, XmlWellFormedWriter.Token token)
		{
			XmlWellFormedWriter.<_AdvanceStateAsync_ContinueWhenFinish>d__156 <_AdvanceStateAsync_ContinueWhenFinish>d__;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_AdvanceStateAsync_ContinueWhenFinish>d__.<>4__this = this;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.task = task;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.newState = newState;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.token = token;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.<>1__state = -1;
			<_AdvanceStateAsync_ContinueWhenFinish>d__.<>t__builder.Start<XmlWellFormedWriter.<_AdvanceStateAsync_ContinueWhenFinish>d__156>(ref <_AdvanceStateAsync_ContinueWhenFinish>d__);
			return <_AdvanceStateAsync_ContinueWhenFinish>d__.<>t__builder.Task;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000D445C File Offset: 0x000D305C
		private Task AdvanceStateAsync(XmlWellFormedWriter.Token token)
		{
			if (this._currentState < XmlWellFormedWriter.State.Closed)
			{
				XmlWellFormedWriter.State state;
				for (;;)
				{
					state = this._stateTable[(int)(((int)token << 4) + (int)this._currentState)];
					if (state < XmlWellFormedWriter.State.Error)
					{
						break;
					}
					if (state != XmlWellFormedWriter.State.Error)
					{
						switch (state)
						{
						case XmlWellFormedWriter.State.StartContent:
							goto IL_D2;
						case XmlWellFormedWriter.State.StartContentEle:
							goto IL_E0;
						case XmlWellFormedWriter.State.StartContentB64:
							goto IL_EE;
						case XmlWellFormedWriter.State.StartDoc:
							goto IL_FC;
						case XmlWellFormedWriter.State.StartDocEle:
							goto IL_10A;
						case XmlWellFormedWriter.State.EndAttrSEle:
							goto IL_118;
						case XmlWellFormedWriter.State.EndAttrEEle:
							goto IL_14E;
						case XmlWellFormedWriter.State.EndAttrSCont:
							goto IL_184;
						case XmlWellFormedWriter.State.EndAttrSAttr:
							goto IL_1BA;
						case XmlWellFormedWriter.State.PostB64Cont:
							if (this._rawWriter != null)
							{
								goto Block_9;
							}
							this._currentState = XmlWellFormedWriter.State.Content;
							continue;
						case XmlWellFormedWriter.State.PostB64Attr:
							if (this._rawWriter != null)
							{
								goto Block_10;
							}
							this._currentState = XmlWellFormedWriter.State.Attribute;
							continue;
						case XmlWellFormedWriter.State.PostB64RootAttr:
							if (this._rawWriter != null)
							{
								goto Block_11;
							}
							this._currentState = XmlWellFormedWriter.State.RootLevelAttr;
							continue;
						case XmlWellFormedWriter.State.StartFragEle:
							goto IL_242;
						case XmlWellFormedWriter.State.StartFragCont:
							goto IL_24C;
						case XmlWellFormedWriter.State.StartFragB64:
							goto IL_256;
						case XmlWellFormedWriter.State.StartRootLevelAttr:
							goto IL_260;
						}
						break;
					}
					goto IL_C0;
				}
				goto IL_26F;
				IL_C0:
				this.ThrowInvalidStateTransition(token, this._currentState);
				goto IL_26F;
				IL_D2:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.StartElementContentAsync(), XmlWellFormedWriter.State.Content);
				IL_E0:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.StartElementContentAsync(), XmlWellFormedWriter.State.Element);
				IL_EE:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.StartElementContentAsync(), XmlWellFormedWriter.State.B64Content);
				IL_FC:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.WriteStartDocumentAsync(), XmlWellFormedWriter.State.Document);
				IL_10A:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.WriteStartDocumentAsync(), XmlWellFormedWriter.State.Element);
				IL_118:
				Task task = this.SequenceRun<XmlWellFormedWriter>(this.WriteEndAttributeAsync(), (XmlWellFormedWriter thisRef) => thisRef.StartElementContentAsync(), this);
				return this.AdvanceStateAsync_ReturnWhenFinish(task, XmlWellFormedWriter.State.Element);
				IL_14E:
				task = this.SequenceRun<XmlWellFormedWriter>(this.WriteEndAttributeAsync(), (XmlWellFormedWriter thisRef) => thisRef.StartElementContentAsync(), this);
				return this.AdvanceStateAsync_ReturnWhenFinish(task, XmlWellFormedWriter.State.Content);
				IL_184:
				task = this.SequenceRun<XmlWellFormedWriter>(this.WriteEndAttributeAsync(), (XmlWellFormedWriter thisRef) => thisRef.StartElementContentAsync(), this);
				return this.AdvanceStateAsync_ReturnWhenFinish(task, XmlWellFormedWriter.State.Content);
				IL_1BA:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.WriteEndAttributeAsync(), XmlWellFormedWriter.State.Attribute);
				Block_9:
				return this.AdvanceStateAsync_ContinueWhenFinish(this._rawWriter.WriteEndBase64Async(), XmlWellFormedWriter.State.Content, token);
				Block_10:
				return this.AdvanceStateAsync_ContinueWhenFinish(this._rawWriter.WriteEndBase64Async(), XmlWellFormedWriter.State.Attribute, token);
				Block_11:
				return this.AdvanceStateAsync_ContinueWhenFinish(this._rawWriter.WriteEndBase64Async(), XmlWellFormedWriter.State.RootLevelAttr, token);
				IL_242:
				this.StartFragment();
				state = XmlWellFormedWriter.State.Element;
				goto IL_26F;
				IL_24C:
				this.StartFragment();
				state = XmlWellFormedWriter.State.Content;
				goto IL_26F;
				IL_256:
				this.StartFragment();
				state = XmlWellFormedWriter.State.B64Content;
				goto IL_26F;
				IL_260:
				return this.AdvanceStateAsync_ReturnWhenFinish(this.WriteEndAttributeAsync(), XmlWellFormedWriter.State.RootLevelAttr);
				IL_26F:
				this._currentState = state;
				return Task.CompletedTask;
			}
			if (this._currentState == XmlWellFormedWriter.State.Closed || this._currentState == XmlWellFormedWriter.State.Error)
			{
				throw new InvalidOperationException(SR.Xml_ClosedOrError);
			}
			throw new InvalidOperationException(SR.Format(SR.Xml_WrongToken, XmlWellFormedWriter.tokenName[(int)token], XmlWellFormedWriter.GetStateName(this._currentState)));
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000D46E4 File Offset: 0x000D32E4
		private Task StartElementContentAsync_WithNS()
		{
			XmlWellFormedWriter.<StartElementContentAsync_WithNS>d__158 <StartElementContentAsync_WithNS>d__;
			<StartElementContentAsync_WithNS>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<StartElementContentAsync_WithNS>d__.<>4__this = this;
			<StartElementContentAsync_WithNS>d__.<>1__state = -1;
			<StartElementContentAsync_WithNS>d__.<>t__builder.Start<XmlWellFormedWriter.<StartElementContentAsync_WithNS>d__158>(ref <StartElementContentAsync_WithNS>d__);
			return <StartElementContentAsync_WithNS>d__.<>t__builder.Task;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000D4727 File Offset: 0x000D3327
		private Task StartElementContentAsync()
		{
			if (this._nsTop > this._elemScopeStack[this._elemTop].prevNSTop)
			{
				return this.StartElementContentAsync_WithNS();
			}
			if (this._rawWriter != null)
			{
				this._rawWriter.StartElementContent();
			}
			return Task.CompletedTask;
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x000D4768 File Offset: 0x000D3368
		protected override ValueTask DisposeAsyncCore()
		{
			XmlWellFormedWriter.<DisposeAsyncCore>d__160 <DisposeAsyncCore>d__;
			<DisposeAsyncCore>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
			<DisposeAsyncCore>d__.<>4__this = this;
			<DisposeAsyncCore>d__.<>1__state = -1;
			<DisposeAsyncCore>d__.<>t__builder.Start<XmlWellFormedWriter.<DisposeAsyncCore>d__160>(ref <DisposeAsyncCore>d__);
			return <DisposeAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x04000A86 RID: 2694
		private readonly XmlWriter _writer;

		// Token: 0x04000A87 RID: 2695
		private readonly XmlRawWriter _rawWriter;

		// Token: 0x04000A88 RID: 2696
		private readonly IXmlNamespaceResolver _predefinedNamespaces;

		// Token: 0x04000A89 RID: 2697
		private XmlWellFormedWriter.Namespace[] _nsStack;

		// Token: 0x04000A8A RID: 2698
		private int _nsTop;

		// Token: 0x04000A8B RID: 2699
		private Dictionary<string, int> _nsHashtable;

		// Token: 0x04000A8C RID: 2700
		private bool _useNsHashtable;

		// Token: 0x04000A8D RID: 2701
		private XmlWellFormedWriter.ElementScope[] _elemScopeStack;

		// Token: 0x04000A8E RID: 2702
		private int _elemTop;

		// Token: 0x04000A8F RID: 2703
		private XmlWellFormedWriter.AttrName[] _attrStack;

		// Token: 0x04000A90 RID: 2704
		private int _attrCount;

		// Token: 0x04000A91 RID: 2705
		private Dictionary<string, int> _attrHashTable;

		// Token: 0x04000A92 RID: 2706
		private XmlWellFormedWriter.SpecialAttribute _specAttr;

		// Token: 0x04000A93 RID: 2707
		private XmlWellFormedWriter.AttributeValueCache _attrValueCache;

		// Token: 0x04000A94 RID: 2708
		private string _curDeclPrefix;

		// Token: 0x04000A95 RID: 2709
		private XmlWellFormedWriter.State[] _stateTable;

		// Token: 0x04000A96 RID: 2710
		private XmlWellFormedWriter.State _currentState;

		// Token: 0x04000A97 RID: 2711
		private readonly bool _checkCharacters;

		// Token: 0x04000A98 RID: 2712
		private readonly bool _omitDuplNamespaces;

		// Token: 0x04000A99 RID: 2713
		private readonly bool _writeEndDocumentOnClose;

		// Token: 0x04000A9A RID: 2714
		private ConformanceLevel _conformanceLevel;

		// Token: 0x04000A9B RID: 2715
		private bool _dtdWritten;

		// Token: 0x04000A9C RID: 2716
		private bool _xmlDeclFollows;

		// Token: 0x04000A9D RID: 2717
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x04000A9E RID: 2718
		internal static readonly string[] stateName = new string[]
		{
			"Start",
			"TopLevel",
			"Document",
			"Element Start Tag",
			"Element Content",
			"Element Content",
			"Attribute",
			"EndRootElement",
			"Attribute",
			"Special Attribute",
			"End Document",
			"Root Level Attribute Value",
			"Root Level Special Attribute Value",
			"Root Level Base64 Attribute Value",
			"After Root Level Attribute",
			"Closed",
			"Error"
		};

		// Token: 0x04000A9F RID: 2719
		internal static readonly string[] tokenName = new string[]
		{
			"StartDocument",
			"EndDocument",
			"PI",
			"Comment",
			"DTD",
			"StartElement",
			"EndElement",
			"StartAttribute",
			"EndAttribute",
			"Text",
			"CDATA",
			"Atomic value",
			"Base64",
			"RawData",
			"Whitespace"
		};

		// Token: 0x04000AA0 RID: 2720
		private static readonly WriteState[] s_state2WriteState = new WriteState[]
		{
			WriteState.Start,
			WriteState.Prolog,
			WriteState.Prolog,
			WriteState.Element,
			WriteState.Content,
			WriteState.Content,
			WriteState.Attribute,
			WriteState.Content,
			WriteState.Attribute,
			WriteState.Attribute,
			WriteState.Content,
			WriteState.Attribute,
			WriteState.Attribute,
			WriteState.Attribute,
			WriteState.Attribute,
			WriteState.Closed,
			WriteState.Error
		};

		// Token: 0x04000AA1 RID: 2721
		private static readonly XmlWellFormedWriter.State[] s_stateTableDocument = new XmlWellFormedWriter.State[]
		{
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndDocument,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDocEle,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.StartContentEle,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrSEle,
			XmlWellFormedWriter.State.EndAttrSEle,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrEEle,
			XmlWellFormedWriter.State.EndAttrEEle,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrSAttr,
			XmlWellFormedWriter.State.EndAttrSAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContentB64,
			XmlWellFormedWriter.State.B64Content,
			XmlWellFormedWriter.State.B64Content,
			XmlWellFormedWriter.State.B64Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.B64Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error
		};

		// Token: 0x04000AA2 RID: 2722
		private static readonly XmlWellFormedWriter.State[] s_stateTableAuto = new XmlWellFormedWriter.State[]
		{
			XmlWellFormedWriter.State.Document,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndDocument,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartDoc,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragEle,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContentEle,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.EndAttrSEle,
			XmlWellFormedWriter.State.EndAttrSEle,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrEEle,
			XmlWellFormedWriter.State.EndAttrEEle,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.EndAttrSAttr,
			XmlWellFormedWriter.State.EndAttrSAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartRootLevelAttr,
			XmlWellFormedWriter.State.StartRootLevelAttr,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Element,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.AfterRootLevelAttr,
			XmlWellFormedWriter.State.AfterRootLevelAttr,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.RootLevelSpecAttr,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.EndAttrSCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragB64,
			XmlWellFormedWriter.State.StartFragB64,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContentB64,
			XmlWellFormedWriter.State.B64Content,
			XmlWellFormedWriter.State.B64Content,
			XmlWellFormedWriter.State.B64Attribute,
			XmlWellFormedWriter.State.B64Content,
			XmlWellFormedWriter.State.B64Attribute,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelB64Attr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartFragCont,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.RootLevelSpecAttr,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.AfterRootLevelAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.TopLevel,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.StartContent,
			XmlWellFormedWriter.State.Content,
			XmlWellFormedWriter.State.PostB64Cont,
			XmlWellFormedWriter.State.PostB64Attr,
			XmlWellFormedWriter.State.AfterRootEle,
			XmlWellFormedWriter.State.Attribute,
			XmlWellFormedWriter.State.SpecialAttr,
			XmlWellFormedWriter.State.Error,
			XmlWellFormedWriter.State.RootLevelAttr,
			XmlWellFormedWriter.State.RootLevelSpecAttr,
			XmlWellFormedWriter.State.PostB64RootAttr,
			XmlWellFormedWriter.State.AfterRootLevelAttr,
			XmlWellFormedWriter.State.Error
		};

		// Token: 0x020001E2 RID: 482
		private enum State
		{
			// Token: 0x04000AA4 RID: 2724
			Start,
			// Token: 0x04000AA5 RID: 2725
			TopLevel,
			// Token: 0x04000AA6 RID: 2726
			Document,
			// Token: 0x04000AA7 RID: 2727
			Element,
			// Token: 0x04000AA8 RID: 2728
			Content,
			// Token: 0x04000AA9 RID: 2729
			B64Content,
			// Token: 0x04000AAA RID: 2730
			B64Attribute,
			// Token: 0x04000AAB RID: 2731
			AfterRootEle,
			// Token: 0x04000AAC RID: 2732
			Attribute,
			// Token: 0x04000AAD RID: 2733
			SpecialAttr,
			// Token: 0x04000AAE RID: 2734
			EndDocument,
			// Token: 0x04000AAF RID: 2735
			RootLevelAttr,
			// Token: 0x04000AB0 RID: 2736
			RootLevelSpecAttr,
			// Token: 0x04000AB1 RID: 2737
			RootLevelB64Attr,
			// Token: 0x04000AB2 RID: 2738
			AfterRootLevelAttr,
			// Token: 0x04000AB3 RID: 2739
			Closed,
			// Token: 0x04000AB4 RID: 2740
			Error,
			// Token: 0x04000AB5 RID: 2741
			StartContent = 101,
			// Token: 0x04000AB6 RID: 2742
			StartContentEle,
			// Token: 0x04000AB7 RID: 2743
			StartContentB64,
			// Token: 0x04000AB8 RID: 2744
			StartDoc,
			// Token: 0x04000AB9 RID: 2745
			StartDocEle = 106,
			// Token: 0x04000ABA RID: 2746
			EndAttrSEle,
			// Token: 0x04000ABB RID: 2747
			EndAttrEEle,
			// Token: 0x04000ABC RID: 2748
			EndAttrSCont,
			// Token: 0x04000ABD RID: 2749
			EndAttrSAttr = 111,
			// Token: 0x04000ABE RID: 2750
			PostB64Cont,
			// Token: 0x04000ABF RID: 2751
			PostB64Attr,
			// Token: 0x04000AC0 RID: 2752
			PostB64RootAttr,
			// Token: 0x04000AC1 RID: 2753
			StartFragEle,
			// Token: 0x04000AC2 RID: 2754
			StartFragCont,
			// Token: 0x04000AC3 RID: 2755
			StartFragB64,
			// Token: 0x04000AC4 RID: 2756
			StartRootLevelAttr
		}

		// Token: 0x020001E3 RID: 483
		private enum Token
		{
			// Token: 0x04000AC6 RID: 2758
			StartDocument,
			// Token: 0x04000AC7 RID: 2759
			EndDocument,
			// Token: 0x04000AC8 RID: 2760
			PI,
			// Token: 0x04000AC9 RID: 2761
			Comment,
			// Token: 0x04000ACA RID: 2762
			Dtd,
			// Token: 0x04000ACB RID: 2763
			StartElement,
			// Token: 0x04000ACC RID: 2764
			EndElement,
			// Token: 0x04000ACD RID: 2765
			StartAttribute,
			// Token: 0x04000ACE RID: 2766
			EndAttribute,
			// Token: 0x04000ACF RID: 2767
			Text,
			// Token: 0x04000AD0 RID: 2768
			CData,
			// Token: 0x04000AD1 RID: 2769
			AtomicValue,
			// Token: 0x04000AD2 RID: 2770
			Base64,
			// Token: 0x04000AD3 RID: 2771
			RawData,
			// Token: 0x04000AD4 RID: 2772
			Whitespace
		}

		// Token: 0x020001E4 RID: 484
		private class NamespaceResolverProxy : IXmlNamespaceResolver
		{
			// Token: 0x06001573 RID: 5491 RVA: 0x000D4935 File Offset: 0x000D3535
			internal NamespaceResolverProxy(XmlWellFormedWriter wfWriter)
			{
				this._wfWriter = wfWriter;
			}

			// Token: 0x06001574 RID: 5492 RVA: 0x00077CEF File Offset: 0x000768EF
			IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06001575 RID: 5493 RVA: 0x000D4944 File Offset: 0x000D3544
			string IXmlNamespaceResolver.LookupNamespace(string prefix)
			{
				return this._wfWriter.LookupNamespace(prefix);
			}

			// Token: 0x06001576 RID: 5494 RVA: 0x000D4952 File Offset: 0x000D3552
			string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
			{
				return this._wfWriter.LookupPrefix(namespaceName);
			}

			// Token: 0x04000AD5 RID: 2773
			private readonly XmlWellFormedWriter _wfWriter;
		}

		// Token: 0x020001E5 RID: 485
		private struct ElementScope
		{
			// Token: 0x06001577 RID: 5495 RVA: 0x000D4960 File Offset: 0x000D3560
			internal void Set(string prefix, string localName, string namespaceUri, int prevNSTop)
			{
				this.prevNSTop = prevNSTop;
				this.prefix = prefix;
				this.namespaceUri = namespaceUri;
				this.localName = localName;
				this.xmlSpace = (XmlSpace)(-1);
				this.xmlLang = null;
			}

			// Token: 0x06001578 RID: 5496 RVA: 0x000D498D File Offset: 0x000D358D
			internal void WriteEndElement(XmlRawWriter rawWriter)
			{
				rawWriter.WriteEndElement(this.prefix, this.localName, this.namespaceUri);
			}

			// Token: 0x06001579 RID: 5497 RVA: 0x000D49A7 File Offset: 0x000D35A7
			internal void WriteFullEndElement(XmlRawWriter rawWriter)
			{
				rawWriter.WriteFullEndElement(this.prefix, this.localName, this.namespaceUri);
			}

			// Token: 0x0600157A RID: 5498 RVA: 0x000D49C1 File Offset: 0x000D35C1
			internal Task WriteEndElementAsync(XmlRawWriter rawWriter)
			{
				return rawWriter.WriteEndElementAsync(this.prefix, this.localName, this.namespaceUri);
			}

			// Token: 0x0600157B RID: 5499 RVA: 0x000D49DB File Offset: 0x000D35DB
			internal Task WriteFullEndElementAsync(XmlRawWriter rawWriter)
			{
				return rawWriter.WriteFullEndElementAsync(this.prefix, this.localName, this.namespaceUri);
			}

			// Token: 0x04000AD6 RID: 2774
			internal int prevNSTop;

			// Token: 0x04000AD7 RID: 2775
			internal string prefix;

			// Token: 0x04000AD8 RID: 2776
			internal string localName;

			// Token: 0x04000AD9 RID: 2777
			internal string namespaceUri;

			// Token: 0x04000ADA RID: 2778
			internal XmlSpace xmlSpace;

			// Token: 0x04000ADB RID: 2779
			internal string xmlLang;
		}

		// Token: 0x020001E6 RID: 486
		private enum NamespaceKind
		{
			// Token: 0x04000ADD RID: 2781
			Written,
			// Token: 0x04000ADE RID: 2782
			NeedToWrite,
			// Token: 0x04000ADF RID: 2783
			Implied,
			// Token: 0x04000AE0 RID: 2784
			Special
		}

		// Token: 0x020001E7 RID: 487
		private struct Namespace
		{
			// Token: 0x0600157C RID: 5500 RVA: 0x000D49F5 File Offset: 0x000D35F5
			internal void Set(string prefix, string namespaceUri, XmlWellFormedWriter.NamespaceKind kind)
			{
				this.prefix = prefix;
				this.namespaceUri = namespaceUri;
				this.kind = kind;
				this.prevNsIndex = -1;
			}

			// Token: 0x0600157D RID: 5501 RVA: 0x000D4A14 File Offset: 0x000D3614
			internal void WriteDecl(XmlWriter writer, XmlRawWriter rawWriter)
			{
				if (rawWriter != null)
				{
					rawWriter.WriteNamespaceDeclaration(this.prefix, this.namespaceUri);
					return;
				}
				if (this.prefix.Length == 0)
				{
					writer.WriteStartAttribute(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/");
				}
				else
				{
					writer.WriteStartAttribute("xmlns", this.prefix, "http://www.w3.org/2000/xmlns/");
				}
				writer.WriteString(this.namespaceUri);
				writer.WriteEndAttribute();
			}

			// Token: 0x0600157E RID: 5502 RVA: 0x000D4A84 File Offset: 0x000D3684
			internal Task WriteDeclAsync(XmlWriter writer, XmlRawWriter rawWriter)
			{
				XmlWellFormedWriter.Namespace.<WriteDeclAsync>d__6 <WriteDeclAsync>d__;
				<WriteDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<WriteDeclAsync>d__.<>4__this = this;
				<WriteDeclAsync>d__.writer = writer;
				<WriteDeclAsync>d__.rawWriter = rawWriter;
				<WriteDeclAsync>d__.<>1__state = -1;
				<WriteDeclAsync>d__.<>t__builder.Start<XmlWellFormedWriter.Namespace.<WriteDeclAsync>d__6>(ref <WriteDeclAsync>d__);
				return <WriteDeclAsync>d__.<>t__builder.Task;
			}

			// Token: 0x04000AE1 RID: 2785
			internal string prefix;

			// Token: 0x04000AE2 RID: 2786
			internal string namespaceUri;

			// Token: 0x04000AE3 RID: 2787
			internal XmlWellFormedWriter.NamespaceKind kind;

			// Token: 0x04000AE4 RID: 2788
			internal int prevNsIndex;
		}

		// Token: 0x020001E9 RID: 489
		private struct AttrName
		{
			// Token: 0x06001581 RID: 5505 RVA: 0x000D4DE2 File Offset: 0x000D39E2
			internal void Set(string prefix, string localName, string namespaceUri)
			{
				this.prefix = prefix;
				this.namespaceUri = namespaceUri;
				this.localName = localName;
				this.prev = 0;
			}

			// Token: 0x06001582 RID: 5506 RVA: 0x000D4E00 File Offset: 0x000D3A00
			internal bool IsDuplicate(string prefix, string localName, string namespaceUri)
			{
				return this.localName == localName && (this.prefix == prefix || this.namespaceUri == namespaceUri);
			}

			// Token: 0x04000AEB RID: 2795
			internal string prefix;

			// Token: 0x04000AEC RID: 2796
			internal string namespaceUri;

			// Token: 0x04000AED RID: 2797
			internal string localName;

			// Token: 0x04000AEE RID: 2798
			internal int prev;
		}

		// Token: 0x020001EA RID: 490
		private enum SpecialAttribute
		{
			// Token: 0x04000AF0 RID: 2800
			No,
			// Token: 0x04000AF1 RID: 2801
			DefaultXmlns,
			// Token: 0x04000AF2 RID: 2802
			PrefixedXmlns,
			// Token: 0x04000AF3 RID: 2803
			XmlSpace,
			// Token: 0x04000AF4 RID: 2804
			XmlLang
		}

		// Token: 0x020001EB RID: 491
		private class AttributeValueCache
		{
			// Token: 0x17000710 RID: 1808
			// (get) Token: 0x06001583 RID: 5507 RVA: 0x000D4E2E File Offset: 0x000D3A2E
			internal string StringValue
			{
				get
				{
					if (this._singleStringValue != null)
					{
						return this._singleStringValue;
					}
					return this._stringValue.ToString();
				}
			}

			// Token: 0x06001584 RID: 5508 RVA: 0x000D4E4C File Offset: 0x000D3A4C
			internal void WriteEntityRef(string name)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				if (!(name == "lt"))
				{
					if (!(name == "gt"))
					{
						if (!(name == "quot"))
						{
							if (!(name == "apos"))
							{
								if (!(name == "amp"))
								{
									this._stringValue.Append('&');
									this._stringValue.Append(name);
									this._stringValue.Append(';');
								}
								else
								{
									this._stringValue.Append('&');
								}
							}
							else
							{
								this._stringValue.Append('\'');
							}
						}
						else
						{
							this._stringValue.Append('"');
						}
					}
					else
					{
						this._stringValue.Append('>');
					}
				}
				else
				{
					this._stringValue.Append('<');
				}
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.EntityRef, name);
			}

			// Token: 0x06001585 RID: 5509 RVA: 0x000D4F2B File Offset: 0x000D3B2B
			internal void WriteCharEntity(char ch)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(ch);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.CharEntity, ch);
			}

			// Token: 0x06001586 RID: 5510 RVA: 0x000D4F55 File Offset: 0x000D3B55
			internal void WriteSurrogateCharEntity(char lowChar, char highChar)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(highChar);
				this._stringValue.Append(lowChar);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.SurrogateCharEntity, new char[]
				{
					lowChar,
					highChar
				});
			}

			// Token: 0x06001587 RID: 5511 RVA: 0x000D4F94 File Offset: 0x000D3B94
			internal void WriteWhitespace(string ws)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(ws);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.Whitespace, ws);
			}

			// Token: 0x06001588 RID: 5512 RVA: 0x000D4FB9 File Offset: 0x000D3BB9
			internal void WriteString(string text)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				else if (this._lastItem == -1)
				{
					this._singleStringValue = text;
					return;
				}
				this._stringValue.Append(text);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.String, text);
			}

			// Token: 0x06001589 RID: 5513 RVA: 0x000D4FF1 File Offset: 0x000D3BF1
			internal void WriteChars(char[] buffer, int index, int count)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(buffer, index, count);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.StringChars, new XmlWellFormedWriter.AttributeValueCache.BufferChunk(buffer, index, count));
			}

			// Token: 0x0600158A RID: 5514 RVA: 0x000D501F File Offset: 0x000D3C1F
			internal void WriteRaw(char[] buffer, int index, int count)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(buffer, index, count);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.RawChars, new XmlWellFormedWriter.AttributeValueCache.BufferChunk(buffer, index, count));
			}

			// Token: 0x0600158B RID: 5515 RVA: 0x000D504D File Offset: 0x000D3C4D
			internal void WriteRaw(string data)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(data);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.Raw, data);
			}

			// Token: 0x0600158C RID: 5516 RVA: 0x000D5072 File Offset: 0x000D3C72
			internal void WriteValue(string value)
			{
				if (this._singleStringValue != null)
				{
					this.StartComplexValue();
				}
				this._stringValue.Append(value);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.ValueString, value);
			}

			// Token: 0x0600158D RID: 5517 RVA: 0x000D5098 File Offset: 0x000D3C98
			internal void Replay(XmlWriter writer)
			{
				if (this._singleStringValue != null)
				{
					writer.WriteString(this._singleStringValue);
					return;
				}
				for (int i = this._firstItem; i <= this._lastItem; i++)
				{
					XmlWellFormedWriter.AttributeValueCache.Item item = this._items[i];
					switch (item.type)
					{
					case XmlWellFormedWriter.AttributeValueCache.ItemType.EntityRef:
						writer.WriteEntityRef((string)item.data);
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.CharEntity:
						writer.WriteCharEntity((char)item.data);
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.SurrogateCharEntity:
					{
						char[] array = (char[])item.data;
						writer.WriteSurrogateCharEntity(array[0], array[1]);
						break;
					}
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Whitespace:
						writer.WriteWhitespace((string)item.data);
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.String:
						writer.WriteString((string)item.data);
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.StringChars:
					{
						XmlWellFormedWriter.AttributeValueCache.BufferChunk bufferChunk = (XmlWellFormedWriter.AttributeValueCache.BufferChunk)item.data;
						writer.WriteChars(bufferChunk.buffer, bufferChunk.index, bufferChunk.count);
						break;
					}
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Raw:
						writer.WriteRaw((string)item.data);
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.RawChars:
					{
						XmlWellFormedWriter.AttributeValueCache.BufferChunk bufferChunk = (XmlWellFormedWriter.AttributeValueCache.BufferChunk)item.data;
						writer.WriteChars(bufferChunk.buffer, bufferChunk.index, bufferChunk.count);
						break;
					}
					case XmlWellFormedWriter.AttributeValueCache.ItemType.ValueString:
						writer.WriteValue((string)item.data);
						break;
					}
				}
			}

			// Token: 0x0600158E RID: 5518 RVA: 0x000D51FC File Offset: 0x000D3DFC
			internal void Trim()
			{
				if (this._singleStringValue != null)
				{
					this._singleStringValue = XmlConvert.TrimString(this._singleStringValue);
					return;
				}
				string text = this._stringValue.ToString();
				string text2 = XmlConvert.TrimString(text);
				if (text != text2)
				{
					this._stringValue = new StringBuilder(text2);
				}
				XmlCharType instance = XmlCharType.Instance;
				int num = this._firstItem;
				while (num == this._firstItem && num <= this._lastItem)
				{
					XmlWellFormedWriter.AttributeValueCache.Item item = this._items[num];
					switch (item.type)
					{
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Whitespace:
						this._firstItem++;
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.String:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Raw:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.ValueString:
						item.data = XmlConvert.TrimStringStart((string)item.data);
						if (((string)item.data).Length == 0)
						{
							this._firstItem++;
						}
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.StringChars:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.RawChars:
					{
						XmlWellFormedWriter.AttributeValueCache.BufferChunk bufferChunk = (XmlWellFormedWriter.AttributeValueCache.BufferChunk)item.data;
						int num2 = bufferChunk.index + bufferChunk.count;
						while (bufferChunk.index < num2 && instance.IsWhiteSpace(bufferChunk.buffer[bufferChunk.index]))
						{
							bufferChunk.index++;
							bufferChunk.count--;
						}
						if (bufferChunk.index == num2)
						{
							this._firstItem++;
						}
						break;
					}
					}
					num++;
				}
				num = this._lastItem;
				while (num == this._lastItem && num >= this._firstItem)
				{
					XmlWellFormedWriter.AttributeValueCache.Item item2 = this._items[num];
					switch (item2.type)
					{
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Whitespace:
						this._lastItem--;
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.String:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.Raw:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.ValueString:
						item2.data = XmlConvert.TrimStringEnd((string)item2.data);
						if (((string)item2.data).Length == 0)
						{
							this._lastItem--;
						}
						break;
					case XmlWellFormedWriter.AttributeValueCache.ItemType.StringChars:
					case XmlWellFormedWriter.AttributeValueCache.ItemType.RawChars:
					{
						XmlWellFormedWriter.AttributeValueCache.BufferChunk bufferChunk2 = (XmlWellFormedWriter.AttributeValueCache.BufferChunk)item2.data;
						while (bufferChunk2.count > 0 && instance.IsWhiteSpace(bufferChunk2.buffer[bufferChunk2.index + bufferChunk2.count - 1]))
						{
							bufferChunk2.count--;
						}
						if (bufferChunk2.count == 0)
						{
							this._lastItem--;
						}
						break;
					}
					}
					num--;
				}
			}

			// Token: 0x0600158F RID: 5519 RVA: 0x000D5489 File Offset: 0x000D4089
			internal void Clear()
			{
				this._singleStringValue = null;
				this._lastItem = -1;
				this._firstItem = 0;
				this._stringValue.Length = 0;
			}

			// Token: 0x06001590 RID: 5520 RVA: 0x000D54AC File Offset: 0x000D40AC
			private void StartComplexValue()
			{
				this._stringValue.Append(this._singleStringValue);
				this.AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType.String, this._singleStringValue);
				this._singleStringValue = null;
			}

			// Token: 0x06001591 RID: 5521 RVA: 0x000D54D4 File Offset: 0x000D40D4
			private void AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data)
			{
				int num = this._lastItem + 1;
				if (this._items == null)
				{
					this._items = new XmlWellFormedWriter.AttributeValueCache.Item[4];
				}
				else if (this._items.Length == num)
				{
					XmlWellFormedWriter.AttributeValueCache.Item[] array = new XmlWellFormedWriter.AttributeValueCache.Item[num * 2];
					Array.Copy(this._items, array, num);
					this._items = array;
				}
				if (this._items[num] == null)
				{
					this._items[num] = new XmlWellFormedWriter.AttributeValueCache.Item(type, data);
				}
				else
				{
					this._items[num].Set(type, data);
				}
				this._lastItem = num;
			}

			// Token: 0x06001592 RID: 5522 RVA: 0x000D555C File Offset: 0x000D415C
			internal Task ReplayAsync(XmlWriter writer)
			{
				XmlWellFormedWriter.AttributeValueCache.<ReplayAsync>d__24 <ReplayAsync>d__;
				<ReplayAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<ReplayAsync>d__.<>4__this = this;
				<ReplayAsync>d__.writer = writer;
				<ReplayAsync>d__.<>1__state = -1;
				<ReplayAsync>d__.<>t__builder.Start<XmlWellFormedWriter.AttributeValueCache.<ReplayAsync>d__24>(ref <ReplayAsync>d__);
				return <ReplayAsync>d__.<>t__builder.Task;
			}

			// Token: 0x04000AF5 RID: 2805
			private StringBuilder _stringValue = new StringBuilder();

			// Token: 0x04000AF6 RID: 2806
			private string _singleStringValue;

			// Token: 0x04000AF7 RID: 2807
			private XmlWellFormedWriter.AttributeValueCache.Item[] _items;

			// Token: 0x04000AF8 RID: 2808
			private int _firstItem;

			// Token: 0x04000AF9 RID: 2809
			private int _lastItem = -1;

			// Token: 0x020001EC RID: 492
			private enum ItemType
			{
				// Token: 0x04000AFB RID: 2811
				EntityRef,
				// Token: 0x04000AFC RID: 2812
				CharEntity,
				// Token: 0x04000AFD RID: 2813
				SurrogateCharEntity,
				// Token: 0x04000AFE RID: 2814
				Whitespace,
				// Token: 0x04000AFF RID: 2815
				String,
				// Token: 0x04000B00 RID: 2816
				StringChars,
				// Token: 0x04000B01 RID: 2817
				Raw,
				// Token: 0x04000B02 RID: 2818
				RawChars,
				// Token: 0x04000B03 RID: 2819
				ValueString
			}

			// Token: 0x020001ED RID: 493
			private class Item
			{
				// Token: 0x06001594 RID: 5524 RVA: 0x000D55C1 File Offset: 0x000D41C1
				internal Item(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data)
				{
					this.Set(type, data);
				}

				// Token: 0x06001595 RID: 5525 RVA: 0x000D55D1 File Offset: 0x000D41D1
				[MemberNotNull("type")]
				[MemberNotNull("data")]
				internal void Set(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data)
				{
					this.type = type;
					this.data = data;
				}

				// Token: 0x04000B04 RID: 2820
				internal XmlWellFormedWriter.AttributeValueCache.ItemType type;

				// Token: 0x04000B05 RID: 2821
				internal object data;
			}

			// Token: 0x020001EE RID: 494
			private class BufferChunk
			{
				// Token: 0x06001596 RID: 5526 RVA: 0x000D55E1 File Offset: 0x000D41E1
				internal BufferChunk(char[] buffer, int index, int count)
				{
					this.buffer = buffer;
					this.index = index;
					this.count = count;
				}

				// Token: 0x04000B06 RID: 2822
				internal char[] buffer;

				// Token: 0x04000B07 RID: 2823
				internal int index;

				// Token: 0x04000B08 RID: 2824
				internal int count;
			}
		}
	}
}
