using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000209 RID: 521
	internal sealed class ParaProp
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x000D0F58 File Offset: 0x000CF558
		internal ParaProp(TextFormatterImp formatter, TextParagraphProperties paragraphProperties, bool optimalBreak)
		{
			this._paragraphProperties = paragraphProperties;
			this._emSize = TextFormatterImp.RealToIdeal(paragraphProperties.DefaultTextRunProperties.FontRenderingEmSize);
			this._indent = TextFormatterImp.RealToIdeal(paragraphProperties.Indent);
			this._paragraphIndent = TextFormatterImp.RealToIdeal(paragraphProperties.ParagraphIndent);
			this._height = TextFormatterImp.RealToIdeal(paragraphProperties.LineHeight);
			if (this._paragraphProperties.FlowDirection == FlowDirection.RightToLeft)
			{
				this._statusFlags |= ParaProp.StatusFlags.Rtl;
			}
			if (optimalBreak)
			{
				this._statusFlags |= ParaProp.StatusFlags.OptimalBreak;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x000D0FE8 File Offset: 0x000CF5E8
		internal bool RightToLeft
		{
			get
			{
				return (this._statusFlags & ParaProp.StatusFlags.Rtl) > (ParaProp.StatusFlags)0;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x000D0FF5 File Offset: 0x000CF5F5
		internal bool OptimalBreak
		{
			get
			{
				return (this._statusFlags & ParaProp.StatusFlags.OptimalBreak) > (ParaProp.StatusFlags)0;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x000D1002 File Offset: 0x000CF602
		internal bool FirstLineInParagraph
		{
			get
			{
				return this._paragraphProperties.FirstLineInParagraph;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x000D100F File Offset: 0x000CF60F
		internal bool AlwaysCollapsible
		{
			get
			{
				return this._paragraphProperties.AlwaysCollapsible;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x000D101C File Offset: 0x000CF61C
		internal int Indent
		{
			get
			{
				return this._indent;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x000D1024 File Offset: 0x000CF624
		internal int ParagraphIndent
		{
			get
			{
				return this._paragraphIndent;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x000D102C File Offset: 0x000CF62C
		internal double DefaultIncrementalTab
		{
			get
			{
				return this._paragraphProperties.DefaultIncrementalTab;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x000D1039 File Offset: 0x000CF639
		internal IList<TextTabProperties> Tabs
		{
			get
			{
				return this._paragraphProperties.Tabs;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x000D1046 File Offset: 0x000CF646
		internal TextAlignment Align
		{
			get
			{
				return this._paragraphProperties.TextAlignment;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x000D1053 File Offset: 0x000CF653
		internal bool Justify
		{
			get
			{
				return this._paragraphProperties.TextAlignment == TextAlignment.Justify;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x000D1063 File Offset: 0x000CF663
		internal bool EmergencyWrap
		{
			get
			{
				return this._paragraphProperties.TextWrapping == TextWrapping.Wrap;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x000D1073 File Offset: 0x000CF673
		internal bool Wrap
		{
			get
			{
				return this._paragraphProperties.TextWrapping == TextWrapping.WrapWithOverflow || this.EmergencyWrap;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x000D108A File Offset: 0x000CF68A
		internal Typeface DefaultTypeface
		{
			get
			{
				return this._paragraphProperties.DefaultTextRunProperties.Typeface;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x000D109C File Offset: 0x000CF69C
		internal int EmSize
		{
			get
			{
				return this._emSize;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x000D10A4 File Offset: 0x000CF6A4
		internal int LineHeight
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x000D10AC File Offset: 0x000CF6AC
		internal TextMarkerProperties TextMarkerProperties
		{
			get
			{
				return this._paragraphProperties.TextMarkerProperties;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x000D10B9 File Offset: 0x000CF6B9
		internal TextLexicalService Hyphenator
		{
			get
			{
				return this._paragraphProperties.Hyphenator;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x000D10C6 File Offset: 0x000CF6C6
		internal TextDecorationCollection TextDecorations
		{
			get
			{
				return this._paragraphProperties.TextDecorations;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x000D10D3 File Offset: 0x000CF6D3
		internal Brush DefaultTextDecorationsBrush
		{
			get
			{
				return this._paragraphProperties.DefaultTextRunProperties.ForegroundBrush;
			}
		}

		// Token: 0x04000F8D RID: 3981
		private ParaProp.StatusFlags _statusFlags;

		// Token: 0x04000F8E RID: 3982
		private TextParagraphProperties _paragraphProperties;

		// Token: 0x04000F8F RID: 3983
		private int _emSize;

		// Token: 0x04000F90 RID: 3984
		private int _indent;

		// Token: 0x04000F91 RID: 3985
		private int _paragraphIndent;

		// Token: 0x04000F92 RID: 3986
		private int _height;

		// Token: 0x020002AC RID: 684
		[Flags]
		private enum StatusFlags
		{
			// Token: 0x040013E8 RID: 5096
			Rtl = 1,
			// Token: 0x040013E9 RID: 5097
			OptimalBreak = 2
		}
	}
}
