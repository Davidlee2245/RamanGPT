using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200027A RID: 634
	internal sealed class AppCommandLineArgs : IAppCommandLineArgs
	{
		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0005B986 File Offset: 0x00059B86
		public string SettingsFilename { get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x0005B98E File Offset: 0x00059B8E
		public IEnumerable<string> Filenames
		{
			get
			{
				return this.filenames;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0005B996 File Offset: 0x00059B96
		public bool SingleInstance { get; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0005B99E File Offset: 0x00059B9E
		public bool Activate { get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x0005B9A6 File Offset: 0x00059BA6
		public string Language { get; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x0005B9AE File Offset: 0x00059BAE
		public string Culture { get; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x0005B9B6 File Offset: 0x00059BB6
		public string SelectMember { get; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x0005B9BE File Offset: 0x00059BBE
		public bool NewTab { get; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x0005B9C6 File Offset: 0x00059BC6
		public string SearchText { get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x0005B9CE File Offset: 0x00059BCE
		public string SearchFor { get; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x0005B9D6 File Offset: 0x00059BD6
		public string SearchIn { get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x0005B9DE File Offset: 0x00059BDE
		public string Theme { get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x0005B9E6 File Offset: 0x00059BE6
		public bool LoadFiles { get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x0005B9EE File Offset: 0x00059BEE
		public bool? FullScreen { get; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x0005B9F6 File Offset: 0x00059BF6
		public string ShowToolWindow { get; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x0005B9FE File Offset: 0x00059BFE
		public string HideToolWindow { get; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x0005BA06 File Offset: 0x00059C06
		public bool ShowStartupTime { get; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x0005BA0E File Offset: 0x00059C0E
		public int DebugAttachPid { get; }

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x0005BA16 File Offset: 0x00059C16
		public uint DebugEvent { get; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x0005BA1E File Offset: 0x00059C1E
		public ulong JitDebugInfo { get; }

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060016E2 RID: 5858 RVA: 0x0005BA26 File Offset: 0x00059C26
		public string DebugAttachProcess { get; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x0005BA2E File Offset: 0x00059C2E
		public string ExtraExtensionDirectory { get; }

		// Token: 0x060016E4 RID: 5860 RVA: 0x0005BA36 File Offset: 0x00059C36
		public AppCommandLineArgs() : this(Environment.GetCommandLineArgs().Skip(1).ToArray<string>())
		{
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0005BA50 File Offset: 0x00059C50
		public AppCommandLineArgs(string[] args)
		{
			this.SettingsFilename = null;
			this.SingleInstance = 1;
			this.Activate = 1;
			this.Language = string.Empty;
			this.Culture = string.Empty;
			this.SelectMember = string.Empty;
			this.NewTab = 0;
			this.SearchText = null;
			this.SearchFor = string.Empty;
			this.SearchIn = string.Empty;
			this.Theme = string.Empty;
			this.LoadFiles = 1;
			this.FullScreen = null;
			this.ShowToolWindow = string.Empty;
			this.HideToolWindow = string.Empty;
			this.ShowStartupTime = 0;
			this.DebugAttachPid = 0;
			this.DebugAttachProcess = string.Empty;
			this.ExtraExtensionDirectory = string.Empty;
			bool canParseCommands = true;
			for (int i = 0; i < args.Length; i++)
			{
				string arg = args[i];
				string next = (i + 1 < args.Length) ? args[i + 1] : string.Empty;
				if (canParseCommands && arg.Length > 0 && arg[0] == '-')
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(arg);
					if (num > 1681985131U)
					{
						if (num <= 2765468999U)
						{
							if (num <= 1758301799U)
							{
								if (num != 1694597896U)
								{
									if (num != 1711776607U)
									{
										if (num != 1758301799U)
										{
											goto IL_6D4;
										}
										if (!(arg == "-e"))
										{
											goto IL_6D4;
										}
										uint debugEvent;
										if (AppCommandLineArgs.TryParseUInt32(next, out debugEvent))
										{
											this.DebugEvent = debugEvent;
										}
										i++;
										goto IL_737;
									}
									else
									{
										if (!(arg == "--select"))
										{
											goto IL_6D4;
										}
										this.SelectMember = next;
										i++;
										goto IL_737;
									}
								}
								else
								{
									if (!(arg == "--process-name"))
									{
										goto IL_6D4;
									}
									goto IL_6B5;
								}
							}
							else if (num <= 1808225382U)
							{
								if (num != 1781123089U)
								{
									if (num != 1808225382U)
									{
										goto IL_6D4;
									}
									if (!(arg == "--no-activate"))
									{
										goto IL_6D4;
									}
								}
								else
								{
									if (!(arg == "--full-screen"))
									{
										goto IL_6D4;
									}
									this.FullScreen = new bool?(true);
									goto IL_737;
								}
							}
							else if (num != 2395800440U)
							{
								if (num != 2765468999U)
								{
									goto IL_6D4;
								}
								if (!(arg == "--hide-tool-window"))
								{
									goto IL_6D4;
								}
								this.HideToolWindow = next;
								i++;
								goto IL_737;
							}
							else
							{
								if (!(arg == "--pid"))
								{
									goto IL_6D4;
								}
								goto IL_65A;
							}
						}
						else if (num <= 2930775349U)
						{
							if (num != 2789577809U)
							{
								if (num != 2825128315U)
								{
									if (num != 2930775349U)
									{
										goto IL_6D4;
									}
									if (!(arg == "--no-load-files"))
									{
										goto IL_6D4;
									}
									goto IL_600;
								}
								else
								{
									if (!(arg == "--settings-file"))
									{
										goto IL_6D4;
									}
									this.SettingsFilename = AppCommandLineArgs.GetFullPath(next);
									i++;
									goto IL_737;
								}
							}
							else
							{
								if (!(arg == "--language"))
								{
									goto IL_6D4;
								}
								goto IL_584;
							}
						}
						else if (num <= 3551907142U)
						{
							if (num != 3355346591U)
							{
								if (num != 3551907142U)
								{
									goto IL_6D4;
								}
								if (!(arg == "--extension-directory"))
								{
									goto IL_6D4;
								}
								this.ExtraExtensionDirectory = AppCommandLineArgs.GetFullPath(next);
								i++;
								goto IL_737;
							}
							else
							{
								if (!(arg == "--search"))
								{
									goto IL_6D4;
								}
								this.SearchText = next;
								i++;
								goto IL_737;
							}
						}
						else if (num != 3875287449U)
						{
							if (num != 3899828938U)
							{
								goto IL_6D4;
							}
							if (!(arg == "--dont-activate"))
							{
								goto IL_6D4;
							}
						}
						else
						{
							if (!(arg == "--jdinfo"))
							{
								goto IL_6D4;
							}
							ulong jdInfo;
							if (AppCommandLineArgs.TryParseUInt64("0x" + next, out jdInfo))
							{
								this.JitDebugInfo = jdInfo;
							}
							i++;
							goto IL_737;
						}
						this.Activate = 0;
						goto IL_737;
					}
					if (num <= 714731578U)
					{
						if (num <= 468433321U)
						{
							if (num != 4858925U)
							{
								if (num != 402724341U)
								{
									if (num != 468433321U)
									{
										goto IL_6D4;
									}
									if (!(arg == "--not-full-screen"))
									{
										goto IL_6D4;
									}
									this.FullScreen = new bool?(false);
									goto IL_737;
								}
								else
								{
									if (!(arg == "--new-tab"))
									{
										goto IL_6D4;
									}
									this.NewTab = 1;
									goto IL_737;
								}
							}
							else
							{
								if (!(arg == "--search-for"))
								{
									goto IL_6D4;
								}
								this.SearchFor = next;
								i++;
								goto IL_737;
							}
						}
						else if (num <= 550313231U)
						{
							if (num != 470945369U)
							{
								if (num != 550313231U)
								{
									goto IL_6D4;
								}
								if (!(arg == "--"))
								{
									goto IL_6D4;
								}
								canParseCommands = false;
								goto IL_737;
							}
							else
							{
								if (!(arg == "--search-in"))
								{
									goto IL_6D4;
								}
								this.SearchIn = next;
								i++;
								goto IL_737;
							}
						}
						else if (num != 576908290U)
						{
							if (num != 714731578U)
							{
								goto IL_6D4;
							}
							if (!(arg == "--show-tool-window"))
							{
								goto IL_6D4;
							}
							this.ShowToolWindow = next;
							i++;
							goto IL_737;
						}
						else
						{
							if (!(arg == "-pn"))
							{
								goto IL_6D4;
							}
							goto IL_6B5;
						}
					}
					else if (num <= 906256780U)
					{
						if (num != 728684135U)
						{
							if (num != 807863697U)
							{
								if (num != 906256780U)
								{
									goto IL_6D4;
								}
								if (!(arg == "--show-startup-time"))
								{
									goto IL_6D4;
								}
								this.ShowStartupTime = 1;
								goto IL_737;
							}
							else
							{
								if (!(arg == "--dont-load-files"))
								{
									goto IL_6D4;
								}
								goto IL_600;
							}
						}
						else
						{
							if (!(arg == "--culture"))
							{
								goto IL_6D4;
							}
							this.Culture = next;
							i++;
							goto IL_737;
						}
					}
					else if (num <= 1405971800U)
					{
						if (num != 1403579584U)
						{
							if (num != 1405971800U)
							{
								goto IL_6D4;
							}
							if (!(arg == "-p"))
							{
								goto IL_6D4;
							}
							goto IL_65A;
						}
						else
						{
							if (!(arg == "--theme"))
							{
								goto IL_6D4;
							}
							this.Theme = next;
							i++;
							goto IL_737;
						}
					}
					else if (num != 1607303228U)
					{
						if (num != 1681985131U)
						{
							goto IL_6D4;
						}
						if (!(arg == "--multiple"))
						{
							goto IL_6D4;
						}
						this.SingleInstance = 0;
						goto IL_737;
					}
					else if (!(arg == "-l"))
					{
						goto IL_6D4;
					}
					IL_584:
					this.Language = next;
					i++;
					goto IL_737;
					IL_600:
					this.LoadFiles = 0;
					goto IL_737;
					IL_65A:
					uint pid;
					if (AppCommandLineArgs.TryParseUInt32(next, out pid))
					{
						this.DebugAttachPid = pid;
					}
					i++;
					goto IL_737;
					IL_6B5:
					this.DebugAttachProcess = next;
					i++;
					goto IL_737;
					IL_6D4:
					int sepIndex = arg.IndexOf(':');
					string argName;
					string argValue;
					if (sepIndex < 0)
					{
						argName = arg;
						argValue = string.Empty;
					}
					else
					{
						argName = arg.Substring(0, sepIndex);
						argValue = arg.Substring(sepIndex + 1);
					}
					if (!this.userArgs.ContainsKey(argName))
					{
						this.userArgs.Add(argName, argValue);
					}
				}
				else
				{
					this.filenames.Add(AppCommandLineArgs.GetFullPath(arg));
				}
				IL_737:;
			}
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x0005C1A4 File Offset: 0x0005A3A4
		private static bool TryParseUInt32(string s, out uint value)
		{
			if (uint.TryParse(s, out value))
			{
				return true;
			}
			int value2;
			if (int.TryParse(s, out value2))
			{
				value = (uint)value2;
				return true;
			}
			if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || s.StartsWith("&H", StringComparison.OrdinalIgnoreCase))
			{
				s = s.Substring(2);
				if (uint.TryParse(s, NumberStyles.HexNumber, null, out value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0005C204 File Offset: 0x0005A404
		private static bool TryParseUInt64(string s, out ulong value)
		{
			if (ulong.TryParse(s, out value))
			{
				return true;
			}
			long value2;
			if (long.TryParse(s, out value2))
			{
				value = (ulong)value2;
				return true;
			}
			if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || s.StartsWith("&H", StringComparison.OrdinalIgnoreCase))
			{
				s = s.Substring(2);
				if (ulong.TryParse(s, NumberStyles.HexNumber, null, out value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0005C264 File Offset: 0x0005A464
		private static string GetFullPath(string file)
		{
			try
			{
				return Path.GetFullPath(file);
			}
			catch
			{
			}
			return file;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x0005C290 File Offset: 0x0005A490
		public bool HasArgument(string argName)
		{
			return this.userArgs.ContainsKey(argName);
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x0005C2A0 File Offset: 0x0005A4A0
		public string GetArgumentValue(string argName)
		{
			string value;
			this.userArgs.TryGetValue(argName, out value);
			return value;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x0005C2BD File Offset: 0x0005A4BD
		[return: TupleElementNames(new string[]
		{
			"argument",
			"value"
		})]
		public IEnumerable<ValueTuple<string, string>> GetArguments()
		{
			return from a in this.userArgs
			select new ValueTuple<string, string>(a.Key, a.Value);
		}

		// Token: 0x0400087E RID: 2174
		private const char ARG_SEP = ':';

		// Token: 0x04000894 RID: 2196
		private readonly Dictionary<string, string> userArgs = new Dictionary<string, string>();

		// Token: 0x04000895 RID: 2197
		private readonly List<string> filenames = new List<string>();
	}
}
