using System;
using System.ComponentModel;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A6 RID: 678
	public abstract class TextFormatter : IDisposable
	{
		// Token: 0x06001D70 RID: 7536 RVA: 0x000E0C8E File Offset: 0x000DF28E
		public static TextFormatter Create(TextFormattingMode textFormattingMode)
		{
			if (textFormattingMode < TextFormattingMode.Ideal || textFormattingMode > TextFormattingMode.Display)
			{
				throw new InvalidEnumArgumentException("textFormattingMode", (int)textFormattingMode, typeof(TextFormattingMode));
			}
			return new TextFormatterImp(textFormattingMode);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000E0CB4 File Offset: 0x000DF2B4
		public static TextFormatter Create()
		{
			return new TextFormatterImp();
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000E0CBB File Offset: 0x000DF2BB
		[FriendAccessAllowed]
		internal static TextFormatter CreateFromContext(TextFormatterContext soleContext)
		{
			return new TextFormatterImp(soleContext, TextFormattingMode.Ideal);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x000E0CC4 File Offset: 0x000DF2C4
		[FriendAccessAllowed]
		internal static TextFormatter CreateFromContext(TextFormatterContext soleContext, TextFormattingMode textFormattingMode)
		{
			return new TextFormatterImp(soleContext, textFormattingMode);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x000E0CCD File Offset: 0x000DF2CD
		[FriendAccessAllowed]
		internal static TextFormatter FromCurrentDispatcher()
		{
			return TextFormatter.FromCurrentDispatcher(TextFormattingMode.Ideal);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x000E0CD8 File Offset: 0x000DF2D8
		[FriendAccessAllowed]
		internal static TextFormatter FromCurrentDispatcher(TextFormattingMode textFormattingMode)
		{
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			if (currentDispatcher == null)
			{
				throw new ArgumentException(SR.Get("CurrentDispatcherNotFound"));
			}
			TextFormatter textFormatter;
			if (textFormattingMode == TextFormattingMode.Display)
			{
				textFormatter = (TextFormatterImp)currentDispatcher.Reserved4;
			}
			else
			{
				textFormatter = (TextFormatterImp)currentDispatcher.Reserved1;
			}
			if (textFormatter == null)
			{
				object staticLock = TextFormatter._staticLock;
				lock (staticLock)
				{
					if (textFormatter == null)
					{
						textFormatter = TextFormatter.Create(textFormattingMode);
						if (textFormattingMode == TextFormattingMode.Display)
						{
							currentDispatcher.Reserved4 = textFormatter;
						}
						else
						{
							currentDispatcher.Reserved1 = textFormatter;
						}
					}
				}
			}
			Invariant.Assert(textFormatter != null);
			return textFormatter;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00087B63 File Offset: 0x00086163
		public virtual void Dispose()
		{
		}

		// Token: 0x06001D77 RID: 7543
		public abstract TextLine FormatLine(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak);

		// Token: 0x06001D78 RID: 7544
		public abstract TextLine FormatLine(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache);

		// Token: 0x06001D79 RID: 7545
		[FriendAccessAllowed]
		internal abstract TextLine RecreateLine(TextSource textSource, int firstCharIndex, int lineLength, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache);

		// Token: 0x06001D7A RID: 7546
		[FriendAccessAllowed]
		internal abstract TextParagraphCache CreateParagraphCache(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache);

		// Token: 0x06001D7B RID: 7547
		public abstract MinMaxParagraphWidth FormatMinMaxParagraphWidth(TextSource textSource, int firstCharIndex, TextParagraphProperties paragraphProperties);

		// Token: 0x06001D7C RID: 7548
		public abstract MinMaxParagraphWidth FormatMinMaxParagraphWidth(TextSource textSource, int firstCharIndex, TextParagraphProperties paragraphProperties, TextRunCache textRunCache);

		// Token: 0x040013CE RID: 5070
		private static object _staticLock = new object();
	}
}
