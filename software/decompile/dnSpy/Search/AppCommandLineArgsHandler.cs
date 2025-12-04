using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Search
{
	// Token: 0x02000210 RID: 528
	[Export(typeof(IAppCommandLineArgsHandler))]
	internal sealed class AppCommandLineArgsHandler : IAppCommandLineArgsHandler
	{
		// Token: 0x06001196 RID: 4502 RVA: 0x0004D38F File Offset: 0x0004B58F
		[ImportingConstructor]
		private AppCommandLineArgsHandler(IDsToolWindowService toolWindowService, Lazy<ISearchService> searchService)
		{
			this.toolWindowService = toolWindowService;
			this.searchService = searchService;
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0004D3A5 File Offset: 0x0004B5A5
		public double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0004D3B0 File Offset: 0x0004B5B0
		public void OnNewArgs(IAppCommandLineArgs args)
		{
			bool show = false;
			SearchLocation? loc = this.GetSearchLocation(args.SearchIn);
			SearchType? typ = this.GetSearchType(args.SearchFor);
			if (loc != null)
			{
				show = true;
				this.searchService.Value.SearchLocation = loc.Value;
			}
			if (typ != null)
			{
				show = true;
				this.searchService.Value.SearchType = typ.Value;
			}
			if (args.SearchText != null)
			{
				show = true;
				this.searchService.Value.SearchText = args.SearchText;
			}
			if (show)
			{
				this.toolWindowService.Show(SearchToolWindowContent.THE_GUID, null);
			}
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0004D45C File Offset: 0x0004B65C
		private SearchLocation? GetSearchLocation(string searchLocation)
		{
			if (string.IsNullOrEmpty(searchLocation))
			{
				return null;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(searchLocation);
			if (num <= 2055664866U)
			{
				if (num <= 882668210U)
				{
					if (num != 321211332U)
					{
						if (num != 548081865U)
						{
							if (num != 882668210U)
							{
								goto IL_208;
							}
							if (!(searchLocation == "selected-files"))
							{
								goto IL_208;
							}
							goto IL_1F3;
						}
						else
						{
							if (!(searchLocation == "same-dir"))
							{
								goto IL_208;
							}
							goto IL_1FA;
						}
					}
					else if (!(searchLocation == "all"))
					{
						goto IL_208;
					}
				}
				else if (num <= 1361572173U)
				{
					if (num != 1309284212U)
					{
						if (num != 1361572173U)
						{
							goto IL_208;
						}
						if (!(searchLocation == "type"))
						{
							goto IL_208;
						}
						goto IL_201;
					}
					else
					{
						if (!(searchLocation == "selected"))
						{
							goto IL_208;
						}
						goto IL_1F3;
					}
				}
				else if (num != 1503272098U)
				{
					if (num != 2055664866U)
					{
						goto IL_208;
					}
					if (!(searchLocation == "sel-type"))
					{
						goto IL_208;
					}
					goto IL_201;
				}
				else if (!(searchLocation == "all-files"))
				{
					goto IL_208;
				}
			}
			else if (num <= 3190225515U)
			{
				if (num != 2485242883U)
				{
					if (num != 3097481194U)
					{
						if (num != 3190225515U)
						{
							goto IL_208;
						}
						if (!(searchLocation == "sel"))
						{
							goto IL_208;
						}
						goto IL_1F3;
					}
					else
					{
						if (!(searchLocation == "same-folder"))
						{
							goto IL_208;
						}
						goto IL_1FA;
					}
				}
				else
				{
					if (!(searchLocation == "selected-type"))
					{
						goto IL_208;
					}
					goto IL_201;
				}
			}
			else if (num <= 3826002220U)
			{
				if (num != 3647911389U)
				{
					if (num != 3826002220U)
					{
						goto IL_208;
					}
					if (!(searchLocation == "a"))
					{
						goto IL_208;
					}
				}
				else
				{
					if (!(searchLocation == "folder"))
					{
						goto IL_208;
					}
					goto IL_1FA;
				}
			}
			else if (num != 3915559316U)
			{
				if (num != 4044111267U)
				{
					goto IL_208;
				}
				if (!(searchLocation == "t"))
				{
					goto IL_208;
				}
				goto IL_201;
			}
			else
			{
				if (!(searchLocation == "dir"))
				{
					goto IL_208;
				}
				goto IL_1FA;
			}
			return new SearchLocation?(SearchLocation.AllFiles);
			IL_1F3:
			return new SearchLocation?(SearchLocation.SelectedFiles);
			IL_1FA:
			return new SearchLocation?(SearchLocation.AllFilesInSameDir);
			IL_201:
			return new SearchLocation?(SearchLocation.SelectedType);
			IL_208:
			return null;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0004D67C File Offset: 0x0004B87C
		private SearchType? GetSearchType(string searchType)
		{
			if (string.IsNullOrEmpty(searchType))
			{
				return null;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(searchType);
			if (num <= 2046231244U)
			{
				if (num <= 1145980326U)
				{
					if (num <= 719708611U)
					{
						if (num <= 343064736U)
						{
							if (num != 110225957U)
							{
								if (num != 187193952U)
								{
									if (num != 343064736U)
									{
										goto IL_936;
									}
									if (!(searchType == "asm"))
									{
										goto IL_936;
									}
								}
								else
								{
									if (!(searchType == "pmloc"))
									{
										goto IL_936;
									}
									goto IL_8C6;
								}
							}
							else
							{
								if (!(searchType == "constant"))
								{
									goto IL_936;
								}
								goto IL_92E;
							}
						}
						else if (num <= 601537893U)
						{
							if (num != 438679544U)
							{
								if (num != 601537893U)
								{
									goto IL_936;
								}
								if (!(searchType == "assembly"))
								{
									goto IL_936;
								}
							}
							else
							{
								if (!(searchType == "asm-ref"))
								{
									goto IL_936;
								}
								goto IL_8CE;
							}
						}
						else if (num != 702513141U)
						{
							if (num != 719708611U)
							{
								goto IL_936;
							}
							if (!(searchType == "member"))
							{
								goto IL_936;
							}
							return new SearchType?(SearchType.Member);
						}
						else
						{
							if (!(searchType == "resource"))
							{
								goto IL_936;
							}
							goto IL_8DE;
						}
						return new SearchType?(SearchType.AssemblyDef);
					}
					if (num <= 894604266U)
					{
						if (num != 740945997U)
						{
							if (num != 804546073U)
							{
								if (num != 894604266U)
								{
									goto IL_936;
								}
								if (!(searchType == "delegate"))
								{
									goto IL_936;
								}
								goto IL_916;
							}
							else
							{
								if (!(searchType == "res"))
								{
									goto IL_936;
								}
								goto IL_8DE;
							}
						}
						else
						{
							if (!(searchType == "any"))
							{
								goto IL_936;
							}
							return new SearchType?(SearchType.Any);
						}
					}
					else if (num <= 1078777270U)
					{
						if (num != 959999494U)
						{
							if (num != 1078777270U)
							{
								goto IL_936;
							}
							if (!(searchType == "lit"))
							{
								goto IL_936;
							}
							goto IL_92E;
						}
						else
						{
							if (!(searchType == "if"))
							{
								goto IL_936;
							}
							goto IL_8FE;
						}
					}
					else if (num != 1129404317U)
					{
						if (num != 1145980326U)
						{
							goto IL_936;
						}
						if (!(searchType == "pm"))
						{
							goto IL_936;
						}
					}
					else
					{
						if (!(searchType == "loc"))
						{
							goto IL_936;
						}
						goto IL_8BE;
					}
				}
				else if (num <= 1429081278U)
				{
					if (num <= 1263673922U)
					{
						if (num != 1162757945U)
						{
							if (num != 1177961446U)
							{
								if (num != 1263673922U)
								{
									goto IL_936;
								}
								if (!(searchType == "st"))
								{
									goto IL_936;
								}
								goto IL_90E;
							}
							else
							{
								if (!(searchType == "ns"))
								{
									goto IL_936;
								}
								goto IL_88D;
							}
						}
						else
						{
							if (!(searchType == "pl"))
							{
								goto IL_936;
							}
							goto IL_8C6;
						}
					}
					else if (num <= 1361572173U)
					{
						if (num != 1309554226U)
						{
							if (num != 1361572173U)
							{
								goto IL_936;
							}
							if (!(searchType == "type"))
							{
								goto IL_936;
							}
							goto IL_894;
						}
						else if (!(searchType == "param"))
						{
							goto IL_936;
						}
					}
					else if (num != 1372385274U)
					{
						if (num != 1429081278U)
						{
							goto IL_936;
						}
						if (!(searchType == "mr"))
						{
							goto IL_936;
						}
						goto IL_8D6;
					}
					else
					{
						if (!(searchType == "generic"))
						{
							goto IL_936;
						}
						return new SearchType?(SearchType.GenericTypeDef);
					}
				}
				else if (num <= 1716507092U)
				{
					if (num != 1562713850U)
					{
						if (num != 1663673754U)
						{
							if (num != 1716507092U)
							{
								goto IL_936;
							}
							if (!(searchType == "const"))
							{
								goto IL_936;
							}
							goto IL_92E;
						}
						else
						{
							if (!(searchType == "cl"))
							{
								goto IL_936;
							}
							goto IL_906;
						}
					}
					else
					{
						if (!(searchType == "ar"))
						{
							goto IL_936;
						}
						goto IL_8CE;
					}
				}
				else if (num <= 1736598119U)
				{
					if (num != 1721130741U)
					{
						if (num != 1736598119U)
						{
							goto IL_936;
						}
						if (!(searchType == "field"))
						{
							goto IL_936;
						}
						goto IL_89B;
					}
					else
					{
						if (!(searchType == "iface"))
						{
							goto IL_936;
						}
						goto IL_8FE;
					}
				}
				else if (num != 1789001058U)
				{
					if (num != 2046231244U)
					{
						goto IL_936;
					}
					if (!(searchType == "non-generic"))
					{
						goto IL_936;
					}
					return new SearchType?(SearchType.NonGenericTypeDef);
				}
				else
				{
					if (!(searchType == "evt"))
					{
						goto IL_936;
					}
					goto IL_8B0;
				}
				return new SearchType?(SearchType.ParamDef);
			}
			if (num > 3478752842U)
			{
				if (num <= 3809224601U)
				{
					if (num <= 3617558685U)
					{
						if (num != 3491654209U)
						{
							if (num != 3602055880U)
							{
								if (num != 3617558685U)
								{
									goto IL_936;
								}
								if (!(searchType == "module"))
								{
									goto IL_936;
								}
							}
							else
							{
								if (!(searchType == "property"))
								{
									goto IL_936;
								}
								goto IL_8A9;
							}
						}
						else
						{
							if (!(searchType == "pm-loc"))
							{
								goto IL_936;
							}
							goto IL_8C6;
						}
					}
					else if (num <= 3751703171U)
					{
						if (num != 3644723704U)
						{
							if (num != 3751703171U)
							{
								goto IL_936;
							}
							if (!(searchType == "mod"))
							{
								goto IL_936;
							}
						}
						else
						{
							if (!(searchType == "prop"))
							{
								goto IL_936;
							}
							goto IL_8A9;
						}
					}
					else if (num != 3758891744U)
					{
						if (num != 3809224601U)
						{
							goto IL_936;
						}
						if (!(searchType == "f"))
						{
							goto IL_936;
						}
						goto IL_89B;
					}
					else
					{
						if (!(searchType == "e"))
						{
							goto IL_936;
						}
						goto IL_8B0;
					}
					return new SearchType?(SearchType.ModuleDef);
				}
				if (num <= 4044111267U)
				{
					if (num <= 3893112696U)
					{
						if (num != 3857565253U)
						{
							if (num != 3893112696U)
							{
								goto IL_936;
							}
							if (!(searchType == "m"))
							{
								goto IL_936;
							}
							goto IL_8A2;
						}
						else
						{
							if (!(searchType == "assembly-ref"))
							{
								goto IL_936;
							}
							goto IL_8CE;
						}
					}
					else if (num != 3971602660U)
					{
						if (num != 4044111267U)
						{
							goto IL_936;
						}
						if (!(searchType == "t"))
						{
							goto IL_936;
						}
						goto IL_894;
					}
					else
					{
						if (!(searchType == "literal"))
						{
							goto IL_936;
						}
						goto IL_92E;
					}
				}
				else if (num <= 4144776981U)
				{
					if (num != 4111221743U)
					{
						if (num != 4144776981U)
						{
							goto IL_936;
						}
						if (!(searchType == "r"))
						{
							goto IL_936;
						}
						goto IL_8DE;
					}
					else if (!(searchType == "p"))
					{
						goto IL_936;
					}
				}
				else if (num != 4218491408U)
				{
					if (num != 4264611999U)
					{
						goto IL_936;
					}
					if (!(searchType == "event"))
					{
						goto IL_936;
					}
					goto IL_8B0;
				}
				else
				{
					if (!(searchType == "param-local"))
					{
						goto IL_936;
					}
					goto IL_8C6;
				}
				IL_8A9:
				return new SearchType?(SearchType.PropertyDef);
			}
			if (num <= 2675825827U)
			{
				if (num <= 2280308729U)
				{
					if (num != 2171383808U)
					{
						if (num != 2229948720U)
						{
							if (num != 2280308729U)
							{
								goto IL_936;
							}
							if (!(searchType == "rsrc"))
							{
								goto IL_936;
							}
							goto IL_8DE;
						}
						else
						{
							if (!(searchType == "interface"))
							{
								goto IL_936;
							}
							goto IL_8FE;
						}
					}
					else
					{
						if (!(searchType == "enum"))
						{
							goto IL_936;
						}
						return new SearchType?(SearchType.EnumTypeDef);
					}
				}
				else if (num <= 2462236192U)
				{
					if (num != 2281991229U)
					{
						if (num != 2462236192U)
						{
							goto IL_936;
						}
						if (!(searchType == "struct"))
						{
							goto IL_936;
						}
						goto IL_90E;
					}
					else
					{
						if (!(searchType == "asmref"))
						{
							goto IL_936;
						}
						goto IL_8CE;
					}
				}
				else if (num != 2621662984U)
				{
					if (num != 2675825827U)
					{
						goto IL_936;
					}
					if (!(searchType == "mod-ref"))
					{
						goto IL_936;
					}
					goto IL_8D6;
				}
				else
				{
					if (!(searchType == "local"))
					{
						goto IL_936;
					}
					goto IL_8BE;
				}
			}
			else if (num <= 3278447484U)
			{
				if (num != 2872970239U)
				{
					if (num != 2873489200U)
					{
						if (num != 3278447484U)
						{
							goto IL_936;
						}
						if (!(searchType == "modref"))
						{
							goto IL_936;
						}
						goto IL_8D6;
					}
					else if (!(searchType == "method"))
					{
						goto IL_936;
					}
				}
				else
				{
					if (!(searchType == "class"))
					{
						goto IL_936;
					}
					goto IL_906;
				}
			}
			else if (num <= 3402529440U)
			{
				if (num != 3296949225U)
				{
					if (num != 3402529440U)
					{
						goto IL_936;
					}
					if (!(searchType == "namespace"))
					{
						goto IL_936;
					}
					goto IL_88D;
				}
				else
				{
					if (!(searchType == "paramlocal"))
					{
						goto IL_936;
					}
					goto IL_8C6;
				}
			}
			else if (num != 3456318957U)
			{
				if (num != 3478752842U)
				{
					goto IL_936;
				}
				if (!(searchType == "del"))
				{
					goto IL_936;
				}
				goto IL_916;
			}
			else
			{
				if (!(searchType == "module-ref"))
				{
					goto IL_936;
				}
				goto IL_8D6;
			}
			IL_8A2:
			return new SearchType?(SearchType.MethodDef);
			IL_88D:
			return new SearchType?(SearchType.Namespace);
			IL_894:
			return new SearchType?(SearchType.TypeDef);
			IL_89B:
			return new SearchType?(SearchType.FieldDef);
			IL_8B0:
			return new SearchType?(SearchType.EventDef);
			IL_8BE:
			return new SearchType?(SearchType.Local);
			IL_8C6:
			return new SearchType?(SearchType.ParamLocal);
			IL_8CE:
			return new SearchType?(SearchType.AssemblyRef);
			IL_8D6:
			return new SearchType?(SearchType.ModuleRef);
			IL_8DE:
			return new SearchType?(SearchType.Resource);
			IL_8FE:
			return new SearchType?(SearchType.InterfaceTypeDef);
			IL_906:
			return new SearchType?(SearchType.ClassTypeDef);
			IL_90E:
			return new SearchType?(SearchType.StructTypeDef);
			IL_916:
			return new SearchType?(SearchType.DelegateTypeDef);
			IL_92E:
			return new SearchType?(SearchType.Literal);
			IL_936:
			return null;
		}

		// Token: 0x04000772 RID: 1906
		private readonly IDsToolWindowService toolWindowService;

		// Token: 0x04000773 RID: 1907
		private readonly Lazy<ISearchService> searchService;
	}
}
