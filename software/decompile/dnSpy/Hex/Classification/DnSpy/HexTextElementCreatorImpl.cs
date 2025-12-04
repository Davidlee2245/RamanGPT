using System;
using System.Windows;
using dnSpy.Contracts.Hex.Classification.DnSpy;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification.DnSpy
{
	// Token: 0x020004F4 RID: 1268
	internal sealed class HexTextElementCreatorImpl : HexTextElementCreator
	{
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x000AA0D8 File Offset: 0x000A82D8
		public override ITextColorWriter Writer
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x000AA0E0 File Offset: 0x000A82E0
		public override bool IsEmpty
		{
			get
			{
				return this.writer.Text.Length == 0;
			}
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000AA0F8 File Offset: 0x000A82F8
		public HexTextElementCreatorImpl(ITextElementProvider textElementProvider, IClassificationFormatMap classificationFormatMap, string contentType)
		{
			if (textElementProvider == null)
			{
				throw new ArgumentNullException("textElementProvider");
			}
			this.textElementProvider = textElementProvider;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.contentType = contentType;
			this.writer = new TextClassifierTextColorWriter();
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000AA158 File Offset: 0x000A8358
		public override FrameworkElement CreateTextElement(bool colorize, string tag)
		{
			TextClassifierContext context = new TextClassifierContext(this.writer.Text, tag, colorize, this.writer.Colors);
			return this.textElementProvider.CreateTextElement(this.classificationFormatMap, context, this.contentType, TextElementFlags.Wrap);
		}

		// Token: 0x04000FCE RID: 4046
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04000FCF RID: 4047
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000FD0 RID: 4048
		private readonly string contentType;

		// Token: 0x04000FD1 RID: 4049
		private readonly TextClassifierTextColorWriter writer;
	}
}
