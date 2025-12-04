using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000D1 RID: 209
	internal class XmlUtf8RawTextWriterIndent : XmlUtf8RawTextWriter
	{
		// Token: 0x06000ABA RID: 2746 RVA: 0x00098EFE File Offset: 0x00097AFE
		public XmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00098F10 File Offset: 0x00097B10
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings settings = base.Settings;
				settings.ReadOnly = false;
				settings.Indent = true;
				settings.IndentChars = this._indentChars;
				settings.NewLineOnAttributes = this._newLineOnAttributes;
				settings.ReadOnly = true;
				return settings;
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00098F52 File Offset: 0x00097B52
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00098F7C File Offset: 0x00097B7C
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			this._indentLevel++;
			this._mixedContentStack.PushBit(this._mixedContent);
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00098FCD File Offset: 0x00097BCD
		internal override void StartElementContent()
		{
			if (this._indentLevel == 1 && this._conformanceLevel == ConformanceLevel.Document)
			{
				this._mixedContent = false;
			}
			else
			{
				this._mixedContent = this._mixedContentStack.PeekBit();
			}
			base.StartElementContent();
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00099001 File Offset: 0x00097C01
		internal override void OnRootElement(ConformanceLevel currentConformanceLevel)
		{
			this._conformanceLevel = currentConformanceLevel;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0009900C File Offset: 0x00097C0C
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this._indentLevel--;
			if (!this._mixedContent && this._contentPos != this._bufPos && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			this._mixedContent = this._mixedContentStack.PopBit();
			base.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0009906C File Offset: 0x00097C6C
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this._indentLevel--;
			if (!this._mixedContent && this._contentPos != this._bufPos && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			this._mixedContent = this._mixedContentStack.PopBit();
			base.WriteFullEndElement(prefix, localName, ns);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000990CB File Offset: 0x00097CCB
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this._newLineOnAttributes)
			{
				this.WriteIndent();
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000990E4 File Offset: 0x00097CE4
		public override void WriteCData(string text)
		{
			this._mixedContent = true;
			base.WriteCData(text);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000990F4 File Offset: 0x00097CF4
		public override void WriteComment(string text)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteComment(text);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00099119 File Offset: 0x00097D19
		public override void WriteProcessingInstruction(string target, string text)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteProcessingInstruction(target, text);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0009913F File Offset: 0x00097D3F
		public override void WriteEntityRef(string name)
		{
			this._mixedContent = true;
			base.WriteEntityRef(name);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0009914F File Offset: 0x00097D4F
		public override void WriteCharEntity(char ch)
		{
			this._mixedContent = true;
			base.WriteCharEntity(ch);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0009915F File Offset: 0x00097D5F
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this._mixedContent = true;
			base.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00099170 File Offset: 0x00097D70
		public override void WriteWhitespace(string ws)
		{
			this._mixedContent = true;
			base.WriteWhitespace(ws);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00099180 File Offset: 0x00097D80
		public override void WriteString(string text)
		{
			this._mixedContent = true;
			base.WriteString(text);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00099190 File Offset: 0x00097D90
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteChars(buffer, index, count);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000991A2 File Offset: 0x00097DA2
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000991B4 File Offset: 0x00097DB4
		public override void WriteRaw(string data)
		{
			this._mixedContent = true;
			base.WriteRaw(data);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000991C4 File Offset: 0x00097DC4
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000991D8 File Offset: 0x00097DD8
		private void Init(XmlWriterSettings settings)
		{
			this._indentLevel = 0;
			this._indentChars = settings.IndentChars;
			this._newLineOnAttributes = settings.NewLineOnAttributes;
			this._mixedContentStack = new BitStack();
			if (this._checkCharacters)
			{
				if (this._newLineOnAttributes)
				{
					base.ValidateContentChars(this._indentChars, "IndentChars", true);
					base.ValidateContentChars(this._newLineChars, "NewLineChars", true);
					return;
				}
				base.ValidateContentChars(this._indentChars, "IndentChars", false);
				if (this._newLineHandling != NewLineHandling.Replace)
				{
					base.ValidateContentChars(this._newLineChars, "NewLineChars", false);
				}
			}
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00099270 File Offset: 0x00097E70
		private void WriteIndent()
		{
			base.RawText(this._newLineChars);
			for (int i = this._indentLevel; i > 0; i--)
			{
				base.RawText(this._indentChars);
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x000992A8 File Offset: 0x00097EA8
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			XmlUtf8RawTextWriterIndent.<WriteDocTypeAsync>d__30 <WriteDocTypeAsync>d__;
			<WriteDocTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteDocTypeAsync>d__.<>4__this = this;
			<WriteDocTypeAsync>d__.name = name;
			<WriteDocTypeAsync>d__.pubid = pubid;
			<WriteDocTypeAsync>d__.sysid = sysid;
			<WriteDocTypeAsync>d__.subset = subset;
			<WriteDocTypeAsync>d__.<>1__state = -1;
			<WriteDocTypeAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteDocTypeAsync>d__30>(ref <WriteDocTypeAsync>d__);
			return <WriteDocTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0009930C File Offset: 0x00097F0C
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			XmlUtf8RawTextWriterIndent.<WriteStartElementAsync>d__31 <WriteStartElementAsync>d__;
			<WriteStartElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartElementAsync>d__.<>4__this = this;
			<WriteStartElementAsync>d__.prefix = prefix;
			<WriteStartElementAsync>d__.localName = localName;
			<WriteStartElementAsync>d__.ns = ns;
			<WriteStartElementAsync>d__.<>1__state = -1;
			<WriteStartElementAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteStartElementAsync>d__31>(ref <WriteStartElementAsync>d__);
			return <WriteStartElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00099368 File Offset: 0x00097F68
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			XmlUtf8RawTextWriterIndent.<WriteEndElementAsync>d__32 <WriteEndElementAsync>d__;
			<WriteEndElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEndElementAsync>d__.<>4__this = this;
			<WriteEndElementAsync>d__.prefix = prefix;
			<WriteEndElementAsync>d__.localName = localName;
			<WriteEndElementAsync>d__.ns = ns;
			<WriteEndElementAsync>d__.<>1__state = -1;
			<WriteEndElementAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteEndElementAsync>d__32>(ref <WriteEndElementAsync>d__);
			return <WriteEndElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000993C4 File Offset: 0x00097FC4
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			XmlUtf8RawTextWriterIndent.<WriteFullEndElementAsync>d__33 <WriteFullEndElementAsync>d__;
			<WriteFullEndElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteFullEndElementAsync>d__.<>4__this = this;
			<WriteFullEndElementAsync>d__.prefix = prefix;
			<WriteFullEndElementAsync>d__.localName = localName;
			<WriteFullEndElementAsync>d__.ns = ns;
			<WriteFullEndElementAsync>d__.<>1__state = -1;
			<WriteFullEndElementAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteFullEndElementAsync>d__33>(ref <WriteFullEndElementAsync>d__);
			return <WriteFullEndElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00099420 File Offset: 0x00098020
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			XmlUtf8RawTextWriterIndent.<WriteStartAttributeAsync>d__34 <WriteStartAttributeAsync>d__;
			<WriteStartAttributeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartAttributeAsync>d__.<>4__this = this;
			<WriteStartAttributeAsync>d__.prefix = prefix;
			<WriteStartAttributeAsync>d__.localName = localName;
			<WriteStartAttributeAsync>d__.ns = ns;
			<WriteStartAttributeAsync>d__.<>1__state = -1;
			<WriteStartAttributeAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteStartAttributeAsync>d__34>(ref <WriteStartAttributeAsync>d__);
			return <WriteStartAttributeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0009947B File Offset: 0x0009807B
		public override Task WriteCDataAsync(string text)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCDataAsync(text);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00099494 File Offset: 0x00098094
		public override Task WriteCommentAsync(string text)
		{
			XmlUtf8RawTextWriterIndent.<WriteCommentAsync>d__36 <WriteCommentAsync>d__;
			<WriteCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentAsync>d__.<>4__this = this;
			<WriteCommentAsync>d__.text = text;
			<WriteCommentAsync>d__.<>1__state = -1;
			<WriteCommentAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteCommentAsync>d__36>(ref <WriteCommentAsync>d__);
			return <WriteCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x000994E0 File Offset: 0x000980E0
		public override Task WriteProcessingInstructionAsync(string target, string text)
		{
			XmlUtf8RawTextWriterIndent.<WriteProcessingInstructionAsync>d__37 <WriteProcessingInstructionAsync>d__;
			<WriteProcessingInstructionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteProcessingInstructionAsync>d__.<>4__this = this;
			<WriteProcessingInstructionAsync>d__.target = target;
			<WriteProcessingInstructionAsync>d__.text = text;
			<WriteProcessingInstructionAsync>d__.<>1__state = -1;
			<WriteProcessingInstructionAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteProcessingInstructionAsync>d__37>(ref <WriteProcessingInstructionAsync>d__);
			return <WriteProcessingInstructionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00099533 File Offset: 0x00098133
		public override Task WriteEntityRefAsync(string name)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteEntityRefAsync(name);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00099549 File Offset: 0x00098149
		public override Task WriteCharEntityAsync(char ch)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCharEntityAsync(ch);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0009955F File Offset: 0x0009815F
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00099576 File Offset: 0x00098176
		public override Task WriteWhitespaceAsync(string ws)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteWhitespaceAsync(ws);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0009958C File Offset: 0x0009818C
		public override Task WriteStringAsync(string text)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteStringAsync(text);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000995A2 File Offset: 0x000981A2
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000995BA File Offset: 0x000981BA
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteRawAsync(buffer, index, count);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000995D2 File Offset: 0x000981D2
		public override Task WriteRawAsync(string data)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteRawAsync(data);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x000995E8 File Offset: 0x000981E8
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteBase64Async(buffer, index, count);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00099600 File Offset: 0x00098200
		private Task WriteIndentAsync()
		{
			XmlUtf8RawTextWriterIndent.<WriteIndentAsync>d__47 <WriteIndentAsync>d__;
			<WriteIndentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteIndentAsync>d__.<>4__this = this;
			<WriteIndentAsync>d__.<>1__state = -1;
			<WriteIndentAsync>d__.<>t__builder.Start<XmlUtf8RawTextWriterIndent.<WriteIndentAsync>d__47>(ref <WriteIndentAsync>d__);
			return <WriteIndentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000468 RID: 1128
		protected int _indentLevel;

		// Token: 0x04000469 RID: 1129
		protected bool _newLineOnAttributes;

		// Token: 0x0400046A RID: 1130
		protected string _indentChars;

		// Token: 0x0400046B RID: 1131
		protected bool _mixedContent;

		// Token: 0x0400046C RID: 1132
		private BitStack _mixedContentStack;

		// Token: 0x0400046D RID: 1133
		protected ConformanceLevel _conformanceLevel;
	}
}
