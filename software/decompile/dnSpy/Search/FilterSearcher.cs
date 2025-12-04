using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Search
{
	// Token: 0x02000222 RID: 546
	internal sealed class FilterSearcher
	{
		// Token: 0x060011E0 RID: 4576 RVA: 0x0004EB03 File Offset: 0x0004CD03
		public FilterSearcher(FilterSearcherOptions options)
		{
			this.options = options;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x0004EB12 File Offset: 0x0004CD12
		private bool IsMatch(string text, object obj)
		{
			return this.options.SearchComparer.IsMatch(text, obj);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0004EB28 File Offset: 0x0004CD28
		public void SearchAssemblies(IEnumerable<DsDocumentNode> fileNodes)
		{
			foreach (DsDocumentNode fileNode in fileNodes)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				if (fileNode is AssemblyDocumentNode)
				{
					this.SearchAssemblyInternal((AssemblyDocumentNode)fileNode);
				}
				else if (fileNode is ModuleDocumentNode)
				{
					this.SearchModule(fileNode.Document);
				}
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0004EBA8 File Offset: 0x0004CDA8
		public void SearchTypes(IEnumerable<SearchTypeInfo> types)
		{
			foreach (SearchTypeInfo info in types)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				if (info.Type.DeclaringType == null)
				{
					this.Search(info.Document, info.Type.Namespace, info.Type);
				}
				else
				{
					this.Search(info.Document, info.Type);
				}
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0004EC40 File Offset: 0x0004CE40
		private void CheckCustomAttributes(IDsDocument file, IHasCustomAttribute hca, object parent)
		{
			if (!this.options.Filter.GetResultAttributes(hca).IsMatch)
			{
				return;
			}
			foreach (CustomAttribute ca in hca.GetCustomAttributes())
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				foreach (CAArgument o in ca.ConstructorArguments)
				{
					this.options.CancellationToken.ThrowIfCancellationRequested();
					if (this.CheckCA(file, hca, parent, o))
					{
						return;
					}
				}
				foreach (CANamedArgument o2 in ca.NamedArguments)
				{
					this.options.CancellationToken.ThrowIfCancellationRequested();
					if (this.CheckCA(file, hca, parent, o2.Argument))
					{
						return;
					}
				}
			}
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0004ED78 File Offset: 0x0004CF78
		private bool CheckCA(IDsDocument file, IHasCustomAttribute hca, object parent, CAArgument o)
		{
			object value = o.Value;
			UTF8String u = value as UTF8String;
			if (u != null)
			{
				value = u.String;
			}
			if (!this.IsMatch(null, value))
			{
				return false;
			}
			Action<SearchResult> onMatch = this.options.OnMatch;
			SearchResult searchResult = new SearchResult();
			searchResult.Context = this.options.Context;
			searchResult.Object = hca;
			searchResult.NameObject = hca;
			searchResult.ObjectImageReference = this.GetImageReference(hca);
			string s = parent as string;
			searchResult.LocationObject = ((s != null) ? new NamespaceSearchResult(s) : parent);
			searchResult.LocationImageReference = this.GetImageReference(parent);
			searchResult.Document = file;
			onMatch(searchResult);
			return true;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0004EE1C File Offset: 0x0004D01C
		private ImageReference GetImageReference(object obj)
		{
			if (obj is ModuleDef)
			{
				return this.options.DotNetImageService.GetImageReference((ModuleDef)obj);
			}
			if (obj is AssemblyDef)
			{
				return this.options.DotNetImageService.GetImageReference((AssemblyDef)obj);
			}
			if (obj is TypeDef)
			{
				return this.options.DotNetImageService.GetImageReference((TypeDef)obj);
			}
			if (obj is MethodDef)
			{
				return this.options.DotNetImageService.GetImageReference((MethodDef)obj);
			}
			if (obj is FieldDef)
			{
				return this.options.DotNetImageService.GetImageReference((FieldDef)obj);
			}
			if (obj is PropertyDef)
			{
				return this.options.DotNetImageService.GetImageReference((PropertyDef)obj);
			}
			if (obj is EventDef)
			{
				return this.options.DotNetImageService.GetImageReference((EventDef)obj);
			}
			if (obj is ParamDef)
			{
				return this.options.DotNetImageService.GetImageReferenceParameter();
			}
			if (obj is GenericParam)
			{
				return this.options.DotNetImageService.GetImageReferenceGenericParameter();
			}
			if (obj is string)
			{
				return this.options.DotNetImageService.GetNamespaceImageReference();
			}
			return default(ImageReference);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0004EF58 File Offset: 0x0004D158
		private void SearchAssemblyInternal(AssemblyDocumentNode asmNode)
		{
			if (asmNode == null)
			{
				return;
			}
			AssemblyDef asm = asmNode.Document.AssemblyDef;
			if (asm == null)
			{
				return;
			}
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(asm);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(asmNode.Document, asm, null);
			if (res.IsMatch && (this.IsMatch(asm.FullName, asmNode.Document) || this.IsMatch(asm.Name, null)))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = asm,
					NameObject = asm,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(asmNode.Document.ModuleDef),
					LocationObject = null,
					LocationImageReference = default(ImageReference),
					Document = asmNode.Document
				});
			}
			if (asmNode.TreeNode.LazyLoading)
			{
				this.options.Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate()
				{
					asmNode.TreeNode.EnsureChildrenLoaded();
				}));
			}
			asmNode.TreeNode.DataChildren.OfType<ModuleDocumentNode>().ToArray<ModuleDocumentNode>();
			foreach (TreeNodeData treeNodeData in asmNode.TreeNode.DataChildren)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				ModuleDocumentNode modNode = treeNodeData as ModuleDocumentNode;
				if (modNode != null)
				{
					this.SearchModule(modNode.Document);
				}
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0004F13C File Offset: 0x0004D33C
		private void SearchModule(IDsDocument module)
		{
			if (module == null)
			{
				return;
			}
			ModuleDef mod = module.ModuleDef;
			if (mod == null)
			{
				this.SearchNonNetFile(module);
				return;
			}
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(mod);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(module, mod, mod.Assembly);
			if (res.IsMatch && this.IsMatch(mod.FullName, module))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = mod,
					NameObject = mod,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(mod),
					LocationObject = mod.Assembly,
					LocationImageReference = ((mod.Assembly != null) ? this.options.DotNetImageService.GetImageReference(mod.Assembly.ManifestModule) : default(ImageReference)),
					Document = module
				});
			}
			this.SearchModAsmReferences(module);
			this.SearchResources(module);
			foreach (KeyValuePair<string, List<TypeDef>> kv in this.GetNamespaces(mod))
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(module, kv.Key, kv.Value);
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x0004F2B0 File Offset: 0x0004D4B0
		private void SearchModAsmReferences(IDsDocument module)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(null);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			foreach (AssemblyRef asmRef in module.ModuleDef.GetAssemblyRefs())
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				res = this.options.Filter.GetResult(asmRef);
				if (res.FilterType != FilterType.Hide && res.IsMatch && (this.IsMatch(asmRef.FullName, asmRef) || this.IsMatch(asmRef.Name, null)))
				{
					this.options.OnMatch(new SearchResult
					{
						Context = this.options.Context,
						Object = asmRef,
						NameObject = asmRef,
						ObjectImageReference = this.options.DotNetImageService.GetImageReferenceAssemblyRef(),
						LocationObject = module.ModuleDef,
						LocationImageReference = this.options.DotNetImageService.GetImageReference(module.ModuleDef),
						Document = module
					});
				}
			}
			foreach (ModuleRef modRef in module.ModuleDef.GetModuleRefs())
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				res = this.options.Filter.GetResult(modRef);
				if (res.FilterType != FilterType.Hide && res.IsMatch && this.IsMatch(modRef.FullName, modRef))
				{
					this.options.OnMatch(new SearchResult
					{
						Context = this.options.Context,
						Object = modRef,
						NameObject = modRef,
						ObjectImageReference = this.options.DotNetImageService.GetImageReferenceModuleRef(),
						LocationObject = module.ModuleDef,
						LocationImageReference = this.options.DotNetImageService.GetImageReference(module.ModuleDef),
						Document = module
					});
				}
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0004F504 File Offset: 0x0004D704
		private void SearchResources(IDsDocument module)
		{
			if (this.options.Filter.GetResult(null).FilterType == FilterType.Hide)
			{
				return;
			}
			if (this.options.Filter.GetResult(null).FilterType == FilterType.Hide)
			{
				return;
			}
			List<ResourceNode> resNodes = new List<ResourceNode>();
			this.options.Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate()
			{
				ModuleDocumentNode modNode = this.options.DocumentTreeView.FindNode(module.ModuleDef);
				if (modNode == null)
				{
					return;
				}
				modNode.TreeNode.EnsureChildrenLoaded();
				ITreeNode resFolder = modNode.TreeNode.Children.FirstOrDefault((ITreeNode a) => a.Data is ResourcesFolderNode);
				if (resFolder != null)
				{
					resFolder.EnsureChildrenLoaded();
					resNodes.AddRange(resFolder.DataChildren.OfType<ResourceNode>());
				}
			}));
			foreach (ResourceNode node in resNodes)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.SearchResourceTreeNodes(module, node);
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0004F5E4 File Offset: 0x0004D7E4
		private string ToString(IResourceNode resource)
		{
			try
			{
				return resource.ToString(this.options.CancellationToken, this.options.SearchDecompiledData);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch
			{
			}
			return string.Empty;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0004F63C File Offset: 0x0004D83C
		private void SearchResourceTreeNodes(IDsDocument module, ResourceNode resTreeNode)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(resTreeNode);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch && (this.IsMatch(resTreeNode.Name, resTreeNode) || this.IsMatch(this.ToString(resTreeNode), null)))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = resTreeNode,
					NameObject = resTreeNode,
					ObjectImageReference = resTreeNode.Icon,
					LocationObject = module.ModuleDef,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(module.ModuleDef),
					Document = module
				});
			}
			res = this.options.Filter.GetResult(null);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			List<ResourceElementNode> resNodes = new List<ResourceElementNode>();
			this.options.Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate()
			{
				resTreeNode.TreeNode.EnsureChildrenLoaded();
				resNodes.AddRange(resTreeNode.TreeNode.DataChildren.OfType<ResourceElementNode>());
			}));
			foreach (ResourceElementNode resElNode in resNodes)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.SearchResourceElementTreeNode(module, resTreeNode, resElNode);
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0004F7D8 File Offset: 0x0004D9D8
		private void SearchResourceElementTreeNode(IDsDocument module, ResourceNode resTreeNode, ResourceElementNode resElNode)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(resElNode);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch)
			{
				bool i = this.IsMatch(resElNode.Name, resElNode) || this.IsMatch(Uri.UnescapeDataString(resElNode.Name), resElNode);
				if (!i)
				{
					BuiltInResourceData builtin = resElNode.ResourceElement.ResourceData as BuiltInResourceData;
					if (builtin != null)
					{
						object val = builtin.Data;
						if (builtin.Code == ResourceTypeCode.TimeSpan)
						{
							val = ((TimeSpan)val).Ticks;
						}
						i = this.IsMatch(val as string, val);
					}
				}
				if (!i)
				{
					i = this.IsMatch(this.ToString(resElNode), null);
				}
				if (i)
				{
					this.options.OnMatch(new SearchResult
					{
						Context = this.options.Context,
						Object = resElNode,
						NameObject = resElNode,
						ObjectImageReference = resElNode.Icon,
						LocationObject = resTreeNode,
						LocationImageReference = resTreeNode.Icon,
						Document = module
					});
				}
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x0004F8EC File Offset: 0x0004DAEC
		private Dictionary<string, List<TypeDef>> GetNamespaces(ModuleDef module)
		{
			Dictionary<string, List<TypeDef>> ns = new Dictionary<string, List<TypeDef>>(StringComparer.Ordinal);
			foreach (TypeDef type in module.Types)
			{
				List<TypeDef> list;
				if (!ns.TryGetValue(type.Namespace, out list))
				{
					ns.Add(type.Namespace, list = new List<TypeDef>());
				}
				list.Add(type);
			}
			return ns;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0004F974 File Offset: 0x0004DB74
		private void SearchNonNetFile(IDsDocument nonNetFile)
		{
			if (nonNetFile == null)
			{
				return;
			}
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(nonNetFile);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch && this.IsMatch(nonNetFile.GetShortName(), nonNetFile))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = nonNetFile,
					NameObject = nonNetFile,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(nonNetFile.PEImage),
					LocationObject = null,
					LocationImageReference = default(ImageReference),
					Document = nonNetFile
				});
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x0004FA28 File Offset: 0x0004DC28
		private void Search(IDsDocument ownerModule, string ns, List<TypeDef> types)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(ns, ownerModule);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch && this.IsMatch(ns, ns))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = ns,
					NameObject = new NamespaceSearchResult(ns),
					ObjectImageReference = this.options.DotNetImageService.GetNamespaceImageReference(),
					LocationObject = ownerModule.ModuleDef,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(ownerModule.ModuleDef),
					Document = ownerModule
				});
			}
			foreach (TypeDef type in types)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, ns, type);
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x0004FB3C File Offset: 0x0004DD3C
		private void Search(IDsDocument ownerModule, string nsOwner, TypeDef type)
		{
			this.CheckCustomAttributes(ownerModule, type, nsOwner);
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(type);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch && (this.IsMatch(FilterSearcher.FixTypeName(type.FullName), type) || this.IsMatch(FilterSearcher.FixTypeName(type.Name), type)))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = type,
					NameObject = type,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(type),
					LocationObject = new NamespaceSearchResult(nsOwner),
					LocationImageReference = this.options.DotNetImageService.GetNamespaceImageReference(),
					Document = ownerModule
				});
			}
			this.SearchMembers(ownerModule, type);
			foreach (TypeDef subType in type.GetTypes())
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, subType);
			}
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x0004FC78 File Offset: 0x0004DE78
		private static string FixTypeName(string name)
		{
			int i;
			for (i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (c == '/' || c == '`')
				{
					break;
				}
			}
			if (i == name.Length)
			{
				return name;
			}
			StringBuilder sb = new StringBuilder();
			sb.Append(name, 0, i);
			while (i < name.Length)
			{
				char c2 = name[i];
				if (c2 != '/')
				{
					if (c2 != '`')
					{
						sb.Append(c2);
					}
					else
					{
						while (++i < name.Length)
						{
							if (!char.IsDigit(name[i]))
							{
								break;
							}
						}
					}
				}
				else
				{
					sb.Append('.');
				}
				i++;
			}
			return sb.ToString();
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0004FD1C File Offset: 0x0004DF1C
		private void Search(IDsDocument ownerModule, TypeDef type)
		{
			this.CheckCustomAttributes(ownerModule, type, type.DeclaringType);
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(type);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (res.IsMatch && (this.IsMatch(FilterSearcher.FixTypeName(type.FullName), type) || this.IsMatch(FilterSearcher.FixTypeName(type.Name), type)))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = type,
					NameObject = type,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(type),
					LocationObject = type.DeclaringType,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(type.DeclaringType),
					Document = ownerModule
				});
			}
			this.SearchMembers(ownerModule, type);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0004FE10 File Offset: 0x0004E010
		private void SearchMembers(IDsDocument ownerModule, TypeDef type)
		{
			foreach (MethodDef method in type.Methods)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, type, method);
			}
			foreach (FieldDef field in type.Fields)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, type, field);
			}
			foreach (PropertyDef prop in type.Properties)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, type, prop);
			}
			foreach (EventDef evt in type.Events)
			{
				this.options.CancellationToken.ThrowIfCancellationRequested();
				this.Search(ownerModule, type, evt);
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0004FF78 File Offset: 0x0004E178
		private bool CheckMatch(MethodDef method)
		{
			if (this.IsMatch(method.Name, method))
			{
				return true;
			}
			if (this.IsMatch(FilterSearcher.FixTypeName(method.DeclaringType.FullName) + "." + method.Name.String, method) || this.IsMatch(FilterSearcher.FixTypeName(method.DeclaringType.FullName) + "::" + method.Name.String, method))
			{
				return true;
			}
			ImplMap im = method.ImplMap;
			if (im != null)
			{
				if (!this.IsMatch(im.Name, im))
				{
					ModuleRef module = im.Module;
					if (!this.IsMatch((module != null) ? module.Name : null, null))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0005003C File Offset: 0x0004E23C
		private void Search(IDsDocument ownerModule, TypeDef type, MethodDef method)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(method);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(ownerModule, method, type);
			if (res.IsMatch && this.CheckMatch(method))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = method,
					NameObject = method,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(method),
					LocationObject = type,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
					Document = ownerModule
				});
				return;
			}
			res = this.options.Filter.GetResultParamDefs(method);
			if (res.FilterType != FilterType.Hide)
			{
				foreach (ParamDef pd in method.ParamDefs)
				{
					this.options.CancellationToken.ThrowIfCancellationRequested();
					this.CheckCustomAttributes(ownerModule, pd, method);
					res = this.options.Filter.GetResult(method, pd);
					if (res.FilterType != FilterType.Hide && res.IsMatch && this.IsMatch(pd.Name, pd))
					{
						this.options.OnMatch(new SearchResult
						{
							Context = this.options.Context,
							Object = method,
							NameObject = method,
							ObjectImageReference = this.options.DotNetImageService.GetImageReference(method),
							LocationObject = type,
							LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
							Document = ownerModule
						});
						return;
					}
				}
			}
			this.SearchBody(ownerModule, type, method);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00050224 File Offset: 0x0004E424
		private void SearchBody(IDsDocument ownerModule, TypeDef type, MethodDef method)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResultLocals(method);
			CilBody body;
			if (res.FilterType != FilterType.Hide)
			{
				body = method.Body;
				if (body == null)
				{
					return;
				}
				foreach (Local local in body.Variables)
				{
					this.options.CancellationToken.ThrowIfCancellationRequested();
					res = this.options.Filter.GetResult(method, local);
					if (res.FilterType != FilterType.Hide && res.IsMatch && this.IsMatch(local.Name, local))
					{
						this.options.OnMatch(new SearchResult
						{
							Context = this.options.Context,
							Object = method,
							NameObject = method,
							ObjectImageReference = this.options.DotNetImageService.GetImageReference(method),
							LocationObject = type,
							LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
							Document = ownerModule
						});
						return;
					}
				}
			}
			res = this.options.Filter.GetResultBody(method);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			if (!res.IsMatch)
			{
				return;
			}
			body = method.Body;
			if (body == null)
			{
				return;
			}
			int counter = 0;
			foreach (Instruction instr in body.Instructions)
			{
				if (counter++ > 1000)
				{
					this.options.CancellationToken.ThrowIfCancellationRequested();
					counter = 0;
				}
				Code code = instr.OpCode.Code;
				object operand;
				switch (code)
				{
				case Code.Ldc_I4_M1:
					operand = -1;
					break;
				case Code.Ldc_I4_0:
					operand = 0;
					break;
				case Code.Ldc_I4_1:
					operand = 1;
					break;
				case Code.Ldc_I4_2:
					operand = 2;
					break;
				case Code.Ldc_I4_3:
					operand = 3;
					break;
				case Code.Ldc_I4_4:
					operand = 4;
					break;
				case Code.Ldc_I4_5:
					operand = 5;
					break;
				case Code.Ldc_I4_6:
					operand = 6;
					break;
				case Code.Ldc_I4_7:
					operand = 7;
					break;
				case Code.Ldc_I4_8:
					operand = 8;
					break;
				case Code.Ldc_I4_S:
				case Code.Ldc_I4:
				case Code.Ldc_R4:
				case Code.Ldc_R8:
					goto IL_253;
				case Code.Ldc_I8:
					goto IL_25E;
				default:
					if (code != Code.Ldstr)
					{
						goto IL_25E;
					}
					goto IL_253;
				}
				IL_261:
				if (operand != null && this.IsMatch(null, operand))
				{
					this.options.OnMatch(new SearchResult
					{
						Context = this.options.Context,
						Object = method,
						NameObject = method,
						ObjectImageReference = this.options.DotNetImageService.GetImageReference(method),
						LocationObject = type,
						LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
						Document = ownerModule,
						ObjectInfo = new BodyResult(instr.Offset)
					});
					break;
				}
				continue;
				IL_253:
				operand = instr.Operand;
				goto IL_261;
				IL_25E:
				operand = null;
				goto IL_261;
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0005057C File Offset: 0x0004E77C
		private bool CheckMatch(FieldDef field)
		{
			if (this.IsMatch(field.Name, field))
			{
				return true;
			}
			if (this.IsMatch(FilterSearcher.FixTypeName(field.DeclaringType.FullName) + "." + field.Name.String, field) || this.IsMatch(FilterSearcher.FixTypeName(field.DeclaringType.FullName) + "::" + field.Name.String, field))
			{
				return true;
			}
			ImplMap im = field.ImplMap;
			if (im != null)
			{
				if (!this.IsMatch(im.Name, im))
				{
					ModuleRef module = im.Module;
					if (!this.IsMatch((module != null) ? module.Name : null, null))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00050640 File Offset: 0x0004E840
		private void Search(IDsDocument ownerModule, TypeDef type, FieldDef field)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(field);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(ownerModule, field, type);
			if (res.IsMatch && this.CheckMatch(field))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = field,
					NameObject = field,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(field),
					LocationObject = type,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
					Document = ownerModule
				});
			}
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000506F4 File Offset: 0x0004E8F4
		private bool CheckMatch(PropertyDef prop)
		{
			return this.IsMatch(prop.Name, prop) || (this.IsMatch(FilterSearcher.FixTypeName(prop.DeclaringType.FullName) + "." + prop.Name.String, prop) || this.IsMatch(FilterSearcher.FixTypeName(prop.DeclaringType.FullName) + "::" + prop.Name.String, prop));
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x00050778 File Offset: 0x0004E978
		private void Search(IDsDocument ownerModule, TypeDef type, PropertyDef prop)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(prop);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(ownerModule, prop, type);
			if (res.IsMatch && this.CheckMatch(prop))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = prop,
					NameObject = prop,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(prop),
					LocationObject = type,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
					Document = ownerModule
				});
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x0005082C File Offset: 0x0004EA2C
		private bool CheckMatch(EventDef evt)
		{
			return this.IsMatch(evt.Name, evt) || (this.IsMatch(FilterSearcher.FixTypeName(evt.DeclaringType.FullName) + "." + evt.Name.String, evt) || this.IsMatch(FilterSearcher.FixTypeName(evt.DeclaringType.FullName) + "::" + evt.Name.String, evt));
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000508B0 File Offset: 0x0004EAB0
		private void Search(IDsDocument ownerModule, TypeDef type, EventDef evt)
		{
			DocumentTreeNodeFilterResult res = this.options.Filter.GetResult(evt);
			if (res.FilterType == FilterType.Hide)
			{
				return;
			}
			this.CheckCustomAttributes(ownerModule, evt, type);
			if (res.IsMatch && this.CheckMatch(evt))
			{
				this.options.OnMatch(new SearchResult
				{
					Context = this.options.Context,
					Object = evt,
					NameObject = evt,
					ObjectImageReference = this.options.DotNetImageService.GetImageReference(evt),
					LocationObject = type,
					LocationImageReference = this.options.DotNetImageService.GetImageReference(type),
					Document = ownerModule
				});
			}
		}

		// Token: 0x04000793 RID: 1939
		private readonly FilterSearcherOptions options;
	}
}
