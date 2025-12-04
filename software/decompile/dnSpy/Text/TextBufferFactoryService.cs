using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Text;
using System.Threading;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x0200003E RID: 62
	[Export(typeof(ITextBufferFactoryService))]
	internal sealed class TextBufferFactoryService : ITextBufferFactoryService3, ITextBufferFactoryService
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		public IContentType InertContentType { get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		public IContentType PlaintextContentType { get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000E7F8 File Offset: 0x0000C9F8
		public IContentType TextContentType { get; }

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600020F RID: 527 RVA: 0x0000E800 File Offset: 0x0000CA00
		// (remove) Token: 0x06000210 RID: 528 RVA: 0x0000E838 File Offset: 0x0000CA38
		public event EventHandler<TextBufferCreatedEventArgs> TextBufferCreated;

		// Token: 0x06000211 RID: 529 RVA: 0x0000E870 File Offset: 0x0000CA70
		[ImportingConstructor]
		private TextBufferFactoryService(IContentTypeRegistryService contentTypeRegistryService)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.InertContentType = contentTypeRegistryService.GetContentType("inert");
			this.PlaintextContentType = contentTypeRegistryService.GetContentType("plaintext");
			this.TextContentType = contentTypeRegistryService.GetContentType("text");
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000E8BD File Offset: 0x0000CABD
		public ITextBuffer CreateTextBuffer()
		{
			return this.CreateTextBuffer(this.TextContentType);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000E8CB File Offset: 0x0000CACB
		public ITextBuffer CreateTextBuffer(IContentType contentType)
		{
			return this.CreateTextBuffer(string.Empty, contentType);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000E8D9 File Offset: 0x0000CAD9
		public ITextBuffer CreateTextBuffer(TextReader reader, IContentType contentType)
		{
			return this.CreateTextBuffer(TextBufferFactoryService.ToString(reader), contentType);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000E8E8 File Offset: 0x0000CAE8
		public ITextBuffer CreateTextBuffer(string text, IContentType contentType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			TextBuffer textBuffer = new TextBuffer(contentType, text);
			EventHandler<TextBufferCreatedEventArgs> textBufferCreated = this.TextBufferCreated;
			if (textBufferCreated != null)
			{
				textBufferCreated(this, new TextBufferCreatedEventArgs(textBuffer));
			}
			return textBuffer;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000E932 File Offset: 0x0000CB32
		public ITextBuffer CreateTextBuffer(SnapshotSpan span, IContentType contentType)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException("span");
			}
			return this.CreateTextBuffer(span.GetText(), contentType);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000E956 File Offset: 0x0000CB56
		public ITextBuffer CreateTextBuffer(TextReader reader, IContentType contentType, long length, string traceId)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000E96B File Offset: 0x0000CB6B
		public ITextBuffer CreateTextBuffer(ITextImage image, IContentType contentType)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			return this.CreateTextBuffer(image.GetText(), contentType);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000E988 File Offset: 0x0000CB88
		private static string ToString(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			StringBuilder sb = new StringBuilder();
			char[] buf = TextBufferFactoryService.Cache.GetReadBuffer();
			for (;;)
			{
				int len = reader.Read(buf, 0, buf.Length);
				if (len == 0)
				{
					break;
				}
				sb.Append(buf, 0, len);
			}
			TextBufferFactoryService.Cache.FreeReadBuffer(buf);
			return sb.ToString();
		}

		// Token: 0x040000C0 RID: 192
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x02000784 RID: 1924
		private static class Cache
		{
			// Token: 0x060039E0 RID: 14816 RVA: 0x000DF748 File Offset: 0x000DD948
			public static void FreeReadBuffer(char[] buffer)
			{
				Interlocked.Exchange<WeakReference>(ref TextBufferFactoryService.Cache.__readBuffer, new WeakReference(buffer));
			}

			// Token: 0x060039E1 RID: 14817 RVA: 0x000DF75B File Offset: 0x000DD95B
			public static char[] GetReadBuffer()
			{
				WeakReference weakReference = Interlocked.Exchange<WeakReference>(ref TextBufferFactoryService.Cache.__readBuffer, null);
				return (((weakReference != null) ? weakReference.Target : null) as char[]) ?? new char[4096];
			}

			// Token: 0x04001657 RID: 5719
			private static WeakReference __readBuffer;

			// Token: 0x04001658 RID: 5720
			private const int BUF_LENGTH = 4096;
		}
	}
}
