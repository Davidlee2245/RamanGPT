using System;
using System.Windows;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000247 RID: 583
	internal sealed class GenericTextParagraphProperties : TextParagraphProperties
	{
		// Token: 0x06001B77 RID: 7031 RVA: 0x000D94D4 File Offset: 0x000D7AD4
		public GenericTextParagraphProperties(FlowDirection flowDirection, TextAlignment textAlignment, bool firstLineInParagraph, bool alwaysCollapsible, TextRunProperties defaultTextRunProperties, TextWrapping textWrap, double lineHeight, double indent)
		{
			this._flowDirection = flowDirection;
			this._textAlignment = textAlignment;
			this._firstLineInParagraph = firstLineInParagraph;
			this._alwaysCollapsible = alwaysCollapsible;
			this._defaultTextRunProperties = defaultTextRunProperties;
			this._textWrap = textWrap;
			this._lineHeight = lineHeight;
			this._indent = indent;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x000D9524 File Offset: 0x000D7B24
		public GenericTextParagraphProperties(TextParagraphProperties textParagraphProperties)
		{
			this._flowDirection = textParagraphProperties.FlowDirection;
			this._defaultTextRunProperties = textParagraphProperties.DefaultTextRunProperties;
			this._textAlignment = textParagraphProperties.TextAlignment;
			this._lineHeight = textParagraphProperties.LineHeight;
			this._firstLineInParagraph = textParagraphProperties.FirstLineInParagraph;
			this._alwaysCollapsible = textParagraphProperties.AlwaysCollapsible;
			this._textWrap = textParagraphProperties.TextWrapping;
			this._indent = textParagraphProperties.Indent;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000D9597 File Offset: 0x000D7B97
		public override FlowDirection FlowDirection
		{
			get
			{
				return this._flowDirection;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x000D959F File Offset: 0x000D7B9F
		public override TextAlignment TextAlignment
		{
			get
			{
				return this._textAlignment;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001B7B RID: 7035 RVA: 0x000D95A7 File Offset: 0x000D7BA7
		public override double LineHeight
		{
			get
			{
				return this._lineHeight;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x000D95AF File Offset: 0x000D7BAF
		public override bool FirstLineInParagraph
		{
			get
			{
				return this._firstLineInParagraph;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x000D95B7 File Offset: 0x000D7BB7
		public override bool AlwaysCollapsible
		{
			get
			{
				return this._alwaysCollapsible;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x000D95BF File Offset: 0x000D7BBF
		public override TextRunProperties DefaultTextRunProperties
		{
			get
			{
				return this._defaultTextRunProperties;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x000D95C7 File Offset: 0x000D7BC7
		public override TextWrapping TextWrapping
		{
			get
			{
				return this._textWrap;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x000884F9 File Offset: 0x00086AF9
		public override TextMarkerProperties TextMarkerProperties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x000D95CF File Offset: 0x000D7BCF
		public override double Indent
		{
			get
			{
				return this._indent;
			}
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000D95D7 File Offset: 0x000D7BD7
		internal void SetFlowDirection(FlowDirection flowDirection)
		{
			this._flowDirection = flowDirection;
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000D95E0 File Offset: 0x000D7BE0
		internal void SetTextAlignment(TextAlignment textAlignment)
		{
			this._textAlignment = textAlignment;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000D95E9 File Offset: 0x000D7BE9
		internal void SetLineHeight(double lineHeight)
		{
			this._lineHeight = lineHeight;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000D95F2 File Offset: 0x000D7BF2
		internal void SetTextWrapping(TextWrapping textWrap)
		{
			this._textWrap = textWrap;
		}

		// Token: 0x04001130 RID: 4400
		private FlowDirection _flowDirection;

		// Token: 0x04001131 RID: 4401
		private TextAlignment _textAlignment;

		// Token: 0x04001132 RID: 4402
		private bool _firstLineInParagraph;

		// Token: 0x04001133 RID: 4403
		private bool _alwaysCollapsible;

		// Token: 0x04001134 RID: 4404
		private TextRunProperties _defaultTextRunProperties;

		// Token: 0x04001135 RID: 4405
		private TextWrapping _textWrap;

		// Token: 0x04001136 RID: 4406
		private double _indent;

		// Token: 0x04001137 RID: 4407
		private double _lineHeight;
	}
}
