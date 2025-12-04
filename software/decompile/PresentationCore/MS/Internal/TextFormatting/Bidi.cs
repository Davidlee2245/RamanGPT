using System;
using System.Collections.Generic;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020001F1 RID: 497
	internal static class Bidi
	{
		// Token: 0x06001831 RID: 6193 RVA: 0x000CB640 File Offset: 0x000C9C40
		static Bidi()
		{
			Bidi.Action = new Bidi.StateMachineAction[,]
			{
				{
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.EN_L,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.NSM_ST,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.EN_AL,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.NSM_ST,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.SEP_ST,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.NSM_ST,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.NUM_NUM,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ES_AN,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.NSM_ST,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.NUM_NUM,
					Bidi.StateMachineAction.ST_ST,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.CS_NUM,
					Bidi.StateMachineAction.ET_EN,
					Bidi.StateMachineAction.NSM_ST,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_ET,
					Bidi.StateMachineAction.ST_ET,
					Bidi.StateMachineAction.ST_ET,
					Bidi.StateMachineAction.EN_ET,
					Bidi.StateMachineAction.ST_ET,
					Bidi.StateMachineAction.SEP_ET,
					Bidi.StateMachineAction.SEP_ET,
					Bidi.StateMachineAction.ET_ET,
					Bidi.StateMachineAction.NSM_ET,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ET
				},
				{
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.NUM_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.ET_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.NUM_NUMSEP,
					Bidi.StateMachineAction.ST_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.ET_NUMSEP,
					Bidi.StateMachineAction.SEP_NUMSEP,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ST
				},
				{
					Bidi.StateMachineAction.ST_N,
					Bidi.StateMachineAction.ST_N,
					Bidi.StateMachineAction.ST_N,
					Bidi.StateMachineAction.EN_N,
					Bidi.StateMachineAction.ST_N,
					Bidi.StateMachineAction.SEP_N,
					Bidi.StateMachineAction.SEP_N,
					Bidi.StateMachineAction.ET_N,
					Bidi.StateMachineAction.NSM_ET,
					Bidi.StateMachineAction.BN_ST,
					Bidi.StateMachineAction.N_ET
				}
			};
			Bidi.NextState = new Bidi.StateMachineState[,]
			{
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ANfCS,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_ENfCS,
					Bidi.StateMachineState.S_ENfCS,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ANfCS,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ENfCS,
					Bidi.StateMachineState.S_N
				},
				{
					Bidi.StateMachineState.S_L,
					Bidi.StateMachineState.S_R,
					Bidi.StateMachineState.S_AN,
					Bidi.StateMachineState.S_EN,
					Bidi.StateMachineState.S_AL,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_ET,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N,
					Bidi.StateMachineState.S_N
				}
			};
			Bidi.ImplictPush = new byte[,]
			{
				{
					0,
					1,
					2,
					2
				},
				{
					1,
					0,
					1,
					1
				}
			};
			Bidi.CharProperty = new byte[,]
			{
				{
					1,
					1,
					0,
					0,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				},
				{
					1,
					1,
					1,
					1,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				},
				{
					1,
					1,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				},
				{
					1,
					1,
					1,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				},
				{
					0,
					0,
					1,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				},
				{
					1,
					1,
					1,
					1,
					1,
					1,
					1,
					1,
					1,
					1,
					1,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0,
					0
				}
			};
			Bidi.ClassToState = new Bidi.StateMachineState[]
			{
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_R,
				Bidi.StateMachineState.S_AN,
				Bidi.StateMachineState.S_EN,
				Bidi.StateMachineState.S_AL,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L,
				Bidi.StateMachineState.S_L
			};
			Bidi.FastPathClass = new byte[]
			{
				2,
				3,
				0,
				0,
				3,
				1,
				1,
				0,
				0,
				0,
				1,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1,
				1,
				1
			};
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000CB6E8 File Offset: 0x000C9CE8
		internal static bool GetLastStongAndNumberClass(CharacterBufferRange charString, ref DirectionClass strongClass, ref DirectionClass numberClass)
		{
			int num;
			for (int i = charString.Length - 1; i >= 0; i -= num)
			{
				int unicodeScalar = (int)charString[i];
				num = 1;
				if ((charString[i] & 'ﰀ') == '\udc00' && i > 0 && (charString[i - 1] & 'ﰀ') == '\ud800')
				{
					unicodeScalar = (int)((int)(charString[i - 1] & 'Ͽ') << 10 | (charString[i] & 'Ͽ')) + 65536;
					num = 2;
				}
				DirectionClass biDi = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(unicodeScalar)).BiDi;
				if (biDi == DirectionClass.ParagraphSeparator)
				{
					return false;
				}
				if (Bidi.CharProperty[1, (int)biDi] == 1)
				{
					if (numberClass == DirectionClass.ClassInvalid)
					{
						numberClass = biDi;
					}
					if (biDi != DirectionClass.EuropeanNumber)
					{
						strongClass = biDi;
						break;
					}
				}
			}
			return true;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x000CB7B0 File Offset: 0x000C9DB0
		private static bool GetFirstStrongCharacter(CharacterBuffer charBuffer, int ichText, int cchText, ref DirectionClass strongClass)
		{
			DirectionClass directionClass = DirectionClass.ClassInvalid;
			int num2;
			for (int i = 0; i < cchText; i += num2)
			{
				int num = (int)charBuffer[ichText + i];
				num2 = 1;
				if ((num & 64512) == 55296)
				{
					num = DoubleWideChar.GetChar(charBuffer, ichText, cchText, i, out num2);
				}
				directionClass = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num)).BiDi;
				if (Bidi.CharProperty[0, (int)directionClass] == 1 || directionClass == DirectionClass.ParagraphSeparator)
				{
					break;
				}
			}
			if (Bidi.CharProperty[0, (int)directionClass] == 1)
			{
				strongClass = directionClass;
				return true;
			}
			return false;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000CB82C File Offset: 0x000C9E2C
		private static void ResolveNeutrals(IList<DirectionClass> characterClass, int classIndex, int count, DirectionClass startClass, DirectionClass endClass, byte runLevel)
		{
			if (characterClass == null || count == 0)
			{
				return;
			}
			DirectionClass directionClass = (startClass == DirectionClass.EuropeanNumber || startClass == DirectionClass.ArabicNumber || startClass == DirectionClass.ArabicLetter) ? DirectionClass.Right : startClass;
			DirectionClass directionClass2 = (endClass == DirectionClass.EuropeanNumber || endClass == DirectionClass.ArabicNumber || endClass == DirectionClass.ArabicLetter) ? DirectionClass.Right : endClass;
			DirectionClass value;
			if (directionClass == directionClass2)
			{
				value = directionClass;
			}
			else
			{
				value = (Bidi.Helper.IsOdd(runLevel) ? DirectionClass.Right : DirectionClass.Left);
			}
			for (int i = 0; i < count; i++)
			{
				characterClass[i + classIndex] = value;
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x000CB894 File Offset: 0x000C9E94
		private static void ChangeType(IList<DirectionClass> characterClass, int classIndex, int count, DirectionClass newClass)
		{
			if (characterClass == null || count == 0)
			{
				return;
			}
			for (int i = 0; i < count; i++)
			{
				characterClass[i + classIndex] = newClass;
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x000CB8C0 File Offset: 0x000C9EC0
		private static int ResolveNeutralAndWeak(IList<DirectionClass> characterClass, int classIndex, int runLength, DirectionClass sor, DirectionClass eor, byte runLevel, Bidi.State stateIn, Bidi.State stateOut, bool previousStrongIsArabic, Bidi.Flags flags)
		{
			int num = -1;
			int num2 = -1;
			DirectionClass lastNumberClass = DirectionClass.ClassInvalid;
			bool flag = false;
			bool flag2 = false;
			int num3 = 0;
			if (runLength == 0)
			{
				return 0;
			}
			DirectionClass directionClass;
			DirectionClass directionClass3;
			DirectionClass directionClass2;
			if (stateIn != null)
			{
				directionClass = stateIn.LastStrongClass;
				if (stateIn.LastNumberClass != DirectionClass.ClassInvalid)
				{
					directionClass2 = (lastNumberClass = (directionClass3 = stateIn.LastNumberClass));
				}
				else
				{
					directionClass3 = (directionClass2 = directionClass);
				}
			}
			else if (previousStrongIsArabic)
			{
				directionClass2 = DirectionClass.ArabicLetter;
				directionClass = sor;
				directionClass3 = sor;
				flag = true;
			}
			else
			{
				directionClass = sor;
				directionClass3 = sor;
				directionClass2 = sor;
			}
			Bidi.StateMachineState stateMachineState = Bidi.ClassToState[(int)directionClass2];
			int i;
			for (i = 0; i < runLength; i++)
			{
				DirectionClass directionClass4 = characterClass[i + classIndex];
				if (Bidi.CharProperty[5, (int)directionClass4] == 0)
				{
					return num3;
				}
				Bidi.StateMachineAction stateMachineAction = Bidi.Action[(int)stateMachineState, (int)directionClass4];
				if (Bidi.CharProperty[4, (int)directionClass4] == 1)
				{
					lastNumberClass = directionClass4;
				}
				if (Bidi.CharProperty[0, (int)directionClass4] == 1)
				{
					flag = false;
				}
				switch (stateMachineAction)
				{
				case Bidi.StateMachineAction.ST_ST:
					if (directionClass4 == DirectionClass.ArabicLetter)
					{
						characterClass[i + classIndex] = DirectionClass.Right;
					}
					if (num2 != -1)
					{
						num = num2;
						Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						num2 = (num = -1);
					}
					if (directionClass4 != DirectionClass.ArabicNumber || (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Right))
					{
						directionClass = directionClass4;
					}
					flag2 = (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Left);
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.ST_ET:
					if (num == -1)
					{
						num = num2;
					}
					if (directionClass4 == DirectionClass.ArabicLetter)
					{
						characterClass[i + classIndex] = DirectionClass.Right;
					}
					Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
					num2 = (num = -1);
					if (directionClass4 != DirectionClass.ArabicNumber || (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Right))
					{
						directionClass = directionClass4;
					}
					flag2 = (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Left);
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.ST_NUMSEP:
				{
					bool flag3 = false;
					if (directionClass4 == DirectionClass.ArabicLetter)
					{
						characterClass[i + classIndex] = DirectionClass.Right;
					}
					if ((directionClass == DirectionClass.ArabicLetter || flag) && ((directionClass4 == DirectionClass.EuropeanNumber && (flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight) || directionClass4 == DirectionClass.ArabicNumber))
					{
						characterClass[i + classIndex] = DirectionClass.ArabicNumber;
						bool flag4 = true;
						int num4 = 0;
						for (int j = num2; j < i; j++)
						{
							if (characterClass[j + classIndex] != DirectionClass.CommonSeparator && characterClass[j + classIndex] != DirectionClass.BoundaryNeutral)
							{
								flag4 = false;
								break;
							}
							if (characterClass[j + classIndex] == DirectionClass.CommonSeparator)
							{
								num4++;
							}
						}
						if (flag4 && num4 == 1)
						{
							Bidi.ChangeType(characterClass, classIndex + num2, i - num2, characterClass[i + classIndex]);
							flag3 = true;
						}
					}
					else if (directionClass == DirectionClass.Left && directionClass4 == DirectionClass.EuropeanNumber)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
					}
					if (!flag3)
					{
						num = num2;
						Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
					}
					num2 = (num = -1);
					if ((directionClass4 != DirectionClass.ArabicNumber || (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Right)) && ((directionClass != DirectionClass.Left && directionClass != DirectionClass.ArabicLetter) || directionClass4 != DirectionClass.EuropeanNumber))
					{
						directionClass = directionClass4;
					}
					flag2 = (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Left);
					directionClass3 = directionClass4;
					if (characterClass[i + classIndex] == DirectionClass.ArabicNumber)
					{
						directionClass4 = DirectionClass.ArabicNumber;
					}
					break;
				}
				case Bidi.StateMachineAction.ST_N:
					if (directionClass4 == DirectionClass.ArabicLetter)
					{
						characterClass[i + classIndex] = DirectionClass.Right;
					}
					Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
					num2 = (num = -1);
					if (directionClass4 != DirectionClass.ArabicNumber || (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Right))
					{
						directionClass = directionClass4;
					}
					flag2 = (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Left);
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.SEP_ST:
					if (num2 != -1)
					{
						num = num2;
						num2 = -1;
					}
					else
					{
						num = i;
					}
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.CS_NUM:
					if (num2 == -1)
					{
						num2 = i;
					}
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.SEP_ET:
					if (num == -1)
					{
						num = num2;
					}
					num2 = -1;
					directionClass3 = DirectionClass.GenericNeutral;
					break;
				case Bidi.StateMachineAction.SEP_NUMSEP:
					num = num2;
					num2 = -1;
					directionClass3 = DirectionClass.GenericNeutral;
					break;
				case Bidi.StateMachineAction.SEP_N:
					num2 = -1;
					break;
				case Bidi.StateMachineAction.ES_AN:
					if (num2 != -1)
					{
						num = num2;
						num2 = -1;
					}
					else
					{
						num = i;
					}
					directionClass3 = DirectionClass.GenericNeutral;
					break;
				case Bidi.StateMachineAction.ET_NUMSEP:
					num = num2;
					num2 = i;
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.ET_EN:
					if (num2 == -1)
					{
						num2 = i;
					}
					if (directionClass != DirectionClass.ArabicLetter && !flag)
					{
						if (directionClass == DirectionClass.Left)
						{
							characterClass[i + classIndex] = DirectionClass.Left;
						}
						else
						{
							characterClass[i + classIndex] = DirectionClass.EuropeanNumber;
						}
						Bidi.ChangeType(characterClass, classIndex + num2, i - num2, characterClass[i + classIndex]);
						num2 = -1;
					}
					directionClass3 = DirectionClass.EuropeanNumber;
					if (i < runLength - 1 && (characterClass[i + 1 + classIndex] == DirectionClass.EuropeanSeparator || characterClass[i + 1 + classIndex] == DirectionClass.CommonSeparator))
					{
						characterClass[i + 1 + classIndex] = DirectionClass.GenericNeutral;
					}
					break;
				case Bidi.StateMachineAction.ET_N:
					if (num2 == -1)
					{
						num2 = i;
					}
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.NUM_NUMSEP:
					if (directionClass == DirectionClass.ArabicLetter || flag || flag2)
					{
						if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight)
						{
							characterClass[i + classIndex] = DirectionClass.ArabicNumber;
						}
					}
					else if (directionClass == DirectionClass.Left)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
					}
					else
					{
						directionClass = directionClass4;
					}
					Bidi.ChangeType(characterClass, classIndex + num2, i - num2, characterClass[i + classIndex]);
					num2 = -1;
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.NUM_NUM:
					if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight && (directionClass == DirectionClass.ArabicLetter || flag))
					{
						characterClass[i + classIndex] = DirectionClass.ArabicNumber;
						directionClass4 = DirectionClass.ArabicNumber;
					}
					else if (directionClass == DirectionClass.Left)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
					}
					if (num2 != -1)
					{
						num = num2;
						Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						num2 = (num = -1);
					}
					flag2 = (directionClass4 == DirectionClass.ArabicNumber && directionClass == DirectionClass.Left);
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.EN_L:
					if (directionClass == DirectionClass.Left)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
					}
					if (num2 != -1)
					{
						num = num2;
						Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						num2 = (num = -1);
					}
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.EN_AL:
					if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight)
					{
						characterClass[i + classIndex] = DirectionClass.ArabicNumber;
					}
					else
					{
						stateMachineState = Bidi.StateMachineState.S_L;
					}
					if (num2 != -1)
					{
						num = num2;
						Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						num2 = (num = -1);
					}
					directionClass3 = characterClass[i + classIndex];
					break;
				case Bidi.StateMachineAction.EN_ET:
					if (directionClass == DirectionClass.ArabicLetter || flag)
					{
						if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight)
						{
							characterClass[i + classIndex] = DirectionClass.ArabicNumber;
							directionClass4 = DirectionClass.ArabicNumber;
						}
						if (num == -1)
						{
							Bidi.ResolveNeutrals(characterClass, classIndex + num2, i - num2, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						}
						else
						{
							Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						}
					}
					else if (directionClass == DirectionClass.Left)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
						Bidi.ChangeType(characterClass, classIndex + num2, i - num2, characterClass[i + classIndex]);
						if (num != -1)
						{
							Bidi.ResolveNeutrals(characterClass, classIndex + num, num2 - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
						}
						flag2 = false;
					}
					else
					{
						Bidi.ChangeType(characterClass, classIndex + num2, i - num2, DirectionClass.EuropeanNumber);
						if (num != -1)
						{
							Bidi.ResolveNeutrals(characterClass, classIndex + num, num2 - num, flag2 ? DirectionClass.ArabicNumber : directionClass, directionClass4, runLevel);
						}
					}
					num2 = (num = -1);
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.EN_N:
					if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight && (directionClass == DirectionClass.ArabicLetter || flag))
					{
						characterClass[i + classIndex] = DirectionClass.ArabicNumber;
						directionClass4 = DirectionClass.ArabicNumber;
					}
					else if (directionClass == DirectionClass.Left)
					{
						characterClass[i + classIndex] = DirectionClass.Left;
					}
					Bidi.ResolveNeutrals(characterClass, classIndex + num, i - num, flag2 ? DirectionClass.ArabicNumber : directionClass, characterClass[i + classIndex], runLevel);
					num2 = (num = -1);
					flag2 = false;
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.BN_ST:
					if (num2 == -1)
					{
						num2 = i;
					}
					break;
				case Bidi.StateMachineAction.NSM_ST:
					if (directionClass == DirectionClass.ArabicLetter)
					{
						if (directionClass3 == DirectionClass.EuropeanNumber)
						{
							if ((flags & Bidi.Flags.OverrideEuropeanNumberResolution) == Bidi.Flags.DirectionLeftToRight)
							{
								characterClass[i + classIndex] = DirectionClass.ArabicNumber;
							}
							else
							{
								characterClass[i + classIndex] = DirectionClass.EuropeanNumber;
							}
						}
						else if (directionClass3 != DirectionClass.ArabicNumber)
						{
							characterClass[i + classIndex] = DirectionClass.Right;
						}
						else
						{
							characterClass[i + classIndex] = DirectionClass.ArabicNumber;
						}
					}
					else
					{
						characterClass[i + classIndex] = ((flag2 || directionClass3 == DirectionClass.ArabicNumber) ? DirectionClass.ArabicNumber : ((directionClass3 == DirectionClass.EuropeanNumber && directionClass != DirectionClass.Left) ? DirectionClass.EuropeanNumber : directionClass));
					}
					if (num2 != -1)
					{
						Bidi.ChangeType(characterClass, classIndex + num2, i - num2, characterClass[i + classIndex]);
						num2 = -1;
					}
					break;
				case Bidi.StateMachineAction.NSM_ET:
					characterClass[i + classIndex] = directionClass3;
					break;
				case Bidi.StateMachineAction.N_ST:
					if (num2 != -1)
					{
						num = num2;
						num2 = -1;
					}
					else
					{
						num = i;
					}
					directionClass3 = directionClass4;
					break;
				case Bidi.StateMachineAction.N_ET:
					if (num == -1 && num2 != -1)
					{
						num = num2;
					}
					num2 = -1;
					directionClass3 = directionClass4;
					break;
				}
				stateMachineState = Bidi.NextState[(int)stateMachineState, (int)directionClass4];
				num3 = ((Math.Max(num, num2) == -1) ? (i + 1) : ((Math.Min(num, num2) == -1) ? Math.Max(num, num2) : Math.Min(num, num2)));
			}
			if (stateOut != null)
			{
				stateOut.LastStrongClass = directionClass;
				stateOut.LastNumberClass = lastNumberClass;
				return num3;
			}
			if (num3 != i)
			{
				Bidi.ResolveNeutrals(characterClass, classIndex + num3, i - num3, flag2 ? DirectionClass.ArabicNumber : directionClass, eor, runLevel);
			}
			return i;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x000CC164 File Offset: 0x000CA764
		private static void ResolveImplictLevels(IList<DirectionClass> characterClass, CharacterBuffer charBuffer, int ichText, int runLength, IList<byte> levels, int index, byte paragraphEmbeddingLevel)
		{
			if (runLength == 0)
			{
				return;
			}
			for (int i = runLength - 1; i >= 0; i--)
			{
				Invariant.Assert(Bidi.CharProperty[3, (int)characterClass[i + index]] == 1, "Cannot have unresolved classes during implict levels resolution");
				int num = (int)charBuffer[ichText + index + i];
				int num2 = 1;
				if ((num & 64512) == 56320 && i > 0 && (charBuffer[ichText + index + i - 1] & 'ﰀ') == '\ud800')
				{
					num = (int)((int)(charBuffer[ichText + index + i - 1] & 'Ͽ') << 10 | (charBuffer[ichText + index + i] & 'Ͽ')) + 65536;
					num2 = 2;
				}
				DirectionClass biDi = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num)).BiDi;
				if (biDi == DirectionClass.ParagraphSeparator || biDi == DirectionClass.SegmentSeparator)
				{
					levels[i + index] = paragraphEmbeddingLevel;
				}
				else
				{
					levels[i + index] = Bidi.ImplictPush[Bidi.Helper.IsOdd(levels[i + index]) ? 1 : 0, (int)characterClass[index + i]] + levels[i + index];
				}
				if (num2 > 1)
				{
					levels[i + index - 1] = levels[i + index];
					i--;
				}
			}
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x000CC2A8 File Offset: 0x000CA8A8
		public static bool Analyze(char[] chars, int cchText, int cchTextMaxHint, Bidi.Flags flags, Bidi.State state, out byte[] levels, out int cchResolved)
		{
			DirectionClass[] array = new DirectionClass[cchText];
			levels = new byte[cchText];
			return Bidi.BidiAnalyzeInternal(new CharArrayCharacterBuffer(chars), 0, cchText, cchTextMaxHint, flags, state, levels, new PartialArray<DirectionClass>(array), out cchResolved);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x000CC2E8 File Offset: 0x000CA8E8
		internal static bool BidiAnalyzeInternal(CharacterBuffer charBuffer, int ichText, int cchText, int cchTextMaxHint, Bidi.Flags flags, Bidi.State state, IList<byte> levels, IList<DirectionClass> characterClass, out int cchResolved)
		{
			Bidi.State state2 = null;
			Bidi.State state3 = null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Invariant.Assert(levels != null && levels.Count >= cchText);
			Invariant.Assert(characterClass != null && characterClass.Count >= cchText);
			cchResolved = 0;
			if (charBuffer == null || cchText <= 0 || charBuffer.Count < cchText || (((flags & Bidi.Flags.ContinueAnalysis) != Bidi.Flags.DirectionLeftToRight || (flags & Bidi.Flags.IncompleteText) != Bidi.Flags.DirectionLeftToRight) && state == null))
			{
				return false;
			}
			int num5;
			if ((flags & Bidi.Flags.MaximumHint) != Bidi.Flags.DirectionLeftToRight && cchTextMaxHint > 0 && cchTextMaxHint < cchText)
			{
				if (cchTextMaxHint > 1 && (charBuffer[ichText + cchTextMaxHint - 2] & 'ﰀ') == '\ud800')
				{
					cchTextMaxHint--;
				}
				int i = cchTextMaxHint - 1;
				int num4 = (int)charBuffer[ichText + i];
				num5 = 1;
				if ((num4 & 64512) == 55296)
				{
					num4 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, i, out num5);
				}
				DirectionClass directionClass = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num4)).BiDi;
				i += num5;
				if (Bidi.CharProperty[1, (int)directionClass] == 1)
				{
					while (i < cchText)
					{
						if (i - cchTextMaxHint >= 20)
						{
							break;
						}
						num4 = (int)charBuffer[ichText + i];
						num5 = 1;
						if ((num4 & 64512) == 55296)
						{
							num4 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, i, out num5);
						}
						if (directionClass != Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num4)).BiDi)
						{
							break;
						}
						i += num5;
					}
				}
				else
				{
					while (i < cchText)
					{
						num4 = (int)charBuffer[ichText + i];
						num5 = 1;
						if ((num4 & 64512) == 55296)
						{
							num4 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, i, out num5);
						}
						if (Bidi.CharProperty[1, (int)Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num4)).BiDi] == 1)
						{
							break;
						}
						i += num5;
					}
					i++;
				}
				cchText = Math.Min(cchText, i);
			}
			Bidi.BidiStack bidiStack = new Bidi.BidiStack();
			if ((flags & Bidi.Flags.IncompleteText) != Bidi.Flags.DirectionLeftToRight)
			{
				int num6 = (int)charBuffer[ichText + cchText - 1];
				if (cchText > 1 && (charBuffer[ichText + cchText - 2] & 'ﰀ') == '\ud800' && (charBuffer[ichText + cchText - 1] & 'ﰀ') == '\udc00')
				{
					num6 = 65536 + (int)((int)(charBuffer[ichText + cchText - 2] & 'Ͽ') << 10 | (charBuffer[ichText + cchText - 1] & 'Ͽ'));
				}
				if (DirectionClass.ParagraphSeparator != Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num6)).BiDi)
				{
					state3 = state;
				}
			}
			if ((flags & Bidi.Flags.ContinueAnalysis) != Bidi.Flags.DirectionLeftToRight)
			{
				int num6 = (int)charBuffer[ichText];
				if (cchText > 1 && (charBuffer[ichText] & 'ﰀ') == '\ud800' && (charBuffer[ichText + 1] & 'ﰀ') == '\udc00')
				{
					num6 = 65536 + (int)((int)(charBuffer[ichText] & 'Ͽ') << 10 | (charBuffer[ichText + 1] & 'Ͽ'));
				}
				DirectionClass directionClass = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num6)).BiDi;
				state2 = state;
				switch (directionClass)
				{
				case DirectionClass.Left:
				case DirectionClass.Right:
				case DirectionClass.ArabicNumber:
				case DirectionClass.ArabicLetter:
					state2.LastNumberClass = directionClass;
					state2.LastStrongClass = directionClass;
					break;
				case DirectionClass.EuropeanNumber:
					state2.LastNumberClass = directionClass;
					break;
				}
			}
			byte b;
			ushort num7;
			ulong num8;
			Bidi.OverrideClass overrideClass;
			if (state2 != null)
			{
				if (!bidiStack.Init(state2.LevelStack))
				{
					cchResolved = 0;
					return false;
				}
				b = bidiStack.GetCurrentLevel();
				num7 = state2.Overflow;
				num8 = state2.OverrideLevels;
				overrideClass = (Bidi.Helper.IsBitSet(num8, b) ? (Bidi.Helper.IsOdd(b) ? Bidi.OverrideClass.OverrideClassRight : Bidi.OverrideClass.OverrideClassLeft) : Bidi.OverrideClass.OverrideClassNeutral);
			}
			else
			{
				b = 0;
				if ((flags & Bidi.Flags.FirstStrongAsBaseDirection) != Bidi.Flags.DirectionLeftToRight)
				{
					DirectionClass directionClass2 = DirectionClass.ClassInvalid;
					if (Bidi.GetFirstStrongCharacter(charBuffer, ichText, cchText, ref directionClass2) && directionClass2 != DirectionClass.Left)
					{
						b = 1;
					}
				}
				else if ((flags & Bidi.Flags.DirectionRightToLeft) != Bidi.Flags.DirectionLeftToRight)
				{
					b = 1;
				}
				bidiStack.Init((ulong)b + 1UL);
				num7 = 0;
				num8 = 0UL;
				overrideClass = Bidi.OverrideClass.OverrideClassNeutral;
			}
			byte stackBottom = bidiStack.GetStackBottom();
			int j = -1;
			byte b2;
			byte b3;
			byte b5;
			byte b4;
			DirectionClass directionClass3;
			if (Bidi.Helper.IsOdd(b))
			{
				b2 = b;
				b3 = b + 1;
				b4 = (b5 = 3);
				if (state2 != null)
				{
					directionClass3 = state2.LastStrongClass;
				}
				else
				{
					directionClass3 = DirectionClass.Right;
				}
			}
			else
			{
				b3 = b;
				b2 = b + 1;
				b4 = (b5 = 2);
				if (state2 != null)
				{
					directionClass3 = state2.LastStrongClass;
				}
				else
				{
					directionClass3 = DirectionClass.Left;
				}
			}
			if (state2 != null && (Bidi.FastPathClass[(int)directionClass3] & 2) == 2)
			{
				b5 = Bidi.FastPathClass[(int)directionClass3];
			}
			DirectionClass directionClass4 = DirectionClass.GenericNeutral;
			int k = 0;
			num5 = 1;
			int l = k;
			while (l < cchText)
			{
				int num9 = (int)charBuffer[ichText + l];
				if ((num9 & 64512) == 55296)
				{
					num9 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, k, out num5);
				}
				if (num9 != (int)Bidi.CharHidden)
				{
					directionClass4 = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num9)).BiDi;
					if (directionClass4 == DirectionClass.EuropeanNumber && (flags & Bidi.Flags.OverrideEuropeanNumberResolution) != Bidi.Flags.DirectionLeftToRight)
					{
						directionClass4 = characterClass[l];
					}
					IL_582:
					while (k < cchText)
					{
						num5 = 1;
						int num6 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, k, out num5);
						DirectionClass directionClass = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num6)).BiDi;
						if (num6 == (int)Bidi.CharHidden)
						{
							directionClass = directionClass4;
						}
						if (Bidi.FastPathClass[(int)directionClass] == 0)
						{
							break;
						}
						characterClass[k] = directionClass;
						directionClass4 = directionClass;
						if (Bidi.FastPathClass[(int)directionClass] == 1)
						{
							if (directionClass != DirectionClass.EuropeanSeparator && directionClass != DirectionClass.CommonSeparator)
							{
								characterClass[k] = DirectionClass.GenericNeutral;
							}
							if (j == -1)
							{
								j = k;
							}
						}
						else
						{
							if (j != -1)
							{
								byte value;
								if (b5 != Bidi.FastPathClass[(int)directionClass])
								{
									value = b;
								}
								else
								{
									value = ((b5 == 2) ? b3 : b2);
								}
								while (j < k)
								{
									levels[j] = value;
									j++;
								}
								j = -1;
							}
							b5 = Bidi.FastPathClass[(int)directionClass];
							levels[k] = ((b5 == 2) ? b3 : b2);
							if (num5 == 2)
							{
								levels[k + 1] = levels[k];
							}
							directionClass3 = directionClass;
						}
						k += num5;
					}
					if (k < cchText)
					{
						for (int m = 0; m < k; m++)
						{
							levels[m] = b;
						}
						byte value2 = b;
						int[] array = new int[cchText];
						while (k < cchText)
						{
							int num10 = (int)charBuffer[ichText + k];
							num5 = 1;
							if ((num10 & 64512) == 55296)
							{
								num10 = DoubleWideChar.GetChar(charBuffer, ichText, cchText, k, out num5);
							}
							DirectionClass directionClass5 = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(num10)).BiDi;
							levels[k] = bidiStack.GetCurrentLevel();
							if (num10 == (int)Bidi.CharHidden)
							{
								directionClass5 = directionClass4;
							}
							switch (directionClass5)
							{
							case DirectionClass.ParagraphSeparator:
								levels[k] = byte.MaxValue;
								array[num3] = k;
								if (k != cchText - 1)
								{
									num3++;
								}
								bidiStack.Init((ulong)b + 1UL);
								num8 = 0UL;
								overrideClass = Bidi.OverrideClass.OverrideClassNeutral;
								num7 = 0;
								goto IL_6DF;
							case DirectionClass.LeftToRightEmbedding:
							case DirectionClass.RightToLeftEmbedding:
								characterClass[k] = DirectionClass.BoundaryNeutral;
								if ((flags & Bidi.Flags.IgnoreDirectionalControls) == Bidi.Flags.DirectionLeftToRight)
								{
									if (!bidiStack.Push(directionClass5 == DirectionClass.LeftToRightEmbedding))
									{
										num7 += 1;
									}
									else
									{
										array[num3] = k;
										if (k != cchText - 1)
										{
											num3++;
										}
										num2++;
									}
									overrideClass = Bidi.OverrideClass.OverrideClassNeutral;
									levels[k] = value2;
								}
								break;
							case DirectionClass.LeftToRightOverride:
							case DirectionClass.RightToLeftOverride:
								characterClass[k] = DirectionClass.BoundaryNeutral;
								if ((flags & Bidi.Flags.IgnoreDirectionalControls) == Bidi.Flags.DirectionLeftToRight)
								{
									if (!bidiStack.Push(directionClass5 == DirectionClass.LeftToRightOverride))
									{
										num7 += 1;
									}
									else
									{
										Bidi.Helper.ResetBit(ref num8, (int)bidiStack.GetCurrentLevel());
										overrideClass = ((directionClass5 == DirectionClass.LeftToRightOverride) ? Bidi.OverrideClass.OverrideClassLeft : Bidi.OverrideClass.OverrideClassRight);
										array[num3] = k;
										if (k != cchText - 1)
										{
											num3++;
										}
										num2++;
									}
									levels[k] = value2;
								}
								break;
							case DirectionClass.PopDirectionalFormat:
								characterClass[k] = DirectionClass.BoundaryNeutral;
								if ((flags & Bidi.Flags.IgnoreDirectionalControls) == Bidi.Flags.DirectionLeftToRight)
								{
									if (num7 != 0)
									{
										num7 -= 1;
									}
									else if (bidiStack.Pop())
									{
										int currentLevel = (int)bidiStack.GetCurrentLevel();
										overrideClass = (Bidi.Helper.IsBitSet(num8, currentLevel) ? (Bidi.Helper.IsOdd(currentLevel) ? Bidi.OverrideClass.OverrideClassRight : Bidi.OverrideClass.OverrideClassLeft) : Bidi.OverrideClass.OverrideClassNeutral);
										if (num2 > 0)
										{
											num3--;
											num2--;
										}
										else
										{
											array[num3] = k;
											if (k != cchText - 1)
											{
												num3++;
											}
										}
									}
									levels[k] = value2;
								}
								break;
							case DirectionClass.SegmentSeparator:
							case DirectionClass.WhiteSpace:
							case DirectionClass.OtherNeutral:
								goto IL_6DF;
							default:
								num2 = 0;
								if (directionClass5 == DirectionClass.EuropeanNumber && (flags & Bidi.Flags.OverrideEuropeanNumberResolution) != Bidi.Flags.DirectionLeftToRight)
								{
									Invariant.Assert(characterClass[k] == DirectionClass.ArabicNumber || characterClass[k] == DirectionClass.EuropeanNumber);
								}
								else
								{
									characterClass[k] = directionClass5;
								}
								if (overrideClass != Bidi.OverrideClass.OverrideClassNeutral)
								{
									characterClass[k] = ((overrideClass == Bidi.OverrideClass.OverrideClassLeft) ? DirectionClass.Left : DirectionClass.Right);
								}
								if (k > 0 && characterClass[k - 1] == DirectionClass.BoundaryNeutral && levels[k - 1] < levels[k])
								{
									levels[k - 1] = levels[k];
								}
								break;
							}
							IL_92B:
							value2 = levels[k];
							if (num5 > 1)
							{
								levels[k + 1] = levels[k];
								characterClass[k + 1] = characterClass[k];
							}
							directionClass4 = characterClass[k];
							k += num5;
							continue;
							IL_6DF:
							characterClass[k] = DirectionClass.GenericNeutral;
							if (k > 0 && characterClass[k - 1] == DirectionClass.BoundaryNeutral && levels[k - 1] < levels[k] && levels[k] != 255)
							{
								levels[k - 1] = levels[k];
							}
							num2 = 0;
							goto IL_92B;
						}
						num3++;
						if (state3 != null)
						{
							state3.LevelStack = bidiStack.GetData();
							state3.OverrideLevels = num8;
							state3.Overflow = num7;
						}
						byte val = b;
						bool flag = false;
						for (k = 0; k < num3; k++)
						{
							bool flag2 = levels[array[k]] == byte.MaxValue;
							if (flag2)
							{
								levels[array[k]] = b;
							}
							int num11 = (k == 0) ? 0 : (array[k - 1] + 1);
							int num12 = (k != num3 - 1) ? (flag2 ? 1 : 0) : 0;
							int num13 = (k == num3 - 1) ? (cchText - num11 - num12) : (array[k] - num11 + 1 - num12);
							bool flag3 = num3 - 1 == k && (flags & Bidi.Flags.IncompleteText) != Bidi.Flags.DirectionLeftToRight && state3 != null;
							bool flag4 = k == 0 && state2 != null;
							DirectionClass sor;
							if (k == 0 || flag)
							{
								sor = (Bidi.Helper.IsOdd(Math.Max(b, levels[num11])) ? DirectionClass.Right : DirectionClass.Left);
							}
							else
							{
								sor = (Bidi.Helper.IsOdd(Math.Max(val, levels[num11])) ? DirectionClass.Right : DirectionClass.Left);
							}
							val = levels[num11];
							DirectionClass eor;
							if (num3 - 1 == k || flag2)
							{
								eor = (Bidi.Helper.IsOdd(Math.Max(levels[num11], b)) ? DirectionClass.Right : DirectionClass.Left);
							}
							else
							{
								int num14 = k + 1;
								while (num14 < num3 - 1 && array[num14] - array[num14 - 1] == 1 && characterClass[array[num14]] == DirectionClass.BoundaryNeutral)
								{
									num14++;
								}
								eor = (Bidi.Helper.IsOdd(Math.Max(levels[num11], levels[array[num14 - 1] + 1])) ? DirectionClass.Right : DirectionClass.Left);
							}
							int num15 = Bidi.ResolveNeutralAndWeak(characterClass, num11, num13, sor, eor, levels[num11], flag4 ? state2 : null, flag3 ? state3 : null, k == 0 && state2 == null && (flags & Bidi.Flags.PreviousStrongIsArabic) > Bidi.Flags.DirectionLeftToRight, flags);
							if (flag3)
							{
								num = num13 - num15;
							}
							Bidi.ResolveImplictLevels(characterClass, charBuffer, ichText, num13 - num, levels, num11, stackBottom);
							flag = flag2;
						}
						cchResolved = cchText - num;
						if ((flags & Bidi.Flags.IncompleteText) != Bidi.Flags.DirectionLeftToRight && state3 == null)
						{
							state.OverrideLevels = 0UL;
							state.Overflow = 0;
							if ((stackBottom & 1) != 0)
							{
								state.LastStrongClass = DirectionClass.Right;
								state.LastNumberClass = DirectionClass.Right;
								state.LevelStack = 2UL;
							}
							else
							{
								state.LastStrongClass = DirectionClass.Left;
								state.LastNumberClass = DirectionClass.Left;
								state.LevelStack = 1UL;
							}
						}
						return true;
					}
					cchResolved = cchText;
					if (state != null)
					{
						state.LastStrongClass = directionClass3;
					}
					if (j != -1)
					{
						if ((flags & Bidi.Flags.IncompleteText) == Bidi.Flags.DirectionLeftToRight)
						{
							byte value;
							if (b5 != b4)
							{
								value = b;
							}
							else
							{
								value = ((b5 == 2) ? b3 : b2);
							}
							while (j < cchText)
							{
								levels[j] = value;
								j++;
							}
						}
						else
						{
							cchResolved = j;
						}
					}
					return true;
				}
				else
				{
					l += num5;
				}
			}
			goto IL_582;
		}

		// Token: 0x04000F04 RID: 3844
		private static readonly Bidi.StateMachineAction[,] Action;

		// Token: 0x04000F05 RID: 3845
		private static readonly Bidi.StateMachineState[,] NextState;

		// Token: 0x04000F06 RID: 3846
		private static readonly byte[,] ImplictPush;

		// Token: 0x04000F07 RID: 3847
		private static readonly byte[,] CharProperty;

		// Token: 0x04000F08 RID: 3848
		private static readonly Bidi.StateMachineState[] ClassToState;

		// Token: 0x04000F09 RID: 3849
		private static readonly byte[] FastPathClass;

		// Token: 0x04000F0A RID: 3850
		private static char CharHidden = char.MaxValue;

		// Token: 0x04000F0B RID: 3851
		private const byte ParagraphTerminatorLevel = 255;

		// Token: 0x04000F0C RID: 3852
		private const int PositionInvalid = -1;

		// Token: 0x04000F0D RID: 3853
		private const byte BaseLevelLeft = 0;

		// Token: 0x04000F0E RID: 3854
		private const byte BaseLevelRight = 1;

		// Token: 0x04000F0F RID: 3855
		private const uint EmptyStack = 0U;

		// Token: 0x04000F10 RID: 3856
		private const uint StackLtr = 1U;

		// Token: 0x04000F11 RID: 3857
		private const uint StackRtl = 2U;

		// Token: 0x04000F12 RID: 3858
		private const int MaxLevel = 63;

		// Token: 0x020001F2 RID: 498
		private static class Helper
		{
			// Token: 0x0600183A RID: 6202 RVA: 0x000CCEDC File Offset: 0x000CB4DC
			public static ulong LeftShift(ulong x, byte y)
			{
				return x << (int)y;
			}

			// Token: 0x0600183B RID: 6203 RVA: 0x000CCEDC File Offset: 0x000CB4DC
			public static ulong LeftShift(ulong x, int y)
			{
				return x << y;
			}

			// Token: 0x0600183C RID: 6204 RVA: 0x000CCEE4 File Offset: 0x000CB4E4
			public static void SetBit(ref ulong x, byte y)
			{
				x |= Bidi.Helper.LeftShift(1UL, y);
			}

			// Token: 0x0600183D RID: 6205 RVA: 0x000CCEF3 File Offset: 0x000CB4F3
			public static void ResetBit(ref ulong x, int y)
			{
				x &= ~Bidi.Helper.LeftShift(1UL, y);
			}

			// Token: 0x0600183E RID: 6206 RVA: 0x000CCF03 File Offset: 0x000CB503
			public static bool IsBitSet(ulong x, byte y)
			{
				return (x & Bidi.Helper.LeftShift(1UL, y)) > 0UL;
			}

			// Token: 0x0600183F RID: 6207 RVA: 0x000CCF13 File Offset: 0x000CB513
			public static bool IsBitSet(ulong x, int y)
			{
				return (x & Bidi.Helper.LeftShift(1UL, y)) > 0UL;
			}

			// Token: 0x06001840 RID: 6208 RVA: 0x000CCF23 File Offset: 0x000CB523
			public static bool IsOdd(byte x)
			{
				return (x & 1) > 0;
			}

			// Token: 0x06001841 RID: 6209 RVA: 0x000CCF23 File Offset: 0x000CB523
			public static bool IsOdd(int x)
			{
				return (x & 1) != 0;
			}
		}

		// Token: 0x020001F3 RID: 499
		internal class BidiStack
		{
			// Token: 0x06001842 RID: 6210 RVA: 0x000CCF2B File Offset: 0x000CB52B
			public BidiStack()
			{
				this.currentStackLevel = 0;
			}

			// Token: 0x06001843 RID: 6211 RVA: 0x000CCF3C File Offset: 0x000CB53C
			public bool Init(ulong initialStack)
			{
				byte maximumLevel = Bidi.BidiStack.GetMaximumLevel(initialStack);
				byte minimumLevel = Bidi.BidiStack.GetMinimumLevel(initialStack);
				if (maximumLevel >= 62 || minimumLevel < 0)
				{
					return false;
				}
				this.stack = initialStack;
				this.currentStackLevel = maximumLevel;
				return true;
			}

			// Token: 0x06001844 RID: 6212 RVA: 0x000CCF74 File Offset: 0x000CB574
			public bool Push(bool pushToGreaterEven)
			{
				byte b;
				if (!Bidi.BidiStack.PushCore(ref this.stack, pushToGreaterEven, this.currentStackLevel, out b))
				{
					return false;
				}
				this.currentStackLevel = b;
				return true;
			}

			// Token: 0x06001845 RID: 6213 RVA: 0x000CCFA4 File Offset: 0x000CB5A4
			public bool Pop()
			{
				byte b;
				if (!Bidi.BidiStack.PopCore(ref this.stack, this.currentStackLevel, out b))
				{
					return false;
				}
				this.currentStackLevel = b;
				return true;
			}

			// Token: 0x06001846 RID: 6214 RVA: 0x000CCFD0 File Offset: 0x000CB5D0
			public byte GetStackBottom()
			{
				return Bidi.BidiStack.GetMinimumLevel(this.stack);
			}

			// Token: 0x06001847 RID: 6215 RVA: 0x000CCFDD File Offset: 0x000CB5DD
			public byte GetCurrentLevel()
			{
				return this.currentStackLevel;
			}

			// Token: 0x06001848 RID: 6216 RVA: 0x000CCFE5 File Offset: 0x000CB5E5
			public ulong GetData()
			{
				return this.stack;
			}

			// Token: 0x06001849 RID: 6217 RVA: 0x000CCFF0 File Offset: 0x000CB5F0
			internal static bool Push(ref ulong stack, bool pushToGreaterEven, out byte topLevel)
			{
				byte maximumLevel = Bidi.BidiStack.GetMaximumLevel(stack);
				return Bidi.BidiStack.PushCore(ref stack, pushToGreaterEven, maximumLevel, out topLevel);
			}

			// Token: 0x0600184A RID: 6218 RVA: 0x000CD010 File Offset: 0x000CB610
			internal static bool Pop(ref ulong stack, out byte topLevel)
			{
				byte maximumLevel = Bidi.BidiStack.GetMaximumLevel(stack);
				return Bidi.BidiStack.PopCore(ref stack, maximumLevel, out topLevel);
			}

			// Token: 0x0600184B RID: 6219 RVA: 0x000CD030 File Offset: 0x000CB630
			internal static byte GetMaximumLevel(ulong inputStack)
			{
				byte result = 0;
				for (int i = 63; i >= 0; i--)
				{
					if (Bidi.Helper.IsBitSet(inputStack, i))
					{
						result = (byte)i;
						break;
					}
				}
				return result;
			}

			// Token: 0x0600184C RID: 6220 RVA: 0x000CD05B File Offset: 0x000CB65B
			private static bool PushCore(ref ulong stack, bool pushToGreaterEven, byte currentStackLevel, out byte newMaximumLevel)
			{
				newMaximumLevel = (pushToGreaterEven ? Bidi.BidiStack.GreaterEven(currentStackLevel) : Bidi.BidiStack.GreaterOdd(currentStackLevel));
				if (newMaximumLevel >= 62)
				{
					newMaximumLevel = currentStackLevel;
					return false;
				}
				Bidi.Helper.SetBit(ref stack, newMaximumLevel);
				return true;
			}

			// Token: 0x0600184D RID: 6221 RVA: 0x000CD084 File Offset: 0x000CB684
			private static bool PopCore(ref ulong stack, byte currentStackLevel, out byte newMaximumLevel)
			{
				newMaximumLevel = currentStackLevel;
				if (currentStackLevel == 0 || (currentStackLevel == 1 && (stack & 1UL) == 0UL))
				{
					return false;
				}
				newMaximumLevel = (Bidi.Helper.IsBitSet(stack, (int)(currentStackLevel - 1)) ? (currentStackLevel - 1) : (currentStackLevel - 2));
				Bidi.Helper.ResetBit(ref stack, (int)currentStackLevel);
				return true;
			}

			// Token: 0x0600184E RID: 6222 RVA: 0x000CD0BC File Offset: 0x000CB6BC
			private static byte GetMinimumLevel(ulong inputStack)
			{
				byte result = byte.MaxValue;
				for (byte b = 0; b <= 63; b += 1)
				{
					if (Bidi.Helper.IsBitSet(inputStack, b))
					{
						result = b;
						break;
					}
				}
				return result;
			}

			// Token: 0x0600184F RID: 6223 RVA: 0x000CD0EB File Offset: 0x000CB6EB
			private static byte GreaterEven(byte level)
			{
				if (!Bidi.Helper.IsOdd(level))
				{
					return level + 2;
				}
				return level + 1;
			}

			// Token: 0x06001850 RID: 6224 RVA: 0x000CD0FE File Offset: 0x000CB6FE
			private static byte GreaterOdd(byte level)
			{
				if (!Bidi.Helper.IsOdd(level))
				{
					return level + 1;
				}
				return level + 2;
			}

			// Token: 0x04000F13 RID: 3859
			private const byte EmbeddingLevelInvalid = 62;

			// Token: 0x04000F14 RID: 3860
			private ulong stack;

			// Token: 0x04000F15 RID: 3861
			private byte currentStackLevel;
		}

		// Token: 0x020001F4 RID: 500
		public enum Flags : uint
		{
			// Token: 0x04000F17 RID: 3863
			DirectionLeftToRight,
			// Token: 0x04000F18 RID: 3864
			DirectionRightToLeft,
			// Token: 0x04000F19 RID: 3865
			FirstStrongAsBaseDirection,
			// Token: 0x04000F1A RID: 3866
			PreviousStrongIsArabic = 4U,
			// Token: 0x04000F1B RID: 3867
			ContinueAnalysis = 8U,
			// Token: 0x04000F1C RID: 3868
			IncompleteText = 16U,
			// Token: 0x04000F1D RID: 3869
			MaximumHint = 32U,
			// Token: 0x04000F1E RID: 3870
			IgnoreDirectionalControls = 64U,
			// Token: 0x04000F1F RID: 3871
			OverrideEuropeanNumberResolution = 128U
		}

		// Token: 0x020001F5 RID: 501
		private enum OverrideClass
		{
			// Token: 0x04000F21 RID: 3873
			OverrideClassNeutral,
			// Token: 0x04000F22 RID: 3874
			OverrideClassLeft,
			// Token: 0x04000F23 RID: 3875
			OverrideClassRight
		}

		// Token: 0x020001F6 RID: 502
		private enum StateMachineState
		{
			// Token: 0x04000F25 RID: 3877
			S_L,
			// Token: 0x04000F26 RID: 3878
			S_AL,
			// Token: 0x04000F27 RID: 3879
			S_R,
			// Token: 0x04000F28 RID: 3880
			S_AN,
			// Token: 0x04000F29 RID: 3881
			S_EN,
			// Token: 0x04000F2A RID: 3882
			S_ET,
			// Token: 0x04000F2B RID: 3883
			S_ANfCS,
			// Token: 0x04000F2C RID: 3884
			S_ENfCS,
			// Token: 0x04000F2D RID: 3885
			S_N
		}

		// Token: 0x020001F7 RID: 503
		private enum StateMachineAction
		{
			// Token: 0x04000F2F RID: 3887
			ST_ST,
			// Token: 0x04000F30 RID: 3888
			ST_ET,
			// Token: 0x04000F31 RID: 3889
			ST_NUMSEP,
			// Token: 0x04000F32 RID: 3890
			ST_N,
			// Token: 0x04000F33 RID: 3891
			SEP_ST,
			// Token: 0x04000F34 RID: 3892
			CS_NUM,
			// Token: 0x04000F35 RID: 3893
			SEP_ET,
			// Token: 0x04000F36 RID: 3894
			SEP_NUMSEP,
			// Token: 0x04000F37 RID: 3895
			SEP_N,
			// Token: 0x04000F38 RID: 3896
			ES_AN,
			// Token: 0x04000F39 RID: 3897
			ET_ET,
			// Token: 0x04000F3A RID: 3898
			ET_NUMSEP,
			// Token: 0x04000F3B RID: 3899
			ET_EN,
			// Token: 0x04000F3C RID: 3900
			ET_N,
			// Token: 0x04000F3D RID: 3901
			NUM_NUMSEP,
			// Token: 0x04000F3E RID: 3902
			NUM_NUM,
			// Token: 0x04000F3F RID: 3903
			EN_L,
			// Token: 0x04000F40 RID: 3904
			EN_AL,
			// Token: 0x04000F41 RID: 3905
			EN_ET,
			// Token: 0x04000F42 RID: 3906
			EN_N,
			// Token: 0x04000F43 RID: 3907
			BN_ST,
			// Token: 0x04000F44 RID: 3908
			NSM_ST,
			// Token: 0x04000F45 RID: 3909
			NSM_ET,
			// Token: 0x04000F46 RID: 3910
			N_ST,
			// Token: 0x04000F47 RID: 3911
			N_ET
		}

		// Token: 0x020001F8 RID: 504
		internal class State
		{
			// Token: 0x06001851 RID: 6225 RVA: 0x000CD111 File Offset: 0x000CB711
			public State(bool isRightToLeft)
			{
				this.OverrideLevels = 0UL;
				this.Overflow = 0;
				this.NumberClass = DirectionClass.Left;
				this.StrongCharClass = DirectionClass.Left;
				this.LevelStack = (isRightToLeft ? 2UL : 1UL);
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06001852 RID: 6226 RVA: 0x000CD144 File Offset: 0x000CB744
			// (set) Token: 0x06001853 RID: 6227 RVA: 0x000CD14C File Offset: 0x000CB74C
			public virtual DirectionClass LastStrongClass
			{
				get
				{
					return this.StrongCharClass;
				}
				set
				{
					this.StrongCharClass = value;
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06001854 RID: 6228 RVA: 0x000CD155 File Offset: 0x000CB755
			// (set) Token: 0x06001855 RID: 6229 RVA: 0x000CD15D File Offset: 0x000CB75D
			public virtual DirectionClass LastNumberClass
			{
				get
				{
					return this.NumberClass;
				}
				set
				{
					this.NumberClass = value;
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06001856 RID: 6230 RVA: 0x000CD166 File Offset: 0x000CB766
			// (set) Token: 0x06001857 RID: 6231 RVA: 0x000CD16E File Offset: 0x000CB76E
			public ulong LevelStack
			{
				get
				{
					return this.m_levelStack;
				}
				set
				{
					this.m_levelStack = value;
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06001858 RID: 6232 RVA: 0x000CD177 File Offset: 0x000CB777
			// (set) Token: 0x06001859 RID: 6233 RVA: 0x000CD17F File Offset: 0x000CB77F
			public ulong OverrideLevels
			{
				get
				{
					return this.m_overrideLevels;
				}
				set
				{
					this.m_overrideLevels = value;
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x0600185A RID: 6234 RVA: 0x000CD188 File Offset: 0x000CB788
			// (set) Token: 0x0600185B RID: 6235 RVA: 0x000CD190 File Offset: 0x000CB790
			public ushort Overflow
			{
				get
				{
					return this.m_overflow;
				}
				set
				{
					this.m_overflow = value;
				}
			}

			// Token: 0x04000F48 RID: 3912
			private ulong m_levelStack;

			// Token: 0x04000F49 RID: 3913
			private ulong m_overrideLevels;

			// Token: 0x04000F4A RID: 3914
			protected DirectionClass NumberClass;

			// Token: 0x04000F4B RID: 3915
			protected DirectionClass StrongCharClass;

			// Token: 0x04000F4C RID: 3916
			private ushort m_overflow;
		}
	}
}
