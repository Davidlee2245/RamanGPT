using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200047B RID: 1147
	internal sealed class NavigatorOutput : IRecordOutput
	{
		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x00160908 File Offset: 0x0015F508
		internal XPathNavigator Navigator
		{
			get
			{
				return ((IXPathNavigable)this._doc).CreateNavigator();
			}
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x00160915 File Offset: 0x0015F515
		internal NavigatorOutput(string baseUri)
		{
			this._doc = new XPathDocument();
			this._wr = this._doc.LoadFromWriter(XPathDocument.LoadFlags.AtomizeNames, baseUri);
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x0016093C File Offset: 0x0015F53C
		public Processor.OutputResult RecordDone(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			this._documentIndex++;
			switch (mainNode.NodeType)
			{
			case XmlNodeType.Element:
				this._wr.WriteStartElement(mainNode.Prefix, mainNode.LocalName, mainNode.NamespaceURI);
				for (int i = 0; i < record.AttributeCount; i++)
				{
					this._documentIndex++;
					BuilderInfo builderInfo = (BuilderInfo)record.AttributeList[i];
					if (builderInfo.NamespaceURI == "http://www.w3.org/2000/xmlns/")
					{
						if (builderInfo.Prefix.Length == 0)
						{
							this._wr.WriteNamespaceDeclaration(string.Empty, builderInfo.Value);
						}
						else
						{
							this._wr.WriteNamespaceDeclaration(builderInfo.LocalName, builderInfo.Value);
						}
					}
					else
					{
						this._wr.WriteAttributeString(builderInfo.Prefix, builderInfo.LocalName, builderInfo.NamespaceURI, builderInfo.Value);
					}
				}
				this._wr.StartElementContent();
				if (mainNode.IsEmptyTag)
				{
					this._wr.WriteEndElement(mainNode.Prefix, mainNode.LocalName, mainNode.NamespaceURI);
				}
				break;
			case XmlNodeType.Text:
				this._wr.WriteString(mainNode.Value);
				break;
			case XmlNodeType.ProcessingInstruction:
				this._wr.WriteProcessingInstruction(mainNode.LocalName, mainNode.Value);
				break;
			case XmlNodeType.Comment:
				this._wr.WriteComment(mainNode.Value);
				break;
			case XmlNodeType.SignificantWhitespace:
				this._wr.WriteString(mainNode.Value);
				break;
			case XmlNodeType.EndElement:
				this._wr.WriteEndElement(mainNode.Prefix, mainNode.LocalName, mainNode.NamespaceURI);
				break;
			}
			record.Reset();
			return Processor.OutputResult.Continue;
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x00160B20 File Offset: 0x0015F720
		public void TheEnd()
		{
			this._wr.Close();
		}

		// Token: 0x040019F5 RID: 6645
		private readonly XPathDocument _doc;

		// Token: 0x040019F6 RID: 6646
		private int _documentIndex;

		// Token: 0x040019F7 RID: 6647
		private readonly XmlRawWriter _wr;
	}
}
