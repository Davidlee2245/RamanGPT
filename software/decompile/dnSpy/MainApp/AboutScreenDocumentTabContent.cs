using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.Text;
using dnSpy.Documents.Tabs.DocViewer;
using dnSpy.Extension;
using dnSpy.Properties;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.MainApp
{
	// Token: 0x02000278 RID: 632
	internal sealed class AboutScreenDocumentTabContent : DocumentTabContent
	{
		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x0005A5BA File Offset: 0x000587BA
		public override string Title
		{
			get
			{
				return dnSpy_Resources.About_TabTitle;
			}
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0005A5C1 File Offset: 0x000587C1
		public AboutScreenDocumentTabContent(IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IAppWindow appWindow, IExtensionService extensionService, IContentType aboutContentType)
		{
			this.documentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.appWindow = appWindow;
			this.extensionService = extensionService;
			this.aboutContentType = aboutContentType;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0005A5E6 File Offset: 0x000587E6
		public override DocumentTabContent Clone()
		{
			return new AboutScreenDocumentTabContent(this.documentViewerContentFactoryProvider, this.appWindow, this.extensionService, this.aboutContentType);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0005A605 File Offset: 0x00058805
		public override DocumentTabUIContext CreateUIContext(IDocumentTabUIContextLocator locator)
		{
			return (DocumentTabUIContext)locator.Get<IDocumentViewer>();
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0005A614 File Offset: 0x00058814
		public override void OnShow(IShowContext ctx)
		{
			IDocumentViewer documentViewer = (IDocumentViewer)ctx.UIContext;
			IDocumentViewerContentFactory contentFactory = this.documentViewerContentFactoryProvider.Create();
			this.Write(contentFactory.Output);
			documentViewer.SetContent(contentFactory.CreateContent(documentViewer, this.aboutContentType), this.aboutContentType);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0005A660 File Offset: 0x00058860
		private void Write(IDecompilerOutput output)
		{
			output.WriteLine("dnSpy " + this.appWindow.AssemblyInformationalVersion + " (.NET)", BoxedTextColor.Text);
			output.WriteLine();
			output.WriteLine(dnSpy_Resources.AboutScreen_LicenseInfo, BoxedTextColor.Text);
			output.WriteLine();
			output.WriteLine(dnSpy_Resources.AboutScreen_LoadedFiles, BoxedTextColor.Text);
			foreach (AboutScreenDocumentTabContent.Info info in this.GetInfos())
			{
				output.WriteLine();
				this.WriteShortInfo(output, info.NameAndVersion);
				this.WriteShortInfo(output, info.Copyright);
				this.WriteShortInfo(output, info.ShortDescription);
			}
			output.WriteLine();
			this.WriteResourceFile(output, "dnSpy.LicenseInfo.CREDITS.txt", true);
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0005A740 File Offset: 0x00058940
		private void WriteResourceFile(IDecompilerOutput output, string name, bool addNewLine = true)
		{
			if (addNewLine)
			{
				output.WriteLine();
			}
			using (Stream stream = base.GetType().Assembly.GetManifestResourceStream(name))
			{
				using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
				{
					for (;;)
					{
						string line = streamReader.ReadLine();
						if (line == null)
						{
							break;
						}
						output.WriteLine(line, BoxedTextColor.Text);
					}
				}
			}
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0005A7C0 File Offset: 0x000589C0
		private void WriteShortInfo(IDecompilerOutput output, string s)
		{
			if (string2.IsNullOrEmpty(s))
			{
				return;
			}
			if (s.Length > 128)
			{
				s = s.Substring(0, 128) + "[...]";
			}
			output.WriteLine("\t" + s, BoxedTextColor.Text);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0005A814 File Offset: 0x00058A14
		private List<AboutScreenDocumentTabContent.Info> GetInfos()
		{
			List<AboutScreenDocumentTabContent.Info> infos = new List<AboutScreenDocumentTabContent.Info>();
			infos.Add(new AboutScreenDocumentTabContent.Info(base.GetType().Assembly, AboutScreenDocumentTabContent.CreateDnSpyInfo()));
			Dictionary<Assembly, IExtension> toExtension = new Dictionary<Assembly, IExtension>();
			foreach (IExtension extension in this.extensionService.Extensions)
			{
				toExtension[extension.GetType().Assembly] = extension;
			}
			Random random = new Random();
			IEnumerable<LoadedExtension> loadedExtensions = this.extensionService.LoadedExtensions;
			Func<LoadedExtension, int> <>9__0;
			Func<LoadedExtension, int> keySelector;
			if ((keySelector = <>9__0) == null)
			{
				keySelector = (<>9__0 = ((LoadedExtension a) => random.Next()));
			}
			foreach (LoadedExtension x in loadedExtensions.OrderBy(keySelector))
			{
				IExtension extension2;
				ExtensionInfo extensionInfo;
				if (toExtension.TryGetValue(x.Assembly, out extension2))
				{
					extensionInfo = extension2.ExtensionInfo;
				}
				else
				{
					extensionInfo = new ExtensionInfo();
				}
				infos.Add(new AboutScreenDocumentTabContent.Info(x.Assembly, extensionInfo));
			}
			return infos;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0005A94C File Offset: 0x00058B4C
		private static ExtensionInfo CreateDnSpyInfo()
		{
			return new ExtensionInfo();
		}

		// Token: 0x04000869 RID: 2153
		private readonly IAppWindow appWindow;

		// Token: 0x0400086A RID: 2154
		private readonly IExtensionService extensionService;

		// Token: 0x0400086B RID: 2155
		private readonly IContentType aboutContentType;

		// Token: 0x0400086C RID: 2156
		private readonly IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider;

		// Token: 0x020009D6 RID: 2518
		private sealed class Info
		{
			// Token: 0x170010FD RID: 4349
			// (get) Token: 0x0600404D RID: 16461 RVA: 0x000F10E4 File Offset: 0x000EF2E4
			private string VersionString
			{
				get
				{
					try
					{
						string fileVer = FileVersionInfo.GetVersionInfo(this.Assembly.Location).FileVersion;
						if (!string2.IsNullOrEmpty(fileVer))
						{
							return fileVer;
						}
					}
					catch
					{
					}
					return this.Assembly.GetName().Version.ToString();
				}
			}

			// Token: 0x170010FE RID: 4350
			// (get) Token: 0x0600404E RID: 16462 RVA: 0x000F1140 File Offset: 0x000EF340
			public string Name
			{
				get
				{
					string s = Path.GetFileNameWithoutExtension(this.Assembly.Location);
					if (s.EndsWith(".x", StringComparison.OrdinalIgnoreCase))
					{
						s = s.Substring(0, s.Length - ".x".Length);
					}
					return s;
				}
			}

			// Token: 0x170010FF RID: 4351
			// (get) Token: 0x0600404F RID: 16463 RVA: 0x000F1188 File Offset: 0x000EF388
			public string NameAndVersion
			{
				get
				{
					string name = this.Name;
					string verStr = this.VersionString;
					if (string2.IsNullOrEmpty(verStr))
					{
						return name;
					}
					return name + " (" + verStr + ")";
				}
			}

			// Token: 0x17001100 RID: 4352
			// (get) Token: 0x06004050 RID: 16464 RVA: 0x000F11C0 File Offset: 0x000EF3C0
			public string Copyright
			{
				get
				{
					string c = this.ExtensionInfo.Copyright;
					if (!string2.IsNullOrEmpty(c))
					{
						return c;
					}
					object[] attr = this.Assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
					if (attr.Length == 0)
					{
						return string.Empty;
					}
					return ((AssemblyCopyrightAttribute)attr[0]).Copyright;
				}
			}

			// Token: 0x17001101 RID: 4353
			// (get) Token: 0x06004051 RID: 16465 RVA: 0x000F1214 File Offset: 0x000EF414
			public string ShortDescription
			{
				get
				{
					string s = this.ExtensionInfo.ShortDescription;
					if (!string2.IsNullOrEmpty(s))
					{
						return s;
					}
					object[] attr = this.Assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
					if (attr.Length == 0)
					{
						return string.Empty;
					}
					return ((AssemblyDescriptionAttribute)attr[0]).Description;
				}
			}

			// Token: 0x06004052 RID: 16466 RVA: 0x000F1265 File Offset: 0x000EF465
			public Info(Assembly asm, ExtensionInfo info)
			{
				this.Assembly = asm;
				this.ExtensionInfo = info;
			}

			// Token: 0x04001AC8 RID: 6856
			public readonly Assembly Assembly;

			// Token: 0x04001AC9 RID: 6857
			public readonly ExtensionInfo ExtensionInfo;
		}
	}
}
