using System;
using System.Collections.Generic;
using System.Windows.Markup;
using System.Xaml;
using MS.Internal.Xaml.Runtime;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000DE RID: 222
	internal class NameFixupToken : IAddLineInfo
	{
		// Token: 0x060009D1 RID: 2513 RVA: 0x0003B15C File Offset: 0x00039F5C
		public NameFixupToken()
		{
			this._names = new List<string>();
			this._nameScopeDictionaryList = new List<INameScopeDictionary>();
			this.Target = new FixupTarget();
			this.Target.TemporaryCollectionIndex = -1;
			this.Target.InstanceIsOnTheStack = true;
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0003B1A8 File Offset: 0x00039FA8
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0003B1B0 File Offset: 0x00039FB0
		public bool CanAssignDirectly { get; set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0003B1B9 File Offset: 0x00039FB9
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0003B1C1 File Offset: 0x00039FC1
		public FixupType FixupType { get; set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0003B1CA File Offset: 0x00039FCA
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0003B1D2 File Offset: 0x00039FD2
		public int LineNumber { get; set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0003B1DB File Offset: 0x00039FDB
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0003B1E3 File Offset: 0x00039FE3
		public int LinePosition { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0003B1EC File Offset: 0x00039FEC
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0003B1F4 File Offset: 0x00039FF4
		public FixupTarget Target { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0003B1FD File Offset: 0x00039FFD
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0003B205 File Offset: 0x0003A005
		public XamlRuntime Runtime
		{
			get
			{
				return this._runtime;
			}
			set
			{
				this._runtime = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0003B20E File Offset: 0x0003A00E
		public ObjectWriterContext TargetContext
		{
			get
			{
				if (this._targetContext == null)
				{
					this._targetContext = new ObjectWriterContext(this.SavedContext, null, null, this.Runtime);
				}
				return this._targetContext;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0003B237 File Offset: 0x0003A037
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0003B23F File Offset: 0x0003A03F
		public XamlSavedContext SavedContext { get; set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0003B248 File Offset: 0x0003A048
		public List<INameScopeDictionary> NameScopeDictionaryList
		{
			get
			{
				return this._nameScopeDictionaryList;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0003B250 File Offset: 0x0003A050
		public List<string> NeededNames
		{
			get
			{
				return this._names;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0003B258 File Offset: 0x0003A058
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0003B260 File Offset: 0x0003A060
		public object ReferencedObject { get; set; }

		// Token: 0x060009E5 RID: 2533 RVA: 0x0003B26C File Offset: 0x0003A06C
		internal object ResolveName(string name)
		{
			object obj = null;
			if (this.CanAssignDirectly)
			{
				using (List<INameScopeDictionary>.Enumerator enumerator = this.NameScopeDictionaryList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						INameScopeDictionary nameScopeDictionary = enumerator.Current;
						obj = nameScopeDictionary.FindName(name);
						if (obj != null)
						{
							break;
						}
					}
					return obj;
				}
			}
			this.TargetContext.IsInitializedCallback = null;
			bool flag;
			obj = this.TargetContext.ResolveName(name, out flag);
			return obj;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0003B2EC File Offset: 0x0003A0EC
		XamlException IAddLineInfo.WithLineInfo(XamlException ex)
		{
			if (this.LineNumber > 0)
			{
				ex.SetLineInfo(this.LineNumber, this.LinePosition);
			}
			return ex;
		}

		// Token: 0x040004B8 RID: 1208
		private List<string> _names;

		// Token: 0x040004B9 RID: 1209
		private List<INameScopeDictionary> _nameScopeDictionaryList;

		// Token: 0x040004BF RID: 1215
		private XamlRuntime _runtime;

		// Token: 0x040004C0 RID: 1216
		private ObjectWriterContext _targetContext;
	}
}
