using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xaml;
using MS.Internal.Xaml.Parser;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E3 RID: 227
	internal class XamlParserContext : XamlContext
	{
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0003C964 File Offset: 0x0003B764
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x0003C96C File Offset: 0x0003B76C
		public bool AllowProtectedMembersOnRoot { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0003C975 File Offset: 0x0003B775
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0003C97D File Offset: 0x0003B77D
		public Func<string, string> XmlNamespaceResolver { get; set; }

		// Token: 0x06000A90 RID: 2704 RVA: 0x0003C988 File Offset: 0x0003B788
		public XamlParserContext(XamlSchemaContext schemaContext, Assembly localAssembly) : base(schemaContext)
		{
			this._stack = new XamlContextStack<XamlParserFrame>(() => new XamlParserFrame());
			this._prescopeNamespaces = new Dictionary<string, string>();
			this._localAssembly = localAssembly;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0003C9D8 File Offset: 0x0003B7D8
		public override void AddNamespacePrefix(string prefix, string xamlNS)
		{
			this._prescopeNamespaces.Add(prefix, xamlNS);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0003C9E8 File Offset: 0x0003B7E8
		public string FindNamespaceByPrefixInParseStack(string prefix)
		{
			string result;
			if (this._prescopeNamespaces != null && this._prescopeNamespaces.TryGetValue(prefix, out result))
			{
				return result;
			}
			XamlParserFrame xamlParserFrame = this._stack.CurrentFrame;
			while (xamlParserFrame.Depth > 0)
			{
				if (xamlParserFrame.TryGetNamespaceByPrefix(prefix, out result))
				{
					return result;
				}
				xamlParserFrame = (XamlParserFrame)xamlParserFrame.Previous;
			}
			return null;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0003CA40 File Offset: 0x0003B840
		public override string FindNamespaceByPrefix(string prefix)
		{
			if (this.XmlNamespaceResolver != null)
			{
				return this.XmlNamespaceResolver(prefix);
			}
			return this.FindNamespaceByPrefixInParseStack(prefix);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0003CA5E File Offset: 0x0003B85E
		public override IEnumerable<NamespaceDeclaration> GetNamespacePrefixes()
		{
			XamlParserFrame frame = this._stack.CurrentFrame;
			Dictionary<string, string> keys = new Dictionary<string, string>();
			while (frame.Depth > 0)
			{
				if (frame._namespaces != null)
				{
					foreach (NamespaceDeclaration namespaceDeclaration in frame.GetNamespacePrefixes())
					{
						if (!keys.ContainsKey(namespaceDeclaration.Prefix))
						{
							keys.Add(namespaceDeclaration.Prefix, null);
							yield return namespaceDeclaration;
						}
					}
					IEnumerator<NamespaceDeclaration> enumerator = null;
				}
				frame = (XamlParserFrame)frame.Previous;
			}
			if (this._prescopeNamespaces != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in this._prescopeNamespaces)
				{
					if (!keys.ContainsKey(keyValuePair.Key))
					{
						keys.Add(keyValuePair.Key, null);
						yield return new NamespaceDeclaration(keyValuePair.Value, keyValuePair.Key);
					}
				}
				Dictionary<string, string>.Enumerator enumerator2 = default(Dictionary<string, string>.Enumerator);
			}
			yield break;
			yield break;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0003CA70 File Offset: 0x0003B870
		internal override bool IsVisible(XamlMember member, XamlType rootObjectType)
		{
			if (member == null)
			{
				return false;
			}
			Type accessingType = null;
			if (this.AllowProtectedMembersOnRoot && rootObjectType != null)
			{
				accessingType = rootObjectType.UnderlyingType;
			}
			return member.IsWriteVisibleTo(this.LocalAssembly, accessingType) || ((member.IsReadOnly || (member.Type != null && member.Type.IsUsableAsReadOnly)) && member.IsReadVisibleTo(this.LocalAssembly, accessingType));
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0003CAE5 File Offset: 0x0003B8E5
		public void PushScope()
		{
			this._stack.PushScope();
			if (this._prescopeNamespaces.Count > 0)
			{
				this._stack.CurrentFrame.SetNamespaces(this._prescopeNamespaces);
				this._prescopeNamespaces = new Dictionary<string, string>();
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0003CB21 File Offset: 0x0003B921
		public void PopScope()
		{
			this._stack.PopScope();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0003CB2E File Offset: 0x0003B92E
		internal void InitBracketCharacterCacheForType(XamlType extensionType)
		{
			this.CurrentEscapeCharacterMapForMarkupExtension = base.SchemaContext.InitBracketCharacterCacheForType(extensionType);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0003CB44 File Offset: 0x0003B944
		internal void InitLongestConstructor(XamlType xamlType)
		{
			IEnumerable<ConstructorInfo> constructors = xamlType.GetConstructors();
			ParameterInfo[] currentLongestConstructorOfMarkupExtension = null;
			int num = 0;
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (parameters.Length >= num)
				{
					num = parameters.Length;
					currentLongestConstructorOfMarkupExtension = parameters;
				}
			}
			this.CurrentLongestConstructorOfMarkupExtension = currentLongestConstructorOfMarkupExtension;
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0003CBA8 File Offset: 0x0003B9A8
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0003CBBA File Offset: 0x0003B9BA
		public XamlType CurrentType
		{
			get
			{
				return this._stack.CurrentFrame.XamlType;
			}
			set
			{
				this._stack.CurrentFrame.XamlType = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0003CBCD File Offset: 0x0003B9CD
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0003CBDF File Offset: 0x0003B9DF
		internal BracketModeParseParameters CurrentBracketModeParseParameters
		{
			get
			{
				return this._stack.CurrentFrame.BracketModeParseParameters;
			}
			set
			{
				this._stack.CurrentFrame.BracketModeParseParameters = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0003CBF2 File Offset: 0x0003B9F2
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0003CC04 File Offset: 0x0003BA04
		internal ParameterInfo[] CurrentLongestConstructorOfMarkupExtension
		{
			get
			{
				return this._stack.CurrentFrame.LongestConstructorOfCurrentMarkupExtensionType;
			}
			set
			{
				this._stack.CurrentFrame.LongestConstructorOfCurrentMarkupExtensionType = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0003CC17 File Offset: 0x0003BA17
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0003CC29 File Offset: 0x0003BA29
		internal Dictionary<string, SpecialBracketCharacters> CurrentEscapeCharacterMapForMarkupExtension
		{
			get
			{
				return this._stack.CurrentFrame.EscapeCharacterMapForMarkupExtension;
			}
			set
			{
				this._stack.CurrentFrame.EscapeCharacterMapForMarkupExtension = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0003CC3C File Offset: 0x0003BA3C
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0003CC4E File Offset: 0x0003BA4E
		public string CurrentTypeNamespace
		{
			get
			{
				return this._stack.CurrentFrame.TypeNamespace;
			}
			set
			{
				this._stack.CurrentFrame.TypeNamespace = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0003CC61 File Offset: 0x0003BA61
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x0003CC73 File Offset: 0x0003BA73
		public bool CurrentInContainerDirective
		{
			get
			{
				return this._stack.CurrentFrame.InContainerDirective;
			}
			set
			{
				this._stack.CurrentFrame.InContainerDirective = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0003CC86 File Offset: 0x0003BA86
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0003CC98 File Offset: 0x0003BA98
		public XamlMember CurrentMember
		{
			get
			{
				return this._stack.CurrentFrame.Member;
			}
			set
			{
				this._stack.CurrentFrame.Member = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0003CCAB File Offset: 0x0003BAAB
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x0003CCBD File Offset: 0x0003BABD
		public int CurrentArgCount
		{
			get
			{
				return this._stack.CurrentFrame.CtorArgCount;
			}
			set
			{
				this._stack.CurrentFrame.CtorArgCount = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0003CCD0 File Offset: 0x0003BAD0
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0003CCE2 File Offset: 0x0003BAE2
		public bool CurrentForcedToUseConstructor
		{
			get
			{
				return this._stack.CurrentFrame.ForcedToUseConstructor;
			}
			set
			{
				this._stack.CurrentFrame.ForcedToUseConstructor = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x0003CCF5 File Offset: 0x0003BAF5
		public bool CurrentInItemsProperty
		{
			get
			{
				return this._stack.CurrentFrame.Member == XamlLanguage.Items;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x0003CD11 File Offset: 0x0003BB11
		public bool CurrentInInitProperty
		{
			get
			{
				return this._stack.CurrentFrame.Member == XamlLanguage.Initialization;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x0003CD2D File Offset: 0x0003BB2D
		public bool CurrentInUnknownContent
		{
			get
			{
				return this._stack.CurrentFrame.Member == XamlLanguage.UnknownContent;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0003CD49 File Offset: 0x0003BB49
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x0003CD5B File Offset: 0x0003BB5B
		public bool CurrentInImplicitArray
		{
			get
			{
				return this._stack.CurrentFrame.InImplicitArray;
			}
			set
			{
				this._stack.CurrentFrame.InImplicitArray = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x0003CD6E File Offset: 0x0003BB6E
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x0003CD80 File Offset: 0x0003BB80
		public bool CurrentInCollectionFromMember
		{
			get
			{
				return this._stack.CurrentFrame.InCollectionFromMember;
			}
			set
			{
				this._stack.CurrentFrame.InCollectionFromMember = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0003CD93 File Offset: 0x0003BB93
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0003CDA5 File Offset: 0x0003BBA5
		public XamlType CurrentPreviousChildType
		{
			get
			{
				return this._stack.CurrentFrame.PreviousChildType;
			}
			set
			{
				this._stack.CurrentFrame.PreviousChildType = value;
			}
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0003CDB8 File Offset: 0x0003BBB8
		public bool CurrentMemberIsWriteVisible()
		{
			Type accessingType = null;
			if (this.AllowProtectedMembersOnRoot && this._stack.Depth == 1)
			{
				accessingType = this.CurrentType.UnderlyingType;
			}
			return this.CurrentMember.IsWriteVisibleTo(this.LocalAssembly, accessingType);
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0003CDFB File Offset: 0x0003BBFB
		public bool CurrentTypeIsRoot
		{
			get
			{
				return this._stack.CurrentFrame.XamlType != null && this._stack.Depth == 1;
			}
		}

		// Token: 0x040004DF RID: 1247
		private XamlContextStack<XamlParserFrame> _stack;

		// Token: 0x040004E0 RID: 1248
		private Dictionary<string, string> _prescopeNamespaces;
	}
}
