using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000248 RID: 584
	public abstract class TextParagraphProperties
	{
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001B86 RID: 7046
		public abstract FlowDirection FlowDirection { get; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001B87 RID: 7047
		public abstract TextAlignment TextAlignment { get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001B88 RID: 7048
		public abstract double LineHeight { get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001B89 RID: 7049
		public abstract bool FirstLineInParagraph { get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000864F4 File Offset: 0x00084AF4
		public virtual bool AlwaysCollapsible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001B8B RID: 7051
		public abstract TextRunProperties DefaultTextRunProperties { get; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual TextDecorationCollection TextDecorations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001B8D RID: 7053
		public abstract TextWrapping TextWrapping { get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001B8E RID: 7054
		public abstract TextMarkerProperties TextMarkerProperties { get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001B8F RID: 7055
		public abstract double Indent { get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x000D95FB File Offset: 0x000D7BFB
		public virtual double ParagraphIndent
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000D9606 File Offset: 0x000D7C06
		public virtual double DefaultIncrementalTab
		{
			get
			{
				return 4.0 * this.DefaultTextRunProperties.FontRenderingEmSize;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual IList<TextTabProperties> Tabs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000D961D File Offset: 0x000D7C1D
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x000D9625 File Offset: 0x000D7C25
		internal virtual TextLexicalService Hyphenator
		{
			[FriendAccessAllowed]
			get
			{
				return this._hyphenator;
			}
			[FriendAccessAllowed]
			set
			{
				this._hyphenator = value;
			}
		}

		// Token: 0x04001138 RID: 4408
		private TextLexicalService _hyphenator;
	}
}
