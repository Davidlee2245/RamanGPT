using System;
using System.ComponentModel.Composition;
using System.IO;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000043 RID: 67
	[Export(typeof(ITextImageFactoryService))]
	internal sealed class TextImageFactoryService : ITextImageFactoryService
	{
		// Token: 0x06000254 RID: 596 RVA: 0x0000F1D2 File Offset: 0x0000D3D2
		public ITextImage CreateTextImage(string text)
		{
			return new SimpleTextImage(text);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000F1DA File Offset: 0x0000D3DA
		public ITextImage CreateTextImage(TextReader reader, long length)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			throw new NotImplementedException();
		}
	}
}
