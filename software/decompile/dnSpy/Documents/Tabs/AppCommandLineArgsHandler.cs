using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Decompiler.XmlDoc;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000569 RID: 1385
	[Export(typeof(IAppCommandLineArgsHandler))]
	internal sealed class AppCommandLineArgsHandler : IAppCommandLineArgsHandler
	{
		// Token: 0x06002C3C RID: 11324 RVA: 0x000B453C File Offset: 0x000B273C
		[ImportingConstructor]
		private AppCommandLineArgsHandler(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000B454B File Offset: 0x000B274B
		public double Order
		{
			get
			{
				return -1000.0;
			}
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000B4558 File Offset: 0x000B2758
		public void OnNewArgs(IAppCommandLineArgs args)
		{
			if (!this.SelectMember(args))
			{
				ModuleDef mod = this.GetLoadedFiles(args).FirstOrDefault<ModuleDef>();
				if (mod != null)
				{
					this.documentTabService.FollowReference(mod.Assembly ?? mod, false, true, null);
					return;
				}
				foreach (string filename in args.Filenames)
				{
					FilenameKey key = new FilenameKey(filename);
					IDsDocument document = this.documentTabService.DocumentTreeView.DocumentService.GetDocuments().FirstOrDefault((IDsDocument a) => a.Key.Equals(key));
					if (document != null)
					{
						this.documentTabService.FollowReference(document, false, true, null);
						break;
					}
				}
			}
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000B4624 File Offset: 0x000B2824
		private bool SelectMember(IAppCommandLineArgs args)
		{
			if (string.IsNullOrEmpty(args.SelectMember))
			{
				return false;
			}
			string error;
			uint token = SimpleTypeConverter.ParseUInt32(args.SelectMember, 0U, uint.MaxValue, out error);
			if (!string.IsNullOrEmpty(error))
			{
				foreach (ModuleDef mod in this.GetLoadedFiles(args))
				{
					if (args.SelectMember.StartsWith("N:"))
					{
						string ns = args.SelectMember.Substring("N:".Length);
						ModuleDocumentNode modNode = this.documentTabService.DocumentTreeView.FindNode(mod);
						NamespaceNode nsNode = (modNode == null) ? null : this.documentTabService.DocumentTreeView.FindNamespaceNode(modNode.Document, ns);
						if (nsNode != null)
						{
							this.documentTabService.FollowReference(nsNode, false, true, null);
							return true;
						}
					}
					else
					{
						IMemberRef member = XmlDocKeyProvider.FindMemberByKey(mod, args.SelectMember);
						if (member != null)
						{
							this.documentTabService.FollowReference(member, false, true, null);
							return true;
						}
					}
				}
				return false;
			}
			ModuleDef moduleDef = this.GetLoadedFiles(args).FirstOrDefault<ModuleDef>();
			IMDTokenProvider member2 = (moduleDef != null) ? moduleDef.ResolveToken(token) : null;
			if (member2 == null)
			{
				return false;
			}
			this.documentTabService.FollowReference(member2, false, true, null);
			return true;
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000B4770 File Offset: 0x000B2970
		private IEnumerable<ModuleDef> GetLoadedFiles(IAppCommandLineArgs args)
		{
			foreach (string filename in args.Filenames)
			{
				FilenameKey key = new FilenameKey(filename);
				IDsDocument document = this.documentTabService.DocumentTreeView.DocumentService.GetDocuments().FirstOrDefault((IDsDocument a) => key.Equals(a.Key));
				if (((document != null) ? document.ModuleDef : null) != null)
				{
					if (document.AssemblyDef != null)
					{
						foreach (ModuleDef mod in document.AssemblyDef.Modules)
						{
							yield return mod;
						}
						IEnumerator<ModuleDef> enumerator2 = null;
					}
					else
					{
						yield return document.ModuleDef;
					}
				}
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x040010FE RID: 4350
		private readonly IDocumentTabService documentTabService;
	}
}
