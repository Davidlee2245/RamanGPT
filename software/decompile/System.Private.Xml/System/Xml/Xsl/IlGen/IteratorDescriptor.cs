using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using System.Xml.XPath;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200055A RID: 1370
	internal class IteratorDescriptor
	{
		// Token: 0x060037CA RID: 14282 RVA: 0x0017EBB4 File Offset: 0x0017D7B4
		public IteratorDescriptor(GenerateHelper helper)
		{
			this.Init(null, helper);
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x0017EBC4 File Offset: 0x0017D7C4
		public IteratorDescriptor(IteratorDescriptor iterParent)
		{
			this.Init(iterParent, iterParent._helper);
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x0017EBD9 File Offset: 0x0017D7D9
		[MemberNotNull("_helper")]
		private void Init(IteratorDescriptor iterParent, GenerateHelper helper)
		{
			this._helper = helper;
			this._iterParent = iterParent;
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060037CD RID: 14285 RVA: 0x0017EBE9 File Offset: 0x0017D7E9
		public IteratorDescriptor ParentIterator
		{
			get
			{
				return this._iterParent;
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060037CE RID: 14286 RVA: 0x0017EBF1 File Offset: 0x0017D7F1
		public bool HasLabelNext
		{
			get
			{
				return this._hasNext;
			}
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x0017EBF9 File Offset: 0x0017D7F9
		public Label GetLabelNext()
		{
			return this._lblNext;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x0017EC01 File Offset: 0x0017D801
		public void SetIterator(Label lblNext, StorageDescriptor storage)
		{
			this._lblNext = lblNext;
			this._hasNext = true;
			this._storage = storage;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0017EC18 File Offset: 0x0017D818
		public void SetIterator(IteratorDescriptor iterInfo)
		{
			if (iterInfo.HasLabelNext)
			{
				this._lblNext = iterInfo.GetLabelNext();
				this._hasNext = true;
			}
			this._storage = iterInfo.Storage;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0017EC41 File Offset: 0x0017D841
		public void LoopToEnd(Label lblOnEnd)
		{
			if (this._hasNext)
			{
				this._helper.BranchAndMark(this._lblNext, lblOnEnd);
				this._hasNext = false;
			}
			this._storage = StorageDescriptor.None();
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x0017EC6F File Offset: 0x0017D86F
		// (set) Token: 0x060037D4 RID: 14292 RVA: 0x0017EC77 File Offset: 0x0017D877
		public LocalBuilder LocalPosition
		{
			get
			{
				return this._locPos;
			}
			set
			{
				this._locPos = value;
			}
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x0017EC80 File Offset: 0x0017D880
		public void CacheCount()
		{
			this.PushValue();
			this._helper.CallCacheCount(this._storage.ItemStorageType);
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x0017ECA0 File Offset: 0x0017D8A0
		public void EnsureNoCache()
		{
			if (this._storage.IsCached)
			{
				if (!this.HasLabelNext)
				{
					this.EnsureStack();
					this._helper.LoadInteger(0);
					this._helper.CallCacheItem(this._storage.ItemStorageType);
					this._storage = StorageDescriptor.Stack(this._storage.ItemStorageType, false);
					return;
				}
				LocalBuilder locBldr = this._helper.DeclareLocal("$$$idx", typeof(int));
				this.EnsureNoStack("$$$cache");
				this._helper.LoadInteger(-1);
				this._helper.Emit(OpCodes.Stloc, locBldr);
				Label label = this._helper.DefineLabel();
				this._helper.MarkLabel(label);
				this._helper.Emit(OpCodes.Ldloc, locBldr);
				this._helper.LoadInteger(1);
				this._helper.Emit(OpCodes.Add);
				this._helper.Emit(OpCodes.Stloc, locBldr);
				this._helper.Emit(OpCodes.Ldloc, locBldr);
				this.CacheCount();
				this._helper.Emit(OpCodes.Bge, this.GetLabelNext());
				this.PushValue();
				this._helper.Emit(OpCodes.Ldloc, locBldr);
				this._helper.CallCacheItem(this._storage.ItemStorageType);
				this.SetIterator(label, StorageDescriptor.Stack(this._storage.ItemStorageType, false));
			}
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x0017EE10 File Offset: 0x0017DA10
		public void SetBranching(BranchingContext brctxt, Label lblBranch)
		{
			this._brctxt = brctxt;
			this._lblBranch = lblBranch;
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060037D8 RID: 14296 RVA: 0x0017EE20 File Offset: 0x0017DA20
		public bool IsBranching
		{
			get
			{
				return this._brctxt > BranchingContext.None;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060037D9 RID: 14297 RVA: 0x0017EE2B File Offset: 0x0017DA2B
		public Label LabelBranch
		{
			get
			{
				return this._lblBranch;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060037DA RID: 14298 RVA: 0x0017EE33 File Offset: 0x0017DA33
		public BranchingContext CurrentBranchingContext
		{
			get
			{
				return this._brctxt;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060037DB RID: 14299 RVA: 0x0017EE3B File Offset: 0x0017DA3B
		// (set) Token: 0x060037DC RID: 14300 RVA: 0x0017EE43 File Offset: 0x0017DA43
		public StorageDescriptor Storage
		{
			get
			{
				return this._storage;
			}
			set
			{
				this._storage = value;
			}
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x0017EE4C File Offset: 0x0017DA4C
		public void PushValue()
		{
			switch (this._storage.Location)
			{
			case ItemLocation.Stack:
				this._helper.Emit(OpCodes.Dup);
				return;
			case ItemLocation.Parameter:
				this._helper.LoadParameter(this._storage.ParameterLocation);
				return;
			case ItemLocation.Local:
				this._helper.Emit(OpCodes.Ldloc, this._storage.LocalLocation);
				return;
			case ItemLocation.Current:
				this._helper.Emit(OpCodes.Ldloca, this._storage.CurrentLocation);
				this._helper.Call(this._storage.CurrentLocation.LocalType.GetMethod("get_Current"));
				return;
			default:
				return;
			}
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x0017EF04 File Offset: 0x0017DB04
		public void EnsureStack()
		{
			switch (this._storage.Location)
			{
			case ItemLocation.Stack:
				return;
			case ItemLocation.Parameter:
			case ItemLocation.Local:
			case ItemLocation.Current:
				this.PushValue();
				break;
			case ItemLocation.Global:
				this._helper.LoadQueryRuntime();
				this._helper.Call(this._storage.GlobalLocation);
				break;
			}
			this._storage = this._storage.ToStack();
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x0017EF76 File Offset: 0x0017DB76
		public void EnsureNoStack(string locName)
		{
			if (this._storage.Location == ItemLocation.Stack)
			{
				this.EnsureLocal(locName);
			}
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x0017EF90 File Offset: 0x0017DB90
		public void EnsureLocal(string locName)
		{
			if (this._storage.Location != ItemLocation.Local)
			{
				if (this._storage.IsCached)
				{
					this.EnsureLocal(this._helper.DeclareLocal(locName, typeof(IList<>).MakeGenericType(new Type[]
					{
						this._storage.ItemStorageType
					})));
					return;
				}
				this.EnsureLocal(this._helper.DeclareLocal(locName, this._storage.ItemStorageType));
			}
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x0017F00B File Offset: 0x0017DC0B
		public void EnsureLocal(LocalBuilder bldr)
		{
			if (this._storage.LocalLocation != bldr)
			{
				this.EnsureStack();
				this._helper.Emit(OpCodes.Stloc, bldr);
				this._storage = this._storage.ToLocal(bldr);
			}
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x0017F044 File Offset: 0x0017DC44
		public void DiscardStack()
		{
			if (this._storage.Location == ItemLocation.Stack)
			{
				this._helper.Emit(OpCodes.Pop);
				this._storage = StorageDescriptor.None();
			}
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x0017F06F File Offset: 0x0017DC6F
		public void EnsureStackNoCache()
		{
			this.EnsureNoCache();
			this.EnsureStack();
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0017F07D File Offset: 0x0017DC7D
		public void EnsureNoStackNoCache(string locName)
		{
			this.EnsureNoCache();
			this.EnsureNoStack(locName);
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x0017F08C File Offset: 0x0017DC8C
		public void EnsureLocalNoCache(string locName)
		{
			this.EnsureNoCache();
			this.EnsureLocal(locName);
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x0017F09B File Offset: 0x0017DC9B
		public void EnsureLocalNoCache(LocalBuilder bldr)
		{
			this.EnsureNoCache();
			this.EnsureLocal(bldr);
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x0017F0AC File Offset: 0x0017DCAC
		public void EnsureItemStorageType(XmlQueryType xmlType, Type storageTypeDest)
		{
			if (!(this._storage.ItemStorageType == storageTypeDest))
			{
				if (this._storage.IsCached)
				{
					if (this._storage.ItemStorageType == typeof(XPathNavigator))
					{
						this.EnsureStack();
						this._helper.Call(XmlILMethods.NavsToItems);
						goto IL_14D;
					}
					if (storageTypeDest == typeof(XPathNavigator))
					{
						this.EnsureStack();
						this._helper.Call(XmlILMethods.ItemsToNavs);
						goto IL_14D;
					}
				}
				this.EnsureStackNoCache();
				if (this._storage.ItemStorageType == typeof(XPathItem))
				{
					if (storageTypeDest == typeof(XPathNavigator))
					{
						this._helper.Emit(OpCodes.Castclass, typeof(XPathNavigator));
					}
					else
					{
						this._helper.CallValueAs(storageTypeDest);
					}
				}
				else if (!(this._storage.ItemStorageType == typeof(XPathNavigator)))
				{
					this._helper.LoadInteger(this._helper.StaticData.DeclareXmlType(xmlType));
					this._helper.LoadQueryRuntime();
					this._helper.Call(XmlILMethods.StorageMethods[this._storage.ItemStorageType].ToAtomicValue);
				}
			}
			IL_14D:
			this._storage = this._storage.ToStorageType(storageTypeDest);
		}

		// Token: 0x04001F20 RID: 7968
		private GenerateHelper _helper;

		// Token: 0x04001F21 RID: 7969
		private IteratorDescriptor _iterParent;

		// Token: 0x04001F22 RID: 7970
		private Label _lblNext;

		// Token: 0x04001F23 RID: 7971
		private bool _hasNext;

		// Token: 0x04001F24 RID: 7972
		private LocalBuilder _locPos;

		// Token: 0x04001F25 RID: 7973
		private BranchingContext _brctxt;

		// Token: 0x04001F26 RID: 7974
		private Label _lblBranch;

		// Token: 0x04001F27 RID: 7975
		private StorageDescriptor _storage;
	}
}
