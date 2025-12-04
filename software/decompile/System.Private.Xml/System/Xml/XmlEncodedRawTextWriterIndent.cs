using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000AE RID: 174
	internal class XmlEncodedRawTextWriterIndent : XmlEncodedRawTextWriter
	{
		// Token: 0x060009D7 RID: 2519 RVA: 0x00090B76 File Offset: 0x0008F776
		public XmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) : base(writer, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00090B87 File Offset: 0x0008F787
		public XmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x00090B98 File Offset: 0x0008F798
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

		// Token: 0x060009DA RID: 2522 RVA: 0x00090BDA File Offset: 0x0008F7DA
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00090C04 File Offset: 0x0008F804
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

		// Token: 0x060009DC RID: 2524 RVA: 0x00090C55 File Offset: 0x0008F855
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

		// Token: 0x060009DD RID: 2525 RVA: 0x00090C89 File Offset: 0x0008F889
		internal override void OnRootElement(ConformanceLevel currentConformanceLevel)
		{
			this._conformanceLevel = currentConformanceLevel;
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00090C94 File Offset: 0x0008F894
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

		// Token: 0x060009DF RID: 2527 RVA: 0x00090CF4 File Offset: 0x0008F8F4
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

		// Token: 0x060009E0 RID: 2528 RVA: 0x00090D53 File Offset: 0x0008F953
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this._newLineOnAttributes)
			{
				this.WriteIndent();
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00090D6C File Offset: 0x0008F96C
		public override void WriteCData(string text)
		{
			this._mixedContent = true;
			base.WriteCData(text);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00090D7C File Offset: 0x0008F97C
		public override void WriteComment(string text)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteComment(text);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00090DA1 File Offset: 0x0008F9A1
		public override void WriteProcessingInstruction(string target, string text)
		{
			if (!this._mixedContent && this._textPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteProcessingInstruction(target, text);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00090DC7 File Offset: 0x0008F9C7
		public override void WriteEntityRef(string name)
		{
			this._mixedContent = true;
			base.WriteEntityRef(name);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00090DD7 File Offset: 0x0008F9D7
		public override void WriteCharEntity(char ch)
		{
			this._mixedContent = true;
			base.WriteCharEntity(ch);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00090DE7 File Offset: 0x0008F9E7
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this._mixedContent = true;
			base.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00090DF8 File Offset: 0x0008F9F8
		public override void WriteWhitespace(string ws)
		{
			this._mixedContent = true;
			base.WriteWhitespace(ws);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00090E08 File Offset: 0x0008FA08
		public override void WriteString(string text)
		{
			this._mixedContent = true;
			base.WriteString(text);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00090E18 File Offset: 0x0008FA18
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteChars(buffer, index, count);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00090E2A File Offset: 0x0008FA2A
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteRaw(buffer, index, count);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00090E3C File Offset: 0x0008FA3C
		public override void WriteRaw(string data)
		{
			this._mixedContent = true;
			base.WriteRaw(data);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00090E4C File Offset: 0x0008FA4C
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this._mixedContent = true;
			base.WriteBase64(buffer, index, count);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00090E60 File Offset: 0x0008FA60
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

		// Token: 0x060009EE RID: 2542 RVA: 0x00090EF8 File Offset: 0x0008FAF8
		private void WriteIndent()
		{
			base.RawText(this._newLineChars);
			for (int i = this._indentLevel; i > 0; i--)
			{
				base.RawText(this._indentChars);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00090F30 File Offset: 0x0008FB30
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			XmlEncodedRawTextWriterIndent.<WriteDocTypeAsync>d__31 <WriteDocTypeAsync>d__;
			<WriteDocTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteDocTypeAsync>d__.<>4__this = this;
			<WriteDocTypeAsync>d__.name = name;
			<WriteDocTypeAsync>d__.pubid = pubid;
			<WriteDocTypeAsync>d__.sysid = sysid;
			<WriteDocTypeAsync>d__.subset = subset;
			<WriteDocTypeAsync>d__.<>1__state = -1;
			<WriteDocTypeAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteDocTypeAsync>d__31>(ref <WriteDocTypeAsync>d__);
			return <WriteDocTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00090F94 File Offset: 0x0008FB94
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			XmlEncodedRawTextWriterIndent.<WriteStartElementAsync>d__32 <WriteStartElementAsync>d__;
			<WriteStartElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartElementAsync>d__.<>4__this = this;
			<WriteStartElementAsync>d__.prefix = prefix;
			<WriteStartElementAsync>d__.localName = localName;
			<WriteStartElementAsync>d__.ns = ns;
			<WriteStartElementAsync>d__.<>1__state = -1;
			<WriteStartElementAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteStartElementAsync>d__32>(ref <WriteStartElementAsync>d__);
			return <WriteStartElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00090FF0 File Offset: 0x0008FBF0
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			XmlEncodedRawTextWriterIndent.<WriteEndElementAsync>d__33 <WriteEndElementAsync>d__;
			<WriteEndElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteEndElementAsync>d__.<>4__this = this;
			<WriteEndElementAsync>d__.prefix = prefix;
			<WriteEndElementAsync>d__.localName = localName;
			<WriteEndElementAsync>d__.ns = ns;
			<WriteEndElementAsync>d__.<>1__state = -1;
			<WriteEndElementAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteEndElementAsync>d__33>(ref <WriteEndElementAsync>d__);
			return <WriteEndElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0009104C File Offset: 0x0008FC4C
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			XmlEncodedRawTextWriterIndent.<WriteFullEndElementAsync>d__34 <WriteFullEndElementAsync>d__;
			<WriteFullEndElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteFullEndElementAsync>d__.<>4__this = this;
			<WriteFullEndElementAsync>d__.prefix = prefix;
			<WriteFullEndElementAsync>d__.localName = localName;
			<WriteFullEndElementAsync>d__.ns = ns;
			<WriteFullEndElementAsync>d__.<>1__state = -1;
			<WriteFullEndElementAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteFullEndElementAsync>d__34>(ref <WriteFullEndElementAsync>d__);
			return <WriteFullEndElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x000910A8 File Offset: 0x0008FCA8
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			XmlEncodedRawTextWriterIndent.<WriteStartAttributeAsync>d__35 <WriteStartAttributeAsync>d__;
			<WriteStartAttributeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteStartAttributeAsync>d__.<>4__this = this;
			<WriteStartAttributeAsync>d__.prefix = prefix;
			<WriteStartAttributeAsync>d__.localName = localName;
			<WriteStartAttributeAsync>d__.ns = ns;
			<WriteStartAttributeAsync>d__.<>1__state = -1;
			<WriteStartAttributeAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteStartAttributeAsync>d__35>(ref <WriteStartAttributeAsync>d__);
			return <WriteStartAttributeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00091103 File Offset: 0x0008FD03
		public override Task WriteCDataAsync(string text)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCDataAsync(text);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0009111C File Offset: 0x0008FD1C
		public override Task WriteCommentAsync(string text)
		{
			XmlEncodedRawTextWriterIndent.<WriteCommentAsync>d__37 <WriteCommentAsync>d__;
			<WriteCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCommentAsync>d__.<>4__this = this;
			<WriteCommentAsync>d__.text = text;
			<WriteCommentAsync>d__.<>1__state = -1;
			<WriteCommentAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteCommentAsync>d__37>(ref <WriteCommentAsync>d__);
			return <WriteCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00091168 File Offset: 0x0008FD68
		public override Task WriteProcessingInstructionAsync(string target, string text)
		{
			XmlEncodedRawTextWriterIndent.<WriteProcessingInstructionAsync>d__38 <WriteProcessingInstructionAsync>d__;
			<WriteProcessingInstructionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteProcessingInstructionAsync>d__.<>4__this = this;
			<WriteProcessingInstructionAsync>d__.target = target;
			<WriteProcessingInstructionAsync>d__.text = text;
			<WriteProcessingInstructionAsync>d__.<>1__state = -1;
			<WriteProcessingInstructionAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteProcessingInstructionAsync>d__38>(ref <WriteProcessingInstructionAsync>d__);
			return <WriteProcessingInstructionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000911BB File Offset: 0x0008FDBB
		public override Task WriteEntityRefAsync(string name)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteEntityRefAsync(name);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000911D1 File Offset: 0x0008FDD1
		public override Task WriteCharEntityAsync(char ch)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCharEntityAsync(ch);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000911E7 File Offset: 0x0008FDE7
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000911FE File Offset: 0x0008FDFE
		public override Task WriteWhitespaceAsync(string ws)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteWhitespaceAsync(ws);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00091214 File Offset: 0x0008FE14
		public override Task WriteStringAsync(string text)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteStringAsync(text);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0009122A File Offset: 0x0008FE2A
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00091242 File Offset: 0x0008FE42
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteRawAsync(buffer, index, count);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0009125A File Offset: 0x0008FE5A
		public override Task WriteRawAsync(string data)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteRawAsync(data);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00091270 File Offset: 0x0008FE70
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			base.CheckAsyncCall();
			this._mixedContent = true;
			return base.WriteBase64Async(buffer, index, count);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00091288 File Offset: 0x0008FE88
		private Task WriteIndentAsync()
		{
			XmlEncodedRawTextWriterIndent.<WriteIndentAsync>d__48 <WriteIndentAsync>d__;
			<WriteIndentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteIndentAsync>d__.<>4__this = this;
			<WriteIndentAsync>d__.<>1__state = -1;
			<WriteIndentAsync>d__.<>t__builder.Start<XmlEncodedRawTextWriterIndent.<WriteIndentAsync>d__48>(ref <WriteIndentAsync>d__);
			return <WriteIndentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000366 RID: 870
		protected int _indentLevel;

		// Token: 0x04000367 RID: 871
		protected bool _newLineOnAttributes;

		// Token: 0x04000368 RID: 872
		protected string _indentChars;

		// Token: 0x04000369 RID: 873
		protected bool _mixedContent;

		// Token: 0x0400036A RID: 874
		private BitStack _mixedContentStack;

		// Token: 0x0400036B RID: 875
		protected ConformanceLevel _conformanceLevel;
	}
}
