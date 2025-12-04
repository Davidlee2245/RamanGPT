using System;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000205 RID: 517
	internal sealed class FormatSettings
	{
		// Token: 0x0600190B RID: 6411 RVA: 0x000D00A8 File Offset: 0x000CE6A8
		internal FormatSettings(TextFormatterImp formatter, TextSource textSource, TextRunCacheImp runCache, ParaProp pap, TextLineBreak previousLineBreak, bool isSingleLineFormatting, TextFormattingMode textFormattingMode, bool isSideways)
		{
			this._isSideways = isSideways;
			this._textFormattingMode = textFormattingMode;
			this._formatter = formatter;
			this._textSource = textSource;
			this._runCache = runCache;
			this._pap = pap;
			this._digitState = new DigitState();
			this._previousLineBreak = previousLineBreak;
			this._maxLineWidth = 1073741822;
			if (isSingleLineFormatting)
			{
				this._textIndent = this._pap.Indent;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x000D011B File Offset: 0x000CE71B
		internal TextFormattingMode TextFormattingMode
		{
			get
			{
				return this._textFormattingMode;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x000D0123 File Offset: 0x000CE723
		internal bool IsSideways
		{
			get
			{
				return this._isSideways;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x000D012B File Offset: 0x000CE72B
		internal TextFormatterImp Formatter
		{
			get
			{
				return this._formatter;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x000D0133 File Offset: 0x000CE733
		internal TextSource TextSource
		{
			get
			{
				return this._textSource;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x000D013B File Offset: 0x000CE73B
		internal TextLineBreak PreviousLineBreak
		{
			get
			{
				return this._previousLineBreak;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x000D0143 File Offset: 0x000CE743
		internal ParaProp Pap
		{
			get
			{
				return this._pap;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x000D014B File Offset: 0x000CE74B
		internal int MaxLineWidth
		{
			get
			{
				return this._maxLineWidth;
			}
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x000D0153 File Offset: 0x000CE753
		internal void UpdateSettingsForCurrentLine(int maxLineWidth, TextLineBreak previousLineBreak, bool isFirstLineInPara)
		{
			this._previousLineBreak = previousLineBreak;
			this._digitState = new DigitState();
			this._maxLineWidth = Math.Max(maxLineWidth, 0);
			if (isFirstLineInPara)
			{
				this._textIndent = this._pap.Indent;
				return;
			}
			this._textIndent = 0;
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000D0190 File Offset: 0x000CE790
		internal int GetFormatWidth(int finiteFormatWidth)
		{
			if (!this._pap.Wrap)
			{
				return 1073741822;
			}
			return finiteFormatWidth;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000D01A6 File Offset: 0x000CE7A6
		internal int GetFiniteFormatWidth(int paragraphWidth)
		{
			return Math.Min(Math.Max(((paragraphWidth <= 0) ? 1073741822 : paragraphWidth) - this._pap.ParagraphIndent, 0), 1073741822);
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x000D01D0 File Offset: 0x000CE7D0
		internal unsafe CharacterBufferRange FetchTextRun(int cpFetch, int cpFirst, out TextRun textRun, out int runLength)
		{
			int num;
			textRun = this._runCache.FetchTextRun(this, cpFetch, cpFirst, out num, out runLength);
			CharacterBufferRange empty;
			switch (TextRunInfo.GetRunType(textRun))
			{
			case Plsrun.Hidden:
				empty = new CharacterBufferRange((char*)((void*)TextStore.PwchHidden), 1);
				break;
			case Plsrun.Text:
			{
				CharacterBufferReference characterBufferReference = textRun.CharacterBufferReference;
				empty = new CharacterBufferRange(characterBufferReference.CharacterBuffer, characterBufferReference.OffsetToFirstChar + num, runLength);
				break;
			}
			case Plsrun.InlineObject:
				empty = new CharacterBufferRange((char*)((void*)TextStore.PwchObjectReplacement), 1);
				break;
			case Plsrun.LineBreak:
				empty = new CharacterBufferRange((char*)((void*)TextStore.PwchLineSeparator), 1);
				break;
			case Plsrun.ParaBreak:
				empty = new CharacterBufferRange((char*)((void*)TextStore.PwchParaSeparator), 1);
				break;
			default:
				empty = CharacterBufferRange.Empty;
				break;
			}
			return empty;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000D0292 File Offset: 0x000CE892
		internal TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int cpLimit)
		{
			return this._runCache.GetPrecedingText(this._textSource, cpLimit);
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x000D02A6 File Offset: 0x000CE8A6
		internal DigitState DigitState
		{
			get
			{
				return this._digitState;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000D02AE File Offset: 0x000CE8AE
		internal int TextIndent
		{
			get
			{
				return this._textIndent;
			}
		}

		// Token: 0x04000F7A RID: 3962
		private TextFormatterImp _formatter;

		// Token: 0x04000F7B RID: 3963
		private TextSource _textSource;

		// Token: 0x04000F7C RID: 3964
		private TextRunCacheImp _runCache;

		// Token: 0x04000F7D RID: 3965
		private ParaProp _pap;

		// Token: 0x04000F7E RID: 3966
		private DigitState _digitState;

		// Token: 0x04000F7F RID: 3967
		private TextLineBreak _previousLineBreak;

		// Token: 0x04000F80 RID: 3968
		private int _maxLineWidth;

		// Token: 0x04000F81 RID: 3969
		private int _textIndent;

		// Token: 0x04000F82 RID: 3970
		private TextFormattingMode _textFormattingMode;

		// Token: 0x04000F83 RID: 3971
		private bool _isSideways;
	}
}
