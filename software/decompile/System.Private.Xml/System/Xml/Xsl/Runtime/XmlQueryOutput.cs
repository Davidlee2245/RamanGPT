using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000512 RID: 1298
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlQueryOutput : XmlWriter
	{
		// Token: 0x060032C8 RID: 13000 RVA: 0x00171647 File Offset: 0x00170247
		internal XmlQueryOutput(XmlQueryRuntime runtime, XmlSequenceWriter seqwrt)
		{
			this._runtime = runtime;
			this._seqwrt = seqwrt;
			this._xstate = XmlState.WithinSequence;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x0017166F File Offset: 0x0017026F
		internal XmlQueryOutput(XmlQueryRuntime runtime, XmlEventCache xwrt)
		{
			this._runtime = runtime;
			this._xwrt = xwrt;
			this._xstate = XmlState.WithinContent;
			this._depth = 1;
			this._rootType = XPathNodeType.Root;
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x001716A5 File Offset: 0x001702A5
		internal XmlSequenceWriter SequenceWriter
		{
			get
			{
				return this._seqwrt;
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x060032CB RID: 13003 RVA: 0x001716AD File Offset: 0x001702AD
		// (set) Token: 0x060032CC RID: 13004 RVA: 0x001716B8 File Offset: 0x001702B8
		internal XmlRawWriter Writer
		{
			get
			{
				return this._xwrt;
			}
			set
			{
				IRemovableWriter removableWriter = value as IRemovableWriter;
				if (removableWriter != null)
				{
					removableWriter.OnRemoveWriterEvent = new OnRemoveWriter(this.SetWrappedWriter);
				}
				this._xwrt = value;
			}
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x001716E8 File Offset: 0x001702E8
		private void SetWrappedWriter(XmlRawWriter writer)
		{
			if (this.Writer is XmlAttributeCache)
			{
				this._attrCache = (XmlAttributeCache)this.Writer;
			}
			this.Writer = writer;
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteStartDocument()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteStartDocument(bool standalone)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteEndDocument()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032D2 RID: 13010 RVA: 0x00171710 File Offset: 0x00170310
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.ConstructWithinContent(XPathNodeType.Element);
			this.WriteStartElementUnchecked(prefix, localName, ns);
			this.WriteNamespaceDeclarationUnchecked(prefix, ns);
			if (this._attrCache == null)
			{
				this._attrCache = new XmlAttributeCache();
			}
			this._attrCache.Init(this.Writer);
			this.Writer = this._attrCache;
			this._attrCache = null;
			this.PushElementNames(prefix, localName, ns);
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x00171778 File Offset: 0x00170378
		public override void WriteEndElement()
		{
			if (this._xstate == XmlState.EnumAttrs)
			{
				this.StartElementContentUnchecked();
			}
			string prefix;
			string localName;
			string ns;
			this.PopElementNames(out prefix, out localName, out ns);
			this.WriteEndElementUnchecked(prefix, localName, ns);
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x000E49E3 File Offset: 0x000E35E3
		public override void WriteFullEndElement()
		{
			this.WriteEndElement();
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x001717B8 File Offset: 0x001703B8
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (prefix.Length == 5 && prefix == "xmlns")
			{
				this.WriteStartNamespace(localName);
				return;
			}
			this.ConstructInEnumAttrs(XPathNodeType.Attribute);
			if (ns.Length != 0 && this._depth != 0)
			{
				prefix = this.CheckAttributePrefix(prefix, ns);
			}
			this.WriteStartAttributeUnchecked(prefix, localName, ns);
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x0017180D File Offset: 0x0017040D
		public override void WriteEndAttribute()
		{
			if (this._xstate == XmlState.WithinNmsp)
			{
				this.WriteEndNamespace();
				return;
			}
			this.WriteEndAttributeUnchecked();
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x00171833 File Offset: 0x00170433
		public override void WriteComment(string text)
		{
			this.WriteStartComment();
			this.WriteCommentString(text);
			this.WriteEndComment();
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x00171848 File Offset: 0x00170448
		public override void WriteProcessingInstruction(string target, string text)
		{
			this.WriteStartProcessingInstruction(target);
			this.WriteProcessingInstructionString(text);
			this.WriteEndProcessingInstruction();
		}

		// Token: 0x060032D9 RID: 13017 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteEntityRef(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteCharEntity(char ch)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteWhitespace(string ws)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x0017185E File Offset: 0x0017045E
		public override void WriteString(string text)
		{
			this.WriteString(text, false);
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteChars(char[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x00171868 File Offset: 0x00170468
		public override void WriteRaw(string data)
		{
			this.WriteString(data, true);
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x0017185E File Offset: 0x0017045E
		public override void WriteCData(string text)
		{
			this.WriteString(text, false);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override WriteState WriteState
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Close()
		{
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Flush()
		{
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override string LookupPrefix(string ns)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x060032E8 RID: 13032 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override string XmlLang
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x00171872 File Offset: 0x00170472
		public void StartTree(XPathNodeType rootType)
		{
			this.Writer = this._seqwrt.StartTree(rootType, this._nsmgr, this._runtime.NameTable);
			this._rootType = rootType;
			this._xstate = ((rootType == XPathNodeType.Attribute || rootType == XPathNodeType.Namespace) ? XmlState.EnumAttrs : XmlState.WithinContent);
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x001718B0 File Offset: 0x001704B0
		public void EndTree()
		{
			this._seqwrt.EndTree();
			this._xstate = XmlState.WithinSequence;
			this.Writer = null;
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x001718CC File Offset: 0x001704CC
		public void WriteStartElementUnchecked(string prefix, string localName, string ns)
		{
			if (this._nsmgr != null)
			{
				this._nsmgr.PushScope();
			}
			this.Writer.WriteStartElement(prefix, localName, ns);
			this._usedPrefixes.Clear();
			this._usedPrefixes[prefix] = ns;
			this._xstate = XmlState.EnumAttrs;
			this._depth++;
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x00171927 File Offset: 0x00170527
		public void WriteStartElementUnchecked(string localName)
		{
			this.WriteStartElementUnchecked(string.Empty, localName, string.Empty);
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x0017193A File Offset: 0x0017053A
		public void StartElementContentUnchecked()
		{
			if (this._cntNmsp != 0)
			{
				this.WriteCachedNamespaces();
			}
			this.Writer.StartElementContent();
			this._xstate = XmlState.WithinContent;
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x0017195C File Offset: 0x0017055C
		public void WriteEndElementUnchecked(string prefix, string localName, string ns)
		{
			this.Writer.WriteEndElement(prefix, localName, ns);
			this._xstate = XmlState.WithinContent;
			this._depth--;
			if (this._nsmgr != null)
			{
				this._nsmgr.PopScope();
			}
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x00171995 File Offset: 0x00170595
		public void WriteEndElementUnchecked(string localName)
		{
			this.WriteEndElementUnchecked(string.Empty, localName, string.Empty);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x001719A8 File Offset: 0x001705A8
		public void WriteStartAttributeUnchecked(string prefix, string localName, string ns)
		{
			this.Writer.WriteStartAttribute(prefix, localName, ns);
			this._xstate = XmlState.WithinAttr;
			this._depth++;
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x001719CD File Offset: 0x001705CD
		public void WriteStartAttributeUnchecked(string localName)
		{
			this.WriteStartAttributeUnchecked(string.Empty, localName, string.Empty);
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x001719E0 File Offset: 0x001705E0
		public void WriteEndAttributeUnchecked()
		{
			this.Writer.WriteEndAttribute();
			this._xstate = XmlState.EnumAttrs;
			this._depth--;
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x00171A04 File Offset: 0x00170604
		public void WriteNamespaceDeclarationUnchecked(string prefix, string ns)
		{
			if (this._depth == 0)
			{
				this.Writer.WriteNamespaceDeclaration(prefix, ns);
				return;
			}
			if (this._nsmgr == null)
			{
				if (ns.Length == 0 && prefix.Length == 0)
				{
					return;
				}
				this._nsmgr = new XmlNamespaceManager(this._runtime.NameTable);
				this._nsmgr.PushScope();
			}
			if (this._nsmgr.LookupNamespace(prefix) != ns)
			{
				this.AddNamespace(prefix, ns);
			}
			this._usedPrefixes[prefix] = ns;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x00171A8A File Offset: 0x0017068A
		public void WriteStringUnchecked(string text)
		{
			this.Writer.WriteString(text);
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x00171A98 File Offset: 0x00170698
		public void WriteRawUnchecked(string text)
		{
			this.Writer.WriteRaw(text);
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x00171AA6 File Offset: 0x001706A6
		public void WriteStartRoot()
		{
			if (this._xstate != XmlState.WithinSequence)
			{
				this.ThrowInvalidStateError(XPathNodeType.Root);
			}
			this.StartTree(XPathNodeType.Root);
			this._depth++;
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x00171ACC File Offset: 0x001706CC
		public void WriteEndRoot()
		{
			this._depth--;
			this.EndTree();
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x00171AE2 File Offset: 0x001706E2
		public void WriteStartElementLocalName(string localName)
		{
			this.WriteStartElement(string.Empty, localName, string.Empty);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00171AF5 File Offset: 0x001706F5
		public void WriteStartAttributeLocalName(string localName)
		{
			this.WriteStartAttribute(string.Empty, localName, string.Empty);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x00171B08 File Offset: 0x00170708
		public void WriteStartElementComputed(string tagName, int prefixMappingsIndex)
		{
			this.WriteStartComputed(XPathNodeType.Element, tagName, prefixMappingsIndex);
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x00171B13 File Offset: 0x00170713
		public void WriteStartElementComputed(string tagName, string ns)
		{
			this.WriteStartComputed(XPathNodeType.Element, tagName, ns);
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x00171B1E File Offset: 0x0017071E
		public void WriteStartElementComputed(XPathNavigator navigator)
		{
			this.WriteStartComputed(XPathNodeType.Element, navigator);
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x00171B28 File Offset: 0x00170728
		public void WriteStartElementComputed(XmlQualifiedName name)
		{
			this.WriteStartComputed(XPathNodeType.Element, name);
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x00171B32 File Offset: 0x00170732
		public void WriteStartAttributeComputed(string tagName, int prefixMappingsIndex)
		{
			this.WriteStartComputed(XPathNodeType.Attribute, tagName, prefixMappingsIndex);
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x00171B3D File Offset: 0x0017073D
		public void WriteStartAttributeComputed(string tagName, string ns)
		{
			this.WriteStartComputed(XPathNodeType.Attribute, tagName, ns);
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x00171B48 File Offset: 0x00170748
		public void WriteStartAttributeComputed(XPathNavigator navigator)
		{
			this.WriteStartComputed(XPathNodeType.Attribute, navigator);
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x00171B52 File Offset: 0x00170752
		public void WriteStartAttributeComputed(XmlQualifiedName name)
		{
			this.WriteStartComputed(XPathNodeType.Attribute, name);
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x00171B5C File Offset: 0x0017075C
		public void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.ConstructInEnumAttrs(XPathNodeType.Namespace);
			if (this._nsmgr == null)
			{
				this.WriteNamespaceDeclarationUnchecked(prefix, ns);
			}
			else
			{
				string text = this._nsmgr.LookupNamespace(prefix);
				if (ns != text)
				{
					if (text != null && this._usedPrefixes.ContainsKey(prefix))
					{
						throw new XslTransformException(SR.XmlIl_NmspConflict, new string[]
						{
							(prefix.Length == 0) ? "" : ":",
							prefix,
							ns,
							text
						});
					}
					this.AddNamespace(prefix, ns);
				}
			}
			if (this._depth == 0)
			{
				this.EndTree();
			}
			this._usedPrefixes[prefix] = ns;
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x00171C00 File Offset: 0x00170800
		public void WriteStartNamespace(string prefix)
		{
			this.ConstructInEnumAttrs(XPathNodeType.Namespace);
			this._piTarget = prefix;
			this._nodeText.Clear();
			this._xstate = XmlState.WithinNmsp;
			this._depth++;
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x00171C30 File Offset: 0x00170830
		public void WriteNamespaceString(string text)
		{
			this._nodeText.ConcatNoDelimiter(text);
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x00171C3E File Offset: 0x0017083E
		public void WriteEndNamespace()
		{
			this._xstate = XmlState.EnumAttrs;
			this._depth--;
			this.WriteNamespaceDeclaration(this._piTarget, this._nodeText.GetResult());
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x00171C7A File Offset: 0x0017087A
		public void WriteStartComment()
		{
			this.ConstructWithinContent(XPathNodeType.Comment);
			this._nodeText.Clear();
			this._xstate = XmlState.WithinComment;
			this._depth++;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x00171C30 File Offset: 0x00170830
		public void WriteCommentString(string text)
		{
			this._nodeText.ConcatNoDelimiter(text);
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x00171CA3 File Offset: 0x001708A3
		public void WriteEndComment()
		{
			this.Writer.WriteComment(this._nodeText.GetResult());
			this._xstate = XmlState.WithinContent;
			this._depth--;
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x00171CE0 File Offset: 0x001708E0
		public void WriteStartProcessingInstruction(string target)
		{
			this.ConstructWithinContent(XPathNodeType.ProcessingInstruction);
			ValidateNames.ValidateNameThrow("", target, "", XPathNodeType.ProcessingInstruction, ValidateNames.Flags.AllExceptPrefixMapping);
			this._piTarget = target;
			this._nodeText.Clear();
			this._xstate = XmlState.WithinPI;
			this._depth++;
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x00171C30 File Offset: 0x00170830
		public void WriteProcessingInstructionString(string text)
		{
			this._nodeText.ConcatNoDelimiter(text);
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x00171D30 File Offset: 0x00170930
		public void WriteEndProcessingInstruction()
		{
			this.Writer.WriteProcessingInstruction(this._piTarget, this._nodeText.GetResult());
			this._xstate = XmlState.WithinContent;
			this._depth--;
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x00171D7C File Offset: 0x0017097C
		public void WriteItem(XPathItem item)
		{
			if (!item.IsNode)
			{
				this._seqwrt.WriteItem(item);
				return;
			}
			XPathNavigator xpathNavigator = (XPathNavigator)item;
			if (this._xstate == XmlState.WithinSequence)
			{
				this._seqwrt.WriteItem(xpathNavigator);
				return;
			}
			this.CopyNode(xpathNavigator);
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x00171DC4 File Offset: 0x001709C4
		public void XsltCopyOf(XPathNavigator navigator)
		{
			RtfNavigator rtfNavigator = navigator as RtfNavigator;
			if (rtfNavigator != null)
			{
				rtfNavigator.CopyToWriter(this);
				return;
			}
			if (navigator.NodeType == XPathNodeType.Root)
			{
				if (navigator.MoveToFirstChild())
				{
					do
					{
						this.CopyNode(navigator);
					}
					while (navigator.MoveToNext());
					navigator.MoveToParent();
					return;
				}
			}
			else
			{
				this.CopyNode(navigator);
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x00171E11 File Offset: 0x00170A11
		public bool StartCopy(XPathNavigator navigator)
		{
			if (navigator.NodeType == XPathNodeType.Root)
			{
				return true;
			}
			if (this.StartCopy(navigator, true))
			{
				this.CopyNamespaces(navigator, XPathNamespaceScope.ExcludeXml);
				return true;
			}
			return false;
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x00171E32 File Offset: 0x00170A32
		public void EndCopy(XPathNavigator navigator)
		{
			if (navigator.NodeType == XPathNodeType.Element)
			{
				this.WriteEndElement();
			}
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x00171E43 File Offset: 0x00170A43
		private void AddNamespace(string prefix, string ns)
		{
			this._nsmgr.AddNamespace(prefix, ns);
			this._cntNmsp++;
			this._usedPrefixes[prefix] = ns;
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x00171E70 File Offset: 0x00170A70
		private void WriteString(string text, bool disableOutputEscaping)
		{
			switch (this._xstate)
			{
			case XmlState.WithinSequence:
				this.StartTree(XPathNodeType.Text);
				break;
			case XmlState.EnumAttrs:
				this.StartElementContentUnchecked();
				break;
			case XmlState.WithinContent:
				break;
			case XmlState.WithinAttr:
				this.WriteStringUnchecked(text);
				goto IL_71;
			case XmlState.WithinNmsp:
				this.WriteNamespaceString(text);
				goto IL_71;
			case XmlState.WithinComment:
				this.WriteCommentString(text);
				goto IL_71;
			case XmlState.WithinPI:
				this.WriteProcessingInstructionString(text);
				goto IL_71;
			default:
				goto IL_71;
			}
			if (disableOutputEscaping)
			{
				this.WriteRawUnchecked(text);
			}
			else
			{
				this.WriteStringUnchecked(text);
			}
			IL_71:
			if (this._depth == 0)
			{
				this.EndTree();
			}
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x00171EFC File Offset: 0x00170AFC
		private void CopyNode(XPathNavigator navigator)
		{
			int depth = this._depth;
			for (;;)
			{
				IL_07:
				if (this.StartCopy(navigator, this._depth == depth))
				{
					XPathNodeType nodeType = navigator.NodeType;
					if (navigator.MoveToFirstAttribute())
					{
						do
						{
							this.StartCopy(navigator, false);
						}
						while (navigator.MoveToNextAttribute());
						navigator.MoveToParent();
					}
					this.CopyNamespaces(navigator, (this._depth - 1 == depth) ? XPathNamespaceScope.ExcludeXml : XPathNamespaceScope.Local);
					this.StartElementContentUnchecked();
					if (navigator.MoveToFirstChild())
					{
						continue;
					}
					this.EndCopy(navigator, this._depth - 1 == depth);
				}
				while (this._depth != depth)
				{
					if (navigator.MoveToNext())
					{
						goto IL_07;
					}
					navigator.MoveToParent();
					this.EndCopy(navigator, this._depth - 1 == depth);
				}
				break;
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00171FB0 File Offset: 0x00170BB0
		private bool StartCopy(XPathNavigator navigator, bool callChk)
		{
			bool result = false;
			switch (navigator.NodeType)
			{
			case XPathNodeType.Root:
				this.ThrowInvalidStateError(XPathNodeType.Root);
				break;
			case XPathNodeType.Element:
				if (callChk)
				{
					this.WriteStartElement(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
				}
				else
				{
					this.WriteStartElementUnchecked(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
				}
				result = true;
				break;
			case XPathNodeType.Attribute:
				if (callChk)
				{
					this.WriteStartAttribute(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
				}
				else
				{
					this.WriteStartAttributeUnchecked(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
				}
				this.WriteString(navigator.Value);
				if (callChk)
				{
					this.WriteEndAttribute();
				}
				else
				{
					this.WriteEndAttributeUnchecked();
				}
				break;
			case XPathNodeType.Namespace:
				if (callChk)
				{
					XmlAttributeCache xmlAttributeCache = this.Writer as XmlAttributeCache;
					if (xmlAttributeCache != null && xmlAttributeCache.Count != 0)
					{
						throw new XslTransformException(SR.XmlIl_NmspAfterAttr, new string[]
						{
							string.Empty
						});
					}
					this.WriteNamespaceDeclaration(navigator.LocalName, navigator.Value);
				}
				else
				{
					this.WriteNamespaceDeclarationUnchecked(navigator.LocalName, navigator.Value);
				}
				break;
			case XPathNodeType.Text:
			case XPathNodeType.SignificantWhitespace:
			case XPathNodeType.Whitespace:
				if (callChk)
				{
					this.WriteString(navigator.Value, false);
				}
				else
				{
					this.WriteStringUnchecked(navigator.Value);
				}
				break;
			case XPathNodeType.ProcessingInstruction:
				this.WriteStartProcessingInstruction(navigator.LocalName);
				this.WriteProcessingInstructionString(navigator.Value);
				this.WriteEndProcessingInstruction();
				break;
			case XPathNodeType.Comment:
				this.WriteStartComment();
				this.WriteCommentString(navigator.Value);
				this.WriteEndComment();
				break;
			}
			return result;
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00172148 File Offset: 0x00170D48
		private void EndCopy(XPathNavigator navigator, bool callChk)
		{
			if (callChk)
			{
				this.WriteEndElement();
				return;
			}
			this.WriteEndElementUnchecked(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x0017216C File Offset: 0x00170D6C
		private void CopyNamespaces(XPathNavigator navigator, XPathNamespaceScope nsScope)
		{
			if (navigator.NamespaceURI.Length == 0)
			{
				this.WriteNamespaceDeclarationUnchecked(string.Empty, string.Empty);
			}
			if (navigator.MoveToFirstNamespace(nsScope))
			{
				this.CopyNamespacesHelper(navigator, nsScope);
				navigator.MoveToParent();
			}
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x001721A4 File Offset: 0x00170DA4
		private void CopyNamespacesHelper(XPathNavigator navigator, XPathNamespaceScope nsScope)
		{
			string localName = navigator.LocalName;
			string value = navigator.Value;
			if (navigator.MoveToNextNamespace(nsScope))
			{
				this.CopyNamespacesHelper(navigator, nsScope);
			}
			this.WriteNamespaceDeclarationUnchecked(localName, value);
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x001721D8 File Offset: 0x00170DD8
		private void ConstructWithinContent(XPathNodeType rootType)
		{
			switch (this._xstate)
			{
			case XmlState.WithinSequence:
				this.StartTree(rootType);
				this._xstate = XmlState.WithinContent;
				return;
			case XmlState.EnumAttrs:
				this.StartElementContentUnchecked();
				return;
			case XmlState.WithinContent:
				break;
			default:
				this.ThrowInvalidStateError(rootType);
				break;
			}
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x00172220 File Offset: 0x00170E20
		private void ConstructInEnumAttrs(XPathNodeType rootType)
		{
			XmlState xstate = this._xstate;
			if (xstate != XmlState.WithinSequence)
			{
				if (xstate != XmlState.EnumAttrs)
				{
					this.ThrowInvalidStateError(rootType);
				}
				return;
			}
			this.StartTree(rootType);
			this._xstate = XmlState.EnumAttrs;
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00172254 File Offset: 0x00170E54
		private void WriteCachedNamespaces()
		{
			while (this._cntNmsp != 0)
			{
				this._cntNmsp--;
				string prefix;
				string ns;
				this._nsmgr.GetNamespaceDeclaration(this._cntNmsp, out prefix, out ns);
				this.Writer.WriteNamespaceDeclaration(prefix, ns);
			}
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x0017229C File Offset: 0x00170E9C
		private XPathNodeType XmlStateToNodeType(XmlState xstate)
		{
			switch (xstate)
			{
			case XmlState.EnumAttrs:
				return XPathNodeType.Element;
			case XmlState.WithinContent:
				return XPathNodeType.Element;
			case XmlState.WithinAttr:
				return XPathNodeType.Attribute;
			case XmlState.WithinComment:
				return XPathNodeType.Comment;
			case XmlState.WithinPI:
				return XPathNodeType.ProcessingInstruction;
			}
			return XPathNodeType.Element;
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x001722CC File Offset: 0x00170ECC
		private string CheckAttributePrefix(string prefix, string ns)
		{
			if (this._nsmgr == null)
			{
				this.WriteNamespaceDeclarationUnchecked(prefix, ns);
			}
			else
			{
				for (;;)
				{
					string text = this._nsmgr.LookupNamespace(prefix);
					if (!(text != ns))
					{
						return prefix;
					}
					if (text == null)
					{
						break;
					}
					prefix = this.RemapPrefix(prefix, ns, false);
				}
				this.AddNamespace(prefix, ns);
			}
			return prefix;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x0017231C File Offset: 0x00170F1C
		private string RemapPrefix(string prefix, string ns, bool isElemPrefix)
		{
			if (this._conflictPrefixes == null)
			{
				this._conflictPrefixes = new Dictionary<string, string>(16);
			}
			if (this._nsmgr == null)
			{
				this._nsmgr = new XmlNamespaceManager(this._runtime.NameTable);
				this._nsmgr.PushScope();
			}
			string text = this._nsmgr.LookupPrefix(ns);
			if ((text == null || (!isElemPrefix && text.Length == 0)) && (!this._conflictPrefixes.TryGetValue(ns, out text) || !(text != prefix) || (!isElemPrefix && text.Length == 0)))
			{
				string str = "xp_";
				int prefixIndex = this._prefixIndex;
				this._prefixIndex = prefixIndex + 1;
				text = str + prefixIndex.ToString(CultureInfo.InvariantCulture);
			}
			this._conflictPrefixes[ns] = text;
			return text;
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x001723DC File Offset: 0x00170FDC
		private void WriteStartComputed(XPathNodeType nodeType, string tagName, int prefixMappingsIndex)
		{
			string prefix;
			string localName;
			string ns;
			this._runtime.ParseTagName(tagName, prefixMappingsIndex, out prefix, out localName, out ns);
			prefix = this.EnsureValidName(prefix, localName, ns, nodeType);
			if (nodeType == XPathNodeType.Element)
			{
				this.WriteStartElement(prefix, localName, ns);
				return;
			}
			this.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00172420 File Offset: 0x00171020
		private void WriteStartComputed(XPathNodeType nodeType, string tagName, string ns)
		{
			string prefix;
			string localName;
			ValidateNames.ParseQNameThrow(tagName, out prefix, out localName);
			prefix = this.EnsureValidName(prefix, localName, ns, nodeType);
			if (nodeType == XPathNodeType.Element)
			{
				this.WriteStartElement(prefix, localName, ns);
				return;
			}
			this.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x0017245C File Offset: 0x0017105C
		private void WriteStartComputed(XPathNodeType nodeType, XPathNavigator navigator)
		{
			string prefix = navigator.Prefix;
			string localName = navigator.LocalName;
			string namespaceURI = navigator.NamespaceURI;
			if (navigator.NodeType != nodeType)
			{
				prefix = this.EnsureValidName(prefix, localName, namespaceURI, nodeType);
			}
			if (nodeType == XPathNodeType.Element)
			{
				this.WriteStartElement(prefix, localName, namespaceURI);
				return;
			}
			this.WriteStartAttribute(prefix, localName, namespaceURI);
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x001724AC File Offset: 0x001710AC
		private void WriteStartComputed(XPathNodeType nodeType, XmlQualifiedName name)
		{
			string prefix = (name.Namespace.Length != 0) ? this.RemapPrefix(string.Empty, name.Namespace, nodeType == XPathNodeType.Element) : string.Empty;
			prefix = this.EnsureValidName(prefix, name.Name, name.Namespace, nodeType);
			if (nodeType == XPathNodeType.Element)
			{
				this.WriteStartElement(prefix, name.Name, name.Namespace);
				return;
			}
			this.WriteStartAttribute(prefix, name.Name, name.Namespace);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x00172523 File Offset: 0x00171123
		private string EnsureValidName(string prefix, string localName, string ns, XPathNodeType nodeType)
		{
			if (!ValidateNames.ValidateName(prefix, localName, ns, nodeType, ValidateNames.Flags.AllExceptNCNames))
			{
				prefix = ((ns.Length != 0) ? this.RemapPrefix(string.Empty, ns, nodeType == XPathNodeType.Element) : string.Empty);
				ValidateNames.ValidateNameThrow(prefix, localName, ns, nodeType, ValidateNames.Flags.AllExceptNCNames);
			}
			return prefix;
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x00172560 File Offset: 0x00171160
		private void PushElementNames(string prefix, string localName, string ns)
		{
			if (this._stkNames == null)
			{
				this._stkNames = new Stack<string>(15);
			}
			this._stkNames.Push(prefix);
			this._stkNames.Push(localName);
			this._stkNames.Push(ns);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x0017259B File Offset: 0x0017119B
		private void PopElementNames(out string prefix, out string localName, out string ns)
		{
			ns = this._stkNames.Pop();
			localName = this._stkNames.Pop();
			prefix = this._stkNames.Pop();
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x001725C4 File Offset: 0x001711C4
		private void ThrowInvalidStateError(XPathNodeType constructorType)
		{
			switch (constructorType)
			{
			case XPathNodeType.Root:
			case XPathNodeType.Element:
			case XPathNodeType.Text:
			case XPathNodeType.ProcessingInstruction:
			case XPathNodeType.Comment:
				break;
			case XPathNodeType.Attribute:
			case XPathNodeType.Namespace:
				if (this._depth == 1)
				{
					throw new XslTransformException(SR.XmlIl_BadXmlState, new string[]
					{
						constructorType.ToString(),
						this._rootType.ToString()
					});
				}
				if (this._xstate == XmlState.WithinContent)
				{
					throw new XslTransformException(SR.XmlIl_BadXmlStateAttr, new string[]
					{
						string.Empty
					});
				}
				break;
			case XPathNodeType.SignificantWhitespace:
			case XPathNodeType.Whitespace:
				goto IL_D0;
			default:
				goto IL_D0;
			}
			throw new XslTransformException(SR.XmlIl_BadXmlState, new string[]
			{
				constructorType.ToString(),
				this.XmlStateToNodeType(this._xstate).ToString()
			});
			IL_D0:
			throw new XslTransformException(SR.XmlIl_BadXmlState, new string[]
			{
				"Unknown",
				this.XmlStateToNodeType(this._xstate).ToString()
			});
		}

		// Token: 0x04001CD7 RID: 7383
		private XmlRawWriter _xwrt;

		// Token: 0x04001CD8 RID: 7384
		private readonly XmlQueryRuntime _runtime;

		// Token: 0x04001CD9 RID: 7385
		private XmlAttributeCache _attrCache;

		// Token: 0x04001CDA RID: 7386
		private int _depth;

		// Token: 0x04001CDB RID: 7387
		private XmlState _xstate;

		// Token: 0x04001CDC RID: 7388
		private readonly XmlSequenceWriter _seqwrt;

		// Token: 0x04001CDD RID: 7389
		private XmlNamespaceManager _nsmgr;

		// Token: 0x04001CDE RID: 7390
		private int _cntNmsp;

		// Token: 0x04001CDF RID: 7391
		private Dictionary<string, string> _conflictPrefixes;

		// Token: 0x04001CE0 RID: 7392
		private int _prefixIndex;

		// Token: 0x04001CE1 RID: 7393
		private string _piTarget;

		// Token: 0x04001CE2 RID: 7394
		private StringConcat _nodeText;

		// Token: 0x04001CE3 RID: 7395
		private Stack<string> _stkNames;

		// Token: 0x04001CE4 RID: 7396
		private XPathNodeType _rootType;

		// Token: 0x04001CE5 RID: 7397
		private readonly Dictionary<string, string> _usedPrefixes = new Dictionary<string, string>();
	}
}
