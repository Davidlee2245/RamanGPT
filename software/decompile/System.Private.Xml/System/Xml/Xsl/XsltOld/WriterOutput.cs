using System;
using System.Collections;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A6 RID: 1190
	internal sealed class WriterOutput : IRecordOutput
	{
		// Token: 0x06003061 RID: 12385 RVA: 0x00167D95 File Offset: 0x00166995
		internal WriterOutput(Processor processor, XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this._writer = writer;
			this._processor = processor;
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x00167DBC File Offset: 0x001669BC
		public Processor.OutputResult RecordDone(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			switch (mainNode.NodeType)
			{
			case XmlNodeType.Element:
				this._writer.WriteStartElement(mainNode.Prefix, mainNode.LocalName, mainNode.NamespaceURI);
				this.WriteAttributes(record.AttributeList, record.AttributeCount);
				if (mainNode.IsEmptyTag)
				{
					this._writer.WriteEndElement();
				}
				break;
			case XmlNodeType.Text:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this._writer.WriteString(mainNode.Value);
				break;
			case XmlNodeType.CDATA:
				this._writer.WriteCData(mainNode.Value);
				break;
			case XmlNodeType.EntityReference:
				this._writer.WriteEntityRef(mainNode.LocalName);
				break;
			case XmlNodeType.ProcessingInstruction:
				this._writer.WriteProcessingInstruction(mainNode.LocalName, mainNode.Value);
				break;
			case XmlNodeType.Comment:
				this._writer.WriteComment(mainNode.Value);
				break;
			case XmlNodeType.DocumentType:
				this._writer.WriteRaw(mainNode.Value);
				break;
			case XmlNodeType.EndElement:
				this._writer.WriteFullEndElement();
				break;
			}
			record.Reset();
			return Processor.OutputResult.Continue;
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x00167EFA File Offset: 0x00166AFA
		public void TheEnd()
		{
			this._writer.Flush();
			this._writer = null;
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x00167F10 File Offset: 0x00166B10
		private void WriteAttributes(ArrayList list, int count)
		{
			for (int i = 0; i < count; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)list[i];
				this._writer.WriteAttributeString(builderInfo.Prefix, builderInfo.LocalName, builderInfo.NamespaceURI, builderInfo.Value);
			}
		}

		// Token: 0x04001ADB RID: 6875
		private XmlWriter _writer;

		// Token: 0x04001ADC RID: 6876
		private readonly Processor _processor;
	}
}
