using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200027B RID: 635
	[Export(typeof(IAppCommandLineArgsHandler))]
	internal sealed class AppCommandLineArgsHandler : IAppCommandLineArgsHandler
	{
		// Token: 0x060016EC RID: 5868 RVA: 0x0005C2E9 File Offset: 0x0005A4E9
		[ImportingConstructor]
		private AppCommandLineArgsHandler(IDsToolWindowService toolWindowService)
		{
			this.toolWindowService = toolWindowService;
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x0005C2F8 File Offset: 0x0005A4F8
		public double Order
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0005C304 File Offset: 0x0005A504
		public void OnNewArgs(IAppCommandLineArgs args)
		{
			foreach (AppCommandLineArgsHandler.ToolWindowInfo info in this.GetToolWindowInfos(args.HideToolWindow))
			{
				this.toolWindowService.Close(info.Guid);
			}
			foreach (AppCommandLineArgsHandler.ToolWindowInfo info2 in this.GetToolWindowInfos(args.ShowToolWindow))
			{
				ToolWindowContent content = this.toolWindowService.Show(info2.Guid, info2.Location);
				if (content != null && info2.Location != null && this.toolWindowService.CanMove(content, info2.Location.Value))
				{
					this.toolWindowService.Move(content, info2.Location.Value);
				}
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x0005C400 File Offset: 0x0005A600
		private IEnumerable<AppCommandLineArgsHandler.ToolWindowInfo> GetToolWindowInfos(string arg)
		{
			if (string.IsNullOrEmpty(arg))
			{
				yield break;
			}
			string[] array = arg.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				string[] opts = array[i].Split(new char[]
				{
					'!'
				}, 2);
				Guid guid;
				if (Guid.TryParse(opts[0], out guid))
				{
					AppCommandLineArgsHandler.ToolWindowInfo info = new AppCommandLineArgsHandler.ToolWindowInfo(guid);
					if (opts.Length == 2)
					{
						info.Location = AppCommandLineArgsHandler.GetLocation(opts[1]);
					}
					yield return info;
				}
			}
			array = null;
			yield break;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0005C410 File Offset: 0x0005A610
		private static AppToolWindowLocation? GetLocation(string arg)
		{
			string text = arg.Trim();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num > 2470140894U)
			{
				if (num <= 3775669363U)
				{
					if (num <= 3490360389U)
					{
						if (num != 2802900028U)
						{
							if (num != 3490360389U)
							{
								goto IL_26B;
							}
							if (!(text == "default-horizontal"))
							{
								goto IL_26B;
							}
							goto IL_25D;
						}
						else if (!(text == "top"))
						{
							goto IL_26B;
						}
					}
					else if (num != 3637242863U)
					{
						if (num != 3775669363U)
						{
							goto IL_26B;
						}
						if (!(text == "d"))
						{
							goto IL_26B;
						}
						goto IL_25D;
					}
					else
					{
						if (!(text == "default-vertical"))
						{
							goto IL_26B;
						}
						goto IL_264;
					}
				}
				else if (num <= 3909890315U)
				{
					if (num != 3876335077U)
					{
						if (num != 3909890315U)
						{
							goto IL_26B;
						}
						if (!(text == "l"))
						{
							goto IL_26B;
						}
						goto IL_241;
					}
					else
					{
						if (!(text == "b"))
						{
							goto IL_26B;
						}
						goto IL_256;
					}
				}
				else if (num != 4044111267U)
				{
					if (num != 4144776981U)
					{
						goto IL_26B;
					}
					if (!(text == "r"))
					{
						goto IL_26B;
					}
					goto IL_248;
				}
				else if (!(text == "t"))
				{
					goto IL_26B;
				}
				return new AppToolWindowLocation?(AppToolWindowLocation.Top);
			}
			if (num <= 1319594794U)
			{
				if (num <= 644327454U)
				{
					if (num != 306900080U)
					{
						if (num != 644327454U)
						{
							goto IL_26B;
						}
						if (!(text == "default-vert"))
						{
							goto IL_26B;
						}
						goto IL_264;
					}
					else if (!(text == "left"))
					{
						goto IL_26B;
					}
				}
				else if (num != 1260172255U)
				{
					if (num != 1319594794U)
					{
						goto IL_26B;
					}
					if (!(text == "bottom"))
					{
						goto IL_26B;
					}
					goto IL_256;
				}
				else
				{
					if (!(text == "dv"))
					{
						goto IL_26B;
					}
					goto IL_264;
				}
			}
			else if (num <= 1629279873U)
			{
				if (num != 1493959681U)
				{
					if (num != 1629279873U)
					{
						goto IL_26B;
					}
					if (!(text == "dh"))
					{
						goto IL_26B;
					}
					goto IL_25D;
				}
				else
				{
					if (!(text == "default-horiz"))
					{
						goto IL_26B;
					}
					goto IL_25D;
				}
			}
			else if (num != 2028154341U)
			{
				if (num != 2470140894U)
				{
					goto IL_26B;
				}
				if (!(text == "default"))
				{
					goto IL_26B;
				}
				goto IL_25D;
			}
			else
			{
				if (!(text == "right"))
				{
					goto IL_26B;
				}
				goto IL_248;
			}
			IL_241:
			return new AppToolWindowLocation?(AppToolWindowLocation.Left);
			IL_248:
			return new AppToolWindowLocation?(AppToolWindowLocation.Right);
			IL_256:
			return new AppToolWindowLocation?(AppToolWindowLocation.Bottom);
			IL_25D:
			return new AppToolWindowLocation?(AppToolWindowLocation.DefaultHorizontal);
			IL_264:
			return new AppToolWindowLocation?(AppToolWindowLocation.DefaultVertical);
			IL_26B:
			return null;
		}

		// Token: 0x04000896 RID: 2198
		private readonly IDsToolWindowService toolWindowService;

		// Token: 0x020009E2 RID: 2530
		private sealed class ToolWindowInfo
		{
			// Token: 0x17001104 RID: 4356
			// (get) Token: 0x06004077 RID: 16503 RVA: 0x000F186F File Offset: 0x000EFA6F
			public Guid Guid { get; }

			// Token: 0x17001105 RID: 4357
			// (get) Token: 0x06004078 RID: 16504 RVA: 0x000F1877 File Offset: 0x000EFA77
			// (set) Token: 0x06004079 RID: 16505 RVA: 0x000F187F File Offset: 0x000EFA7F
			public AppToolWindowLocation? Location { get; set; }

			// Token: 0x0600407A RID: 16506 RVA: 0x000F1888 File Offset: 0x000EFA88
			public ToolWindowInfo(Guid guid)
			{
				this.Guid = guid;
			}
		}
	}
}
