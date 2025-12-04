using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200044C RID: 1100
	internal class XsltLoader : IErrorHelper
	{
		// Token: 0x06002C9A RID: 11418 RVA: 0x0015552C File Offset: 0x0015412C
		public void Load(Compiler compiler, object stylesheet, XmlResolver xmlResolver)
		{
			this._compiler = compiler;
			this._xmlResolver = (xmlResolver ?? XmlNullResolver.Singleton);
			XmlReader xmlReader = stylesheet as XmlReader;
			if (xmlReader != null)
			{
				this._readerSettings = new QueryReaderSettings(xmlReader);
				this.Load(xmlReader);
			}
			else
			{
				string text = stylesheet as string;
				if (text != null)
				{
					XmlResolver xmlResolver2 = xmlResolver;
					if (xmlResolver == null || xmlResolver == XmlNullResolver.Singleton)
					{
						xmlResolver2 = new XmlUrlResolver();
					}
					Uri uri = xmlResolver2.ResolveUri(null, text);
					if (uri == null)
					{
						throw new XslLoadException(SR.Xslt_CantResolve, new string[]
						{
							text
						});
					}
					this._readerSettings = new QueryReaderSettings(new NameTable());
					XmlReader xmlReader2;
					xmlReader = (xmlReader2 = this.CreateReader(uri, xmlResolver2));
					try
					{
						this.Load(xmlReader);
						goto IL_DF;
					}
					finally
					{
						if (xmlReader2 != null)
						{
							((IDisposable)xmlReader2).Dispose();
						}
					}
				}
				IXPathNavigable ixpathNavigable = stylesheet as IXPathNavigable;
				if (ixpathNavigable != null)
				{
					xmlReader = XPathNavigatorReader.Create(ixpathNavigable.CreateNavigator());
					this._readerSettings = new QueryReaderSettings(xmlReader.NameTable);
					this.Load(xmlReader);
				}
			}
			IL_DF:
			compiler.StartApplyTemplates = AstFactory.ApplyTemplates(XsltLoader.nullMode);
			this.ProcessOutputSettings();
			foreach (AttributeSet attSet in compiler.AttributeSets.Values)
			{
				this.CheckAttributeSetsDfs(attSet);
			}
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x00155688 File Offset: 0x00154288
		private void Load(XmlReader reader)
		{
			this._atoms = new KeywordsTable(reader.NameTable);
			this.AtomizeAttributes();
			this.LoadStylesheet(reader, false);
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x001556AC File Offset: 0x001542AC
		private void AtomizeAttributes(XsltInput.XsltAttribute[] attributes)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				attributes[i].name = this._atoms.NameTable.Add(attributes[i].name);
			}
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x001556F0 File Offset: 0x001542F0
		private void AtomizeAttributes()
		{
			this.AtomizeAttributes(this._stylesheetAttributes);
			this.AtomizeAttributes(this._importIncludeAttributes);
			this.AtomizeAttributes(this._loadStripSpaceAttributes);
			this.AtomizeAttributes(this._outputAttributes);
			this.AtomizeAttributes(this._keyAttributes);
			this.AtomizeAttributes(this._decimalFormatAttributes);
			this.AtomizeAttributes(this._namespaceAliasAttributes);
			this.AtomizeAttributes(this._attributeSetAttributes);
			this.AtomizeAttributes(this._templateAttributes);
			this.AtomizeAttributes(this._scriptAttributes);
			this.AtomizeAttributes(this._assemblyAttributes);
			this.AtomizeAttributes(this._usingAttributes);
			this.AtomizeAttributes(this._applyTemplatesAttributes);
			this.AtomizeAttributes(this._callTemplateAttributes);
			this.AtomizeAttributes(this._copyAttributes);
			this.AtomizeAttributes(this._copyOfAttributes);
			this.AtomizeAttributes(this._ifAttributes);
			this.AtomizeAttributes(this._forEachAttributes);
			this.AtomizeAttributes(this._messageAttributes);
			this.AtomizeAttributes(this._numberAttributes);
			this.AtomizeAttributes(this._valueOfAttributes);
			this.AtomizeAttributes(this._variableAttributes);
			this.AtomizeAttributes(this._paramAttributes);
			this.AtomizeAttributes(this._withParamAttributes);
			this.AtomizeAttributes(this._commentAttributes);
			this.AtomizeAttributes(this._processingInstructionAttributes);
			this.AtomizeAttributes(this._textAttributes);
			this.AtomizeAttributes(this._elementAttributes);
			this.AtomizeAttributes(this._attributeAttributes);
			this.AtomizeAttributes(this._sortAttributes);
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x00155865 File Offset: 0x00154465
		private bool V1
		{
			get
			{
				return this._compiler.Version == 1;
			}
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x00155878 File Offset: 0x00154478
		private Uri ResolveUri(string relativeUri, string baseUri)
		{
			Uri baseUri2 = (baseUri.Length != 0) ? this._xmlResolver.ResolveUri(null, baseUri) : null;
			Uri uri = this._xmlResolver.ResolveUri(baseUri2, relativeUri);
			if (uri == null)
			{
				throw new XslLoadException(SR.Xslt_CantResolve, new string[]
				{
					relativeUri
				});
			}
			return uri;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x001558CC File Offset: 0x001544CC
		private XmlReader CreateReader(Uri uri, XmlResolver xmlResolver)
		{
			object entity = xmlResolver.GetEntity(uri, null, null);
			Stream stream = entity as Stream;
			if (stream != null)
			{
				return this._readerSettings.CreateReader(stream, uri.ToString());
			}
			XmlReader xmlReader = entity as XmlReader;
			if (xmlReader != null)
			{
				return xmlReader;
			}
			IXPathNavigable ixpathNavigable = entity as IXPathNavigable;
			if (ixpathNavigable != null)
			{
				return XPathNavigatorReader.Create(ixpathNavigable.CreateNavigator());
			}
			throw new XslLoadException(SR.Xslt_CannotLoadStylesheet, new string[]
			{
				uri.ToString(),
				(entity == null) ? "null" : entity.GetType().ToString()
			});
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x00155954 File Offset: 0x00154554
		private Stylesheet LoadStylesheet(Uri uri, bool include)
		{
			Stylesheet result;
			using (XmlReader xmlReader = this.CreateReader(uri, this._xmlResolver))
			{
				result = this.LoadStylesheet(xmlReader, include);
			}
			return result;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x00155998 File Offset: 0x00154598
		private Stylesheet LoadStylesheet(XmlReader reader, bool include)
		{
			string baseURI = reader.BaseURI;
			this._documentUriInUse.Add(baseURI, null);
			this._compiler.AddModule(baseURI);
			Stylesheet curStylesheet = this._curStylesheet;
			XsltInput input = this._input;
			Stylesheet stylesheet = include ? this._curStylesheet : this._compiler.CreateStylesheet();
			this._input = new XsltInput(reader, this._compiler, this._atoms);
			this._curStylesheet = stylesheet;
			try
			{
				this.LoadDocument();
				if (!include)
				{
					this._compiler.MergeWithStylesheet(this._curStylesheet);
					List<Uri> importHrefs = this._curStylesheet.ImportHrefs;
					this._curStylesheet.Imports = new Stylesheet[importHrefs.Count];
					int num = importHrefs.Count;
					while (0 <= --num)
					{
						this._curStylesheet.Imports[num] = this.LoadStylesheet(importHrefs[num], false);
					}
				}
			}
			catch (XslLoadException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (!XmlException.IsCatchableException(ex))
				{
					throw;
				}
				XmlException ex2 = ex as XmlException;
				ISourceLineInfo sourceLineInfo;
				if (ex2 == null || ex2.SourceUri == null)
				{
					sourceLineInfo = this._input.BuildReaderLineInfo();
				}
				else
				{
					ISourceLineInfo sourceLineInfo2 = new SourceLineInfo(ex2.SourceUri, ex2.LineNumber, ex2.LinePosition, ex2.LineNumber, ex2.LinePosition);
					sourceLineInfo = sourceLineInfo2;
				}
				ISourceLineInfo lineInfo = sourceLineInfo;
				throw new XslLoadException(ex, lineInfo);
			}
			finally
			{
				this._documentUriInUse.Remove(baseURI);
				this._input = input;
				this._curStylesheet = curStylesheet;
			}
			return stylesheet;
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x00155B30 File Offset: 0x00154730
		private void LoadDocument()
		{
			if (!this._input.FindStylesheetElement())
			{
				this.ReportError(SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
				return;
			}
			if (this._input.IsXsltNamespace())
			{
				if (this._input.IsKeyword(this._atoms.Stylesheet) || this._input.IsKeyword(this._atoms.Transform))
				{
					this.LoadRealStylesheet();
				}
				else
				{
					this.ReportError(SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
					this._input.SkipNode();
				}
			}
			else
			{
				this.LoadSimplifiedStylesheet();
			}
			this._input.Finish();
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x00155BD0 File Offset: 0x001547D0
		private void LoadSimplifiedStylesheet()
		{
			this._curTemplate = AstFactory.Template(null, "/", XsltLoader.nullMode, double.NaN, this._input.XslVersion);
			this._input.CanHaveApplyImports = true;
			XslNode xslNode = this.LoadLiteralResultElement(true);
			if (xslNode != null)
			{
				XsltLoader.SetLineInfo(this._curTemplate, xslNode.SourceLine);
				List<XslNode> list = new List<XslNode>();
				list.Add(xslNode);
				XsltLoader.SetContent(this._curTemplate, list);
				this._curStylesheet.AddTemplate(this._curTemplate);
			}
			this._curTemplate = null;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x00155C64 File Offset: 0x00154864
		private void LoadRealStylesheet()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._stylesheetAttributes);
			this.ParseValidationAttribute(2, true);
			this.ParseInputTypeAnnotationsAttribute(3);
			XsltInput.DelayedQName elementName = this._input.ElementName;
			if (this._input.MoveToFirstChild())
			{
				bool flag = true;
				do
				{
					bool flag2 = false;
					XmlNodeType nodeType = this._input.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType - XmlNodeType.Whitespace > 1)
						{
							this.ReportError(SR.Xslt_TextNodesNotAllowed, new string[]
							{
								elementName
							});
						}
					}
					else
					{
						if (this._input.IsXsltNamespace())
						{
							if (this._input.IsKeyword(this._atoms.Import))
							{
								if (!flag)
								{
									this.ReportError(SR.Xslt_NotAtTop, new string[]
									{
										this._input.QualifiedName,
										elementName
									});
									this._input.SkipNode();
								}
								else
								{
									flag2 = true;
									this.LoadImport();
								}
							}
							else if (this._input.IsKeyword(this._atoms.Include))
							{
								this.LoadInclude();
							}
							else if (this._input.IsKeyword(this._atoms.StripSpace))
							{
								this.LoadStripSpace(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.PreserveSpace))
							{
								this.LoadPreserveSpace(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.Output))
							{
								this.LoadOutput();
							}
							else if (this._input.IsKeyword(this._atoms.Key))
							{
								this.LoadKey(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.DecimalFormat))
							{
								this.LoadDecimalFormat(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.NamespaceAlias))
							{
								this.LoadNamespaceAlias(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.AttributeSet))
							{
								this.LoadAttributeSet(attributes.nsList);
							}
							else if (this._input.IsKeyword(this._atoms.Variable))
							{
								this.LoadGlobalVariableOrParameter(attributes.nsList, XslNodeType.Variable);
							}
							else if (this._input.IsKeyword(this._atoms.Param))
							{
								this.LoadGlobalVariableOrParameter(attributes.nsList, XslNodeType.Param);
							}
							else if (this._input.IsKeyword(this._atoms.Template))
							{
								this.LoadTemplate(attributes.nsList);
							}
							else
							{
								this._input.GetVersionAttribute();
								if (!this._input.ForwardCompatibility)
								{
									this.ReportError(SR.Xslt_UnexpectedElement, new string[]
									{
										this._input.QualifiedName,
										elementName
									});
								}
								this._input.SkipNode();
							}
						}
						else if (this._input.IsNs(this._atoms.UrnMsxsl) && this._input.IsKeyword(this._atoms.Script))
						{
							this.LoadMsScript(attributes.nsList);
						}
						else
						{
							if (this._input.IsNullNamespace())
							{
								this.ReportError(SR.Xslt_NullNsAtTopLevel, new string[]
								{
									this._input.LocalName
								});
							}
							this._input.SkipNode();
						}
						flag = flag2;
					}
				}
				while (this._input.MoveToNextSibling());
			}
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x00155FF0 File Offset: 0x00154BF0
		private void LoadImport()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._importIncludeAttributes);
			if (this._input.MoveToXsltAttribute(0, "href"))
			{
				Uri uri = this.ResolveUri(this._input.Value, this._input.BaseUri);
				if (this._documentUriInUse.Contains(uri.ToString()))
				{
					this.ReportError(SR.Xslt_CircularInclude, new string[]
					{
						this._input.Value
					});
				}
				else
				{
					this._curStylesheet.ImportHrefs.Add(uri);
				}
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x0015608C File Offset: 0x00154C8C
		private void LoadInclude()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._importIncludeAttributes);
			if (this._input.MoveToXsltAttribute(0, "href"))
			{
				Uri uri = this.ResolveUri(this._input.Value, this._input.BaseUri);
				if (this._documentUriInUse.Contains(uri.ToString()))
				{
					this.ReportError(SR.Xslt_CircularInclude, new string[]
					{
						this._input.Value
					});
				}
				else
				{
					this.LoadStylesheet(uri, true);
				}
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x00156120 File Offset: 0x00154D20
		private void LoadStripSpace(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._loadStripSpaceAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			if (this._input.MoveToXsltAttribute(0, this._atoms.Elements))
			{
				this.ParseWhitespaceRules(this._input.Value, false);
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x00156184 File Offset: 0x00154D84
		private void LoadPreserveSpace(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._loadStripSpaceAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			if (this._input.MoveToXsltAttribute(0, this._atoms.Elements))
			{
				this.ParseWhitespaceRules(this._input.Value, true);
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x001561E8 File Offset: 0x00154DE8
		private void LoadOutput()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._outputAttributes);
			Output output = this._compiler.Output;
			XmlWriterSettings settings = output.Settings;
			int currentPrecedence = this._compiler.CurrentPrecedence;
			QilName a = this.ParseQNameAttribute(0);
			if (a != null)
			{
				this.ReportNYI("xsl:output/@name");
			}
			if (this._input.MoveToXsltAttribute(1, "method") && output.MethodPrec <= currentPrecedence)
			{
				this._compiler.EnterForwardsCompatible();
				XmlOutputMethod outputMethod;
				XmlQualifiedName xmlQualifiedName = this.ParseOutputMethod(this._input.Value, out outputMethod);
				if (this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility) && xmlQualifiedName != null)
				{
					if (currentPrecedence == output.MethodPrec && !output.Method.Equals(xmlQualifiedName))
					{
						this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
						{
							"method"
						});
					}
					settings.OutputMethod = outputMethod;
					output.Method = xmlQualifiedName;
					output.MethodPrec = currentPrecedence;
				}
			}
			TriState triState = this.ParseYesNoAttribute(2, "byte-order-mark");
			if (triState != TriState.Unknown)
			{
				this.ReportNYI("xsl:output/@byte-order-mark");
			}
			if (this._input.MoveToXsltAttribute(3, "cdata-section-elements"))
			{
				this._compiler.EnterForwardsCompatible();
				string[] array = XmlConvert.SplitString(this._input.Value);
				List<XmlQualifiedName> list = new List<XmlQualifiedName>();
				for (int i = 0; i < array.Length; i++)
				{
					list.Add(this.ResolveQName(false, array[i]));
				}
				if (this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
				{
					settings.CDataSectionElements.AddRange(list);
				}
			}
			if (this._input.MoveToXsltAttribute(4, "doctype-public") && output.DocTypePublicPrec <= currentPrecedence)
			{
				if (currentPrecedence == output.DocTypePublicPrec && settings.DocTypePublic != this._input.Value)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"doctype-public"
					});
				}
				settings.DocTypePublic = this._input.Value;
				output.DocTypePublicPrec = currentPrecedence;
			}
			if (this._input.MoveToXsltAttribute(5, "doctype-system") && output.DocTypeSystemPrec <= currentPrecedence)
			{
				if (currentPrecedence == output.DocTypeSystemPrec && settings.DocTypeSystem != this._input.Value)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"doctype-system"
					});
				}
				settings.DocTypeSystem = this._input.Value;
				output.DocTypeSystemPrec = currentPrecedence;
			}
			if (this._input.MoveToXsltAttribute(6, "encoding") && output.EncodingPrec <= currentPrecedence)
			{
				try
				{
					Encoding encoding = Encoding.GetEncoding(this._input.Value);
					if (currentPrecedence == output.EncodingPrec && output.Encoding != this._input.Value)
					{
						this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
						{
							"encoding"
						});
					}
					settings.Encoding = encoding;
					output.Encoding = this._input.Value;
					output.EncodingPrec = currentPrecedence;
				}
				catch (ArgumentException)
				{
					if (!this._input.ForwardCompatibility)
					{
						this.ReportWarning(SR.Xslt_InvalidEncoding, new string[]
						{
							this._input.Value
						});
					}
				}
			}
			if (this.ParseYesNoAttribute(7, "escape-uri-attributes") <= TriState.False)
			{
				this.ReportNYI("xsl:output/@escape-uri-attributes == flase()");
			}
			if (this.ParseYesNoAttribute(8, "include-content-type") <= TriState.False)
			{
				this.ReportNYI("xsl:output/@include-content-type == flase()");
			}
			TriState triState2 = this.ParseYesNoAttribute(9, "indent");
			if (triState2 != TriState.Unknown && output.IndentPrec <= currentPrecedence)
			{
				bool flag = triState2 == TriState.True;
				if (currentPrecedence == output.IndentPrec && settings.Indent != flag)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"indent"
					});
				}
				settings.Indent = flag;
				output.IndentPrec = currentPrecedence;
			}
			if (this._input.MoveToXsltAttribute(10, "media-type") && output.MediaTypePrec <= currentPrecedence)
			{
				if (currentPrecedence == output.MediaTypePrec && settings.MediaType != this._input.Value)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"media-type"
					});
				}
				settings.MediaType = this._input.Value;
				output.MediaTypePrec = currentPrecedence;
			}
			if (this._input.MoveToXsltAttribute(11, "normalization-form"))
			{
				this.ReportNYI("xsl:output/@normalization-form");
			}
			triState2 = this.ParseYesNoAttribute(12, "omit-xml-declaration");
			if (triState2 != TriState.Unknown && output.OmitXmlDeclarationPrec <= currentPrecedence)
			{
				bool flag2 = triState2 == TriState.True;
				if (currentPrecedence == output.OmitXmlDeclarationPrec && settings.OmitXmlDeclaration != flag2)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"omit-xml-declaration"
					});
				}
				settings.OmitXmlDeclaration = flag2;
				output.OmitXmlDeclarationPrec = currentPrecedence;
			}
			triState2 = this.ParseYesNoAttribute(13, "standalone");
			if (triState2 != TriState.Unknown && output.StandalonePrec <= currentPrecedence)
			{
				XmlStandalone xmlStandalone = (triState2 == TriState.True) ? XmlStandalone.Yes : XmlStandalone.No;
				if (currentPrecedence == output.StandalonePrec && settings.Standalone != xmlStandalone)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"standalone"
					});
				}
				settings.Standalone = xmlStandalone;
				output.StandalonePrec = currentPrecedence;
			}
			bool flag3 = this.ParseYesNoAttribute(14, "undeclare-prefixes") == TriState.True;
			if (flag3)
			{
				this.ReportNYI("xsl:output/@undeclare-prefixes == true()");
			}
			List<QilName> list2 = this.ParseUseCharacterMaps(15);
			if (list2.Count != 0)
			{
				this.ReportNYI("xsl:output/@use-character-maps");
			}
			if (this._input.MoveToXsltAttribute(16, "version") && output.VersionPrec <= currentPrecedence)
			{
				if (currentPrecedence == output.VersionPrec && output.Version != this._input.Value)
				{
					this.ReportWarning(SR.Xslt_AttributeRedefinition, new string[]
					{
						"version"
					});
				}
				output.Version = this._input.Value;
				output.VersionPrec = currentPrecedence;
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x001567E0 File Offset: 0x001553E0
		private void ProcessOutputSettings()
		{
			Output output = this._compiler.Output;
			XmlWriterSettings settings = output.Settings;
			if (settings.OutputMethod == XmlOutputMethod.Html && output.IndentPrec == -2147483648)
			{
				settings.Indent = true;
			}
			if (output.MediaTypePrec == -2147483648)
			{
				settings.MediaType = ((settings.OutputMethod == XmlOutputMethod.Xml) ? "text/xml" : ((settings.OutputMethod == XmlOutputMethod.Html) ? "text/html" : ((settings.OutputMethod == XmlOutputMethod.Text) ? "text/plain" : null)));
			}
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x00156860 File Offset: 0x00155460
		private void CheckUseAttrubuteSetInList(IList<XslNode> list)
		{
			foreach (XslNode xslNode in list)
			{
				XslNodeType nodeType = xslNode.NodeType;
				if (nodeType != XslNodeType.List)
				{
					AttributeSet attSet;
					if (nodeType == XslNodeType.UseAttributeSet && this._compiler.AttributeSets.TryGetValue(xslNode.Name, out attSet))
					{
						this.CheckAttributeSetsDfs(attSet);
					}
				}
				else
				{
					this.CheckUseAttrubuteSetInList(xslNode.Content);
				}
			}
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x001568E4 File Offset: 0x001554E4
		private void CheckAttributeSetsDfs(AttributeSet attSet)
		{
			CycleCheck cycleCheck = attSet.CycleCheck;
			if (cycleCheck != CycleCheck.NotStarted)
			{
				if (cycleCheck != CycleCheck.Completed)
				{
					this._compiler.ReportError(attSet.Content[0].SourceLine, SR.Xslt_CircularAttributeSet, new string[]
					{
						attSet.Name.QualifiedName
					});
				}
				return;
			}
			attSet.CycleCheck = CycleCheck.Processing;
			this.CheckUseAttrubuteSetInList(attSet.Content);
			attSet.CycleCheck = CycleCheck.Completed;
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x00156954 File Offset: 0x00155554
		private void LoadKey(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._keyAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			QilName qilName = this.ParseQNameAttribute(0);
			string match = this.ParseStringAttribute(1, "match");
			string text = this.ParseStringAttribute(2, "use");
			string text2 = this.ParseCollationAttribute(3);
			this._input.MoveToElement();
			if (this.V1)
			{
				if (text == null)
				{
					this._input.SkipNode();
				}
				else
				{
					this.CheckNoContent();
				}
			}
			else
			{
				List<XslNode> list = this.LoadInstructions();
				if (list.Count != 0)
				{
					list = this.LoadEndTag(list);
				}
				if (text == null == (list.Count == 0))
				{
					this.ReportError(SR.Xslt_KeyCntUse, Array.Empty<string>());
				}
				else if (text == null)
				{
					this.ReportNYI("xsl:key[count(@use) = 0]");
				}
			}
			Key item = (Key)XsltLoader.SetInfo(AstFactory.Key(qilName, match, text, this._input.XslVersion), null, attributes);
			if (this._compiler.Keys.Contains(qilName))
			{
				this._compiler.Keys[qilName].Add(item);
				return;
			}
			List<Key> list2 = new List<Key>();
			list2.Add(item);
			this._compiler.Keys.Add(list2);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x00156A98 File Offset: 0x00155698
		private void LoadDecimalFormat(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._decimalFormatAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			XmlQualifiedName xmlQualifiedName;
			if (this._input.MoveToXsltAttribute(0, "name"))
			{
				this._compiler.EnterForwardsCompatible();
				xmlQualifiedName = this.ResolveQName(true, this._input.Value);
				if (!this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
				{
					xmlQualifiedName = new XmlQualifiedName();
				}
			}
			else
			{
				xmlQualifiedName = new XmlQualifiedName();
			}
			string text = DecimalFormatDecl.Default.InfinitySymbol;
			if (this._input.MoveToXsltAttribute(1, "infinity"))
			{
				text = this._input.Value;
			}
			string text2 = DecimalFormatDecl.Default.NanSymbol;
			if (this._input.MoveToXsltAttribute(2, "NaN"))
			{
				text2 = this._input.Value;
			}
			char[] characters = DecimalFormatDecl.Default.Characters;
			char[] array = new char[8];
			for (int i = 0; i < 8; i++)
			{
				array[i] = this.ParseCharAttribute(3 + i, this._decimalFormatAttributes[3 + i].name, characters[i]);
			}
			for (int j = 0; j < 7; j++)
			{
				for (int k = j + 1; k < 7; k++)
				{
					if (array[j] == array[k])
					{
						bool flag = this._input.MoveToXsltAttribute(3 + k, this._decimalFormatAttributes[3 + k].name) || this._input.MoveToXsltAttribute(3 + j, this._decimalFormatAttributes[3 + j].name);
						this.ReportError(SR.Xslt_DecimalFormatSignsNotDistinct, new string[]
						{
							this._decimalFormatAttributes[3 + j].name,
							this._decimalFormatAttributes[3 + k].name
						});
						break;
					}
				}
			}
			if (this._compiler.DecimalFormats.Contains(xmlQualifiedName))
			{
				DecimalFormatDecl decimalFormatDecl = this._compiler.DecimalFormats[xmlQualifiedName];
				this._input.MoveToXsltAttribute(1, "infinity");
				this.CheckError(text != decimalFormatDecl.InfinitySymbol, SR.Xslt_DecimalFormatRedefined, new string[]
				{
					"infinity",
					text
				});
				this._input.MoveToXsltAttribute(2, "NaN");
				this.CheckError(text2 != decimalFormatDecl.NanSymbol, SR.Xslt_DecimalFormatRedefined, new string[]
				{
					"NaN",
					text2
				});
				for (int l = 0; l < 8; l++)
				{
					this._input.MoveToXsltAttribute(3 + l, this._decimalFormatAttributes[3 + l].name);
					this.CheckError(array[l] != decimalFormatDecl.Characters[l], SR.Xslt_DecimalFormatRedefined, new string[]
					{
						this._decimalFormatAttributes[3 + l].name,
						char.ToString(array[l])
					});
				}
			}
			else
			{
				DecimalFormatDecl item = new DecimalFormatDecl(xmlQualifiedName, text, text2, new string(array));
				this._compiler.DecimalFormats.Add(item);
			}
			this.CheckNoContent();
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x00156DD8 File Offset: 0x001559D8
		private void LoadNamespaceAlias(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._namespaceAliasAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			string text = null;
			string text2 = null;
			string text3 = null;
			if (this._input.MoveToXsltAttribute(0, "stylesheet-prefix"))
			{
				if (this._input.Value.Length == 0)
				{
					this.ReportError(SR.Xslt_EmptyNsAlias, new string[]
					{
						"stylesheet-prefix"
					});
				}
				else
				{
					text = this._input.LookupXmlNamespace((this._input.Value == "#default") ? string.Empty : this._input.Value);
				}
			}
			if (this._input.MoveToXsltAttribute(1, "result-prefix"))
			{
				if (this._input.Value.Length == 0)
				{
					this.ReportError(SR.Xslt_EmptyNsAlias, new string[]
					{
						"result-prefix"
					});
				}
				else
				{
					text2 = ((this._input.Value == "#default") ? string.Empty : this._input.Value);
					text3 = this._input.LookupXmlNamespace(text2);
				}
			}
			this.CheckNoContent();
			if (text == null || text3 == null)
			{
				return;
			}
			if (this._compiler.SetNsAlias(text, text3, text2, this._curStylesheet.ImportPrecedence))
			{
				this._input.MoveToElement();
				this.ReportWarning(SR.Xslt_DupNsAlias, new string[]
				{
					text
				});
			}
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x00156F44 File Offset: 0x00155B44
		private void LoadAttributeSet(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._attributeSetAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			QilName qilName = this.ParseQNameAttribute(0);
			AttributeSet attributeSet;
			if (!this._curStylesheet.AttributeSets.TryGetValue(qilName, out attributeSet))
			{
				attributeSet = AstFactory.AttributeSet(qilName);
				this._curStylesheet.AttributeSets[qilName] = attributeSet;
				if (!this._compiler.AttributeSets.ContainsKey(qilName))
				{
					this._compiler.AllTemplates.Add(attributeSet);
				}
			}
			List<XslNode> list = new List<XslNode>();
			if (this._input.MoveToXsltAttribute(1, "use-attribute-sets"))
			{
				this.AddUseAttributeSets(list);
			}
			XsltInput.DelayedQName elementName = this._input.ElementName;
			if (this._input.MoveToFirstChild())
			{
				do
				{
					XmlNodeType nodeType = this._input.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType - XmlNodeType.Whitespace > 1)
						{
							this.ReportError(SR.Xslt_TextNodesNotAllowed, new string[]
							{
								elementName
							});
						}
					}
					else if (this._input.IsXsltKeyword(this._atoms.Attribute))
					{
						XsltLoader.AddInstruction(list, this.XslAttribute());
					}
					else
					{
						this.ReportError(SR.Xslt_UnexpectedElement, new string[]
						{
							this._input.QualifiedName,
							elementName
						});
						this._input.SkipNode();
					}
				}
				while (this._input.MoveToNextSibling());
			}
			attributeSet.AddContent(XsltLoader.SetInfo(AstFactory.List(), this.LoadEndTag(list), attributes));
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x001570C8 File Offset: 0x00155CC8
		private void LoadGlobalVariableOrParameter(NsDecl stylesheetNsList, XslNodeType nodeType)
		{
			VarPar varPar = this.XslVarPar();
			varPar.Namespaces = XsltLoader.MergeNamespaces(varPar.Namespaces, stylesheetNsList);
			this.CheckError(!this._curStylesheet.AddVarPar(varPar), SR.Xslt_DupGlobalVariable, new string[]
			{
				varPar.Name.QualifiedName
			});
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x0015711C File Offset: 0x00155D1C
		private void LoadTemplate(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._templateAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			string text = this.ParseStringAttribute(0, "match");
			QilName name = this.ParseQNameAttribute(1);
			double num = double.NaN;
			if (this._input.MoveToXsltAttribute(2, "priority"))
			{
				num = XPathConvert.StringToDouble(this._input.Value);
				if (double.IsNaN(num) && !this._input.ForwardCompatibility)
				{
					this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
					{
						"priority",
						this._input.Value
					});
				}
			}
			QilName mode = this.V1 ? this.ParseModeAttribute(3) : this.ParseModeListAttribute(3);
			if (text == null)
			{
				this.CheckError(!this._input.AttributeExists(1, "name"), SR.Xslt_BothMatchNameAbsent, Array.Empty<string>());
				this.CheckError(this._input.AttributeExists(3, "mode"), SR.Xslt_ModeWithoutMatch, Array.Empty<string>());
				mode = XsltLoader.nullMode;
				if (this._input.AttributeExists(2, "priority"))
				{
					if (this.V1)
					{
						this.ReportWarning(SR.Xslt_PriorityWithoutMatch, Array.Empty<string>());
					}
					else
					{
						this.ReportError(SR.Xslt_PriorityWithoutMatch, Array.Empty<string>());
					}
				}
			}
			if (this._input.MoveToXsltAttribute(4, "as"))
			{
				this.ReportNYI("xsl:template/@as");
			}
			this._curTemplate = AstFactory.Template(name, text, mode, num, this._input.XslVersion);
			this._input.CanHaveApplyImports = (text != null);
			XsltLoader.SetInfo(this._curTemplate, this.LoadEndTag(this.LoadInstructions(XsltLoader.InstructionFlags.AllowParam)), attributes);
			if (!this._curStylesheet.AddTemplate(this._curTemplate))
			{
				this.ReportError(SR.Xslt_DupTemplateName, new string[]
				{
					this._curTemplate.Name.QualifiedName
				});
			}
			this._curTemplate = null;
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x00157318 File Offset: 0x00155F18
		private void LoadMsScript(NsDecl stylesheetNsList)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._scriptAttributes);
			attributes.nsList = XsltLoader.MergeNamespaces(attributes.nsList, stylesheetNsList);
			string text = null;
			if (this._input.MoveToXsltAttribute(0, "implements-prefix"))
			{
				if (this._input.Value.Length == 0)
				{
					this.ReportError(SR.Xslt_EmptyAttrValue, new string[]
					{
						"implements-prefix",
						this._input.Value
					});
				}
				else
				{
					text = this._input.LookupXmlNamespace(this._input.Value);
					if (text == "http://www.w3.org/1999/XSL/Transform")
					{
						this.ReportError(SR.Xslt_ScriptXsltNamespace, Array.Empty<string>());
						text = null;
					}
				}
			}
			if (text == null)
			{
				text = this._compiler.CreatePhantomNamespace();
			}
			if (this.ParseStringAttribute(1, "language") == null)
			{
			}
			if (!this._compiler.Settings.EnableScript)
			{
				this._compiler.Scripts.ScriptClasses[text] = null;
				this._input.SkipNode();
				return;
			}
			throw new PlatformNotSupportedException(SR.CompilingScriptsNotSupported);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x00157433 File Offset: 0x00156033
		private List<XslNode> LoadInstructions()
		{
			return this.LoadInstructions(new List<XslNode>(), XsltLoader.InstructionFlags.None);
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x00157441 File Offset: 0x00156041
		private List<XslNode> LoadInstructions(XsltLoader.InstructionFlags flags)
		{
			return this.LoadInstructions(new List<XslNode>(), flags);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x0015744F File Offset: 0x0015604F
		private List<XslNode> LoadInstructions(List<XslNode> content)
		{
			return this.LoadInstructions(content, XsltLoader.InstructionFlags.None);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x0015745C File Offset: 0x0015605C
		private List<XslNode> LoadInstructions(List<XslNode> content, XsltLoader.InstructionFlags flags)
		{
			int num = this._loadInstructionsDepth + 1;
			this._loadInstructionsDepth = num;
			if (num > 1024 && LocalAppContextSwitches.LimitXPathComplexity)
			{
				throw XsltException.Create(SR.Xslt_InputTooComplex, Array.Empty<string>());
			}
			XsltInput.DelayedQName elementName = this._input.ElementName;
			if (this._input.MoveToFirstChild())
			{
				bool flag = true;
				int num2 = 0;
				for (;;)
				{
					XmlNodeType nodeType = this._input.NodeType;
					XslNode instruction;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.Whitespace)
						{
							if (nodeType != XmlNodeType.SignificantWhitespace)
							{
								flag = false;
							}
							instruction = XsltLoader.SetLineInfo(AstFactory.Text(this._input.Value), this._input.BuildLineInfo());
							goto IL_3EB;
						}
					}
					else
					{
						string namespaceUri = this._input.NamespaceUri;
						string localName = this._input.LocalName;
						if (namespaceUri == this._atoms.UriXsl)
						{
							XsltLoader.InstructionFlags instructionFlags = Ref.Equal(localName, this._atoms.Param) ? XsltLoader.InstructionFlags.AllowParam : (Ref.Equal(localName, this._atoms.Sort) ? XsltLoader.InstructionFlags.AllowSort : XsltLoader.InstructionFlags.None);
							if (instructionFlags != XsltLoader.InstructionFlags.None)
							{
								string text = ((flags & instructionFlags) == XsltLoader.InstructionFlags.None) ? SR.Xslt_UnexpectedElement : ((!flag) ? SR.Xslt_NotAtTop : null);
								if (text != null)
								{
									this.ReportError(text, new string[]
									{
										this._input.QualifiedName,
										elementName
									});
									flag = false;
									this._input.SkipNode();
									goto IL_3F3;
								}
							}
							else
							{
								flag = false;
							}
							instruction = (Ref.Equal(localName, this._atoms.ApplyImports) ? this.XslApplyImports() : (Ref.Equal(localName, this._atoms.ApplyTemplates) ? this.XslApplyTemplates() : (Ref.Equal(localName, this._atoms.CallTemplate) ? this.XslCallTemplate() : (Ref.Equal(localName, this._atoms.Copy) ? this.XslCopy() : (Ref.Equal(localName, this._atoms.CopyOf) ? this.XslCopyOf() : (Ref.Equal(localName, this._atoms.Fallback) ? this.XslFallback() : (Ref.Equal(localName, this._atoms.If) ? this.XslIf() : (Ref.Equal(localName, this._atoms.Choose) ? this.XslChoose() : (Ref.Equal(localName, this._atoms.ForEach) ? this.XslForEach() : (Ref.Equal(localName, this._atoms.Message) ? this.XslMessage() : (Ref.Equal(localName, this._atoms.Number) ? this.XslNumber() : (Ref.Equal(localName, this._atoms.ValueOf) ? this.XslValueOf() : (Ref.Equal(localName, this._atoms.Comment) ? this.XslComment() : (Ref.Equal(localName, this._atoms.ProcessingInstruction) ? this.XslProcessingInstruction() : (Ref.Equal(localName, this._atoms.Text) ? this.XslText() : (Ref.Equal(localName, this._atoms.Element) ? this.XslElement() : (Ref.Equal(localName, this._atoms.Attribute) ? this.XslAttribute() : (Ref.Equal(localName, this._atoms.Variable) ? this.XslVarPar() : (Ref.Equal(localName, this._atoms.Param) ? this.XslVarPar() : (Ref.Equal(localName, this._atoms.Sort) ? this.XslSort(num2++) : this.LoadUnknownXsltInstruction(elementName)))))))))))))))))))));
							goto IL_3EB;
						}
						flag = false;
						instruction = this.LoadLiteralResultElement(false);
						goto IL_3EB;
					}
					IL_3F3:
					if (!this._input.MoveToNextSibling())
					{
						break;
					}
					continue;
					IL_3EB:
					XsltLoader.AddInstruction(content, instruction);
					goto IL_3F3;
				}
			}
			this._loadInstructionsDepth--;
			return content;
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x0015787C File Offset: 0x0015647C
		private List<XslNode> LoadWithParams(XsltLoader.InstructionFlags flags)
		{
			XsltInput.DelayedQName elementName = this._input.ElementName;
			List<XslNode> list = new List<XslNode>();
			if (this._input.MoveToFirstChild())
			{
				int num = 0;
				do
				{
					XmlNodeType nodeType = this._input.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType - XmlNodeType.Whitespace > 1)
						{
							this.ReportError(SR.Xslt_TextNodesNotAllowed, new string[]
							{
								elementName
							});
						}
					}
					else if (this._input.IsXsltKeyword(this._atoms.WithParam))
					{
						XslNode xslNode = this.XslVarPar();
						this.CheckWithParam(list, xslNode);
						XsltLoader.AddInstruction(list, xslNode);
					}
					else if (flags == XsltLoader.InstructionFlags.AllowSort && this._input.IsXsltKeyword(this._atoms.Sort))
					{
						XsltLoader.AddInstruction(list, this.XslSort(num++));
					}
					else if (flags == XsltLoader.InstructionFlags.AllowFallback && this._input.IsXsltKeyword(this._atoms.Fallback))
					{
						this.XslFallback();
					}
					else
					{
						this.ReportError(SR.Xslt_UnexpectedElement, new string[]
						{
							this._input.QualifiedName,
							elementName
						});
						this._input.SkipNode();
					}
				}
				while (this._input.MoveToNextSibling());
			}
			return list;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x001579B8 File Offset: 0x001565B8
		private XslNode XslApplyImports()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes();
			if (!this._input.CanHaveApplyImports)
			{
				this.ReportError(SR.Xslt_InvalidApplyImports, Array.Empty<string>());
				this._input.SkipNode();
				return null;
			}
			List<XslNode> list = this.LoadWithParams(XsltLoader.InstructionFlags.None);
			attributes.SaveExtendedLineInfo(this._input);
			if (this.V1)
			{
				if (list.Count != 0)
				{
					ISourceLineInfo sourceLine = list[0].SourceLine;
					if (this._input.ForwardCompatibility)
					{
						return XsltLoader.SetInfo(AstFactory.Error(XslLoadException.CreateMessage(sourceLine, SR.Xslt_NotEmptyContents, new string[]
						{
							this._atoms.ApplyImports
						})), null, attributes);
					}
					this._compiler.ReportError(sourceLine, SR.Xslt_NotEmptyContents, new string[]
					{
						this._atoms.ApplyImports
					});
				}
				list = null;
			}
			else
			{
				if (list.Count != 0)
				{
					this.ReportNYI("xsl:apply-imports/xsl:with-param");
				}
				list = null;
			}
			return XsltLoader.SetInfo(AstFactory.ApplyImports(this._curTemplate.Mode, this._curStylesheet, this._input.XslVersion), list, attributes);
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00157AD0 File Offset: 0x001566D0
		private XslNode XslApplyTemplates()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._applyTemplatesAttributes);
			string text = this.ParseStringAttribute(0, "select");
			if (text == null)
			{
				text = "node()";
			}
			QilName mode = this.ParseModeAttribute(1);
			List<XslNode> content = this.LoadWithParams(XsltLoader.InstructionFlags.AllowSort);
			attributes.SaveExtendedLineInfo(this._input);
			return XsltLoader.SetInfo(AstFactory.ApplyTemplates(mode, text, attributes, this._input.XslVersion), content, attributes);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x00157B3C File Offset: 0x0015673C
		private XslNode XslCallTemplate()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._callTemplateAttributes);
			QilName name = this.ParseQNameAttribute(0);
			List<XslNode> content = this.LoadWithParams(XsltLoader.InstructionFlags.None);
			attributes.SaveExtendedLineInfo(this._input);
			return XsltLoader.SetInfo(AstFactory.CallTemplate(name, attributes), content, attributes);
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x00157B88 File Offset: 0x00156788
		private XslNode XslCopy()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._copyAttributes);
			bool flag = this.ParseYesNoAttribute(0, "copy-namespaces") > TriState.False;
			bool flag2 = this.ParseYesNoAttribute(1, "inherit-namespaces") > TriState.False;
			if (!flag)
			{
				this.ReportNYI("xsl:copy[@copy-namespaces    = 'no']");
			}
			if (!flag2)
			{
				this.ReportNYI("xsl:copy[@inherit-namespaces = 'no']");
			}
			List<XslNode> list = new List<XslNode>();
			if (this._input.MoveToXsltAttribute(2, "use-attribute-sets"))
			{
				this.AddUseAttributeSets(list);
			}
			this.ParseTypeAttribute(3);
			this.ParseValidationAttribute(4, false);
			return XsltLoader.SetInfo(AstFactory.Copy(), this.LoadEndTag(this.LoadInstructions(list)), attributes);
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x00157C2C File Offset: 0x0015682C
		private XslNode XslCopyOf()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._copyOfAttributes);
			string select = this.ParseStringAttribute(0, "select");
			if (this.ParseYesNoAttribute(1, "copy-namespaces") <= TriState.False)
			{
				this.ReportNYI("xsl:copy-of[@copy-namespaces    = 'no']");
			}
			this.ParseTypeAttribute(2);
			this.ParseValidationAttribute(3, false);
			this.CheckNoContent();
			return XsltLoader.SetInfo(AstFactory.CopyOf(select, this._input.XslVersion), null, attributes);
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x00157CA3 File Offset: 0x001568A3
		private XslNode XslFallback()
		{
			this._input.GetAttributes();
			this._input.SkipNode();
			return null;
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x00157CC0 File Offset: 0x001568C0
		private XslNode XslIf()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._ifAttributes);
			string test = this.ParseStringAttribute(0, "test");
			return XsltLoader.SetInfo(AstFactory.If(test, this._input.XslVersion), this.LoadInstructions(), attributes);
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00157D0C File Offset: 0x0015690C
		private XslNode XslChoose()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes();
			List<XslNode> content = new List<XslNode>();
			bool flag = false;
			bool flag2 = false;
			XsltInput.DelayedQName elementName = this._input.ElementName;
			if (this._input.MoveToFirstChild())
			{
				do
				{
					XmlNodeType nodeType = this._input.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType - XmlNodeType.Whitespace > 1)
						{
							this.ReportError(SR.Xslt_TextNodesNotAllowed, new string[]
							{
								elementName
							});
						}
					}
					else
					{
						XslNode xslNode = null;
						if (Ref.Equal(this._input.NamespaceUri, this._atoms.UriXsl))
						{
							if (Ref.Equal(this._input.LocalName, this._atoms.When))
							{
								if (flag)
								{
									this.ReportError(SR.Xslt_WhenAfterOtherwise, Array.Empty<string>());
									this._input.SkipNode();
									goto IL_16A;
								}
								flag2 = true;
								xslNode = this.XslIf();
							}
							else if (Ref.Equal(this._input.LocalName, this._atoms.Otherwise))
							{
								if (flag)
								{
									this.ReportError(SR.Xslt_DupOtherwise, Array.Empty<string>());
									this._input.SkipNode();
									goto IL_16A;
								}
								flag = true;
								xslNode = this.XslOtherwise();
							}
						}
						if (xslNode == null)
						{
							this.ReportError(SR.Xslt_UnexpectedElement, new string[]
							{
								this._input.QualifiedName,
								elementName
							});
							this._input.SkipNode();
						}
						else
						{
							XsltLoader.AddInstruction(content, xslNode);
						}
					}
					IL_16A:;
				}
				while (this._input.MoveToNextSibling());
			}
			this.CheckError(!flag2, SR.Xslt_NoWhen, Array.Empty<string>());
			return XsltLoader.SetInfo(AstFactory.Choose(), content, attributes);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00157EB4 File Offset: 0x00156AB4
		private XslNode XslOtherwise()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes();
			return XsltLoader.SetInfo(AstFactory.Otherwise(), this.LoadInstructions(), attributes);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x00157EE0 File Offset: 0x00156AE0
		private XslNode XslForEach()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._forEachAttributes);
			string select = this.ParseStringAttribute(0, "select");
			this._input.CanHaveApplyImports = false;
			List<XslNode> content = this.LoadInstructions(XsltLoader.InstructionFlags.AllowSort);
			attributes.SaveExtendedLineInfo(this._input);
			return XsltLoader.SetInfo(AstFactory.ForEach(select, attributes, this._input.XslVersion), content, attributes);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x00157F48 File Offset: 0x00156B48
		private XslNode XslMessage()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._messageAttributes);
			string text = this.ParseStringAttribute(0, "select");
			bool term = this.ParseYesNoAttribute(1, "terminate") == TriState.True;
			List<XslNode> list = this.LoadInstructions();
			if (list.Count != 0)
			{
				list = this.LoadEndTag(list);
			}
			if (text != null)
			{
				list.Insert(0, AstFactory.CopyOf(text, this._input.XslVersion));
			}
			return XsltLoader.SetInfo(AstFactory.Message(term), list, attributes);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x00157FC4 File Offset: 0x00156BC4
		private XslNode XslNumber()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._numberAttributes);
			string value = this.ParseStringAttribute(0, "value");
			string text = this.ParseStringAttribute(1, "select");
			if (text != null)
			{
				this.ReportNYI("xsl:number/@select");
			}
			NumberLevel level = NumberLevel.Single;
			if (this._input.MoveToXsltAttribute(2, "level"))
			{
				string value2 = this._input.Value;
				if (!(value2 == "single"))
				{
					if (!(value2 == "multiple"))
					{
						if (!(value2 == "any"))
						{
							if (!this._input.ForwardCompatibility)
							{
								this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
								{
									"level",
									this._input.Value
								});
							}
						}
						else
						{
							level = NumberLevel.Any;
						}
					}
					else
					{
						level = NumberLevel.Multiple;
					}
				}
				else
				{
					level = NumberLevel.Single;
				}
			}
			string count = this.ParseStringAttribute(3, "count");
			string from = this.ParseStringAttribute(4, "from");
			string text2 = this.ParseStringAttribute(5, "format");
			string lang = this.ParseStringAttribute(6, "lang");
			string letterValue = this.ParseStringAttribute(7, "letter-value");
			string value3 = this.ParseStringAttribute(8, "ordinal");
			if (!string.IsNullOrEmpty(value3))
			{
				this.ReportNYI("xsl:number/@ordinal");
			}
			string groupingSeparator = this.ParseStringAttribute(9, "grouping-separator");
			string groupingSize = this.ParseStringAttribute(10, "grouping-size");
			if (text2 == null)
			{
				text2 = "1";
			}
			this.CheckNoContent();
			return XsltLoader.SetInfo(AstFactory.Number(level, count, from, value, text2, lang, letterValue, groupingSeparator, groupingSize, this._input.XslVersion), null, attributes);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00158158 File Offset: 0x00156D58
		private XslNode XslValueOf()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._valueOfAttributes);
			string text = this.ParseStringAttribute(0, "select");
			string text2 = this.ParseStringAttribute(1, "separator");
			bool flag = this.ParseYesNoAttribute(2, "disable-output-escaping") == TriState.True;
			if (text2 == null)
			{
				if (!this._input.BackwardCompatibility)
				{
					string text3 = (text != null) ? " " : string.Empty;
				}
			}
			else
			{
				this.ReportNYI("xsl:value-of/@separator");
			}
			if (this.V1)
			{
				if (text == null)
				{
					this._input.SkipNode();
					return XsltLoader.SetInfo(AstFactory.Error(XslLoadException.CreateMessage(attributes.lineInfo, SR.Xslt_MissingAttribute, new string[]
					{
						"select"
					})), null, attributes);
				}
				this.CheckNoContent();
			}
			else
			{
				List<XslNode> list = this.LoadContent(text != null);
				this.CheckError(text == null && list.Count == 0, SR.Xslt_NoSelectNoContent, new string[]
				{
					this._input.ElementName
				});
				if (list.Count != 0)
				{
					this.ReportNYI("xsl:value-of/*");
				}
			}
			return XsltLoader.SetInfo(AstFactory.XslNode(flag ? XslNodeType.ValueOfDoe : XslNodeType.ValueOf, null, text, this._input.XslVersion), null, attributes);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x00158294 File Offset: 0x00156E94
		private VarPar XslVarPar()
		{
			string localName = this._input.LocalName;
			XslNodeType xslNodeType = Ref.Equal(localName, this._atoms.Variable) ? XslNodeType.Variable : (Ref.Equal(localName, this._atoms.Param) ? XslNodeType.Param : (Ref.Equal(localName, this._atoms.WithParam) ? XslNodeType.WithParam : XslNodeType.Unknown));
			bool flag = Ref.Equal(localName, this._atoms.Param);
			XsltInput.ContextInfo attributes = this._input.GetAttributes((xslNodeType == XslNodeType.Variable) ? this._variableAttributes : ((xslNodeType == XslNodeType.Param) ? this._paramAttributes : this._withParamAttributes));
			QilName qilName = this.ParseQNameAttribute(0);
			string text = this.ParseStringAttribute(1, "select");
			string text2 = this.ParseStringAttribute(2, "as");
			TriState triState = this.ParseYesNoAttribute(3, "required");
			if (triState == TriState.True)
			{
				this.ReportNYI("xsl:param/@required == true()");
			}
			if (text2 != null)
			{
				this.ReportNYI("xsl:param/@as");
			}
			TriState triState2 = this.ParseYesNoAttribute(4, "tunnel");
			if (triState2 != TriState.Unknown)
			{
				if (xslNodeType == XslNodeType.Param && this._curTemplate == null)
				{
					if (!this._input.ForwardCompatibility)
					{
						this.ReportError(SR.Xslt_NonTemplateTunnel, new string[]
						{
							qilName.ToString()
						});
					}
				}
				else if (triState2 == TriState.True)
				{
					this.ReportNYI("xsl:param/@tunnel == true()");
				}
			}
			List<XslNode> list = this.LoadContent(text != null);
			this.CheckError(triState == TriState.True && (text != null || list.Count != 0), SR.Xslt_RequiredAndSelect, new string[]
			{
				qilName.ToString()
			});
			VarPar varPar = AstFactory.VarPar(xslNodeType, qilName, text, this._input.XslVersion);
			XsltLoader.SetInfo(varPar, list, attributes);
			return varPar;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x00158444 File Offset: 0x00157044
		private XslNode XslComment()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._commentAttributes);
			string text = this.ParseStringAttribute(0, "select");
			if (text != null)
			{
				this.ReportNYI("xsl:comment/@select");
			}
			return XsltLoader.SetInfo(AstFactory.Comment(), this.LoadContent(text != null), attributes);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x00158494 File Offset: 0x00157094
		private List<XslNode> LoadContent(bool hasSelect)
		{
			XsltInput.DelayedQName elementName = this._input.ElementName;
			List<XslNode> list = this.LoadInstructions();
			this.CheckError(hasSelect && list.Count != 0, SR.Xslt_ElementCntSel, new string[]
			{
				elementName
			});
			if (list.Count != 0)
			{
				list = this.LoadEndTag(list);
			}
			return list;
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x001584F0 File Offset: 0x001570F0
		private XslNode XslProcessingInstruction()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._processingInstructionAttributes);
			string name = this.ParseNCNameAttribute(0);
			string text = this.ParseStringAttribute(1, "select");
			if (text != null)
			{
				this.ReportNYI("xsl:processing-instruction/@select");
			}
			return XsltLoader.SetInfo(AstFactory.PI(name, this._input.XslVersion), this.LoadContent(text != null), attributes);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x00158554 File Offset: 0x00157154
		private XslNode XslText()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._textAttributes);
			SerializationHints hints = (this.ParseYesNoAttribute(0, "disable-output-escaping") == TriState.True) ? SerializationHints.DisableOutputEscaping : SerializationHints.None;
			List<XslNode> list = new List<XslNode>();
			XsltInput.DelayedQName elementName = this._input.ElementName;
			if (this._input.MoveToFirstChild())
			{
				do
				{
					XmlNodeType nodeType = this._input.NodeType;
					if (nodeType == XmlNodeType.Text || nodeType - XmlNodeType.Whitespace <= 1)
					{
						list.Add(AstFactory.Text(this._input.Value, hints));
					}
					else
					{
						this.ReportError(SR.Xslt_UnexpectedElement, new string[]
						{
							this._input.QualifiedName,
							elementName
						});
						this._input.SkipNode();
					}
				}
				while (this._input.MoveToNextSibling());
			}
			return XsltLoader.SetInfo(AstFactory.List(), list, attributes);
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x0015862C File Offset: 0x0015722C
		private XslNode XslElement()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._elementAttributes);
			string nameAvt = this.ParseNCNameAttribute(0);
			string text = this.ParseStringAttribute(1, "namespace");
			this.CheckError(text == "http://www.w3.org/2000/xmlns/", SR.Xslt_ReservedNS, new string[]
			{
				text
			});
			if (this.ParseYesNoAttribute(2, "inherit-namespaces") <= TriState.False)
			{
				this.ReportNYI("xsl:copy[@inherit-namespaces = 'no']");
			}
			this.ParseTypeAttribute(4);
			this.ParseValidationAttribute(5, false);
			List<XslNode> list = new List<XslNode>();
			if (this._input.MoveToXsltAttribute(3, "use-attribute-sets"))
			{
				this.AddUseAttributeSets(list);
			}
			return XsltLoader.SetInfo(AstFactory.Element(nameAvt, text, this._input.XslVersion), this.LoadEndTag(this.LoadInstructions(list)), attributes);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x001586F8 File Offset: 0x001572F8
		private XslNode XslAttribute()
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._attributeAttributes);
			string nameAvt = this.ParseNCNameAttribute(0);
			string text = this.ParseStringAttribute(1, "namespace");
			this.CheckError(text == "http://www.w3.org/2000/xmlns/", SR.Xslt_ReservedNS, new string[]
			{
				text
			});
			string text2 = this.ParseStringAttribute(2, "select");
			if (text2 != null)
			{
				this.ReportNYI("xsl:attribute/@select");
			}
			string text3 = this.ParseStringAttribute(3, "separator");
			if (text3 != null)
			{
				this.ReportNYI("xsl:attribute/@separator");
			}
			string text4 = (text3 != null) ? text3 : ((text2 != null) ? " " : string.Empty);
			this.ParseTypeAttribute(4);
			this.ParseValidationAttribute(5, false);
			return XsltLoader.SetInfo(AstFactory.Attribute(nameAvt, text, this._input.XslVersion), this.LoadContent(text2 != null), attributes);
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x001587D0 File Offset: 0x001573D0
		private XslNode XslSort(int sortNumber)
		{
			XsltInput.ContextInfo attributes = this._input.GetAttributes(this._sortAttributes);
			string text = this.ParseStringAttribute(0, "select");
			string lang = this.ParseStringAttribute(1, "lang");
			string order = this.ParseStringAttribute(2, "order");
			string text2 = this.ParseCollationAttribute(3);
			TriState triState = this.ParseYesNoAttribute(4, "stable");
			string caseOrder = this.ParseStringAttribute(5, "case-order");
			string dataType = this.ParseStringAttribute(6, "data-type");
			if (triState != TriState.Unknown)
			{
				this.CheckError(sortNumber != 0, SR.Xslt_SortStable, Array.Empty<string>());
			}
			if (this.V1)
			{
				this.CheckNoContent();
			}
			else
			{
				List<XslNode> list = this.LoadContent(text != null);
				if (list.Count != 0)
				{
					this.ReportNYI("xsl:sort/*");
				}
			}
			if (text == null)
			{
				text = ".";
			}
			return XsltLoader.SetInfo(AstFactory.Sort(text, lang, dataType, order, caseOrder, this._input.XslVersion), null, attributes);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x001588C0 File Offset: 0x001574C0
		private XslNode LoadLiteralResultElement(bool asStylesheet)
		{
			string prefix = this._input.Prefix;
			string localName = this._input.LocalName;
			string namespaceUri = this._input.NamespaceUri;
			XsltInput.ContextInfo literalAttributes = this._input.GetLiteralAttributes(asStylesheet);
			if (this._input.IsExtensionNamespace(namespaceUri))
			{
				return XsltLoader.SetInfo(AstFactory.List(), this.LoadFallbacks(localName), literalAttributes);
			}
			List<XslNode> list = new List<XslNode>();
			int num = 1;
			while (this._input.MoveToLiteralAttribute(num))
			{
				if (this._input.IsXsltNamespace() && this._input.IsKeyword(this._atoms.UseAttributeSets))
				{
					this.AddUseAttributeSets(list);
				}
				num++;
			}
			int num2 = 1;
			while (this._input.MoveToLiteralAttribute(num2))
			{
				if (!this._input.IsXsltNamespace())
				{
					XslNode node = AstFactory.LiteralAttribute(AstFactory.QName(this._input.LocalName, this._input.NamespaceUri, this._input.Prefix), this._input.Value, this._input.XslVersion);
					XsltLoader.AddInstruction(list, XsltLoader.SetLineInfo(node, literalAttributes.lineInfo));
				}
				num2++;
			}
			list = this.LoadEndTag(this.LoadInstructions(list));
			return XsltLoader.SetInfo(AstFactory.LiteralElement(AstFactory.QName(localName, namespaceUri, prefix)), list, literalAttributes);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x00158A10 File Offset: 0x00157610
		private void CheckWithParam(List<XslNode> content, XslNode withParam)
		{
			foreach (XslNode xslNode in content)
			{
				if (xslNode.NodeType == XslNodeType.WithParam && xslNode.Name.Equals(withParam.Name))
				{
					this.ReportError(SR.Xslt_DuplicateWithParam, new string[]
					{
						withParam.Name.QualifiedName
					});
					break;
				}
			}
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x00158A98 File Offset: 0x00157698
		private static void AddInstruction(List<XslNode> content, XslNode instruction)
		{
			if (instruction != null)
			{
				content.Add(instruction);
			}
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x00158AA4 File Offset: 0x001576A4
		private List<XslNode> LoadEndTag(List<XslNode> content)
		{
			if (this._compiler.IsDebug && !this._input.IsEmptyElement)
			{
				XsltLoader.AddInstruction(content, XsltLoader.SetLineInfo(AstFactory.Nop(), this._input.BuildLineInfo()));
			}
			return content;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x00158ADC File Offset: 0x001576DC
		private XslNode LoadUnknownXsltInstruction(string parentName)
		{
			this._input.GetVersionAttribute();
			if (!this._input.ForwardCompatibility)
			{
				this.ReportError(SR.Xslt_UnexpectedElement, new string[]
				{
					this._input.QualifiedName,
					parentName
				});
				this._input.SkipNode();
				return null;
			}
			XsltInput.ContextInfo attributes = this._input.GetAttributes();
			List<XslNode> content = this.LoadFallbacks(this._input.LocalName);
			return XsltLoader.SetInfo(AstFactory.List(), content, attributes);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x00158B5C File Offset: 0x0015775C
		private List<XslNode> LoadFallbacks(string instrName)
		{
			this._input.MoveToElement();
			ISourceLineInfo lineInfo = this._input.BuildNameLineInfo();
			List<XslNode> list = new List<XslNode>();
			if (this._input.MoveToFirstChild())
			{
				do
				{
					if (this._input.IsXsltKeyword(this._atoms.Fallback))
					{
						XsltInput.ContextInfo attributes = this._input.GetAttributes();
						list.Add(XsltLoader.SetInfo(AstFactory.List(), this.LoadInstructions(), attributes));
					}
					else
					{
						this._input.SkipNode();
					}
				}
				while (this._input.MoveToNextSibling());
			}
			if (list.Count == 0)
			{
				list.Add(AstFactory.Error(XslLoadException.CreateMessage(lineInfo, SR.Xslt_UnknownExtensionElement, new string[]
				{
					instrName
				})));
			}
			return list;
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x00158C14 File Offset: 0x00157814
		private QilName ParseModeAttribute(int attNum)
		{
			if (!this._input.MoveToXsltAttribute(attNum, "mode"))
			{
				return XsltLoader.nullMode;
			}
			this._compiler.EnterForwardsCompatible();
			string value = this._input.Value;
			QilName result;
			if (!this.V1 && value == "#default")
			{
				result = XsltLoader.nullMode;
			}
			else if (!this.V1 && value == "#current")
			{
				this.ReportNYI("xsl:apply-templates[@mode='#current']");
				result = XsltLoader.nullMode;
			}
			else if (!this.V1 && value == "#all")
			{
				this.ReportError(SR.Xslt_ModeListAll, Array.Empty<string>());
				result = XsltLoader.nullMode;
			}
			else
			{
				result = this.CreateXPathQName(value);
			}
			if (!this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
			{
				result = XsltLoader.nullMode;
			}
			return result;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x00158CEC File Offset: 0x001578EC
		private QilName ParseModeListAttribute(int attNum)
		{
			if (!this._input.MoveToXsltAttribute(attNum, "mode"))
			{
				return XsltLoader.nullMode;
			}
			string value = this._input.Value;
			if (value == "#all")
			{
				this.ReportNYI("xsl:template[@mode='#all']");
				return XsltLoader.nullMode;
			}
			string[] array = XmlConvert.SplitString(value);
			List<QilName> list = new List<QilName>(array.Length);
			this._compiler.EnterForwardsCompatible();
			if (array.Length == 0)
			{
				this.ReportError(SR.Xslt_ModeListEmpty, Array.Empty<string>());
			}
			else
			{
				foreach (string text in array)
				{
					QilName qilName;
					if (text == "#default")
					{
						qilName = XsltLoader.nullMode;
					}
					else
					{
						if (text == "#current")
						{
							this.ReportNYI("xsl:apply-templates[@mode='#current']");
							break;
						}
						if (text == "#all")
						{
							this.ReportError(SR.Xslt_ModeListAll, Array.Empty<string>());
							break;
						}
						qilName = this.CreateXPathQName(text);
					}
					bool flag = false;
					foreach (QilName qilName2 in list)
					{
						flag |= qilName2.Equals(qilName);
					}
					if (flag)
					{
						this.ReportError(SR.Xslt_ModeListDup, new string[]
						{
							text
						});
					}
					else
					{
						list.Add(qilName);
					}
				}
			}
			if (!this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
			{
				list.Clear();
				list.Add(XsltLoader.nullMode);
			}
			if (1 < list.Count)
			{
				this.ReportNYI("Multipe modes");
				return XsltLoader.nullMode;
			}
			if (list.Count == 0)
			{
				return XsltLoader.nullMode;
			}
			return list[0];
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x00158EB8 File Offset: 0x00157AB8
		private string ParseCollationAttribute(int attNum)
		{
			if (this._input.MoveToXsltAttribute(attNum, "collation"))
			{
				this.ReportNYI("@collation");
			}
			return null;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x00158EDC File Offset: 0x00157ADC
		private bool ResolveQName(bool ignoreDefaultNs, string qname, out string localName, out string namespaceName, out string prefix)
		{
			if (qname == null)
			{
				prefix = this._compiler.PhantomNCName;
				localName = this._compiler.PhantomNCName;
				namespaceName = this._compiler.CreatePhantomNamespace();
				return false;
			}
			if (!this._compiler.ParseQName(qname, out prefix, out localName, this))
			{
				namespaceName = this._compiler.CreatePhantomNamespace();
				return false;
			}
			if (ignoreDefaultNs && prefix.Length == 0)
			{
				namespaceName = string.Empty;
			}
			else
			{
				namespaceName = this._input.LookupXmlNamespace(prefix);
				if (namespaceName == null)
				{
					namespaceName = this._compiler.CreatePhantomNamespace();
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x00158F78 File Offset: 0x00157B78
		private QilName ParseQNameAttribute(int attNum)
		{
			bool flag = this._input.IsRequiredAttribute(attNum);
			QilName qilName = null;
			if (!flag)
			{
				this._compiler.EnterForwardsCompatible();
			}
			string local;
			string uri;
			string prefix;
			if (this._input.MoveToXsltAttribute(attNum, "name") && this.ResolveQName(true, this._input.Value, out local, out uri, out prefix))
			{
				qilName = AstFactory.QName(local, uri, prefix);
			}
			if (!flag)
			{
				this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility);
			}
			if (qilName == null && flag)
			{
				qilName = AstFactory.QName(this._compiler.PhantomNCName, this._compiler.CreatePhantomNamespace(), this._compiler.PhantomNCName);
			}
			return qilName;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x00159026 File Offset: 0x00157C26
		private string ParseNCNameAttribute(int attNum)
		{
			if (this._input.MoveToXsltAttribute(attNum, "name"))
			{
				return this._input.Value;
			}
			return this._compiler.PhantomNCName;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x00159054 File Offset: 0x00157C54
		private QilName CreateXPathQName(string qname)
		{
			string local;
			string uri;
			string prefix;
			this.ResolveQName(true, qname, out local, out uri, out prefix);
			return AstFactory.QName(local, uri, prefix);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x00159078 File Offset: 0x00157C78
		private XmlQualifiedName ResolveQName(bool ignoreDefaultNs, string qname)
		{
			string name;
			string ns;
			string text;
			this.ResolveQName(ignoreDefaultNs, qname, out name, out ns, out text);
			return new XmlQualifiedName(name, ns);
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x0015909C File Offset: 0x00157C9C
		private void ParseWhitespaceRules(string elements, bool preserveSpace)
		{
			if (elements != null && elements.Length != 0)
			{
				string[] array = XmlConvert.SplitString(elements);
				for (int i = 0; i < array.Length; i++)
				{
					string text;
					string text2;
					string text3;
					if (!this._compiler.ParseNameTest(array[i], out text, out text2, this))
					{
						text3 = this._compiler.CreatePhantomNamespace();
					}
					else if (text == null || text.Length == 0)
					{
						text3 = text;
					}
					else
					{
						text3 = this._input.LookupXmlNamespace(text);
						if (text3 == null)
						{
							text3 = this._compiler.CreatePhantomNamespace();
						}
					}
					int index = ((text2 == null) ? 1 : 0) + ((text3 == null) ? 1 : 0);
					this._curStylesheet.AddWhitespaceRule(index, new WhitespaceRule(text2, text3, preserveSpace));
				}
			}
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x00159150 File Offset: 0x00157D50
		private XmlQualifiedName ParseOutputMethod(string attValue, out XmlOutputMethod method)
		{
			string text;
			string text2;
			string text3;
			this.ResolveQName(true, attValue, out text, out text2, out text3);
			method = XmlOutputMethod.AutoDetect;
			if (this._compiler.IsPhantomNamespace(text2))
			{
				return null;
			}
			if (text3.Length == 0)
			{
				if (!(text == "xml"))
				{
					if (!(text == "html"))
					{
						if (!(text == "text"))
						{
							this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
							{
								"method",
								attValue
							});
							return null;
						}
						method = XmlOutputMethod.Text;
					}
					else
					{
						method = XmlOutputMethod.Html;
					}
				}
				else
				{
					method = XmlOutputMethod.Xml;
				}
			}
			else if (!this._input.ForwardCompatibility)
			{
				this.ReportWarning(SR.Xslt_InvalidMethod, new string[]
				{
					attValue
				});
			}
			return new XmlQualifiedName(text, text2);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x00159208 File Offset: 0x00157E08
		private void AddUseAttributeSets(List<XslNode> list)
		{
			this._compiler.EnterForwardsCompatible();
			foreach (string qname in XmlConvert.SplitString(this._input.Value))
			{
				XsltLoader.AddInstruction(list, XsltLoader.SetLineInfo(AstFactory.UseAttributeSet(this.CreateXPathQName(qname)), this._input.BuildLineInfo()));
			}
			if (!this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
			{
				list.Clear();
			}
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x00159284 File Offset: 0x00157E84
		private List<QilName> ParseUseCharacterMaps(int attNum)
		{
			List<QilName> list = new List<QilName>();
			if (this._input.MoveToXsltAttribute(attNum, "use-character-maps"))
			{
				this._compiler.EnterForwardsCompatible();
				foreach (string qname in XmlConvert.SplitString(this._input.Value))
				{
					list.Add(this.CreateXPathQName(qname));
				}
				if (!this._compiler.ExitForwardsCompatible(this._input.ForwardCompatibility))
				{
					list.Clear();
				}
			}
			return list;
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x00159304 File Offset: 0x00157F04
		private string ParseStringAttribute(int attNum, string attName)
		{
			if (this._input.MoveToXsltAttribute(attNum, attName))
			{
				return this._input.Value;
			}
			return null;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x00159324 File Offset: 0x00157F24
		private char ParseCharAttribute(int attNum, string attName, char defVal)
		{
			if (this._input.MoveToXsltAttribute(attNum, attName))
			{
				if (this._input.Value.Length == 1)
				{
					return this._input.Value[0];
				}
				if (this._input.IsRequiredAttribute(attNum) || !this._input.ForwardCompatibility)
				{
					this.ReportError(SR.Xslt_CharAttribute, new string[]
					{
						attName
					});
				}
			}
			return defVal;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x00159398 File Offset: 0x00157F98
		private TriState ParseYesNoAttribute(int attNum, string attName)
		{
			if (this._input.MoveToXsltAttribute(attNum, attName))
			{
				string value = this._input.Value;
				if (value == "yes")
				{
					return TriState.True;
				}
				if (value == "no")
				{
					return TriState.False;
				}
				if (!this._input.ForwardCompatibility)
				{
					this.ReportError(SR.Xslt_BistateAttribute, new string[]
					{
						attName,
						"yes",
						"no"
					});
				}
			}
			return TriState.Unknown;
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x00159413 File Offset: 0x00158013
		private void ParseTypeAttribute(int attNum)
		{
			if (this._input.MoveToXsltAttribute(attNum, "type"))
			{
				this.CheckError(true, SR.Xslt_SchemaAttribute, new string[]
				{
					"type"
				});
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x00159444 File Offset: 0x00158044
		private void ParseValidationAttribute(int attNum, bool defVal)
		{
			string text = defVal ? this._atoms.DefaultValidation : "validation";
			if (this._input.MoveToXsltAttribute(attNum, text))
			{
				string value = this._input.Value;
				if (!(value == "strip"))
				{
					if (value == "preserve" || (value == "strict" && !defVal) || (value == "lax" && !defVal))
					{
						this.ReportError(SR.Xslt_SchemaAttributeValue, new string[]
						{
							text,
							value
						});
						return;
					}
					if (!this._input.ForwardCompatibility)
					{
						this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
						{
							text,
							value
						});
					}
				}
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x00159500 File Offset: 0x00158100
		private void ParseInputTypeAnnotationsAttribute(int attNum)
		{
			if (this._input.MoveToXsltAttribute(attNum, "input-type-annotations"))
			{
				string value = this._input.Value;
				if (!(value == "unspecified"))
				{
					if (value == "strip" || value == "preserve")
					{
						if (this._compiler.inputTypeAnnotations == null)
						{
							this._compiler.inputTypeAnnotations = value;
							return;
						}
						this.CheckError(this._compiler.inputTypeAnnotations != value, SR.Xslt_InputTypeAnnotations, Array.Empty<string>());
						return;
					}
					else if (!this._input.ForwardCompatibility)
					{
						this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
						{
							"input-type-annotations",
							value
						});
					}
				}
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x001595C0 File Offset: 0x001581C0
		private void CheckNoContent()
		{
			this._input.MoveToElement();
			XsltInput.DelayedQName elementName = this._input.ElementName;
			ISourceLineInfo sourceLineInfo = this.SkipEmptyContent();
			if (sourceLineInfo != null)
			{
				this._compiler.ReportError(sourceLineInfo, SR.Xslt_NotEmptyContents, new string[]
				{
					elementName
				});
			}
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x00159610 File Offset: 0x00158210
		private ISourceLineInfo SkipEmptyContent()
		{
			ISourceLineInfo sourceLineInfo = null;
			if (this._input.MoveToFirstChild())
			{
				do
				{
					if (this._input.NodeType != XmlNodeType.Whitespace)
					{
						if (sourceLineInfo == null)
						{
							sourceLineInfo = this._input.BuildNameLineInfo();
						}
						this._input.SkipNode();
					}
				}
				while (this._input.MoveToNextSibling());
			}
			return sourceLineInfo;
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x00159663 File Offset: 0x00158263
		private static XslNode SetLineInfo(XslNode node, ISourceLineInfo lineInfo)
		{
			node.SourceLine = lineInfo;
			return node;
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x0015966D File Offset: 0x0015826D
		private static void SetContent(XslNode node, List<XslNode> content)
		{
			if (content != null && content.Count == 0)
			{
				content = null;
			}
			node.SetContent(content);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x00159684 File Offset: 0x00158284
		internal static XslNode SetInfo(XslNode to, List<XslNode> content, XsltInput.ContextInfo info)
		{
			to.Namespaces = info.nsList;
			XsltLoader.SetContent(to, content);
			XsltLoader.SetLineInfo(to, info.lineInfo);
			return to;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x001596A8 File Offset: 0x001582A8
		private static NsDecl MergeNamespaces(NsDecl thisList, NsDecl parentList)
		{
			if (parentList == null)
			{
				return thisList;
			}
			if (thisList == null)
			{
				return parentList;
			}
			while (parentList != null)
			{
				bool flag = false;
				for (NsDecl nsDecl = thisList; nsDecl != null; nsDecl = nsDecl.Prev)
				{
					if (Ref.Equal(nsDecl.Prefix, parentList.Prefix) && (nsDecl.Prefix != null || nsDecl.NsUri == parentList.NsUri))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					thisList = new NsDecl(thisList, parentList.Prefix, parentList.NsUri);
				}
				parentList = parentList.Prev;
			}
			return thisList;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x00159724 File Offset: 0x00158324
		public void ReportError(string res, params string[] args)
		{
			this._compiler.ReportError(this._input.BuildNameLineInfo(), res, args);
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x0015973E File Offset: 0x0015833E
		public void ReportWarning(string res, params string[] args)
		{
			this._compiler.ReportWarning(this._input.BuildNameLineInfo(), res, args);
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x00159758 File Offset: 0x00158358
		private void ReportNYI(string arg)
		{
			if (!this._input.ForwardCompatibility)
			{
				this.ReportError(SR.Xslt_NotYetImplemented, new string[]
				{
					arg
				});
			}
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x0015977C File Offset: 0x0015837C
		public void CheckError(bool cond, string res, params string[] args)
		{
			if (cond)
			{
				this._compiler.ReportError(this._input.BuildNameLineInfo(), res, args);
			}
		}

		// Token: 0x04001937 RID: 6455
		private Compiler _compiler;

		// Token: 0x04001938 RID: 6456
		private XmlResolver _xmlResolver;

		// Token: 0x04001939 RID: 6457
		private QueryReaderSettings _readerSettings;

		// Token: 0x0400193A RID: 6458
		private KeywordsTable _atoms;

		// Token: 0x0400193B RID: 6459
		private XsltInput _input;

		// Token: 0x0400193C RID: 6460
		private Stylesheet _curStylesheet;

		// Token: 0x0400193D RID: 6461
		private Template _curTemplate;

		// Token: 0x0400193E RID: 6462
		internal static QilName nullMode = AstFactory.QName(string.Empty);

		// Token: 0x0400193F RID: 6463
		public static int V1Opt = 1;

		// Token: 0x04001940 RID: 6464
		public static int V1Req = 2;

		// Token: 0x04001941 RID: 6465
		public static int V2Opt = 4;

		// Token: 0x04001942 RID: 6466
		public static int V2Req = 8;

		// Token: 0x04001943 RID: 6467
		private readonly HybridDictionary _documentUriInUse = new HybridDictionary();

		// Token: 0x04001944 RID: 6468
		private readonly XsltInput.XsltAttribute[] _stylesheetAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("version", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("id", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("default-validation", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("input-type-annotations", XsltLoader.V2Opt)
		};

		// Token: 0x04001945 RID: 6469
		private readonly XsltInput.XsltAttribute[] _importIncludeAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("href", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001946 RID: 6470
		private readonly XsltInput.XsltAttribute[] _loadStripSpaceAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("elements", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001947 RID: 6471
		private readonly XsltInput.XsltAttribute[] _outputAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("method", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("byte-order-mark", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("cdata-section-elements", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("doctype-public", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("doctype-system", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("encoding", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("escape-uri-attributes", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("include-content-type", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("indent", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("media-type", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("normalization-form", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("omit-xml-declaration", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("standalone", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("undeclare-prefixes", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("use-character-maps", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("version", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x04001948 RID: 6472
		private readonly XsltInput.XsltAttribute[] _keyAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("match", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("use", XsltLoader.V1Req | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("collation", XsltLoader.V2Opt)
		};

		// Token: 0x04001949 RID: 6473
		private readonly XsltInput.XsltAttribute[] _decimalFormatAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("infinity", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("NaN", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("decimal-separator", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("grouping-separator", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("percent", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("per-mille", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("zero-digit", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("digit", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("pattern-separator", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("minus-sign", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0400194A RID: 6474
		private readonly XsltInput.XsltAttribute[] _namespaceAliasAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("stylesheet-prefix", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("result-prefix", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x0400194B RID: 6475
		private readonly XsltInput.XsltAttribute[] _attributeSetAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("use-attribute-sets", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0400194C RID: 6476
		private readonly XsltInput.XsltAttribute[] _templateAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("match", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("name", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("priority", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("mode", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("as", XsltLoader.V2Opt)
		};

		// Token: 0x0400194D RID: 6477
		private readonly XsltInput.XsltAttribute[] _scriptAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("implements-prefix", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("language", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0400194E RID: 6478
		private readonly XsltInput.XsltAttribute[] _assemblyAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("href", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0400194F RID: 6479
		private readonly XsltInput.XsltAttribute[] _usingAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("namespace", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001950 RID: 6480
		private int _loadInstructionsDepth;

		// Token: 0x04001951 RID: 6481
		private readonly XsltInput.XsltAttribute[] _applyTemplatesAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("mode", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x04001952 RID: 6482
		private readonly XsltInput.XsltAttribute[] _callTemplateAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001953 RID: 6483
		private readonly XsltInput.XsltAttribute[] _copyAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("copy-namespaces", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("inherit-namespaces", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("use-attribute-sets", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("type", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("validation", XsltLoader.V2Opt)
		};

		// Token: 0x04001954 RID: 6484
		private readonly XsltInput.XsltAttribute[] _copyOfAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("copy-namespaces", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("type", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("validation", XsltLoader.V2Opt)
		};

		// Token: 0x04001955 RID: 6485
		private readonly XsltInput.XsltAttribute[] _ifAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("test", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001956 RID: 6486
		private readonly XsltInput.XsltAttribute[] _forEachAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V1Req | XsltLoader.V2Req)
		};

		// Token: 0x04001957 RID: 6487
		private readonly XsltInput.XsltAttribute[] _messageAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("terminate", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x04001958 RID: 6488
		private readonly XsltInput.XsltAttribute[] _numberAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("value", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("select", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("level", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("count", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("from", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("format", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("lang", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("letter-value", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("ordinal", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("grouping-separator", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("grouping-size", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x04001959 RID: 6489
		private readonly XsltInput.XsltAttribute[] _valueOfAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V1Req | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("separator", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("disable-output-escaping", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0400195A RID: 6490
		private readonly XsltInput.XsltAttribute[] _variableAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("select", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("as", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("required", 0),
			new XsltInput.XsltAttribute("tunnel", 0)
		};

		// Token: 0x0400195B RID: 6491
		private readonly XsltInput.XsltAttribute[] _paramAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("select", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("as", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("required", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("tunnel", XsltLoader.V2Opt)
		};

		// Token: 0x0400195C RID: 6492
		private readonly XsltInput.XsltAttribute[] _withParamAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("select", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("as", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("required", 0),
			new XsltInput.XsltAttribute("tunnel", XsltLoader.V2Opt)
		};

		// Token: 0x0400195D RID: 6493
		private readonly XsltInput.XsltAttribute[] _commentAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V2Opt)
		};

		// Token: 0x0400195E RID: 6494
		private readonly XsltInput.XsltAttribute[] _processingInstructionAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("select", XsltLoader.V2Opt)
		};

		// Token: 0x0400195F RID: 6495
		private readonly XsltInput.XsltAttribute[] _textAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("disable-output-escaping", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x04001960 RID: 6496
		private readonly XsltInput.XsltAttribute[] _elementAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("namespace", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("inherit-namespaces", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("use-attribute-sets", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("type", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("validation", XsltLoader.V2Opt)
		};

		// Token: 0x04001961 RID: 6497
		private readonly XsltInput.XsltAttribute[] _attributeAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("name", XsltLoader.V1Req | XsltLoader.V2Req),
			new XsltInput.XsltAttribute("namespace", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("select", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("separator", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("type", XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("validation", XsltLoader.V2Opt)
		};

		// Token: 0x04001962 RID: 6498
		private readonly XsltInput.XsltAttribute[] _sortAttributes = new XsltInput.XsltAttribute[]
		{
			new XsltInput.XsltAttribute("select", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("lang", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("order", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("collation", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("stable", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("case-order", XsltLoader.V1Opt | XsltLoader.V2Opt),
			new XsltInput.XsltAttribute("data-type", XsltLoader.V1Opt | XsltLoader.V2Opt)
		};

		// Token: 0x0200044D RID: 1101
		private enum InstructionFlags
		{
			// Token: 0x04001964 RID: 6500
			None,
			// Token: 0x04001965 RID: 6501
			AllowParam,
			// Token: 0x04001966 RID: 6502
			AllowSort,
			// Token: 0x04001967 RID: 6503
			AllowFallback = 4
		}
	}
}
