using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000040 RID: 64
	internal sealed class TextDataModel : ITextDataModel
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000EC7A File Offset: 0x0000CE7A
		public IContentType ContentType
		{
			get
			{
				return this.textBuffer.ContentType;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000EC87 File Offset: 0x0000CE87
		public ITextBuffer DataBuffer
		{
			get
			{
				return this.textBuffer;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000EC8F File Offset: 0x0000CE8F
		public ITextBuffer DocumentBuffer
		{
			get
			{
				return this.textBuffer;
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000231 RID: 561 RVA: 0x0000EC97 File Offset: 0x0000CE97
		// (remove) Token: 0x06000232 RID: 562 RVA: 0x0000ECCF File Offset: 0x0000CECF
		public event EventHandler<TextDataModelContentTypeChangedEventArgs> ContentTypeChanged
		{
			add
			{
				if (this.realContentTypeChanged == null)
				{
					this.textBuffer.ContentTypeChanged += this.TextBuffer_ContentTypeChanged;
				}
				this.realContentTypeChanged = (EventHandler<TextDataModelContentTypeChangedEventArgs>)Delegate.Combine(this.realContentTypeChanged, value);
			}
			remove
			{
				this.realContentTypeChanged = (EventHandler<TextDataModelContentTypeChangedEventArgs>)Delegate.Remove(this.realContentTypeChanged, value);
				if (this.realContentTypeChanged == null)
				{
					this.textBuffer.ContentTypeChanged -= this.TextBuffer_ContentTypeChanged;
				}
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000ED07 File Offset: 0x0000CF07
		private void TextBuffer_ContentTypeChanged(object sender, ContentTypeChangedEventArgs e)
		{
			EventHandler<TextDataModelContentTypeChangedEventArgs> eventHandler = this.realContentTypeChanged;
			if (eventHandler == null)
			{
				return;
			}
			eventHandler(this, new TextDataModelContentTypeChangedEventArgs(e.BeforeContentType, e.AfterContentType));
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000ED2B File Offset: 0x0000CF2B
		public TextDataModel(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
		}

		// Token: 0x040000C5 RID: 197
		private readonly ITextBuffer textBuffer;

		// Token: 0x040000C6 RID: 198
		private EventHandler<TextDataModelContentTypeChangedEventArgs> realContentTypeChanged;
	}
}
