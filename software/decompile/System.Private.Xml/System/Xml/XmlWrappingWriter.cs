using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x0200020E RID: 526
	internal class XmlWrappingWriter : XmlWriter
	{
		// Token: 0x06001609 RID: 5641 RVA: 0x000D9C4A File Offset: 0x000D884A
		internal XmlWrappingWriter(XmlWriter baseWriter)
		{
			this.writer = baseWriter;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x000D9C59 File Offset: 0x000D8859
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.writer.Settings;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000D9C66 File Offset: 0x000D8866
		public override WriteState WriteState
		{
			get
			{
				return this.writer.WriteState;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x000D9C73 File Offset: 0x000D8873
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.writer.XmlSpace;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x000D9C80 File Offset: 0x000D8880
		public override string XmlLang
		{
			get
			{
				return this.writer.XmlLang;
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x000D9C8D File Offset: 0x000D888D
		public override void WriteStartDocument()
		{
			this.writer.WriteStartDocument();
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000D9C9A File Offset: 0x000D889A
		public override void WriteStartDocument(bool standalone)
		{
			this.writer.WriteStartDocument(standalone);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000D9CA8 File Offset: 0x000D88A8
		public override void WriteEndDocument()
		{
			this.writer.WriteEndDocument();
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000D9CB5 File Offset: 0x000D88B5
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.writer.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x000D9CC7 File Offset: 0x000D88C7
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000D9CD7 File Offset: 0x000D88D7
		public override void WriteEndElement()
		{
			this.writer.WriteEndElement();
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x000D9CE4 File Offset: 0x000D88E4
		public override void WriteFullEndElement()
		{
			this.writer.WriteFullEndElement();
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x000D9CF1 File Offset: 0x000D88F1
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.writer.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000D9D01 File Offset: 0x000D8901
		public override void WriteEndAttribute()
		{
			this.writer.WriteEndAttribute();
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000D9D0E File Offset: 0x000D890E
		public override void WriteCData(string text)
		{
			this.writer.WriteCData(text);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000D9D1C File Offset: 0x000D891C
		public override void WriteComment(string text)
		{
			this.writer.WriteComment(text);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000D9D2A File Offset: 0x000D892A
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.writer.WriteProcessingInstruction(name, text);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000D9D39 File Offset: 0x000D8939
		public override void WriteEntityRef(string name)
		{
			this.writer.WriteEntityRef(name);
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000D9D47 File Offset: 0x000D8947
		public override void WriteCharEntity(char ch)
		{
			this.writer.WriteCharEntity(ch);
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000D9D55 File Offset: 0x000D8955
		public override void WriteWhitespace(string ws)
		{
			this.writer.WriteWhitespace(ws);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000D9D63 File Offset: 0x000D8963
		public override void WriteString(string text)
		{
			this.writer.WriteString(text);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x000A66E0 File Offset: 0x000A52E0
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.writer.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x000D9D71 File Offset: 0x000D8971
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.writer.WriteChars(buffer, index, count);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000D9D81 File Offset: 0x000D8981
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.writer.WriteRaw(buffer, index, count);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000D9D91 File Offset: 0x000D8991
		public override void WriteRaw(string data)
		{
			this.writer.WriteRaw(data);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000D9D9F File Offset: 0x000D899F
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.writer.WriteBase64(buffer, index, count);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000D9DAF File Offset: 0x000D89AF
		public override void Close()
		{
			this.writer.Close();
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000D9DBC File Offset: 0x000D89BC
		public override void Flush()
		{
			this.writer.Flush();
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000D9DC9 File Offset: 0x000D89C9
		public override string LookupPrefix(string ns)
		{
			return this.writer.LookupPrefix(ns);
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x000D9DD7 File Offset: 0x000D89D7
		public override void WriteValue(object value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x000D9DE5 File Offset: 0x000D89E5
		public override void WriteValue(string value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000D9DF3 File Offset: 0x000D89F3
		public override void WriteValue(bool value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x000D9E01 File Offset: 0x000D8A01
		public override void WriteValue(DateTime value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x000D9E0F File Offset: 0x000D8A0F
		public override void WriteValue(DateTimeOffset value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000D9E1D File Offset: 0x000D8A1D
		public override void WriteValue(double value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x000D9E2B File Offset: 0x000D8A2B
		public override void WriteValue(float value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x000D9E39 File Offset: 0x000D8A39
		public override void WriteValue(decimal value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x000D9E47 File Offset: 0x000D8A47
		public override void WriteValue(int value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x000D9E55 File Offset: 0x000D8A55
		public override void WriteValue(long value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x000D9E63 File Offset: 0x000D8A63
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.writer).Dispose();
			}
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000D9E73 File Offset: 0x000D8A73
		public override Task WriteStartDocumentAsync()
		{
			return this.writer.WriteStartDocumentAsync();
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x000D9E80 File Offset: 0x000D8A80
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			return this.writer.WriteStartDocumentAsync(standalone);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x000D9E8E File Offset: 0x000D8A8E
		public override Task WriteEndDocumentAsync()
		{
			return this.writer.WriteEndDocumentAsync();
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x000D9E9B File Offset: 0x000D8A9B
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return this.writer.WriteDocTypeAsync(name, pubid, sysid, subset);
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x000D9EAD File Offset: 0x000D8AAD
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartElementAsync(prefix, localName, ns);
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000D9EBD File Offset: 0x000D8ABD
		public override Task WriteEndElementAsync()
		{
			return this.writer.WriteEndElementAsync();
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x000D9ECA File Offset: 0x000D8ACA
		public override Task WriteFullEndElementAsync()
		{
			return this.writer.WriteFullEndElementAsync();
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x000D9ED7 File Offset: 0x000D8AD7
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartAttributeAsync(prefix, localName, ns);
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x000D9EE7 File Offset: 0x000D8AE7
		protected internal override Task WriteEndAttributeAsync()
		{
			return this.writer.WriteEndAttributeAsync();
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000D9EF4 File Offset: 0x000D8AF4
		public override Task WriteCDataAsync(string text)
		{
			return this.writer.WriteCDataAsync(text);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000D9F02 File Offset: 0x000D8B02
		public override Task WriteCommentAsync(string text)
		{
			return this.writer.WriteCommentAsync(text);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000D9F10 File Offset: 0x000D8B10
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			return this.writer.WriteProcessingInstructionAsync(name, text);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x000D9F1F File Offset: 0x000D8B1F
		public override Task WriteEntityRefAsync(string name)
		{
			return this.writer.WriteEntityRefAsync(name);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000D9F2D File Offset: 0x000D8B2D
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.writer.WriteCharEntityAsync(ch);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x000D9F3B File Offset: 0x000D8B3B
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.writer.WriteWhitespaceAsync(ws);
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000D9F49 File Offset: 0x000D8B49
		public override Task WriteStringAsync(string text)
		{
			return this.writer.WriteStringAsync(text);
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000A6E80 File Offset: 0x000A5A80
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.writer.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000D9F57 File Offset: 0x000D8B57
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000D9F67 File Offset: 0x000D8B67
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteRawAsync(buffer, index, count);
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x000D9F77 File Offset: 0x000D8B77
		public override Task WriteRawAsync(string data)
		{
			return this.writer.WriteRawAsync(data);
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000D9F85 File Offset: 0x000D8B85
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			return this.writer.WriteBase64Async(buffer, index, count);
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x000D9F95 File Offset: 0x000D8B95
		public override Task FlushAsync()
		{
			return this.writer.FlushAsync();
		}

		// Token: 0x04000BC5 RID: 3013
		protected XmlWriter writer;
	}
}
