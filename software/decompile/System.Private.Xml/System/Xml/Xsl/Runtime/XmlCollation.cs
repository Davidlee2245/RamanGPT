using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000501 RID: 1281
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlCollation
	{
		// Token: 0x06003249 RID: 12873 RVA: 0x0016FD4E File Offset: 0x0016E94E
		private XmlCollation(CultureInfo cultureInfo, XmlCollation.Options options)
		{
			this._cultInfo = cultureInfo;
			this._options = options;
			this._compops = options.CompareOptions;
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x0016FD71 File Offset: 0x0016E971
		internal static XmlCollation CodePointCollation
		{
			get
			{
				return XmlCollation.s_cp;
			}
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x0016FD78 File Offset: 0x0016E978
		internal static XmlCollation Create(string collationLiteral)
		{
			return XmlCollation.Create(collationLiteral, true);
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x0016FD84 File Offset: 0x0016E984
		internal static XmlCollation Create(string collationLiteral, bool throwOnError)
		{
			if (collationLiteral == "http://www.w3.org/2004/10/xpath-functions/collation/codepoint")
			{
				return XmlCollation.CodePointCollation;
			}
			CultureInfo cultureInfo = null;
			XmlCollation.Options options = default(XmlCollation.Options);
			Uri uri;
			if (throwOnError)
			{
				uri = new Uri(collationLiteral);
			}
			else if (!Uri.TryCreate(collationLiteral, UriKind.Absolute, out uri))
			{
				return null;
			}
			string components = uri.GetComponents(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port, UriFormat.UriEscaped);
			if (components == "http://collations.microsoft.com")
			{
				string text = uri.LocalPath.Substring(1);
				if (text.Length == 0)
				{
					goto IL_CB;
				}
				try
				{
					cultureInfo = new CultureInfo(text);
					goto IL_CB;
				}
				catch (ArgumentException)
				{
					if (!throwOnError)
					{
						return null;
					}
					throw new XslTransformException(SR.Coll_UnsupportedLanguage, new string[]
					{
						text
					});
				}
			}
			if (uri.IsBaseOf(new Uri("http://www.w3.org/2004/10/xpath-functions/collation/codepoint")))
			{
				options.CompareOptions = CompareOptions.Ordinal;
			}
			else
			{
				if (!throwOnError)
				{
					return null;
				}
				throw new XslTransformException(SR.Coll_Unsupported, new string[]
				{
					collationLiteral
				});
			}
			IL_CB:
			string query = uri.Query;
			string text2 = null;
			if (query.Length != 0)
			{
				string[] array = query.Substring(1).Split('&', StringSplitOptions.None);
				int i = 0;
				while (i < array.Length)
				{
					string text3 = array[i];
					string[] array2 = text3.Split('=', StringSplitOptions.None);
					if (array2.Length != 2)
					{
						if (!throwOnError)
						{
							return null;
						}
						throw new XslTransformException(SR.Coll_BadOptFormat, new string[]
						{
							text3
						});
					}
					else
					{
						string text4 = array2[0].ToUpperInvariant();
						string text5 = array2[1].ToUpperInvariant();
						if (text4 == "SORT")
						{
							text2 = text5;
						}
						else
						{
							uint num = <PrivateImplementationDetails>.ComputeStringHash(text4);
							int flag;
							if (num <= 1153929311U)
							{
								if (num <= 399689514U)
								{
									if (num != 346004547U)
									{
										if (num != 399689514U)
										{
											goto IL_2A8;
										}
										if (!(text4 == "IGNOREKANATYPE"))
										{
											goto IL_2A8;
										}
										flag = 8;
									}
									else
									{
										if (!(text4 == "UPPERFIRST"))
										{
											goto IL_2A8;
										}
										flag = 4096;
									}
								}
								else if (num != 542255445U)
								{
									if (num != 1153929311U)
									{
										goto IL_2A8;
									}
									if (!(text4 == "IGNORECASE"))
									{
										goto IL_2A8;
									}
									flag = 1;
								}
								else
								{
									if (!(text4 == "IGNOREWIDTH"))
									{
										goto IL_2A8;
									}
									flag = 16;
								}
							}
							else if (num <= 1618186332U)
							{
								if (num != 1537080989U)
								{
									if (num != 1618186332U)
									{
										goto IL_2A8;
									}
									if (!(text4 == "IGNORENONSPACE"))
									{
										goto IL_2A8;
									}
									flag = 2;
								}
								else
								{
									if (!(text4 == "DESCENDINGORDER"))
									{
										goto IL_2A8;
									}
									flag = 16384;
								}
							}
							else if (num != 1721049792U)
							{
								if (num != 3407466425U)
								{
									goto IL_2A8;
								}
								if (!(text4 == "EMPTYGREATEST"))
								{
									goto IL_2A8;
								}
								flag = 8192;
							}
							else
							{
								if (!(text4 == "IGNORESYMBOLS"))
								{
									goto IL_2A8;
								}
								flag = 4;
							}
							if (text5 == "0" || text5 == "FALSE")
							{
								options.SetFlag(flag, false);
								goto IL_33B;
							}
							if (text5 == "1" || text5 == "TRUE")
							{
								options.SetFlag(flag, true);
								goto IL_33B;
							}
							if (!throwOnError)
							{
								return null;
							}
							throw new XslTransformException(SR.Coll_UnsupportedOptVal, new string[]
							{
								array2[0],
								array2[1]
							});
							IL_2A8:
							if (!throwOnError)
							{
								return null;
							}
							throw new XslTransformException(SR.Coll_UnsupportedOpt, new string[]
							{
								array2[0]
							});
						}
						IL_33B:
						i++;
					}
				}
			}
			if (options.UpperFirst && options.IgnoreCase)
			{
				options.UpperFirst = false;
			}
			if (options.Ordinal)
			{
				options.CompareOptions = CompareOptions.Ordinal;
				options.UpperFirst = false;
			}
			if (text2 != null && cultureInfo != null)
			{
				string name = cultureInfo.Name;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 1363454193U)
				{
					if (num <= 1283486598U)
					{
						if (num != 1278716217U)
						{
							if (num == 1283486598U)
							{
								if (text2 == "trad")
								{
									goto IL_5F4;
								}
							}
						}
						else if (text2 == "dict")
						{
							goto IL_5F4;
						}
					}
					else if (num != 1339334217U)
					{
						if (num == 1363454193U)
						{
							if (text2 == "phn")
							{
								if (name == "de-DE")
								{
									cultureInfo = new CultureInfo("de-DE_phoneb");
									goto IL_5F4;
								}
								goto IL_5F4;
							}
						}
					}
					else if (text2 == "uni")
					{
						if (name == "ja-JP" || name == "ko-KR")
						{
							cultureInfo = new CultureInfo(name);
							goto IL_5F4;
						}
						goto IL_5F4;
					}
				}
				else if (num <= 3314303423U)
				{
					if (num != 2751005041U)
					{
						if (num == 3314303423U)
						{
							if (text2 == "bopo")
							{
								if (name == "zh-TW")
								{
									cultureInfo = new CultureInfo("zh-TW_pronun");
									goto IL_5F4;
								}
								goto IL_5F4;
							}
						}
					}
					else if (text2 == "tech")
					{
						if (name == "hu-HU")
						{
							cultureInfo = new CultureInfo("hu-HU_technl");
							goto IL_5F4;
						}
						goto IL_5F4;
					}
				}
				else if (num != 3629878817U)
				{
					if (num != 3751703171U)
					{
						if (num == 3879610370U)
						{
							if (text2 == "pron")
							{
								goto IL_5F4;
							}
						}
					}
					else if (text2 == "mod")
					{
						if (name == "ka-GE")
						{
							cultureInfo = new CultureInfo("ka-GE_modern");
							goto IL_5F4;
						}
						goto IL_5F4;
					}
				}
				else if (text2 == "strk")
				{
					if (name == "zh-CN" || name == "zh-HK" || name == "zh-SG" || name == "zh-MO")
					{
						cultureInfo = new CultureInfo(name);
						goto IL_5F4;
					}
					goto IL_5F4;
				}
				if (!throwOnError)
				{
					return null;
				}
				throw new XslTransformException(SR.Coll_UnsupportedSortOpt, new string[]
				{
					text2
				});
			}
			IL_5F4:
			return new XmlCollation(cultureInfo, options);
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x001703A0 File Offset: 0x0016EFA0
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			XmlCollation xmlCollation = obj as XmlCollation;
			return xmlCollation != null && this._options == xmlCollation._options && object.Equals(this._cultInfo, xmlCollation._cultInfo);
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x001703E8 File Offset: 0x0016EFE8
		public override int GetHashCode()
		{
			int num = this._options;
			if (this._cultInfo != null)
			{
				num ^= this._cultInfo.GetHashCode();
			}
			return num;
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x00170418 File Offset: 0x0016F018
		internal void GetObjectData(BinaryWriter writer)
		{
			writer.Write((this._cultInfo != null) ? this._cultInfo.Name : "<!-- LOCALE CURRENT -->");
			writer.Write(this._options);
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x0017044C File Offset: 0x0016F04C
		internal XmlCollation(BinaryReader reader)
		{
			string text = reader.ReadString();
			this._cultInfo = ((text != "<!-- LOCALE CURRENT -->") ? new CultureInfo(text) : null);
			this._options = new XmlCollation.Options(reader.ReadInt32());
			this._compops = this._options.CompareOptions;
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003251 RID: 12881 RVA: 0x001704A4 File Offset: 0x0016F0A4
		internal bool UpperFirst
		{
			get
			{
				return this._options.UpperFirst;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x001704B1 File Offset: 0x0016F0B1
		internal bool EmptyGreatest
		{
			get
			{
				return this._options.EmptyGreatest;
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x001704BE File Offset: 0x0016F0BE
		internal bool DescendingOrder
		{
			get
			{
				return this._options.DescendingOrder;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x001704CB File Offset: 0x0016F0CB
		internal CultureInfo Culture
		{
			get
			{
				if (this._cultInfo == null)
				{
					return CultureInfo.CurrentCulture;
				}
				return this._cultInfo;
			}
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x001704E4 File Offset: 0x0016F0E4
		internal XmlSortKey CreateSortKey(string s)
		{
			SortKey sortKey = this.Culture.CompareInfo.GetSortKey(s, this._compops);
			if (!this.UpperFirst)
			{
				return new XmlStringSortKey(sortKey, this.DescendingOrder);
			}
			byte[] keyData = sortKey.KeyData;
			if (this.UpperFirst && keyData.Length != 0)
			{
				int num = 0;
				while (keyData[num] != 1)
				{
					num++;
				}
				do
				{
					num++;
				}
				while (keyData[num] != 1);
				do
				{
					num++;
					byte[] array = keyData;
					int num2 = num;
					array[num2] ^= byte.MaxValue;
				}
				while (keyData[num] != 254);
			}
			return new XmlStringSortKey(keyData, this.DescendingOrder);
		}

		// Token: 0x04001CA3 RID: 7331
		private readonly CultureInfo _cultInfo;

		// Token: 0x04001CA4 RID: 7332
		private XmlCollation.Options _options;

		// Token: 0x04001CA5 RID: 7333
		private readonly CompareOptions _compops;

		// Token: 0x04001CA6 RID: 7334
		private static readonly XmlCollation s_cp = new XmlCollation(CultureInfo.InvariantCulture, new XmlCollation.Options(1073741824));

		// Token: 0x02000502 RID: 1282
		private struct Options
		{
			// Token: 0x06003257 RID: 12887 RVA: 0x0017058F File Offset: 0x0016F18F
			public Options(int value)
			{
				this._value = value;
			}

			// Token: 0x06003258 RID: 12888 RVA: 0x00170598 File Offset: 0x0016F198
			public bool GetFlag(int flag)
			{
				return (this._value & flag) != 0;
			}

			// Token: 0x06003259 RID: 12889 RVA: 0x001705A5 File Offset: 0x0016F1A5
			public void SetFlag(int flag, bool value)
			{
				if (value)
				{
					this._value |= flag;
					return;
				}
				this._value &= ~flag;
			}

			// Token: 0x17000D9C RID: 3484
			// (get) Token: 0x0600325A RID: 12890 RVA: 0x001705C8 File Offset: 0x0016F1C8
			// (set) Token: 0x0600325B RID: 12891 RVA: 0x001705D5 File Offset: 0x0016F1D5
			public bool UpperFirst
			{
				get
				{
					return this.GetFlag(4096);
				}
				set
				{
					this.SetFlag(4096, value);
				}
			}

			// Token: 0x17000D9D RID: 3485
			// (get) Token: 0x0600325C RID: 12892 RVA: 0x001705E3 File Offset: 0x0016F1E3
			public bool EmptyGreatest
			{
				get
				{
					return this.GetFlag(8192);
				}
			}

			// Token: 0x17000D9E RID: 3486
			// (get) Token: 0x0600325D RID: 12893 RVA: 0x001705F0 File Offset: 0x0016F1F0
			public bool DescendingOrder
			{
				get
				{
					return this.GetFlag(16384);
				}
			}

			// Token: 0x17000D9F RID: 3487
			// (get) Token: 0x0600325E RID: 12894 RVA: 0x001705FD File Offset: 0x0016F1FD
			public bool IgnoreCase
			{
				get
				{
					return this.GetFlag(1);
				}
			}

			// Token: 0x17000DA0 RID: 3488
			// (get) Token: 0x0600325F RID: 12895 RVA: 0x00170606 File Offset: 0x0016F206
			public bool Ordinal
			{
				get
				{
					return this.GetFlag(1073741824);
				}
			}

			// Token: 0x17000DA1 RID: 3489
			// (get) Token: 0x06003260 RID: 12896 RVA: 0x00170613 File Offset: 0x0016F213
			// (set) Token: 0x06003261 RID: 12897 RVA: 0x00170621 File Offset: 0x0016F221
			public CompareOptions CompareOptions
			{
				get
				{
					return (CompareOptions)(this._value & -28673);
				}
				set
				{
					this._value = ((this._value & 28672) | (int)value);
				}
			}

			// Token: 0x06003262 RID: 12898 RVA: 0x00170637 File Offset: 0x0016F237
			public static implicit operator int(XmlCollation.Options options)
			{
				return options._value;
			}

			// Token: 0x04001CA7 RID: 7335
			private int _value;
		}
	}
}
