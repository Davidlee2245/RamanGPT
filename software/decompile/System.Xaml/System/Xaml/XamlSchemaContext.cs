using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x0200004A RID: 74
	public class XamlSchemaContext
	{
		// Token: 0x060002FB RID: 763 RVA: 0x000235C1 File Offset: 0x000223C1
		public XamlSchemaContext() : this(null, null)
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000235CB File Offset: 0x000223CB
		public XamlSchemaContext(XamlSchemaContextSettings settings) : this(null, settings)
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000235D5 File Offset: 0x000223D5
		public XamlSchemaContext(IEnumerable<Assembly> referenceAssemblies) : this(referenceAssemblies, null)
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000235E0 File Offset: 0x000223E0
		public XamlSchemaContext(IEnumerable<Assembly> referenceAssemblies, XamlSchemaContextSettings settings)
		{
			if (referenceAssemblies != null)
			{
				List<Assembly> list = new List<Assembly>(referenceAssemblies);
				this._referenceAssemblies = new ReadOnlyCollection<Assembly>(list);
			}
			this._settings = ((settings != null) ? new XamlSchemaContextSettings(settings) : new XamlSchemaContextSettings());
			this._syncExaminingAssemblies = new object();
			this.InitializeAssemblyLoadHook();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00023630 File Offset: 0x00022430
		~XamlSchemaContext()
		{
			try
			{
				if (this._assemblyLoadHandler != null && !Environment.HasShutdownStarted)
				{
					this._assemblyLoadHandler.Unhook();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00023680 File Offset: 0x00022480
		public virtual ICollection<XamlType> GetAllXamlTypes(string xamlNamespace)
		{
			this.UpdateXmlNsInfo();
			return this.GetXamlNamespace(xamlNamespace).GetAllXamlTypes();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00023694 File Offset: 0x00022494
		public virtual IEnumerable<string> GetAllXamlNamespaces()
		{
			this.UpdateXmlNsInfo();
			IList<string> list = this._nonClrNamespaces;
			if (list == null)
			{
				object syncExaminingAssemblies = this._syncExaminingAssemblies;
				lock (syncExaminingAssemblies)
				{
					list = new List<string>();
					foreach (KeyValuePair<string, XamlNamespace> keyValuePair in this.NamespaceByUriList)
					{
						if (keyValuePair.Value.IsResolved && !keyValuePair.Value.IsClrNamespace)
						{
							list.Add(keyValuePair.Key);
						}
					}
					list = new ReadOnlyCollection<string>(list);
					this._nonClrNamespaces = list;
				}
			}
			return list;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00023758 File Offset: 0x00022558
		public virtual string GetPreferredPrefix(string xmlns)
		{
			if (xmlns == null)
			{
				throw new ArgumentNullException("xmlns");
			}
			this.UpdateXmlNsInfo();
			if (this._preferredPrefixes == null)
			{
				this.InitializePreferredPrefixes();
			}
			string text;
			if (!this._preferredPrefixes.TryGetValue(xmlns, out text))
			{
				string clrNs;
				string assemblyName;
				if (XamlLanguage.XamlNamespaces.Contains(xmlns))
				{
					text = "x";
				}
				else if (ClrNamespaceUriParser.TryParseUri(xmlns, out clrNs, out assemblyName))
				{
					text = this.GetPrefixForClrNs(clrNs, assemblyName);
				}
				else
				{
					text = "p";
				}
				text = XamlSchemaContext.TryAdd<string, string>(this._preferredPrefixes, xmlns, text);
			}
			return text;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000237D8 File Offset: 0x000225D8
		private string GetPrefixForClrNs(string clrNs, string assemblyName)
		{
			if (string.IsNullOrEmpty(assemblyName))
			{
				return "local";
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in clrNs.Split('.', StringSplitOptions.None))
			{
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(char.ToLower(text[0], TypeConverterHelper.InvariantEnglishUS));
				}
			}
			if (stringBuilder.Length <= 0)
			{
				return "local";
			}
			string text2 = stringBuilder.ToString();
			if (KS.Eq(text2, "x"))
			{
				return "p";
			}
			if (KS.Eq(text2, "xml"))
			{
				return "p";
			}
			return text2;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00023878 File Offset: 0x00022678
		private void InitializePreferredPrefixes()
		{
			object syncExaminingAssemblies = this._syncExaminingAssemblies;
			lock (syncExaminingAssemblies)
			{
				ConcurrentDictionary<string, string> concurrentDictionary = XamlSchemaContext.CreateDictionary<string, string>();
				foreach (XmlNsInfo newNamespaces in this.EnumerateXmlnsInfos())
				{
					this.UpdatePreferredPrefixes(newNamespaces, concurrentDictionary);
				}
				this._preferredPrefixes = concurrentDictionary;
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00023900 File Offset: 0x00022700
		private void UpdatePreferredPrefixes(XmlNsInfo newNamespaces, ConcurrentDictionary<string, string> prefixDict)
		{
			foreach (KeyValuePair<string, string> keyValuePair in newNamespaces.Prefixes)
			{
				string text = keyValuePair.Value;
				string text2;
				if (!prefixDict.TryGetValue(keyValuePair.Key, out text2))
				{
					text2 = XamlSchemaContext.TryAdd<string, string>(prefixDict, keyValuePair.Key, text);
				}
				while (text2 != text)
				{
					text = XmlNsInfo.GetPreferredPrefix(text2, text);
					if (!KS.Eq(text, text2))
					{
						text2 = XamlSchemaContext.TryUpdate<string, string>(prefixDict, keyValuePair.Key, text, text2);
					}
				}
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000239A0 File Offset: 0x000227A0
		public virtual XamlDirective GetXamlDirective(string xamlNamespace, string name)
		{
			if (xamlNamespace == null)
			{
				throw new ArgumentNullException("xamlNamespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (XamlLanguage.XamlNamespaces.Contains(xamlNamespace))
			{
				return XamlLanguage.LookupXamlDirective(name);
			}
			if (XamlLanguage.XmlNamespaces.Contains(xamlNamespace))
			{
				return XamlLanguage.LookupXmlDirective(name);
			}
			return null;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000239F4 File Offset: 0x000227F4
		public XamlType GetXamlType(XamlTypeName xamlTypeName)
		{
			if (xamlTypeName == null)
			{
				throw new ArgumentNullException("xamlTypeName");
			}
			if (xamlTypeName.Name == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"xamlTypeName.Name"
				}), "xamlTypeName");
			}
			if (xamlTypeName.Namespace == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"xamlTypeName.Namespace"
				}), "xamlTypeName");
			}
			XamlType[] array = null;
			if (xamlTypeName.HasTypeArgs)
			{
				array = new XamlType[xamlTypeName.TypeArguments.Count];
				for (int i = 0; i < xamlTypeName.TypeArguments.Count; i++)
				{
					if (xamlTypeName.TypeArguments[i] == null)
					{
						throw new ArgumentException(SR.Get("CollectionCannotContainNulls", new object[]
						{
							"xamlTypeName.TypeArguments"
						}));
					}
					array[i] = this.GetXamlType(xamlTypeName.TypeArguments[i]);
					if (array[i] == null)
					{
						return null;
					}
				}
			}
			return this.GetXamlType(xamlTypeName.Namespace, xamlTypeName.Name, array);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00023AF8 File Offset: 0x000228F8
		protected internal virtual XamlType GetXamlType(string xamlNamespace, string name, params XamlType[] typeArguments)
		{
			if (xamlNamespace == null)
			{
				throw new ArgumentNullException("xamlNamespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (typeArguments != null)
			{
				foreach (XamlType xamlType in typeArguments)
				{
					if (xamlType == null)
					{
						throw new ArgumentException(SR.Get("CollectionCannotContainNulls", new object[]
						{
							"typeArguments"
						}));
					}
					if (xamlType.UnderlyingType == null)
					{
						return null;
					}
				}
			}
			XamlType xamlType2;
			if (typeArguments == null || typeArguments.Length == 0)
			{
				xamlType2 = XamlLanguage.LookupXamlType(xamlNamespace, name);
				if (xamlType2 != null)
				{
					if (this.FullyQualifyAssemblyNamesInClrNamespaces)
					{
						xamlType2 = this.GetXamlType(xamlType2.UnderlyingType);
					}
					return xamlType2;
				}
			}
			XamlNamespace xamlNamespace2 = this.GetXamlNamespace(xamlNamespace);
			int revisionNumber = xamlNamespace2.RevisionNumber;
			xamlType2 = xamlNamespace2.GetXamlType(name, typeArguments);
			if (xamlType2 == null && !xamlNamespace2.IsClrNamespace)
			{
				this.UpdateXmlNsInfo();
				if (xamlNamespace2.RevisionNumber > revisionNumber)
				{
					xamlType2 = xamlNamespace2.GetXamlType(name, typeArguments);
				}
			}
			return xamlType2;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00023BEA File Offset: 0x000229EA
		private ConcurrentDictionary<string, string> XmlNsCompatDict
		{
			get
			{
				if (this._xmlNsCompatDict == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<string, string>>(ref this._xmlNsCompatDict, XamlSchemaContext.CreateDictionary<string, string>(), null);
				}
				return this._xmlNsCompatDict;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00023C0C File Offset: 0x00022A0C
		public virtual bool TryGetCompatibleXamlNamespace(string xamlNamespace, out string compatibleNamespace)
		{
			if (xamlNamespace == null)
			{
				throw new ArgumentNullException("xamlNamespace");
			}
			if (this.XmlNsCompatDict.TryGetValue(xamlNamespace, out compatibleNamespace))
			{
				return true;
			}
			this.UpdateXmlNsInfo();
			compatibleNamespace = this.GetCompatibleNamespace(xamlNamespace);
			if (compatibleNamespace == null)
			{
				compatibleNamespace = xamlNamespace;
			}
			if (this.GetXamlNamespace(compatibleNamespace).IsResolved)
			{
				compatibleNamespace = XamlSchemaContext.TryAdd<string, string>(this.XmlNsCompatDict, xamlNamespace, compatibleNamespace);
				return true;
			}
			compatibleNamespace = null;
			return false;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00023C74 File Offset: 0x00022A74
		private string GetCompatibleNamespace(string oldNs)
		{
			string text = null;
			Assembly assembly = null;
			object syncExaminingAssemblies = this._syncExaminingAssemblies;
			lock (syncExaminingAssemblies)
			{
				foreach (XmlNsInfo xmlNsInfo in this.EnumerateXmlnsInfos())
				{
					Assembly assembly2 = xmlNsInfo.Assembly;
					if (!(assembly2 == null))
					{
						IDictionary<string, string> dictionary = null;
						if (this.ReferenceAssemblies == null)
						{
							try
							{
								dictionary = xmlNsInfo.OldToNewNs;
								goto IL_6D;
							}
							catch (Exception ex)
							{
								if (CriticalExceptions.IsCriticalException(ex))
								{
									throw;
								}
								continue;
							}
							goto IL_64;
						}
						goto IL_64;
						IL_6D:
						string text2;
						if (!dictionary.TryGetValue(oldNs, out text2))
						{
							continue;
						}
						if (text != null && text != text2)
						{
							throw new XamlSchemaException(SR.Get("DuplicateXmlnsCompatAcrossAssemblies", new object[]
							{
								assembly.FullName,
								assembly2.FullName,
								oldNs
							}));
						}
						text = text2;
						assembly = assembly2;
						continue;
						IL_64:
						dictionary = xmlNsInfo.OldToNewNs;
						goto IL_6D;
					}
				}
			}
			return text;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00023D88 File Offset: 0x00022B88
		private ConcurrentDictionary<XamlType, Dictionary<string, SpecialBracketCharacters>> MasterBracketCharacterCache
		{
			get
			{
				if (this._masterBracketCharacterCache == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<XamlType, Dictionary<string, SpecialBracketCharacters>>>(ref this._masterBracketCharacterCache, XamlSchemaContext.CreateDictionary<XamlType, Dictionary<string, SpecialBracketCharacters>>(), null);
				}
				return this._masterBracketCharacterCache;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00023DAA File Offset: 0x00022BAA
		private ConcurrentDictionary<Type, XamlType> MasterTypeList
		{
			get
			{
				if (this._masterTypeList == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<Type, XamlType>>(ref this._masterTypeList, XamlSchemaContext.CreateDictionary<Type, XamlType>(ReferenceEqualityComparer.Instance), null);
				}
				return this._masterTypeList;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00023DD1 File Offset: 0x00022BD1
		private ConcurrentDictionary<ReferenceEqualityTuple<Type, XamlType, Type>, object> MasterValueConverterList
		{
			get
			{
				if (this._masterValueConverterList == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<ReferenceEqualityTuple<Type, XamlType, Type>, object>>(ref this._masterValueConverterList, XamlSchemaContext.CreateDictionary<ReferenceEqualityTuple<Type, XamlType, Type>, object>(), null);
				}
				return this._masterValueConverterList;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00023DF3 File Offset: 0x00022BF3
		private ConcurrentDictionary<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember> MasterMemberList
		{
			get
			{
				if (this._masterMemberList == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>>(ref this._masterMemberList, XamlSchemaContext.CreateDictionary<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>(), null);
				}
				return this._masterMemberList;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00023E15 File Offset: 0x00022C15
		public virtual XamlType GetXamlType(Type type)
		{
			return this.GetXamlType(type, XamlLanguage.TypeAlias(type));
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00023E24 File Offset: 0x00022C24
		internal XamlType GetXamlType(Type type, string alias)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			XamlType xamlType = null;
			if (!this.MasterTypeList.TryGetValue(type, out xamlType))
			{
				xamlType = new XamlType(alias, type, this, null, null);
				xamlType = XamlSchemaContext.TryAdd<Type, XamlType>(this.MasterTypeList, type, xamlType);
			}
			return xamlType;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00023E74 File Offset: 0x00022C74
		internal Dictionary<string, SpecialBracketCharacters> InitBracketCharacterCacheForType(XamlType type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Dictionary<string, SpecialBracketCharacters> dictionary = null;
			if (type.IsMarkupExtension && !this.MasterBracketCharacterCache.TryGetValue(type, out dictionary))
			{
				dictionary = this.BuildBracketCharacterCacheForType(type);
				dictionary = XamlSchemaContext.TryAdd<XamlType, Dictionary<string, SpecialBracketCharacters>>(this.MasterBracketCharacterCache, type, dictionary);
			}
			return dictionary;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00023EC8 File Offset: 0x00022CC8
		private Dictionary<string, SpecialBracketCharacters> BuildBracketCharacterCacheForType(XamlType type)
		{
			Dictionary<string, SpecialBracketCharacters> dictionary = new Dictionary<string, SpecialBracketCharacters>(StringComparer.OrdinalIgnoreCase);
			foreach (XamlMember xamlMember in type.GetAllMembers())
			{
				string constructorArgument = xamlMember.ConstructorArgument;
				string name = xamlMember.Name;
				IReadOnlyDictionary<char, char> markupExtensionBracketCharacters = xamlMember.MarkupExtensionBracketCharacters;
				SpecialBracketCharacters specialBracketCharacters = (markupExtensionBracketCharacters != null && markupExtensionBracketCharacters.Count > 0) ? new SpecialBracketCharacters(markupExtensionBracketCharacters) : null;
				if (specialBracketCharacters != null)
				{
					specialBracketCharacters.EndInit();
					dictionary.Add(name, specialBracketCharacters);
					if (!string.IsNullOrEmpty(constructorArgument))
					{
						dictionary.Add(constructorArgument, specialBracketCharacters);
					}
				}
			}
			if (dictionary.Count <= 0)
			{
				return null;
			}
			return dictionary;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00023F78 File Offset: 0x00022D78
		protected internal XamlValueConverter<TConverterBase> GetValueConverter<TConverterBase>(Type converterType, XamlType targetType) where TConverterBase : class
		{
			ReferenceEqualityTuple<Type, XamlType, Type> key = new ReferenceEqualityTuple<Type, XamlType, Type>(converterType, targetType, typeof(TConverterBase));
			object obj;
			if (!this.MasterValueConverterList.TryGetValue(key, out obj))
			{
				obj = new XamlValueConverter<TConverterBase>(converterType, targetType);
				obj = XamlSchemaContext.TryAdd<ReferenceEqualityTuple<Type, XamlType, Type>, object>(this.MasterValueConverterList, key, obj);
			}
			return (XamlValueConverter<TConverterBase>)obj;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00023FC4 File Offset: 0x00022DC4
		internal virtual XamlMember GetProperty(PropertyInfo pi)
		{
			ReferenceEqualityTuple<MemberInfo, MemberInfo> key = new ReferenceEqualityTuple<MemberInfo, MemberInfo>(pi, null);
			XamlMember xamlMember;
			if (!this.MasterMemberList.TryGetValue(key, out xamlMember))
			{
				xamlMember = new XamlMember(pi, this);
				xamlMember = XamlSchemaContext.TryAdd<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>(this.MasterMemberList, key, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00024000 File Offset: 0x00022E00
		internal virtual XamlMember GetEvent(EventInfo ei)
		{
			ReferenceEqualityTuple<MemberInfo, MemberInfo> key = new ReferenceEqualityTuple<MemberInfo, MemberInfo>(ei, null);
			XamlMember xamlMember;
			if (!this.MasterMemberList.TryGetValue(key, out xamlMember))
			{
				xamlMember = new XamlMember(ei, this);
				xamlMember = XamlSchemaContext.TryAdd<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>(this.MasterMemberList, key, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0002403C File Offset: 0x00022E3C
		internal virtual XamlMember GetAttachableProperty(string name, MethodInfo getter, MethodInfo setter)
		{
			ReferenceEqualityTuple<MemberInfo, MemberInfo> key = new ReferenceEqualityTuple<MemberInfo, MemberInfo>(getter, setter);
			XamlMember xamlMember;
			if (!this.MasterMemberList.TryGetValue(key, out xamlMember))
			{
				xamlMember = new XamlMember(name, getter, setter, this);
				xamlMember = XamlSchemaContext.TryAdd<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>(this.MasterMemberList, key, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0002407C File Offset: 0x00022E7C
		internal virtual XamlMember GetAttachableEvent(string name, MethodInfo adder)
		{
			ReferenceEqualityTuple<MemberInfo, MemberInfo> key = new ReferenceEqualityTuple<MemberInfo, MemberInfo>(adder, null);
			XamlMember xamlMember;
			if (!this.MasterMemberList.TryGetValue(key, out xamlMember))
			{
				xamlMember = new XamlMember(name, adder, this);
				xamlMember = XamlSchemaContext.TryAdd<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember>(this.MasterMemberList, key, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000319 RID: 793 RVA: 0x000240B9 File Offset: 0x00022EB9
		public bool SupportMarkupExtensionsWithDuplicateArity
		{
			get
			{
				return this._settings.SupportMarkupExtensionsWithDuplicateArity;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600031A RID: 794 RVA: 0x000240C6 File Offset: 0x00022EC6
		public bool FullyQualifyAssemblyNamesInClrNamespaces
		{
			get
			{
				return this._settings.FullyQualifyAssemblyNamesInClrNamespaces;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600031B RID: 795 RVA: 0x000240D3 File Offset: 0x00022ED3
		public IList<Assembly> ReferenceAssemblies
		{
			get
			{
				return this._referenceAssemblies;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600031C RID: 796 RVA: 0x000240DB File Offset: 0x00022EDB
		private ConcurrentDictionary<Assembly, XmlNsInfo> XmlnsInfo
		{
			get
			{
				if (this._xmlnsInfo == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<Assembly, XmlNsInfo>>(ref this._xmlnsInfo, XamlSchemaContext.CreateDictionary<Assembly, XmlNsInfo>(ReferenceEqualityComparer.Instance), null);
				}
				return this._xmlnsInfo;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00024102 File Offset: 0x00022F02
		private ConcurrentDictionary<WeakRefKey, XmlNsInfo> XmlnsInfoForDynamicAssemblies
		{
			get
			{
				if (this._xmlnsInfoForDynamicAssemblies == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<WeakRefKey, XmlNsInfo>>(ref this._xmlnsInfoForDynamicAssemblies, XamlSchemaContext.CreateDictionary<WeakRefKey, XmlNsInfo>(), null);
				}
				return this._xmlnsInfoForDynamicAssemblies;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00024124 File Offset: 0x00022F24
		private ConcurrentDictionary<string, XamlNamespace> NamespaceByUriList
		{
			get
			{
				if (this._namespaceByUriList == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<string, XamlNamespace>>(ref this._namespaceByUriList, XamlSchemaContext.CreateDictionary<string, XamlNamespace>(), null);
				}
				return this._namespaceByUriList;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00024146 File Offset: 0x00022F46
		private ConcurrentDictionary<Assembly, XmlNsInfo> XmlnsInfoForUnreferencedAssemblies
		{
			get
			{
				if (this._xmlnsInfoForUnreferencedAssemblies == null)
				{
					Interlocked.CompareExchange<ConcurrentDictionary<Assembly, XmlNsInfo>>(ref this._xmlnsInfoForUnreferencedAssemblies, XamlSchemaContext.CreateDictionary<Assembly, XmlNsInfo>(ReferenceEqualityComparer.Instance), null);
				}
				return this._xmlnsInfoForUnreferencedAssemblies;
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00024170 File Offset: 0x00022F70
		internal bool AreInternalsVisibleTo(Assembly fromAssembly, Assembly toAssembly)
		{
			if (fromAssembly.Equals(toAssembly))
			{
				return true;
			}
			ICollection<AssemblyName> internalsVisibleTo = this.GetXmlNsInfo(fromAssembly).InternalsVisibleTo;
			if (internalsVisibleTo.Count == 0)
			{
				return false;
			}
			AssemblyName assemblyName = new AssemblyName(toAssembly.FullName);
			foreach (AssemblyName assemblyName2 in internalsVisibleTo)
			{
				if (assemblyName2.Name == assemblyName.Name)
				{
					byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
					if (publicKeyToken == null)
					{
						return true;
					}
					byte[] publicKeyToken2 = assemblyName.GetPublicKeyToken();
					return SafeSecurityHelper.IsSameKeyToken(publicKeyToken, publicKeyToken2);
				}
			}
			return false;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0002421C File Offset: 0x0002301C
		private static void CleanupCollectedAssemblies(object schemaContextWeakRef)
		{
			XamlSchemaContext xamlSchemaContext = ((WeakReference)schemaContextWeakRef).Target as XamlSchemaContext;
			if (xamlSchemaContext != null)
			{
				xamlSchemaContext.CleanupCollectedAssemblies();
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00024244 File Offset: 0x00023044
		private void CleanupCollectedAssemblies()
		{
			bool flag = false;
			object obj = this._syncAccessingUnexaminedAssemblies;
			lock (obj)
			{
				this._isGCCallbackPending = false;
				if (this._unexaminedAssemblies is XamlSchemaContext.WeakReferenceList<Assembly>)
				{
					for (int i = this._unexaminedAssemblies.Count - 1; i >= 0; i--)
					{
						Assembly assembly = this._unexaminedAssemblies[i];
						if (assembly == null)
						{
							this._unexaminedAssemblies.RemoveAt(i);
						}
						else if (assembly.IsDynamic)
						{
							flag = true;
						}
					}
				}
			}
			obj = this._syncExaminingAssemblies;
			lock (obj)
			{
				if (this._xmlnsInfoForDynamicAssemblies != null)
				{
					foreach (WeakRefKey weakRefKey in this._xmlnsInfoForDynamicAssemblies.Keys)
					{
						if (weakRefKey.IsAlive)
						{
							flag = true;
						}
						else
						{
							XmlNsInfo xmlNsInfo;
							this._xmlnsInfoForDynamicAssemblies.TryRemove(weakRefKey, out xmlNsInfo);
						}
					}
				}
			}
			if (flag)
			{
				this.RegisterAssemblyCleanup();
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00024374 File Offset: 0x00023174
		private void RegisterAssemblyCleanup()
		{
			object syncAccessingUnexaminedAssemblies = this._syncAccessingUnexaminedAssemblies;
			lock (syncAccessingUnexaminedAssemblies)
			{
				if (!this._isGCCallbackPending)
				{
					GCNotificationToken.RegisterCallback(new WaitCallback(XamlSchemaContext.CleanupCollectedAssemblies), new WeakReference(this));
					this._isGCCallbackPending = true;
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000243D4 File Offset: 0x000231D4
		private IEnumerable<XmlNsInfo> EnumerateXmlnsInfos()
		{
			if (this._xmlnsInfoForDynamicAssemblies == null)
			{
				return this.XmlnsInfo.Values;
			}
			return this.EnumerateStaticAndDynamicXmlnsInfos();
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000243F0 File Offset: 0x000231F0
		private IEnumerable<XmlNsInfo> EnumerateStaticAndDynamicXmlnsInfos()
		{
			foreach (XmlNsInfo xmlNsInfo in this.XmlnsInfo.Values)
			{
				yield return xmlNsInfo;
			}
			IEnumerator<XmlNsInfo> enumerator = null;
			foreach (XmlNsInfo xmlNsInfo2 in this.XmlnsInfoForDynamicAssemblies.Values)
			{
				yield return xmlNsInfo2;
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00024400 File Offset: 0x00023200
		internal string GetRootNamespace(Assembly asm)
		{
			return this.GetXmlNsInfo(asm).RootNamespace;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00024410 File Offset: 0x00023210
		internal ReadOnlyCollection<string> GetXamlNamespaces(XamlType type)
		{
			Type underlyingType = type.UnderlyingType;
			if (underlyingType == null || underlyingType.Assembly == null)
			{
				return null;
			}
			if (XamlLanguage.AllTypes.Contains(type))
			{
				IList<string> xmlNsMappings = this.GetXmlNsMappings(underlyingType.Assembly, underlyingType.Namespace);
				List<string> list = new List<string>();
				list.AddRange(XamlLanguage.XamlNamespaces);
				list.AddRange(xmlNsMappings);
				return list.AsReadOnly();
			}
			return this.GetXmlNsMappings(underlyingType.Assembly, underlyingType.Namespace);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0002448C File Offset: 0x0002328C
		private XamlNamespace GetXamlNamespace(string xmlns)
		{
			XamlNamespace xamlNamespace = null;
			if (this.NamespaceByUriList.TryGetValue(xmlns, out xamlNamespace))
			{
				return xamlNamespace;
			}
			string clrNs;
			string assemblyName;
			if (ClrNamespaceUriParser.TryParseUri(xmlns, out clrNs, out assemblyName))
			{
				xamlNamespace = new XamlNamespace(this, clrNs, assemblyName);
			}
			else
			{
				xamlNamespace = new XamlNamespace(this);
			}
			xamlNamespace = XamlSchemaContext.TryAdd<string, XamlNamespace>(this.NamespaceByUriList, xmlns, xamlNamespace);
			return xamlNamespace;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000244DC File Offset: 0x000232DC
		private XmlNsInfo GetXmlNsInfo(Assembly assembly)
		{
			XmlNsInfo xmlNsInfo;
			if (this.XmlnsInfo.TryGetValue(assembly, out xmlNsInfo) || (this._xmlnsInfoForDynamicAssemblies != null && assembly.IsDynamic && this._xmlnsInfoForDynamicAssemblies.TryGetValue(new WeakRefKey(assembly), out xmlNsInfo)) || (this._xmlnsInfoForUnreferencedAssemblies != null && this._xmlnsInfoForUnreferencedAssemblies.TryGetValue(assembly, out xmlNsInfo)))
			{
				return xmlNsInfo;
			}
			bool flag = false;
			if (this._referenceAssemblies != null)
			{
				using (IEnumerator<Assembly> enumerator = this._referenceAssemblies.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == assembly)
						{
							flag = true;
							break;
						}
					}
					goto IL_B3;
				}
			}
			flag = (!assembly.ReflectionOnly && typeof(object).Assembly.GetType().IsAssignableFrom(assembly.GetType()));
			IL_B3:
			xmlNsInfo = new XmlNsInfo(assembly, this.FullyQualifyAssemblyNamesInClrNamespaces);
			if (flag)
			{
				if (assembly.IsDynamic && this._referenceAssemblies == null)
				{
					xmlNsInfo = XamlSchemaContext.TryAdd<WeakRefKey, XmlNsInfo>(this.XmlnsInfoForDynamicAssemblies, new WeakRefKey(assembly), xmlNsInfo);
					this.RegisterAssemblyCleanup();
				}
				else
				{
					xmlNsInfo = XamlSchemaContext.TryAdd<Assembly, XmlNsInfo>(this.XmlnsInfo, assembly, xmlNsInfo);
				}
			}
			else
			{
				xmlNsInfo = XamlSchemaContext.TryAdd<Assembly, XmlNsInfo>(this.XmlnsInfoForUnreferencedAssemblies, assembly, xmlNsInfo);
			}
			return xmlNsInfo;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00024608 File Offset: 0x00023408
		private ReadOnlyCollection<string> GetXmlNsMappings(Assembly assembly, string clrNs)
		{
			ConcurrentDictionary<string, IList<string>> clrToXmlNs = this.GetXmlNsInfo(assembly).ClrToXmlNs;
			clrNs = (clrNs ?? string.Empty);
			IList<string> list;
			if (!clrToXmlNs.TryGetValue(clrNs, out list))
			{
				string assemblyName = this.FullyQualifyAssemblyNamesInClrNamespaces ? assembly.FullName : XamlSchemaContext.GetAssemblyShortName(assembly);
				string uri = ClrNamespaceUriParser.GetUri(clrNs, assemblyName);
				list = new List<string>
				{
					uri
				}.AsReadOnly();
				XamlSchemaContext.TryAdd<string, IList<string>>(clrToXmlNs, clrNs, list);
			}
			return (ReadOnlyCollection<string>)list;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0002467C File Offset: 0x0002347C
		private void InitializeAssemblyLoadHook()
		{
			this._syncAccessingUnexaminedAssemblies = new object();
			if (this.ReferenceAssemblies == null)
			{
				this._assemblyLoadHandler = new XamlSchemaContext.AssemblyLoadHandler(this);
				this._assemblyLoadHandler.Hook();
				object syncAccessingUnexaminedAssemblies = this._syncAccessingUnexaminedAssemblies;
				lock (syncAccessingUnexaminedAssemblies)
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					this._unexaminedAssemblies = new XamlSchemaContext.WeakReferenceList<Assembly>(assemblies.Length);
					bool flag2 = false;
					foreach (Assembly assembly in assemblies)
					{
						this._unexaminedAssemblies.Add(assembly);
						if (assembly.IsDynamic)
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						this.RegisterAssemblyCleanup();
					}
					return;
				}
			}
			this._unexaminedAssemblies = new List<Assembly>(this.ReferenceAssemblies);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00024750 File Offset: 0x00023550
		private void SchemaContextAssemblyLoadEventHandler(object sender, AssemblyLoadEventArgs args)
		{
			object syncAccessingUnexaminedAssemblies = this._syncAccessingUnexaminedAssemblies;
			lock (syncAccessingUnexaminedAssemblies)
			{
				if (!args.LoadedAssembly.ReflectionOnly && !this._unexaminedAssemblies.Contains(args.LoadedAssembly))
				{
					this._unexaminedAssemblies.Add(args.LoadedAssembly);
					if (args.LoadedAssembly.IsDynamic)
					{
						this.RegisterAssemblyCleanup();
					}
				}
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000247D0 File Offset: 0x000235D0
		private void UpdateXmlNsInfo()
		{
			bool flag = false;
			object syncExaminingAssemblies = this._syncExaminingAssemblies;
			lock (syncExaminingAssemblies)
			{
				object syncAccessingUnexaminedAssemblies = this._syncAccessingUnexaminedAssemblies;
				IList<Assembly> unexaminedAssemblies;
				lock (syncAccessingUnexaminedAssemblies)
				{
					unexaminedAssemblies = this._unexaminedAssemblies;
					this._unexaminedAssemblies = new XamlSchemaContext.WeakReferenceList<Assembly>(0);
				}
				bool flag4 = this.ReferenceAssemblies != null;
				for (int i = 0; i < unexaminedAssemblies.Count; i++)
				{
					Assembly assembly = unexaminedAssemblies[i];
					if (!(assembly == null))
					{
						XmlNsInfo xmlNsInfo = this.GetXmlNsInfo(assembly);
						try
						{
							if (this.UpdateXmlNsInfo(xmlNsInfo))
							{
								flag = true;
							}
						}
						catch (Exception ex)
						{
							if (flag4 || CriticalExceptions.IsCriticalException(ex))
							{
								syncAccessingUnexaminedAssemblies = this._syncAccessingUnexaminedAssemblies;
								lock (syncAccessingUnexaminedAssemblies)
								{
									for (int j = i; j < unexaminedAssemblies.Count; j++)
									{
										this._unexaminedAssemblies.Add(unexaminedAssemblies[j]);
									}
								}
								throw;
							}
						}
					}
				}
				if (flag && this._nonClrNamespaces != null)
				{
					this._nonClrNamespaces = null;
				}
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00024958 File Offset: 0x00023758
		private bool UpdateXmlNsInfo(XmlNsInfo nsInfo)
		{
			bool result = this.UpdateNamespaceByUriList(nsInfo);
			if (this._preferredPrefixes != null)
			{
				this.UpdatePreferredPrefixes(nsInfo, this._preferredPrefixes);
			}
			return result;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00024978 File Offset: 0x00023778
		private bool UpdateNamespaceByUriList(XmlNsInfo nsInfo)
		{
			bool result = false;
			foreach (XmlNsInfo.XmlNsDefinition xmlNsDefinition in nsInfo.NsDefs)
			{
				AssemblyNamespacePair pair = new AssemblyNamespacePair(nsInfo.Assembly, xmlNsDefinition.ClrNamespace);
				this.GetXamlNamespace(xmlNsDefinition.XmlNamespace).AddAssemblyNamespacePair(pair);
				result = true;
			}
			return result;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000249E8 File Offset: 0x000237E8
		internal static string GetAssemblyShortName(Assembly assembly)
		{
			string fullName = assembly.FullName;
			return fullName.Substring(0, fullName.IndexOf(','));
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00024A0B File Offset: 0x0002380B
		internal static ConcurrentDictionary<K, V> CreateDictionary<K, V>()
		{
			return new ConcurrentDictionary<K, V>(1, 17);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00024A15 File Offset: 0x00023815
		internal static ConcurrentDictionary<K, V> CreateDictionary<K, V>(IEqualityComparer<K> comparer)
		{
			return new ConcurrentDictionary<K, V>(1, 17, comparer);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00024A20 File Offset: 0x00023820
		internal static V TryAdd<K, V>(ConcurrentDictionary<K, V> dictionary, K key, V value)
		{
			if (dictionary.TryAdd(key, value))
			{
				return value;
			}
			return dictionary[key];
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00024A35 File Offset: 0x00023835
		internal static V TryUpdate<K, V>(ConcurrentDictionary<K, V> dictionary, K key, V value, V comparand)
		{
			if (dictionary.TryUpdate(key, value, comparand))
			{
				return value;
			}
			return dictionary[key];
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00024A4B File Offset: 0x0002384B
		protected internal virtual Assembly OnAssemblyResolve(string assemblyName)
		{
			if (string.IsNullOrEmpty(assemblyName))
			{
				return null;
			}
			if (this._referenceAssemblies != null)
			{
				return this.ResolveReferenceAssembly(assemblyName);
			}
			return this.ResolveAssembly(assemblyName);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00024A70 File Offset: 0x00023870
		private Assembly ResolveReferenceAssembly(string assemblyName)
		{
			AssemblyName reference = new AssemblyName(assemblyName);
			if (this._referenceAssemblyNames == null)
			{
				AssemblyName[] value = new AssemblyName[this._referenceAssemblies.Count];
				Interlocked.CompareExchange<AssemblyName[]>(ref this._referenceAssemblyNames, value, null);
			}
			for (int i = 0; i < this._referenceAssemblies.Count; i++)
			{
				AssemblyName assemblyName2 = this._referenceAssemblyNames[i];
				if (this._referenceAssemblyNames[i] == null)
				{
					this._referenceAssemblyNames[i] = new AssemblyName(this._referenceAssemblies[i].FullName);
				}
				if (XamlSchemaContext.AssemblySatisfiesReference(this._referenceAssemblyNames[i], reference))
				{
					return this._referenceAssemblies[i];
				}
			}
			return null;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00024B10 File Offset: 0x00023910
		private static bool AssemblySatisfiesReference(AssemblyName assemblyName, AssemblyName reference)
		{
			if (reference.Name != assemblyName.Name)
			{
				return false;
			}
			if (reference.Version != null && !reference.Version.Equals(assemblyName.Version))
			{
				return false;
			}
			if (reference.CultureInfo != null && !reference.CultureInfo.Equals(assemblyName.CultureInfo))
			{
				return false;
			}
			byte[] publicKeyToken = reference.GetPublicKeyToken();
			if (publicKeyToken != null)
			{
				byte[] publicKeyToken2 = assemblyName.GetPublicKeyToken();
				if (!SafeSecurityHelper.IsSameKeyToken(publicKeyToken, publicKeyToken2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00024B90 File Offset: 0x00023990
		private Assembly ResolveAssembly(string assemblyName)
		{
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			Assembly loadedAssembly = SafeSecurityHelper.GetLoadedAssembly(assemblyName2);
			if (loadedAssembly != null)
			{
				return loadedAssembly;
			}
			Assembly result;
			try
			{
				byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
				if (assemblyName2.Version != null || assemblyName2.CultureInfo != null || publicKeyToken != null)
				{
					try
					{
						return Assembly.Load(assemblyName);
					}
					catch (Exception ex)
					{
						if (CriticalExceptions.IsCriticalException(ex))
						{
							throw;
						}
						AssemblyName assemblyName3 = new AssemblyName(assemblyName2.Name);
						if (publicKeyToken != null)
						{
							assemblyName3.SetPublicKeyToken(publicKeyToken);
						}
						return Assembly.Load(assemblyName3);
					}
				}
				result = Assembly.LoadWithPartialName(assemblyName);
			}
			catch (Exception ex2)
			{
				if (CriticalExceptions.IsCriticalException(ex2))
				{
					throw;
				}
				result = null;
			}
			return result;
		}

		// Token: 0x04000271 RID: 625
		private const int ConcurrencyLevel = 1;

		// Token: 0x04000272 RID: 626
		private const int DictionaryCapacity = 17;

		// Token: 0x04000273 RID: 627
		private readonly ReadOnlyCollection<Assembly> _referenceAssemblies;

		// Token: 0x04000274 RID: 628
		private object _syncExaminingAssemblies;

		// Token: 0x04000275 RID: 629
		private IList<string> _nonClrNamespaces;

		// Token: 0x04000276 RID: 630
		private ConcurrentDictionary<string, string> _preferredPrefixes;

		// Token: 0x04000277 RID: 631
		private ConcurrentDictionary<string, string> _xmlNsCompatDict;

		// Token: 0x04000278 RID: 632
		private ConcurrentDictionary<Type, XamlType> _masterTypeList;

		// Token: 0x04000279 RID: 633
		private ConcurrentDictionary<ReferenceEqualityTuple<Type, XamlType, Type>, object> _masterValueConverterList;

		// Token: 0x0400027A RID: 634
		private ConcurrentDictionary<ReferenceEqualityTuple<MemberInfo, MemberInfo>, XamlMember> _masterMemberList;

		// Token: 0x0400027B RID: 635
		private ConcurrentDictionary<XamlType, Dictionary<string, SpecialBracketCharacters>> _masterBracketCharacterCache;

		// Token: 0x0400027C RID: 636
		private readonly XamlSchemaContextSettings _settings;

		// Token: 0x0400027D RID: 637
		private ConcurrentDictionary<string, XamlNamespace> _namespaceByUriList;

		// Token: 0x0400027E RID: 638
		private ConcurrentDictionary<Assembly, XmlNsInfo> _xmlnsInfo;

		// Token: 0x0400027F RID: 639
		private ConcurrentDictionary<WeakRefKey, XmlNsInfo> _xmlnsInfoForDynamicAssemblies;

		// Token: 0x04000280 RID: 640
		private ConcurrentDictionary<Assembly, XmlNsInfo> _xmlnsInfoForUnreferencedAssemblies;

		// Token: 0x04000281 RID: 641
		private XamlSchemaContext.AssemblyLoadHandler _assemblyLoadHandler;

		// Token: 0x04000282 RID: 642
		private IList<Assembly> _unexaminedAssemblies;

		// Token: 0x04000283 RID: 643
		private bool _isGCCallbackPending;

		// Token: 0x04000284 RID: 644
		private object _syncAccessingUnexaminedAssemblies;

		// Token: 0x04000285 RID: 645
		private AssemblyName[] _referenceAssemblyNames;

		// Token: 0x0200010F RID: 271
		private class AssemblyLoadHandler
		{
			// Token: 0x06000C36 RID: 3126 RVA: 0x00041B77 File Offset: 0x00040977
			public AssemblyLoadHandler(XamlSchemaContext schemaContext)
			{
				this.schemaContextRef = new WeakReference(schemaContext);
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x00041B8C File Offset: 0x0004098C
			private void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
			{
				XamlSchemaContext xamlSchemaContext = (XamlSchemaContext)this.schemaContextRef.Target;
				if (xamlSchemaContext != null)
				{
					xamlSchemaContext.SchemaContextAssemblyLoadEventHandler(sender, args);
				}
			}

			// Token: 0x06000C38 RID: 3128 RVA: 0x00041BB5 File Offset: 0x000409B5
			public void Hook()
			{
				AppDomain.CurrentDomain.AssemblyLoad += this.OnAssemblyLoad;
			}

			// Token: 0x06000C39 RID: 3129 RVA: 0x00041BCD File Offset: 0x000409CD
			public void Unhook()
			{
				AppDomain.CurrentDomain.AssemblyLoad -= this.OnAssemblyLoad;
			}

			// Token: 0x04000543 RID: 1347
			private WeakReference schemaContextRef;
		}

		// Token: 0x02000110 RID: 272
		private class WeakReferenceList<T> : List<WeakReference>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : class
		{
			// Token: 0x06000C3A RID: 3130 RVA: 0x00041BE5 File Offset: 0x000409E5
			public WeakReferenceList(int capacity) : base(capacity)
			{
			}

			// Token: 0x06000C3B RID: 3131 RVA: 0x00041BEE File Offset: 0x000409EE
			int IList<!0>.IndexOf(T item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000C3C RID: 3132 RVA: 0x00041BF5 File Offset: 0x000409F5
			void IList<!0>.Insert(int index, T item)
			{
				base.Insert(index, new WeakReference(item));
			}

			// Token: 0x1700036B RID: 875
			T IList<!0>.this[int index]
			{
				get
				{
					return (T)((object)base[index].Target);
				}
				set
				{
					base[index] = new WeakReference(value);
				}
			}

			// Token: 0x06000C3F RID: 3135 RVA: 0x00041C30 File Offset: 0x00040A30
			void ICollection<!0>.Add(T item)
			{
				base.Add(new WeakReference(item));
			}

			// Token: 0x06000C40 RID: 3136 RVA: 0x00041C44 File Offset: 0x00040A44
			bool ICollection<!0>.Contains(T item)
			{
				foreach (WeakReference weakReference in ((IEnumerable<WeakReference>)this))
				{
					if (item == weakReference.Target)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000C41 RID: 3137 RVA: 0x00041C9C File Offset: 0x00040A9C
			void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
			{
				for (int i = 0; i < base.Count; i++)
				{
					array[i + arrayIndex] = (T)((object)base[i].Target);
				}
			}

			// Token: 0x06000C42 RID: 3138 RVA: 0x00041BEE File Offset: 0x000409EE
			bool ICollection<!0>.Remove(T item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00019ACB File Offset: 0x000188CB
			bool ICollection<!0>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06000C44 RID: 3140 RVA: 0x00041CD4 File Offset: 0x00040AD4
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.Enumerate().GetEnumerator();
			}

			// Token: 0x06000C45 RID: 3141 RVA: 0x00041CE1 File Offset: 0x00040AE1
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<!0>)this).GetEnumerator();
			}

			// Token: 0x06000C46 RID: 3142 RVA: 0x00041CE9 File Offset: 0x00040AE9
			private IEnumerable<T> Enumerate()
			{
				foreach (WeakReference weakReference in ((IEnumerable<WeakReference>)this))
				{
					yield return (T)((object)weakReference.Target);
				}
				IEnumerator<WeakReference> enumerator = null;
				yield break;
				yield break;
			}
		}
	}
}
