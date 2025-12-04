using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200020E RID: 526
	internal class TextStore
	{
		// Token: 0x06001977 RID: 6519 RVA: 0x000D141C File Offset: 0x000CFA1C
		static TextStore()
		{
			EscStringInfo escStringInfo = default(EscStringInfo);
			UnsafeNativeMethods.LoGetEscString(ref escStringInfo);
			TextStore.ControlRuns = new LSRun[3];
			TextStore.ControlRuns[0] = new LSRun(Plsrun.CloseAnchor, escStringInfo.szObjectTerminator);
			TextStore.ControlRuns[1] = new LSRun(Plsrun.Reverse, escStringInfo.szObjectReplacement);
			TextStore.ControlRuns[2] = new LSRun(Plsrun.FakeLineBreak, escStringInfo.szLineSeparator);
			TextStore.PwchNbsp = escStringInfo.szNbsp;
			TextStore.PwchHidden = escStringInfo.szHidden;
			TextStore.PwchParaSeparator = escStringInfo.szParaSeparator;
			TextStore.PwchLineSeparator = escStringInfo.szLineSeparator;
			TextStore.PwchObjectReplacement = escStringInfo.szObjectReplacement;
			TextStore.PwchObjectTerminator = escStringInfo.szObjectTerminator;
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x000D14C0 File Offset: 0x000CFAC0
		public TextStore(FormatSettings settings, int cpFirst, int lscpFirstValue, int formatWidth)
		{
			this._settings = settings;
			this._formatWidth = formatWidth;
			this._cpFirst = cpFirst;
			this._lscpFirstValue = lscpFirstValue;
			this._lsrunList = new ArrayList(2);
			this._plsrunVector = new SpanVector(null);
			this._plsrunVectorLatestPosition = default(SpanPosition);
			TextLineBreak previousLineBreak = settings.PreviousLineBreak;
			if (previousLineBreak != null && previousLineBreak.TextModifierScope != null)
			{
				this._modifierScope = previousLineBreak.TextModifierScope.CloneStack();
				this._bidiState = new BidiState(this._settings, this._cpFirst, this._modifierScope);
			}
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x000D1554 File Offset: 0x000CFB54
		internal LSRun FetchLSRun(int lscpFetch, TextFormattingMode textFormattingMode, bool isSideways, out Plsrun plsrun, out int lsrunOffset, out int lsrunLength)
		{
			lscpFetch -= this._lscpFirstValue;
			Invariant.Assert(lscpFetch >= this._cpFirst);
			if (this._cpFirst + this._lscchUpTo <= lscpFetch)
			{
				ushort num = 0;
				ushort num2 = 0;
				int num3 = 0;
				int num4 = this._cchUpTo;
				int num5 = 0;
				int num6 = 0;
				SpanVector spanVector = new SpanVector(null);
				SpanVector textEffectsVector = new SpanVector(null);
				byte[] array = null;
				int num7 = this.GetLastLevel();
				do
				{
					TextRunInfo textRunInfo = this.FetchTextRun(this._cpFirst + num4);
					if (textRunInfo != null)
					{
						if (this._bidiState == null && (this.IsDirectionalModifier(textRunInfo.TextRun as TextModifier) || this.IsEndOfDirectionalModifier(textRunInfo)))
						{
							this._bidiState = new BidiState(this._settings, this._cpFirst);
						}
						int num8 = textRunInfo.StringLength;
						if (textRunInfo.TextRun is ITextSymbols)
						{
							ushort mask;
							ushort num9;
							if (!textRunInfo.IsSymbol)
							{
								mask = 524;
								num9 = 2;
							}
							else
							{
								mask = 1032;
								num9 = 0;
							}
							ushort num10;
							num8 = Classification.AdvanceUntilUTF16(textRunInfo.CharacterBuffer, textRunInfo.OffsetToFirstChar, textRunInfo.Length, mask, out num10);
							num10 &= 65019;
							if (num8 <= 0)
							{
								textRunInfo = this.CreateSpecialRunFromTextContent(textRunInfo, num4);
								num8 = textRunInfo.StringLength;
								num10 = textRunInfo.CharacterAttributeFlags;
							}
							else if (num8 != textRunInfo.Length)
							{
								textRunInfo.Length = num8;
							}
							TextRunInfo textRunInfo2 = textRunInfo;
							textRunInfo2.CharacterAttributeFlags |= num10;
							num |= num10;
							num2 |= (num10 & num9);
							num6 += num8;
						}
						this._accNominalWidthSoFar += textRunInfo.GetRoughWidth(TextFormatterImp.ToIdeal);
						spanVector.SetReference(num5, num8, textRunInfo);
						TextEffectCollection textEffectCollection = (textRunInfo.Properties != null) ? textRunInfo.Properties.TextEffects : null;
						if (textEffectCollection != null && textEffectCollection.Count != 0)
						{
							this.SetTextEffectsVector(textEffectsVector, num5, textRunInfo, textEffectCollection);
						}
						num5 += num8;
						num4 += textRunInfo.Length;
						if (this._accNominalWidthSoFar < this._formatWidth && !textRunInfo.IsEndOfLine && !TextStore.IsNewline(num) && this._accTextLengthSoFar + num6 <= 9600)
						{
							continue;
						}
					}
					if (num7 > 0 || num2 != 0 || this._bidiState != null)
					{
						num3 = this.BidiAnalyze(spanVector, num5, out array);
						if (num3 == 0 && this._accTextLengthSoFar + num6 >= 9600)
						{
							num3 = num5;
							array = null;
						}
					}
					else
					{
						num3 = num5;
					}
				}
				while (num3 <= 0);
				bool flag = this.IsForceBreakRequired(spanVector, ref num3);
				if (array == null)
				{
					this.CreateLSRunsUniformBidiLevel(spanVector, textEffectsVector, this._cchUpTo, 0, num3, 0, textFormattingMode, isSideways, ref num7);
				}
				else
				{
					int cchUpTo = this._cchUpTo;
					int num11;
					for (int i = 0; i < num3; i += num11)
					{
						num11 = 1;
						int num12 = (int)array[i];
						while (i + num11 < num3 && (int)array[i + num11] == num12)
						{
							num11++;
						}
						this.CreateLSRunsUniformBidiLevel(spanVector, textEffectsVector, cchUpTo, i, num11, num12, textFormattingMode, isSideways, ref num7);
					}
				}
				if (flag)
				{
					if (num7 != 0)
					{
						num7 = this.CreateReverseLSRuns(this.BaseBidiLevel, num7);
					}
					this._plsrunVectorLatestPosition = this._plsrunVector.SetValue(this._lscchUpTo, 1, Plsrun.FakeLineBreak, this._plsrunVectorLatestPosition);
					this._lscchUpTo++;
				}
			}
			return this.GrabLSRun(lscpFetch, out plsrun, out lsrunOffset, out lsrunLength);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x000D188C File Offset: 0x000CFE8C
		internal TextRunInfo FetchTextRun(int cpFetch)
		{
			TextRun textRun;
			int textRunLength;
			CharacterBufferRange charBufferRange = this._settings.FetchTextRun(cpFetch, this._cpFirst, out textRun, out textRunLength);
			CultureInfo digitCulture = null;
			bool contextualSubstitution = false;
			bool flag = false;
			Plsrun runType = TextRunInfo.GetRunType(textRun);
			if (runType == Plsrun.Text)
			{
				TextRunProperties properties = textRun.Properties;
				flag = properties.Typeface.Symbol;
				if (!flag)
				{
					this._settings.DigitState.SetTextRunProperties(properties);
					digitCulture = this._settings.DigitState.DigitCulture;
					contextualSubstitution = this._settings.DigitState.Contextual;
				}
			}
			TextModifierScope modifierScope = this._modifierScope;
			TextModifier textModifier = textRun as TextModifier;
			if (textModifier != null)
			{
				this._modifierScope = new TextModifierScope(this._modifierScope, textModifier, cpFetch);
				modifierScope = this._modifierScope;
			}
			else if (this._modifierScope != null && textRun is TextEndOfSegment)
			{
				this._modifierScope = this._modifierScope.ParentScope;
			}
			return new TextRunInfo(charBufferRange, textRunLength, cpFetch - this._cpFirst, textRun, runType, 0, digitCulture, contextualSubstitution, flag, modifierScope);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x000D197C File Offset: 0x000CFF7C
		private void SetTextEffectsVector(SpanVector textEffectsVector, int ich, TextRunInfo runInfo, TextEffectCollection textEffects)
		{
			int num = this._cpFirst + this._cchUpTo + ich;
			int num2 = num - this._settings.TextSource.GetTextEffectCharacterIndexFromTextSourceCharacterIndex(num);
			int count = textEffects.Count;
			TextStore.TextEffectBoundary[] array = new TextStore.TextEffectBoundary[count * 2];
			for (int i = 0; i < count; i++)
			{
				TextEffect textEffect = textEffects[i];
				array[2 * i] = new TextStore.TextEffectBoundary(textEffect.PositionStart, true);
				array[2 * i + 1] = new TextStore.TextEffectBoundary(textEffect.PositionStart + textEffect.PositionCount, false);
			}
			Array.Sort<TextStore.TextEffectBoundary>(array);
			int num3 = Math.Max(num - num2, array[0].Position);
			int num4 = Math.Min(num - num2 + runInfo.Length, array[array.Length - 1].Position);
			int num5 = 0;
			int num6 = num3;
			int num7 = 0;
			while (num7 < array.Length && num6 < num4)
			{
				if (num6 < array[num7].Position && num5 > 0)
				{
					int num8 = Math.Min(array[num7].Position, num4);
					IList<TextEffect> list = new TextEffect[num5];
					int num9 = 0;
					for (int j = 0; j < count; j++)
					{
						TextEffect textEffect2 = textEffects[j];
						if (num6 >= textEffect2.PositionStart && num6 < textEffect2.PositionStart + textEffect2.PositionCount)
						{
							list[num9++] = textEffect2;
						}
					}
					Invariant.Assert(num9 == num5);
					textEffectsVector.SetReference(num6 + num2 - this._cchUpTo - this._cpFirst, num8 - num6, list);
					num6 = num8;
				}
				num5 += (array[num7].IsStart ? 1 : -1);
				if (num5 == 0 && num7 < array.Length - 1)
				{
					Invariant.Assert(array[num7 + 1].IsStart);
					num6 = Math.Max(num6, array[num7 + 1].Position);
				}
				num7++;
			}
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x000D1B78 File Offset: 0x000D0178
		private unsafe TextRunInfo CreateSpecialRunFromTextContent(TextRunInfo runInfo, int cchFetched)
		{
			CharacterBuffer characterBuffer = runInfo.CharacterBuffer;
			int offsetToFirstChar = runInfo.OffsetToFirstChar;
			char c = characterBuffer[offsetToFirstChar];
			ushort flags = Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(c)).Flags;
			if ((flags & 4) != 0)
			{
				int num = 1;
				if (c == '\r')
				{
					if (runInfo.Length > 1)
					{
						num += ((characterBuffer[offsetToFirstChar + 1] == '\n') ? 1 : 0);
					}
					else
					{
						TextRunInfo textRunInfo = this.FetchTextRun(this._cpFirst + cchFetched + 1);
						if (textRunInfo != null && textRunInfo.TextRun is ITextSymbols)
						{
							num += ((textRunInfo.CharacterBuffer[textRunInfo.OffsetToFirstChar] == '\n') ? 1 : 0);
						}
					}
				}
				runInfo = new TextRunInfo(new CharacterBufferRange((char*)((void*)TextStore.PwchLineSeparator), 1), num, runInfo.OffsetToFirstCp, runInfo.TextRun, Plsrun.LineBreak, flags, null, false, false, runInfo.TextModifierScope);
			}
			else if ((flags & 512) != 0)
			{
				runInfo = new TextRunInfo(new CharacterBufferRange((char*)((void*)TextStore.PwchParaSeparator), 1), 1, runInfo.OffsetToFirstCp, runInfo.TextRun, Plsrun.ParaBreak, flags, null, false, false, runInfo.TextModifierScope);
			}
			else
			{
				Invariant.Assert((flags & 8) > 0);
				runInfo = new TextRunInfo(new CharacterBufferRange((char*)((void*)TextStore.PwchNbsp), 1), 1, runInfo.OffsetToFirstCp, runInfo.TextRun, runInfo.Plsrun, flags, null, false, false, runInfo.TextModifierScope);
			}
			return runInfo;
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x000D1CD0 File Offset: 0x000D02D0
		private LSRun GrabLSRun(int lscpFetch, out Plsrun plsrun, out int lsrunOffset, out int lsrunLength)
		{
			int num = lscpFetch - this._cpFirst;
			SpanRider spanRider = new SpanRider(this._plsrunVector, this._plsrunVectorLatestPosition, num);
			this._plsrunVectorLatestPosition = spanRider.SpanPosition;
			plsrun = (Plsrun)spanRider.CurrentElement;
			LSRun result;
			if (plsrun < Plsrun.FormatAnchor)
			{
				result = TextStore.ControlRuns[(int)plsrun];
				lsrunOffset = 0;
			}
			else
			{
				result = (LSRun)this._lsrunList[(int)(TextStore.ToIndex(plsrun) - Plsrun.FormatAnchor)];
				lsrunOffset = num - spanRider.CurrentSpanStart;
			}
			if (this._lscpFirstValue != 0)
			{
				plsrun = TextStore.MakePlsrunMarker(plsrun);
			}
			lsrunLength = spanRider.Length;
			return result;
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000D1D6C File Offset: 0x000D036C
		private int GetLastLevel()
		{
			if (this._lscchUpTo > 0)
			{
				SpanRider spanRider = new SpanRider(this._plsrunVector, this._plsrunVectorLatestPosition, this._lscchUpTo - 1);
				this._plsrunVectorLatestPosition = spanRider.SpanPosition;
				return (int)this.GetRun((Plsrun)spanRider.CurrentElement).BidiLevel;
			}
			return this.BaseBidiLevel;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x000D1DC8 File Offset: 0x000D03C8
		private int BaseBidiLevel
		{
			get
			{
				if (!this._settings.Pap.RightToLeft)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x000D1DE0 File Offset: 0x000D03E0
		private int BidiAnalyze(SpanVector runInfoVector, int stringLength, out byte[] bidiLevels)
		{
			SpanRider spanRider = new SpanRider(runInfoVector);
			CharacterBuffer charBuffer;
			int num;
			if (spanRider.Length >= stringLength)
			{
				TextRunInfo textRunInfo = (TextRunInfo)spanRider.CurrentElement;
				if (!textRunInfo.IsSymbol)
				{
					charBuffer = textRunInfo.CharacterBuffer;
					num = textRunInfo.OffsetToFirstChar;
				}
				else
				{
					charBuffer = new StringCharacterBuffer(new string('A', stringLength));
					num = 0;
				}
			}
			else
			{
				int i = 0;
				StringBuilder stringBuilder = new StringBuilder(stringLength);
				while (i < stringLength)
				{
					spanRider.At(i);
					int length = spanRider.Length;
					TextRunInfo textRunInfo2 = (TextRunInfo)spanRider.CurrentElement;
					if (!textRunInfo2.IsSymbol)
					{
						textRunInfo2.CharacterBuffer.AppendToStringBuilder(stringBuilder, textRunInfo2.OffsetToFirstChar, length);
					}
					else
					{
						stringBuilder.Append('A', length);
					}
					i += length;
				}
				charBuffer = new StringCharacterBuffer(stringBuilder.ToString());
				num = 0;
			}
			if (this._bidiState == null)
			{
				this._bidiState = new BidiState(this._settings, this._cpFirst);
			}
			bidiLevels = new byte[stringLength];
			DirectionClass[] array = new DirectionClass[stringLength];
			int num2 = 0;
			for (int j = 0; j < runInfoVector.Count; j++)
			{
				int num3 = 0;
				TextRunInfo textRunInfo3 = (TextRunInfo)runInfoVector[j].element;
				TextModifier textModifier = textRunInfo3.TextRun as TextModifier;
				if (this.IsDirectionalModifier(textModifier))
				{
					bidiLevels[num2] = this.AnalyzeDirectionalModifier(this._bidiState, textModifier.FlowDirection);
					num3 = 1;
				}
				else
				{
					if (!this.IsEndOfDirectionalModifier(textRunInfo3))
					{
						int num4 = num2;
						for (;;)
						{
							CultureInfo specificCulture = CultureMapper.GetSpecificCulture((textRunInfo3.Properties == null) ? null : textRunInfo3.Properties.CultureInfo);
							DirectionClass europeanNumberClassOverride = this._bidiState.GetEuropeanNumberClassOverride(specificCulture);
							for (int k = 0; k < runInfoVector[j].length; k++)
							{
								array[num4 + k] = europeanNumberClassOverride;
							}
							num4 += runInfoVector[j].length;
							if (++j >= runInfoVector.Count)
							{
								break;
							}
							textRunInfo3 = (TextRunInfo)runInfoVector[j].element;
							if (textRunInfo3.Plsrun == Plsrun.Hidden && (this.IsDirectionalModifier(textRunInfo3.TextRun as TextModifier) || this.IsEndOfDirectionalModifier(textRunInfo3)))
							{
								goto IL_22E;
							}
						}
						IL_234:
						Bidi.Flags flags = (j < runInfoVector.Count) ? ((Bidi.Flags)200U) : ((Bidi.Flags)216U);
						Bidi.BidiAnalyzeInternal(charBuffer, num + num2, num4 - num2, 0, flags, this._bidiState, new PartialArray<byte>(bidiLevels, num2, num4 - num2), new PartialArray<DirectionClass>(array, num2, num4 - num2), out num3);
						Invariant.Assert(num3 == num4 - num2 || (flags & Bidi.Flags.IncompleteText) > Bidi.Flags.DirectionLeftToRight);
						goto IL_2A5;
						IL_22E:
						j--;
						goto IL_234;
					}
					bidiLevels[num2] = this.AnalyzeEndOfDirectionalModifier(this._bidiState);
					num3 = 1;
				}
				IL_2A5:
				num2 += num3;
			}
			Invariant.Assert(num2 <= bidiLevels.Length);
			return num2;
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x000D20C0 File Offset: 0x000D06C0
		private byte AnalyzeDirectionalModifier(BidiState state, FlowDirection flowDirection)
		{
			bool pushToGreaterEven = flowDirection == FlowDirection.LeftToRight;
			ulong levelStack = state.LevelStack;
			byte maximumLevel = Bidi.BidiStack.GetMaximumLevel(levelStack);
			byte b;
			if (!Bidi.BidiStack.Push(ref levelStack, pushToGreaterEven, out b))
			{
				ushort overflow = state.Overflow;
				state.Overflow = overflow + 1;
			}
			state.LevelStack = levelStack;
			state.SetLastDirectionClassesAtLevelChange();
			return maximumLevel;
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x000D210C File Offset: 0x000D070C
		private byte AnalyzeEndOfDirectionalModifier(BidiState state)
		{
			if (state.Overflow > 0)
			{
				ushort overflow = state.Overflow;
				state.Overflow = overflow - 1;
				return state.CurrentLevel;
			}
			ulong levelStack = state.LevelStack;
			byte result;
			Invariant.Assert(Bidi.BidiStack.Pop(ref levelStack, out result));
			state.LevelStack = levelStack;
			state.SetLastDirectionClassesAtLevelChange();
			return result;
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x000D215D File Offset: 0x000D075D
		private bool IsEndOfDirectionalModifier(TextRunInfo runInfo)
		{
			return runInfo.TextModifierScope != null && runInfo.TextModifierScope.TextModifier.HasDirectionalEmbedding && runInfo.TextRun is TextEndOfSegment;
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x000D2189 File Offset: 0x000D0789
		private bool IsDirectionalModifier(TextModifier modifier)
		{
			return modifier != null && modifier.HasDirectionalEmbedding;
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x000D2198 File Offset: 0x000D0798
		internal bool InsertFakeLineBreak(int cpLimit)
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < this._plsrunVector.Count)
			{
				Span span = this._plsrunVector[i];
				Plsrun plsrun = (Plsrun)span.element;
				if (plsrun >= Plsrun.FormatAnchor)
				{
					LSRun run = this.GetRun(plsrun);
					if (num + run.Length >= cpLimit)
					{
						this._plsrunVector.Delete(i + 1, this._plsrunVector.Count - (i + 1), ref this._plsrunVectorLatestPosition);
						if (run.Type == Plsrun.Text && num + run.Length > cpLimit)
						{
							run.Truncate(cpLimit - num);
							span.length = run.Length;
						}
						this._lscchUpTo = num2 + run.Length;
						this.CreateReverseLSRuns(this.BaseBidiLevel, (int)run.BidiLevel);
						this._plsrunVectorLatestPosition = this._plsrunVector.SetValue(this._lscchUpTo, 1, Plsrun.FakeLineBreak, this._plsrunVectorLatestPosition);
						this._lscchUpTo++;
						return true;
					}
					num += run.Length;
				}
				num2 += span.length;
				i++;
			}
			return false;
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x000D22BC File Offset: 0x000D08BC
		private bool IsForceBreakRequired(SpanVector runInfoVector, ref int cchToAdd)
		{
			bool result = false;
			int num = 0;
			int num2 = 0;
			while (num2 < runInfoVector.Count && num < cchToAdd)
			{
				Span span = runInfoVector[num2];
				TextRunInfo textRunInfo = (TextRunInfo)span.element;
				int num3 = Math.Min(span.length, cchToAdd - num);
				if (textRunInfo.Plsrun == Plsrun.Text && !TextStore.IsNewline(textRunInfo.CharacterAttributeFlags))
				{
					if (this._accTextLengthSoFar + num3 <= 9600)
					{
						this._accTextLengthSoFar += num3;
					}
					else
					{
						num3 = 9600 - this._accTextLengthSoFar;
						this._accTextLengthSoFar = 9600;
						cchToAdd = num + num3;
						result = true;
					}
				}
				num += num3;
				num2++;
			}
			return result;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000D236C File Offset: 0x000D096C
		private TextStore.NumberContext GetNumberContext(TextModifierScope scope)
		{
			int i = this._cpFirst + this._cchUpTo;
			int num = this._cpNumberContext;
			TextStore.NumberContext numberContext = this._numberContext;
			while (scope != null)
			{
				if (scope.TextModifier.HasDirectionalEmbedding)
				{
					int textSourceCharacterIndex = scope.TextSourceCharacterIndex;
					if (textSourceCharacterIndex >= this._cpNumberContext)
					{
						num = textSourceCharacterIndex;
						numberContext = TextStore.NumberContext.Unknown;
						break;
					}
					break;
				}
				else
				{
					scope = scope.ParentScope;
				}
			}
			bool flag = (scope != null) ? (scope.TextModifier.FlowDirection == FlowDirection.RightToLeft) : this.Pap.RightToLeft;
			while (i > num)
			{
				TextSpan<CultureSpecificCharacterBufferRange> precedingText = this._settings.GetPrecedingText(i);
				if (precedingText.Length <= 0)
				{
					break;
				}
				CharacterBufferRange characterBufferRange = precedingText.Value.CharacterBufferRange;
				if (!characterBufferRange.IsEmpty)
				{
					CharacterBuffer characterBuffer = characterBufferRange.CharacterBuffer;
					int num2 = characterBufferRange.OffsetToFirstChar + characterBufferRange.Length;
					int num3 = num2 - Math.Min(characterBufferRange.Length, i - num);
					int j = num2 - 1;
					while (j >= num3)
					{
						CharacterAttribute characterAttribute = Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(characterBuffer[j]));
						ushort num4 = characterAttribute.Flags & 2052;
						if (num4 != 0)
						{
							if ((num4 & 2048) != 0)
							{
								if (characterAttribute.Script != 1 && characterAttribute.Script != 49)
								{
									return TextStore.NumberContext.European | TextStore.NumberContext.FromLetter;
								}
								return TextStore.NumberContext.Arabic | TextStore.NumberContext.FromLetter;
							}
							else
							{
								if (!flag)
								{
									return TextStore.NumberContext.European | TextStore.NumberContext.FromFlowDirection;
								}
								return TextStore.NumberContext.Arabic | TextStore.NumberContext.FromFlowDirection;
							}
						}
						else
						{
							j--;
						}
					}
				}
				i -= precedingText.Length;
			}
			if (i <= num && (numberContext & TextStore.NumberContext.FromLetter) != TextStore.NumberContext.Unknown)
			{
				return numberContext;
			}
			if (!flag)
			{
				return TextStore.NumberContext.European | TextStore.NumberContext.FromFlowDirection;
			}
			return TextStore.NumberContext.Arabic | TextStore.NumberContext.FromFlowDirection;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x000D24D8 File Offset: 0x000D0AD8
		private void CreateLSRunsUniformBidiLevel(SpanVector runInfoVector, SpanVector textEffectsVector, int runInfoFirstCp, int ichUniform, int cchUniform, int uniformBidiLevel, TextFormattingMode textFormattingMode, bool isSideways, ref int lastBidiLevel)
		{
			int i = 0;
			SpanRider spanRider = new SpanRider(runInfoVector);
			SpanRider spanRider2 = new SpanRider(textEffectsVector);
			while (i < cchUniform)
			{
				spanRider.At(ichUniform + i);
				spanRider2.At(ichUniform + i);
				int num = Math.Min(spanRider.Length, spanRider2.Length);
				int num2 = Math.Min(i + num, cchUniform);
				TextRunInfo textRunInfo = (TextRunInfo)spanRider.CurrentElement;
				IList<TextEffect> textEffects = (IList<TextEffect>)spanRider2.CurrentElement;
				CultureInfo digitCulture = null;
				TextStore.NumberContext numberContext = TextStore.NumberContext.Unknown;
				int num4;
				if ((textRunInfo.CharacterAttributeFlags & 256) != 0)
				{
					if (!textRunInfo.ContextualSubstitution)
					{
						digitCulture = textRunInfo.DigitCulture;
					}
					else
					{
						TextStore.NumberContext numberContext2 = TextStore.NumberContext.Unknown;
						CharacterBuffer characterBuffer = textRunInfo.CharacterBuffer;
						int num3 = ichUniform - spanRider.CurrentSpanStart + textRunInfo.OffsetToFirstChar;
						for (int j = i; j < num2; j++)
						{
							CharacterAttribute characterAttribute = Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(characterBuffer[j + num3]));
							if ((characterAttribute.Flags & 256) != 0)
							{
								if (numberContext == TextStore.NumberContext.Unknown)
								{
									numberContext = this.GetNumberContext(textRunInfo.TextModifierScope);
								}
								if ((numberContext2 & TextStore.NumberContext.Mask) != (numberContext & TextStore.NumberContext.Mask))
								{
									if (numberContext2 != TextStore.NumberContext.Unknown)
									{
										this.CreateLSRuns(textRunInfo, textEffects, digitCulture, ichUniform + i - spanRider.CurrentSpanStart, j - i, uniformBidiLevel, textFormattingMode, isSideways, ref lastBidiLevel, out num4);
										this._cchUpTo += num4;
										i = j;
									}
									digitCulture = (((numberContext & TextStore.NumberContext.Mask) == TextStore.NumberContext.Arabic) ? textRunInfo.DigitCulture : null);
									numberContext2 = numberContext;
								}
							}
							else if ((characterAttribute.Flags & 2048) != 0)
							{
								numberContext = ((characterAttribute.Script == 1 || characterAttribute.Script == 49) ? (TextStore.NumberContext.Arabic | TextStore.NumberContext.FromLetter) : (TextStore.NumberContext.European | TextStore.NumberContext.FromLetter));
							}
						}
					}
				}
				this.CreateLSRuns(textRunInfo, textEffects, digitCulture, ichUniform + i - spanRider.CurrentSpanStart, num2 - i, uniformBidiLevel, textFormattingMode, isSideways, ref lastBidiLevel, out num4);
				this._cchUpTo += num4;
				i = num2;
				if (numberContext != TextStore.NumberContext.Unknown)
				{
					this._numberContext = numberContext;
					this._cpNumberContext = this._cpFirst + this._cchUpTo;
				}
			}
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x000D26D8 File Offset: 0x000D0CD8
		private int CreateReverseLSRuns(int currentBidiLevel, int lastBidiLevel)
		{
			int num = currentBidiLevel - lastBidiLevel;
			Plsrun plsrun;
			if (num > 0)
			{
				plsrun = Plsrun.Reverse;
			}
			else
			{
				plsrun = Plsrun.CloseAnchor;
				num = -num;
			}
			for (int i = 0; i < num; i++)
			{
				this._plsrunVectorLatestPosition = this._plsrunVector.SetValue(this._lscchUpTo, 1, plsrun, this._plsrunVectorLatestPosition);
				this._lscchUpTo++;
			}
			return currentBidiLevel;
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x000D2738 File Offset: 0x000D0D38
		private void CreateLSRuns(TextRunInfo runInfo, IList<TextEffect> textEffects, CultureInfo digitCulture, int offsetToFirstChar, int stringLength, int uniformBidiLevel, TextFormattingMode textFormattingMode, bool isSideways, ref int lastBidiLevel, out int textRunLength)
		{
			LSRun lsrun = null;
			int num = 0;
			textRunLength = 0;
			switch (runInfo.Plsrun)
			{
			case Plsrun.Hidden:
				num = runInfo.Length - offsetToFirstChar;
				textRunLength = num;
				lsrun = new LSRun(runInfo, Plsrun.Hidden, TextStore.PwchHidden, textRunLength, runInfo.OffsetToFirstCp, (byte)uniformBidiLevel);
				break;
			case Plsrun.Text:
			{
				ushort characterAttributeFlags = runInfo.CharacterAttributeFlags;
				Invariant.Assert(!TextStore.IsNewline(characterAttributeFlags));
				if ((characterAttributeFlags & 8) != 0)
				{
					lsrun = new LSRun(runInfo, Plsrun.FormatAnchor, TextStore.PwchNbsp, 1, runInfo.OffsetToFirstCp, (byte)uniformBidiLevel);
					num = (textRunLength = lsrun.StringLength);
				}
				else
				{
					num = stringLength;
					textRunLength = stringLength;
					this.CreateTextLSRuns(runInfo, textEffects, digitCulture, offsetToFirstChar, stringLength, uniformBidiLevel, textFormattingMode, isSideways, ref lastBidiLevel);
				}
				break;
			}
			case Plsrun.InlineObject:
			{
				double toIdeal = TextFormatterImp.ToIdeal;
				lsrun = new LSRun(runInfo, textEffects, Plsrun.InlineObject, runInfo.OffsetToFirstCp, runInfo.Length, (int)Math.Round(toIdeal * runInfo.TextRun.Properties.FontRenderingEmSize), 0, new CharacterBufferRange(runInfo.CharacterBuffer, 0, stringLength), null, toIdeal, (byte)uniformBidiLevel);
				num = stringLength;
				textRunLength = runInfo.Length;
				break;
			}
			case Plsrun.LineBreak:
				uniformBidiLevel = (this.Pap.RightToLeft ? 1 : 0);
				lsrun = this.CreateLineBreakLSRun(runInfo, stringLength, out num, out textRunLength);
				break;
			case Plsrun.ParaBreak:
				lsrun = this.CreateLineBreakLSRun(runInfo, stringLength, out num, out textRunLength);
				break;
			}
			if (lsrun != null)
			{
				if (lastBidiLevel != uniformBidiLevel)
				{
					lastBidiLevel = this.CreateReverseLSRuns(uniformBidiLevel, lastBidiLevel);
				}
				this._plsrunVectorLatestPosition = this._plsrunVector.SetValue(this._lscchUpTo, num, this.AddLSRun(lsrun), this._plsrunVectorLatestPosition);
				this._lscchUpTo += num;
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000D28DC File Offset: 0x000D0EDC
		private void CreateTextLSRuns(TextRunInfo runInfo, IList<TextEffect> textEffects, CultureInfo digitCulture, int offsetToFirstChar, int stringLength, int uniformBidiLevel, TextFormattingMode textFormattingMode, bool isSideways, ref int lastBidiLevel)
		{
			ICollection<TextShapeableSymbols> collection = null;
			ITextSymbols textSymbols = runInfo.TextRun as ITextSymbols;
			if (textSymbols != null)
			{
				bool isRightToLeftParagraph = (runInfo.TextModifierScope != null) ? (runInfo.TextModifierScope.TextModifier.FlowDirection == FlowDirection.RightToLeft) : this._settings.Pap.RightToLeft;
				collection = textSymbols.GetTextShapeableSymbols(this._settings.Formatter.GlyphingCache, new CharacterBufferReference(runInfo.CharacterBuffer, runInfo.OffsetToFirstChar + offsetToFirstChar), stringLength, (uniformBidiLevel & 1) != 0, isRightToLeftParagraph, digitCulture, runInfo.TextModifierScope, textFormattingMode, isSideways);
			}
			else
			{
				TextShapeableSymbols textShapeableSymbols = runInfo.TextRun as TextShapeableSymbols;
				if (textShapeableSymbols != null)
				{
					collection = new TextShapeableSymbols[]
					{
						textShapeableSymbols
					};
				}
			}
			if (collection == null)
			{
				throw new NotSupportedException();
			}
			double toIdeal = TextFormatterImp.ToIdeal;
			int num = 0;
			foreach (TextShapeableSymbols textShapeableSymbols2 in collection)
			{
				int length = textShapeableSymbols2.Length;
				LSRun lsrun = new LSRun(runInfo, textEffects, Plsrun.Text, runInfo.OffsetToFirstCp + offsetToFirstChar + num, length, (int)Math.Round(toIdeal * runInfo.TextRun.Properties.FontRenderingEmSize), runInfo.CharacterAttributeFlags, new CharacterBufferRange(runInfo.CharacterBuffer, runInfo.OffsetToFirstChar + offsetToFirstChar + num, length), textShapeableSymbols2, toIdeal, (byte)uniformBidiLevel);
				if (uniformBidiLevel != lastBidiLevel)
				{
					lastBidiLevel = this.CreateReverseLSRuns(uniformBidiLevel, lastBidiLevel);
				}
				this._plsrunVectorLatestPosition = this._plsrunVector.SetValue(this._lscchUpTo, length, this.AddLSRun(lsrun), this._plsrunVectorLatestPosition);
				this._lscchUpTo += length;
				num += length;
			}
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x000D2A90 File Offset: 0x000D1090
		private LSRun CreateLineBreakLSRun(TextRunInfo runInfo, int stringLength, out int lsrunLength, out int textRunLength)
		{
			lsrunLength = stringLength;
			textRunLength = runInfo.Length;
			return new LSRun(runInfo, null, runInfo.Plsrun, runInfo.OffsetToFirstCp, runInfo.Length, 0, runInfo.CharacterAttributeFlags, new CharacterBufferRange(runInfo.CharacterBuffer, runInfo.OffsetToFirstChar, stringLength), null, TextFormatterImp.ToIdeal, this.Pap.RightToLeft ? 1 : 0);
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x000D2AF4 File Offset: 0x000D10F4
		private Plsrun AddLSRun(LSRun lsrun)
		{
			if (lsrun.Type < Plsrun.FormatAnchor)
			{
				return lsrun.Type;
			}
			Plsrun plsrun = (uint)this._lsrunList.Count + Plsrun.FormatAnchor;
			if (lsrun.IsSymbol)
			{
				plsrun = TextStore.MakePlsrunSymbol(plsrun);
			}
			this._lsrunList.Add(lsrun);
			return plsrun;
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x000D2B3C File Offset: 0x000D113C
		internal int GetExternalCp(int lscp)
		{
			lscp -= this._lscpFirstValue;
			SpanRider spanRider = new SpanRider(this._plsrunVector, this._plsrunVectorLatestPosition, lscp - this._cpFirst);
			this._plsrunVectorLatestPosition = spanRider.SpanPosition;
			return this.GetRun((Plsrun)spanRider.CurrentElement).OffsetToFirstCp + lscp - spanRider.CurrentSpanStart;
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x000D2B9C File Offset: 0x000D119C
		internal LSRun GetRun(Plsrun plsrun)
		{
			plsrun = TextStore.ToIndex(plsrun);
			return (LSRun)(TextStore.IsContent(plsrun) ? this._lsrunList[(int)(plsrun - Plsrun.FormatAnchor)] : TextStore.ControlRuns[(int)plsrun]);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000D2BCA File Offset: 0x000D11CA
		internal static bool IsMarker(Plsrun plsrun)
		{
			return (plsrun & Plsrun.IsMarker) > Plsrun.CloseAnchor;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x000D2BD6 File Offset: 0x000D11D6
		internal static Plsrun MakePlsrunMarker(Plsrun plsrun)
		{
			return plsrun | Plsrun.IsMarker;
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x000D2BDF File Offset: 0x000D11DF
		internal static Plsrun MakePlsrunSymbol(Plsrun plsrun)
		{
			return plsrun | Plsrun.IsSymbol;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x000D2BE8 File Offset: 0x000D11E8
		internal static Plsrun ToIndex(Plsrun plsrun)
		{
			return plsrun & Plsrun.UnmaskAll;
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x000D2BF1 File Offset: 0x000D11F1
		internal static bool IsContent(Plsrun plsrun)
		{
			plsrun = TextStore.ToIndex(plsrun);
			return plsrun >= Plsrun.FormatAnchor;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x000D2C02 File Offset: 0x000D1202
		internal static bool IsSpace(char ch)
		{
			return ch == ' ' || ch == '\u00a0';
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x000D2C13 File Offset: 0x000D1213
		internal static bool IsStrong(char ch)
		{
			return Classification.CharAttributeOf((int)Classification.GetUnicodeClass((int)ch)).ItemClass == 5;
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x000D2C28 File Offset: 0x000D1228
		internal static bool IsNewline(Plsrun plsrun)
		{
			return plsrun == Plsrun.LineBreak || plsrun == Plsrun.ParaBreak;
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x000D2C34 File Offset: 0x000D1234
		internal static bool IsNewline(ushort flags)
		{
			return (flags & 4) != 0 || (flags & 512) > 0;
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x000D2C48 File Offset: 0x000D1248
		internal void AdjustRunsVerticalOffset(int dcpLimit, int height, int baselineOffset, out int cellHeight, out int cellAscent)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			ArrayList arrayList = new ArrayList(3);
			int i = 0;
			int num4 = 0;
			while (i < dcpLimit)
			{
				Span span = this._plsrunVector[num4++];
				LSRun run = this.GetRun((Plsrun)span.element);
				if (run.Type == Plsrun.Text || run.Type == Plsrun.InlineObject)
				{
					if (run.RunProp.BaselineAlignment == BaselineAlignment.Baseline)
					{
						num2 = Math.Max(num2, run.BaselineOffset);
						num3 = Math.Max(num3, run.Descent);
					}
					arrayList.Add(run);
				}
				i += span.length;
			}
			num2 = -num2;
			num = ((height > 0) ? (-baselineOffset) : num2);
			foreach (object obj in arrayList)
			{
				LSRun lsrun = (LSRun)obj;
				BaselineAlignment baselineAlignment = lsrun.RunProp.BaselineAlignment;
				if (baselineAlignment != BaselineAlignment.Top)
				{
					if (baselineAlignment == BaselineAlignment.TextTop)
					{
						num3 = Math.Max(num3, lsrun.Height + num2);
					}
				}
				else
				{
					num3 = Math.Max(num3, lsrun.Height + num);
				}
			}
			int num5 = (height > 0) ? (height - baselineOffset) : num3;
			int num6 = (num + num5) / 2;
			int num7 = num5 / 2;
			int num8 = num * 2 / 3;
			cellAscent = 0;
			int num9 = 0;
			foreach (object obj2 in arrayList)
			{
				LSRun lsrun2 = (LSRun)obj2;
				int num10 = 0;
				switch (lsrun2.RunProp.BaselineAlignment)
				{
				case BaselineAlignment.Top:
					num10 = num + lsrun2.BaselineOffset;
					break;
				case BaselineAlignment.Center:
					num10 = num6 - lsrun2.Height / 2 + lsrun2.BaselineOffset;
					break;
				case BaselineAlignment.Bottom:
					num10 = num5 - lsrun2.Height + lsrun2.BaselineOffset;
					break;
				case BaselineAlignment.TextTop:
					num10 = num2 + lsrun2.BaselineOffset;
					break;
				case BaselineAlignment.TextBottom:
					num10 = num3 - lsrun2.Height + lsrun2.BaselineOffset;
					break;
				case BaselineAlignment.Subscript:
					num10 = num7;
					break;
				case BaselineAlignment.Superscript:
					num10 = num8;
					break;
				}
				lsrun2.Move(num10);
				cellAscent = Math.Max(cellAscent, lsrun2.BaselineOffset - num10);
				num9 = Math.Max(num9, lsrun2.Descent + num10);
			}
			cellHeight = cellAscent + num9;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x000D2ED8 File Offset: 0x000D14D8
		internal char[] CollectRawWord(int lscpCurrent, bool isCurrentAtWordStart, bool isSideways, out int lscpChunk, out int lscchChunk, out CultureInfo textCulture, out int cchWordMax, out SpanVector<int> textVector)
		{
			textVector = default(SpanVector<int>);
			textCulture = null;
			lscpChunk = lscpCurrent;
			lscchChunk = 0;
			cchWordMax = 0;
			Plsrun plsrun;
			int num;
			int num2;
			LSRun lsrun = this.FetchLSRun(lscpCurrent, this.Settings.Formatter.TextFormattingMode, isSideways, out plsrun, out num, out num2);
			if (lsrun == null)
			{
				return null;
			}
			textCulture = lsrun.TextCulture;
			int num3 = 0;
			if (!isCurrentAtWordStart && lscpChunk > this._cpFirst)
			{
				SpanRider spanRider = new SpanRider(this._plsrunVector, this._plsrunVectorLatestPosition);
				int num7;
				for (;;)
				{
					spanRider.At(lscpChunk - this._cpFirst - 1);
					int num4 = spanRider.CurrentSpanStart + this._cpFirst;
					lsrun = this.GetRun((Plsrun)spanRider.CurrentElement);
					if (TextStore.IsNewline(lsrun.Type) || lsrun.Type == Plsrun.InlineObject)
					{
						goto IL_168;
					}
					if (lsrun.Type == Plsrun.Text)
					{
						if (!lsrun.TextCulture.Equals(textCulture))
						{
							goto IL_168;
						}
						int num5 = lscpChunk - num4;
						int num6 = lsrun.OffsetToFirstChar + lscpChunk - this._cpFirst - spanRider.CurrentSpanStart;
						num7 = 0;
						while (num7 < num5 && !TextStore.IsSpace(lsrun.CharacterBuffer[num6 - num7 - 1]))
						{
							num7++;
						}
						num3 += num7;
						if (num7 < num5)
						{
							break;
						}
					}
					Invariant.Assert(num4 < lscpChunk);
					lscpChunk = num4;
					if (lscpChunk <= this._cpFirst || num3 > 80)
					{
						goto IL_168;
					}
				}
				lscpChunk -= num7;
				IL_168:
				this._plsrunVectorLatestPosition = spanRider.SpanPosition;
			}
			if (num3 > 80)
			{
				return null;
			}
			StringBuilder stringBuilder = null;
			int num8 = lscpChunk;
			int num9 = 0;
			int num10 = 0;
			int num13;
			for (;;)
			{
				lsrun = this.FetchLSRun(num8, this.Settings.Formatter.TextFormattingMode, isSideways, out plsrun, out num, out num2);
				if (lsrun == null)
				{
					break;
				}
				int num4 = num8 + num2;
				if (TextStore.IsNewline(lsrun.Type) || lsrun.Type == Plsrun.InlineObject)
				{
					goto IL_2F5;
				}
				if (lsrun.Type == Plsrun.Text)
				{
					if (!lsrun.TextCulture.Equals(textCulture))
					{
						goto IL_2F5;
					}
					int num11 = num4 - num8;
					int num12 = lsrun.OffsetToFirstChar + lsrun.Length - num2;
					num13 = 0;
					if (num9 == 0)
					{
						while (num13 < num11 && TextStore.IsSpace(lsrun.CharacterBuffer[num12 + num13]))
						{
							num13++;
						}
					}
					int num14 = num10;
					char ch;
					while (num13 < num11 && num9 + num13 < 80 && !TextStore.IsSpace(ch = lsrun.CharacterBuffer[num12 + num13]))
					{
						num13++;
						if (TextStore.IsStrong(ch))
						{
							num14++;
						}
						else
						{
							if (num14 > cchWordMax)
							{
								cchWordMax = num14;
							}
							num14 = 0;
						}
					}
					num10 = num14;
					if (num10 > cchWordMax)
					{
						cchWordMax = num10;
					}
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
					}
					lsrun.CharacterBuffer.AppendToStringBuilder(stringBuilder, num12, num13);
					textVector.Set(num9, num13, num8 - lscpChunk);
					num9 += num13;
					if (num13 < num11)
					{
						goto Block_25;
					}
				}
				Invariant.Assert(num4 > num8);
				num8 = num4;
				if (num9 >= 80)
				{
					goto IL_2F5;
				}
			}
			return null;
			Block_25:
			num8 += num13;
			IL_2F5:
			if (stringBuilder == null)
			{
				return null;
			}
			lscchChunk = num8 - lscpChunk;
			Invariant.Assert(stringBuilder.Length == num9);
			char[] array = new char[stringBuilder.Length];
			stringBuilder.CopyTo(0, array, 0, array.Length);
			return array;
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x000D3218 File Offset: 0x000D1818
		internal TextEmbeddedObjectMetrics FormatTextObject(TextEmbeddedObject textObject, int cpFirst, int currentPosition, int rightMargin)
		{
			if (this._textObjectMetricsVector == null)
			{
				this._textObjectMetricsVector = new SpanVector(null);
			}
			SpanRider spanRider = new SpanRider(this._textObjectMetricsVector);
			spanRider.At(cpFirst);
			TextEmbeddedObjectMetrics textEmbeddedObjectMetrics = (TextEmbeddedObjectMetrics)spanRider.CurrentElement;
			if (textEmbeddedObjectMetrics == null)
			{
				int num = this._formatWidth - currentPosition;
				if (num <= 0)
				{
					num = rightMargin - this._formatWidth;
				}
				textEmbeddedObjectMetrics = textObject.Format(this._settings.Formatter.IdealToReal((double)num, this._settings.TextSource.PixelsPerDip));
				if (double.IsPositiveInfinity(textEmbeddedObjectMetrics.Width))
				{
					textEmbeddedObjectMetrics = new TextEmbeddedObjectMetrics(this._settings.Formatter.IdealToReal((double)(1073741822 - currentPosition), this._settings.TextSource.PixelsPerDip), textEmbeddedObjectMetrics.Height, textEmbeddedObjectMetrics.Baseline);
				}
				else if (textEmbeddedObjectMetrics.Width > this._settings.Formatter.IdealToReal((double)(1073741822 - currentPosition), this._settings.TextSource.PixelsPerDip))
				{
					throw new ArgumentException(SR.Get("TextObjectMetrics_WidthOutOfRange"));
				}
				this._textObjectMetricsVector.SetReference(cpFirst, textObject.Length, textEmbeddedObjectMetrics);
			}
			return textEmbeddedObjectMetrics;
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x000D333F File Offset: 0x000D193F
		internal FormatSettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x000D3347 File Offset: 0x000D1947
		internal ParaProp Pap
		{
			get
			{
				return this._settings.Pap;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x000D3354 File Offset: 0x000D1954
		internal int CpFirst
		{
			get
			{
				return this._cpFirst;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x000D335C File Offset: 0x000D195C
		internal SpanVector PlsrunVector
		{
			get
			{
				return this._plsrunVector;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x000D3364 File Offset: 0x000D1964
		internal ArrayList LsrunList
		{
			get
			{
				return this._lsrunList;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x000D336C File Offset: 0x000D196C
		internal int FormatWidth
		{
			get
			{
				return this._formatWidth;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x000D3374 File Offset: 0x000D1974
		// (set) Token: 0x060019A3 RID: 6563 RVA: 0x000D337C File Offset: 0x000D197C
		internal int CchEol
		{
			get
			{
				return this._cchEol;
			}
			set
			{
				this._cchEol = value;
			}
		}

		// Token: 0x04000FAE RID: 4014
		private FormatSettings _settings;

		// Token: 0x04000FAF RID: 4015
		private int _lscpFirstValue;

		// Token: 0x04000FB0 RID: 4016
		private int _cpFirst;

		// Token: 0x04000FB1 RID: 4017
		private int _lscchUpTo;

		// Token: 0x04000FB2 RID: 4018
		private int _cchUpTo;

		// Token: 0x04000FB3 RID: 4019
		private int _cchEol;

		// Token: 0x04000FB4 RID: 4020
		private int _accNominalWidthSoFar;

		// Token: 0x04000FB5 RID: 4021
		private int _accTextLengthSoFar;

		// Token: 0x04000FB6 RID: 4022
		private TextStore.NumberContext _numberContext;

		// Token: 0x04000FB7 RID: 4023
		private int _cpNumberContext;

		// Token: 0x04000FB8 RID: 4024
		private SpanVector _plsrunVector;

		// Token: 0x04000FB9 RID: 4025
		private SpanPosition _plsrunVectorLatestPosition;

		// Token: 0x04000FBA RID: 4026
		private ArrayList _lsrunList;

		// Token: 0x04000FBB RID: 4027
		private BidiState _bidiState;

		// Token: 0x04000FBC RID: 4028
		private TextModifierScope _modifierScope;

		// Token: 0x04000FBD RID: 4029
		private int _formatWidth;

		// Token: 0x04000FBE RID: 4030
		private SpanVector _textObjectMetricsVector;

		// Token: 0x04000FBF RID: 4031
		internal static LSRun[] ControlRuns;

		// Token: 0x04000FC0 RID: 4032
		internal const int LscpFirstMarker = -2147483647;

		// Token: 0x04000FC1 RID: 4033
		internal const int TypicalCharactersPerLine = 100;

		// Token: 0x04000FC2 RID: 4034
		internal const char CharLineSeparator = '\u2028';

		// Token: 0x04000FC3 RID: 4035
		internal const char CharParaSeparator = '\u2029';

		// Token: 0x04000FC4 RID: 4036
		internal const char CharLineFeed = '\n';

		// Token: 0x04000FC5 RID: 4037
		internal const char CharCarriageReturn = '\r';

		// Token: 0x04000FC6 RID: 4038
		internal const char CharTab = '\t';

		// Token: 0x04000FC7 RID: 4039
		internal static IntPtr PwchParaSeparator;

		// Token: 0x04000FC8 RID: 4040
		internal static IntPtr PwchLineSeparator;

		// Token: 0x04000FC9 RID: 4041
		internal static IntPtr PwchNbsp;

		// Token: 0x04000FCA RID: 4042
		internal static IntPtr PwchHidden;

		// Token: 0x04000FCB RID: 4043
		internal static IntPtr PwchObjectTerminator;

		// Token: 0x04000FCC RID: 4044
		internal static IntPtr PwchObjectReplacement;

		// Token: 0x04000FCD RID: 4045
		internal const int MaxCharactersPerLine = 9600;

		// Token: 0x04000FCE RID: 4046
		private const int MaxCchWordToHyphenate = 80;

		// Token: 0x020002AE RID: 686
		private struct TextEffectBoundary : IComparable<TextStore.TextEffectBoundary>
		{
			// Token: 0x06001D9C RID: 7580 RVA: 0x000E1415 File Offset: 0x000DFA15
			internal TextEffectBoundary(int position, bool isStart)
			{
				this._position = position;
				this._isStart = isStart;
			}

			// Token: 0x170005D3 RID: 1491
			// (get) Token: 0x06001D9D RID: 7581 RVA: 0x000E1425 File Offset: 0x000DFA25
			internal int Position
			{
				get
				{
					return this._position;
				}
			}

			// Token: 0x170005D4 RID: 1492
			// (get) Token: 0x06001D9E RID: 7582 RVA: 0x000E142D File Offset: 0x000DFA2D
			internal bool IsStart
			{
				get
				{
					return this._isStart;
				}
			}

			// Token: 0x06001D9F RID: 7583 RVA: 0x000E1435 File Offset: 0x000DFA35
			public int CompareTo(TextStore.TextEffectBoundary other)
			{
				if (this.Position != other.Position)
				{
					return this.Position - other.Position;
				}
				if (this.IsStart == other.IsStart)
				{
					return 0;
				}
				if (!this.IsStart)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x040013ED RID: 5101
			private readonly int _position;

			// Token: 0x040013EE RID: 5102
			private readonly bool _isStart;
		}

		// Token: 0x020002AF RID: 687
		[Flags]
		private enum NumberContext
		{
			// Token: 0x040013F0 RID: 5104
			Unknown = 0,
			// Token: 0x040013F1 RID: 5105
			Arabic = 1,
			// Token: 0x040013F2 RID: 5106
			European = 2,
			// Token: 0x040013F3 RID: 5107
			Mask = 3,
			// Token: 0x040013F4 RID: 5108
			FromLetter = 4,
			// Token: 0x040013F5 RID: 5109
			FromFlowDirection = 8
		}

		// Token: 0x020002B0 RID: 688
		internal enum ObjectId : ushort
		{
			// Token: 0x040013F7 RID: 5111
			Reverse,
			// Token: 0x040013F8 RID: 5112
			MaxNative,
			// Token: 0x040013F9 RID: 5113
			InlineObject = 1,
			// Token: 0x040013FA RID: 5114
			Max,
			// Token: 0x040013FB RID: 5115
			Text_chp = 65535
		}
	}
}
