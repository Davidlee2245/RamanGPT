using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020002B1 RID: 689
	internal sealed class BidiState : Bidi.State
	{
		// Token: 0x06001DA0 RID: 7584 RVA: 0x000E1471 File Offset: 0x000DFA71
		public BidiState(FormatSettings settings, int cpFirst) : this(settings, cpFirst, null)
		{
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x000E147C File Offset: 0x000DFA7C
		public BidiState(FormatSettings settings, int cpFirst, TextModifierScope modifierScope) : base(settings.Pap.RightToLeft)
		{
			this._settings = settings;
			this._cpFirst = cpFirst;
			this.NumberClass = DirectionClass.ClassInvalid;
			this.StrongCharClass = DirectionClass.ClassInvalid;
			while (modifierScope != null && !modifierScope.TextModifier.HasDirectionalEmbedding)
			{
				modifierScope = modifierScope.ParentScope;
			}
			if (modifierScope != null)
			{
				this._cpFirstScope = modifierScope.TextSourceCharacterIndex;
				Bidi.BidiStack bidiStack = new Bidi.BidiStack();
				bidiStack.Init(base.LevelStack);
				ushort overflow = 0;
				BidiState.InitLevelStackFromModifierScope(bidiStack, modifierScope, ref overflow);
				base.LevelStack = bidiStack.GetData();
				base.Overflow = overflow;
			}
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x000E1512 File Offset: 0x000DFB12
		internal void SetLastDirectionClassesAtLevelChange()
		{
			if ((this.CurrentLevel & 1) == 0)
			{
				this.LastStrongClass = DirectionClass.Left;
				this.LastNumberClass = DirectionClass.Left;
				return;
			}
			this.LastStrongClass = DirectionClass.ArabicLetter;
			this.LastNumberClass = DirectionClass.ArabicNumber;
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x000E153B File Offset: 0x000DFB3B
		internal byte CurrentLevel
		{
			get
			{
				return Bidi.BidiStack.GetMaximumLevel(base.LevelStack);
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x000E1548 File Offset: 0x000DFB48
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x000CD15D File Offset: 0x000CB75D
		public override DirectionClass LastNumberClass
		{
			get
			{
				if (this.NumberClass == DirectionClass.ClassInvalid)
				{
					this.GetLastDirectionClasses();
				}
				return this.NumberClass;
			}
			set
			{
				this.NumberClass = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000E1560 File Offset: 0x000DFB60
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x000E1578 File Offset: 0x000DFB78
		public override DirectionClass LastStrongClass
		{
			get
			{
				if (this.StrongCharClass == DirectionClass.ClassInvalid)
				{
					this.GetLastDirectionClasses();
				}
				return this.StrongCharClass;
			}
			set
			{
				this.StrongCharClass = value;
				this.NumberClass = value;
			}
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x000E1588 File Offset: 0x000DFB88
		private void GetLastDirectionClasses()
		{
			DirectionClass directionClass = DirectionClass.ClassInvalid;
			DirectionClass directionClass2 = DirectionClass.ClassInvalid;
			bool flag = true;
			while (flag && this._cpFirst > this._cpFirstScope)
			{
				TextSpan<CultureSpecificCharacterBufferRange> precedingText = this._settings.GetPrecedingText(this._cpFirst);
				CultureSpecificCharacterBufferRange value = precedingText.Value;
				if (precedingText.Length <= 0)
				{
					break;
				}
				if (!value.CharacterBufferRange.IsEmpty)
				{
					flag = Bidi.GetLastStongAndNumberClass(value.CharacterBufferRange, ref directionClass, ref directionClass2);
					if (directionClass != DirectionClass.ClassInvalid)
					{
						this.StrongCharClass = directionClass;
						if (this.NumberClass == DirectionClass.ClassInvalid)
						{
							if (directionClass2 == DirectionClass.EuropeanNumber)
							{
								directionClass2 = this.GetEuropeanNumberClassOverride(CultureMapper.GetSpecificCulture(value.CultureInfo));
							}
							this.NumberClass = directionClass2;
							break;
						}
						break;
					}
				}
				this._cpFirst -= precedingText.Length;
			}
			if (directionClass == DirectionClass.ClassInvalid)
			{
				this.StrongCharClass = (((this.CurrentLevel & 1) == 0) ? DirectionClass.Left : DirectionClass.ArabicLetter);
			}
			if (directionClass2 == DirectionClass.ClassInvalid)
			{
				this.NumberClass = (((this.CurrentLevel & 1) == 0) ? DirectionClass.Left : DirectionClass.ArabicNumber);
			}
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000E167C File Offset: 0x000DFC7C
		private static void InitLevelStackFromModifierScope(Bidi.BidiStack stack, TextModifierScope scope, ref ushort overflowLevels)
		{
			Stack<TextModifier> stack2 = new Stack<TextModifier>(32);
			for (TextModifierScope textModifierScope = scope; textModifierScope != null; textModifierScope = textModifierScope.ParentScope)
			{
				if (textModifierScope.TextModifier.HasDirectionalEmbedding)
				{
					stack2.Push(textModifierScope.TextModifier);
				}
			}
			while (stack2.Count > 0)
			{
				TextModifier textModifier = stack2.Pop();
				if (overflowLevels > 0)
				{
					overflowLevels += 1;
				}
				else if (!stack.Push(textModifier.FlowDirection == FlowDirection.LeftToRight))
				{
					overflowLevels = 1;
				}
			}
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x000E16EC File Offset: 0x000DFCEC
		internal DirectionClass GetEuropeanNumberClassOverride(CultureInfo cultureInfo)
		{
			if (cultureInfo != null && ((cultureInfo.LCID & 255) == 1 || (cultureInfo.LCID & 255) == 41) && (this.CurrentLevel & 1) != 0)
			{
				return DirectionClass.ArabicNumber;
			}
			return DirectionClass.EuropeanNumber;
		}

		// Token: 0x040013FC RID: 5116
		private FormatSettings _settings;

		// Token: 0x040013FD RID: 5117
		private int _cpFirst;

		// Token: 0x040013FE RID: 5118
		private int _cpFirstScope;
	}
}
