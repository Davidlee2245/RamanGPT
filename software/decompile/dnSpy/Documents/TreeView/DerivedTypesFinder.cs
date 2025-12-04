using System;
using System.Collections.Generic;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051B RID: 1307
	internal sealed class DerivedTypesFinder : AsyncNodeProvider
	{
		// Token: 0x06002A11 RID: 10769 RVA: 0x000AE15C File Offset: 0x000AC35C
		public DerivedTypesFinder(DocumentTreeNodeData targetNode, TypeDef type) : base(targetNode)
		{
			this.msgNodeGroup = targetNode.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MessageTreeNodeGroupDerivedTypes);
			this.derivedTypesGroup = targetNode.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.DerivedTypeTreeNodeGroupDerivedTypes);
			this.weakModules = (from a in (from a in targetNode.Context.DocumentTreeView.DocumentService.GetDocuments()
			where a.ModuleDef != null
			select a).SelectMany(delegate(IDsDocument a)
			{
				if (a.AssemblyDef == null)
				{
					return new ModuleDef[]
					{
						a.ModuleDef
					};
				}
				return a.AssemblyDef.Modules;
			})
			select new WeakReference(a)).ToArray<WeakReference>();
			this.type = type;
			base.Start();
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000AE243 File Offset: 0x000AC443
		public static bool QuickCheck(TypeDef type)
		{
			return type != null && (type.IsInterface || !type.IsSealed);
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x000AE260 File Offset: 0x000AC460
		protected override void ThreadMethod()
		{
			if (!DerivedTypesFinder.QuickCheck(this.type))
			{
				return;
			}
			base.AddMessageNode(() => new MessageNodeImpl(this.msgNodeGroup, new Guid("C6F57A88-A030-4E8F-BCBC-3F17A3EADE57"), DsImages.Search, dnSpy_Resources.Searching));
			foreach (WeakReference weakReference in this.weakModules)
			{
				this.cancellationToken.ThrowIfCancellationRequested();
				ModuleDef mod = (ModuleDef)weakReference.Target;
				if (mod != null)
				{
					foreach (TypeDef td in this.FindDerivedTypes(mod))
					{
						base.AddNode(new DerivedTypeNodeImpl(this.derivedTypesGroup, td));
					}
				}
			}
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000AE30C File Offset: 0x000AC50C
		private IEnumerable<TypeDef> FindDerivedTypes(ModuleDef module)
		{
			if (this.type.IsInterface)
			{
				foreach (TypeDef td in module.GetTypes())
				{
					foreach (InterfaceImpl iface in td.Interfaces)
					{
						SigComparer sigComparer = default(SigComparer);
						if (sigComparer.Equals(this.type, iface.Interface.GetScopeType()))
						{
							yield return td;
						}
					}
					IEnumerator<InterfaceImpl> enumerator2 = null;
					td = null;
				}
				IEnumerator<TypeDef> enumerator = null;
			}
			else
			{
				foreach (TypeDef td2 in module.GetTypes())
				{
					ITypeDefOrRef bt = td2.BaseType;
					if (bt != null)
					{
						SigComparer sigComparer = default(SigComparer);
						if (sigComparer.Equals(this.type, bt.GetScopeType()))
						{
							yield return td2;
						}
					}
				}
				IEnumerator<TypeDef> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x04001041 RID: 4161
		private readonly WeakReference[] weakModules;

		// Token: 0x04001042 RID: 4162
		private readonly TypeDef type;

		// Token: 0x04001043 RID: 4163
		private readonly ITreeNodeGroup msgNodeGroup;

		// Token: 0x04001044 RID: 4164
		private readonly ITreeNodeGroup derivedTypesGroup;
	}
}
