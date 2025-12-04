using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace System.Windows.Input
{
	// Token: 0x0200019B RID: 411
	public class KeyConverter : TypeConverter
	{
		// Token: 0x06001031 RID: 4145 RVA: 0x000596CE File Offset: 0x00057CCE
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x000596E8 File Offset: 0x00057CE8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(string) && context != null && context.Instance != null)
			{
				Key key = (Key)context.Instance;
				return key >= Key.None && key <= Key.DeadCharProcessed;
			}
			return false;
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00059734 File Offset: 0x00057D34
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			if (!(source is string))
			{
				throw base.GetConvertFromException(source);
			}
			string text = ((string)source).Trim();
			object key = this.GetKey(text, CultureInfo.InvariantCulture);
			if (key != null)
			{
				return (Key)key;
			}
			throw new NotSupportedException(SR.Get("Unsupported_Key", new object[]
			{
				text
			}));
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00059794 File Offset: 0x00057D94
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null)
			{
				Key key = (Key)value;
				if (key == Key.None)
				{
					return string.Empty;
				}
				if (key >= Key.D0 && key <= Key.D9)
				{
					return char.ToString((char)(key - Key.D0 + 48));
				}
				if (key >= Key.A && key <= Key.Z)
				{
					return char.ToString((char)(key - Key.A + 65));
				}
				string text = KeyConverter.MatchKey(key, culture);
				if (text != null && (text.Length != 0 || text == string.Empty))
				{
					return text;
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00059838 File Offset: 0x00057E38
		private object GetKey(string keyToken, CultureInfo culture)
		{
			if (keyToken == string.Empty)
			{
				return Key.None;
			}
			keyToken = keyToken.ToUpper(culture);
			if (keyToken.Length == 1 && char.IsLetterOrDigit(keyToken[0]))
			{
				if (char.IsDigit(keyToken[0]) && keyToken[0] >= '0' && keyToken[0] <= '9')
				{
					return (int)('"' + keyToken[0] - '0');
				}
				if (char.IsLetter(keyToken[0]) && keyToken[0] >= 'A' && keyToken[0] <= 'Z')
				{
					return (int)(',' + keyToken[0] - 'A');
				}
				throw new ArgumentException(SR.Get("CannotConvertStringToType", new object[]
				{
					keyToken,
					typeof(Key)
				}));
			}
			else
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(keyToken);
				Key key;
				if (num <= 1989218074U)
				{
					if (num <= 1037912023U)
					{
						if (num <= 677626392U)
						{
							if (num <= 182603211U)
							{
								if (num != 57309092U)
								{
									if (num == 182603211U)
									{
										if (keyToken == "LEFTALT")
										{
											key = Key.LeftAlt;
											goto IL_922;
										}
									}
								}
								else if (keyToken == "CTRL")
								{
									key = Key.LeftCtrl;
									goto IL_922;
								}
							}
							else if (num != 185321121U)
							{
								if (num != 536009340U)
								{
									if (num == 677626392U)
									{
										if (keyToken == "COMMA")
										{
											key = Key.OemComma;
											goto IL_922;
										}
									}
								}
								else if (keyToken == "RIGHTALT")
								{
									key = Key.RightAlt;
									goto IL_922;
								}
							}
							else if (keyToken == "PA1")
							{
								key = Key.Pa1;
								goto IL_922;
							}
						}
						else if (num <= 918598162U)
						{
							if (num != 769487330U)
							{
								if (num != 797844868U)
								{
									if (num == 918598162U)
									{
										if (keyToken == "FINISH")
										{
											key = Key.OemFinish;
											goto IL_922;
										}
									}
								}
								else if (keyToken == "PERIOD")
								{
									key = Key.OemPeriod;
									goto IL_922;
								}
							}
							else if (keyToken == "BS")
							{
								key = Key.Back;
								goto IL_922;
							}
						}
						else if (num != 976085841U)
						{
							if (num != 1019827948U)
							{
								if (num == 1037912023U)
								{
									if (keyToken == "PRTSC")
									{
										key = Key.Snapshot;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "QUOTES")
							{
								key = Key.Oem7;
								goto IL_922;
							}
						}
						else if (keyToken == "BKSP")
						{
							key = Key.Back;
							goto IL_922;
						}
					}
					else if (num <= 1417088842U)
					{
						if (num <= 1372159321U)
						{
							if (num != 1311932089U)
							{
								if (num != 1342989783U)
								{
									if (num == 1372159321U)
									{
										if (keyToken == "LEFTCTRL")
										{
											key = Key.LeftCtrl;
											goto IL_922;
										}
									}
								}
								else if (keyToken == "BACKSLASH")
								{
									key = Key.Oem102;
									goto IL_922;
								}
							}
							else if (keyToken == "WIN")
							{
								key = Key.LWin;
								goto IL_922;
							}
						}
						else if (num != 1396475646U)
						{
							if (num != 1410273130U)
							{
								if (num == 1417088842U)
								{
									if (keyToken == "RIGHTWINDOWS")
									{
										key = Key.RWin;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "DEL")
							{
								key = Key.Delete;
								goto IL_922;
							}
						}
						else if (keyToken == "SEMICOLON")
						{
							key = Key.Oem1;
							goto IL_922;
						}
					}
					else if (num <= 1745009349U)
					{
						if (num != 1492812877U)
						{
							if (num != 1566678716U)
							{
								if (num == 1745009349U)
								{
									if (keyToken == "QUESTION")
									{
										key = Key.Oem2;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "ALT")
							{
								key = Key.LeftAlt;
								goto IL_922;
							}
						}
						else if (keyToken == "LEFTWINDOWS")
						{
							key = Key.LWin;
							goto IL_922;
						}
					}
					else if (num != 1852273845U)
					{
						if (num != 1982388111U)
						{
							if (num == 1989218074U)
							{
								if (keyToken == "CLOSEBRACKETS")
								{
									key = Key.Oem6;
									goto IL_922;
								}
							}
						}
						else if (keyToken == "MINUS")
						{
							key = Key.OemMinus;
							goto IL_922;
						}
					}
					else if (keyToken == "PLUS")
					{
						key = Key.OemPlus;
						goto IL_922;
					}
				}
				else if (num <= 2954236900U)
				{
					if (num <= 2719206190U)
					{
						if (num <= 2559560205U)
						{
							if (num != 2122825908U)
							{
								if (num != 2424645220U)
								{
									if (num == 2559560205U)
									{
										if (keyToken == "APPS")
										{
											key = Key.Apps;
											goto IL_922;
										}
									}
								}
								else if (keyToken == "RIGHTCTRL")
								{
									key = Key.RightCtrl;
									goto IL_922;
								}
							}
							else if (keyToken == "LEFTSHIFT")
							{
								key = Key.LeftShift;
								goto IL_922;
							}
						}
						else if (num != 2603405400U)
						{
							if (num != 2690950400U)
							{
								if (num == 2719206190U)
								{
									if (keyToken == "PGDN")
									{
										key = Key.Next;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "EXSEL")
							{
								key = Key.ExSel;
								goto IL_922;
							}
						}
						else if (keyToken == "BREAK")
						{
							key = Key.Cancel;
							goto IL_922;
						}
					}
					else if (num <= 2811553272U)
					{
						if (num != 2756784441U)
						{
							if (num != 2769530482U)
							{
								if (num == 2811553272U)
								{
									if (keyToken == "CRSEL")
									{
										key = Key.CrSel;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "ZOOM")
							{
								key = Key.Zoom;
								goto IL_922;
							}
						}
						else if (keyToken == "PIPE")
						{
							key = Key.Oem5;
							goto IL_922;
						}
					}
					else if (num != 2853924197U)
					{
						if (num != 2894457699U)
						{
							if (num == 2954236900U)
							{
								if (keyToken == "OPENBRACKETS")
								{
									key = Key.Oem4;
									goto IL_922;
								}
							}
						}
						else if (keyToken == "PLAY")
						{
							key = Key.Play;
							goto IL_922;
						}
					}
					else if (keyToken == "APPLICATION")
					{
						key = Key.Apps;
						goto IL_922;
					}
				}
				else if (num <= 3725453694U)
				{
					if (num <= 3379591433U)
					{
						if (num != 3044644013U)
						{
							if (num != 3161116647U)
							{
								if (num == 3379591433U)
								{
									if (keyToken == "TILDE")
									{
										key = Key.Oem3;
										goto IL_922;
									}
								}
							}
							else if (keyToken == "SHIFT")
							{
								key = Key.LeftShift;
								goto IL_922;
							}
						}
						else if (keyToken == "ENTER")
						{
							key = Key.Return;
							goto IL_922;
						}
					}
					else if (num != 3522015973U)
					{
						if (num != 3687029303U)
						{
							if (num == 3725453694U)
							{
								if (keyToken == "CONTROL")
								{
									key = Key.LeftCtrl;
									goto IL_922;
								}
							}
						}
						else if (keyToken == "INS")
						{
							key = Key.Insert;
							goto IL_922;
						}
					}
					else if (keyToken == "PGUP")
					{
						key = Key.Prior;
						goto IL_922;
					}
				}
				else if (num <= 3931159262U)
				{
					if (num != 3805831818U)
					{
						if (num != 3876645550U)
						{
							if (num == 3931159262U)
							{
								if (keyToken == "ESC")
								{
									key = Key.Escape;
									goto IL_922;
								}
							}
						}
						else if (keyToken == "ATTN")
						{
							key = Key.Attn;
							goto IL_922;
						}
					}
					else if (keyToken == "WINDOWS")
					{
						key = Key.LWin;
						goto IL_922;
					}
				}
				else if (num != 3978442060U)
				{
					if (num != 4046196135U)
					{
						if (num == 4105067089U)
						{
							if (keyToken == "ERASEEOF")
							{
								key = Key.EraseEof;
								goto IL_922;
							}
						}
					}
					else if (keyToken == "RIGHTSHIFT")
					{
						key = Key.RightShift;
						goto IL_922;
					}
				}
				else if (keyToken == "BACKSPACE")
				{
					key = Key.Back;
					goto IL_922;
				}
				key = (Key)Enum.Parse(typeof(Key), keyToken, true);
				IL_922:
				if (key != (Key)(-1))
				{
					return key;
				}
				return null;
			}
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0005A174 File Offset: 0x00058774
		private static string MatchKey(Key key, CultureInfo culture)
		{
			if (key == Key.None)
			{
				return string.Empty;
			}
			if (key == Key.Back)
			{
				return "Backspace";
			}
			if (key == Key.LineFeed)
			{
				return "Clear";
			}
			if (key == Key.Escape)
			{
				return "Esc";
			}
			if (key >= Key.None && key <= Key.DeadCharProcessed)
			{
				return key.ToString();
			}
			return null;
		}
	}
}
