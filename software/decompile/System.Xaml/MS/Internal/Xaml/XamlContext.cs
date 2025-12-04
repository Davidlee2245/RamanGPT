using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xaml;
using System.Xaml.Schema;
using MS.Internal.Xaml.Parser;

namespace MS.Internal.Xaml
{
	// Token: 0x020000B7 RID: 183
	internal abstract class XamlContext
	{
		// Token: 0x060007A0 RID: 1952 RVA: 0x00033B7C File Offset: 0x0003297C
		protected XamlContext(XamlSchemaContext schemaContext)
		{
			this._schemaContext = schemaContext;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00033B8B File Offset: 0x0003298B
		public XamlSchemaContext SchemaContext
		{
			get
			{
				return this._schemaContext;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00033B93 File Offset: 0x00032993
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00033B9B File Offset: 0x0003299B
		public virtual Assembly LocalAssembly
		{
			get
			{
				return this._localAssembly;
			}
			protected set
			{
				this._localAssembly = value;
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00033BA4 File Offset: 0x000329A4
		public XamlMember GetXamlProperty(XamlType xamlType, string propertyName, XamlType rootObjectType)
		{
			if (xamlType.IsUnknown)
			{
				return null;
			}
			XamlMember member = xamlType.GetMember(propertyName);
			if (!this.IsVisible(member, rootObjectType))
			{
				return null;
			}
			return member;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00033BD0 File Offset: 0x000329D0
		public XamlMember GetXamlAttachableProperty(XamlType xamlType, string propertyName)
		{
			if (xamlType.IsUnknown)
			{
				return null;
			}
			XamlMember attachableMember = xamlType.GetAttachableMember(propertyName);
			if (!this.IsVisible(attachableMember, null))
			{
				return null;
			}
			return attachableMember;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00033BFC File Offset: 0x000329FC
		public XamlMember GetDottedProperty(XamlType tagType, string tagNamespace, XamlPropertyName propName, bool tagIsRoot)
		{
			if (tagType == null)
			{
				throw new XamlInternalException(SR.Get("ParentlessPropertyElement", new object[]
				{
					propName.ScopedName
				}));
			}
			string text = this.ResolveXamlNameNS(propName);
			if (text == null)
			{
				throw new XamlParseException(SR.Get("PrefixNotFound", new object[]
				{
					propName.Prefix
				}));
			}
			XamlType rootTagType = tagIsRoot ? tagType : null;
			bool flag = false;
			XamlMember xamlMember;
			if (tagType.IsGeneric)
			{
				flag = this.PropertyTypeMatchesGenericTagType(tagType, tagNamespace, text, propName.OwnerName);
				if (flag)
				{
					xamlMember = this.GetInstanceOrAttachableProperty(tagType, propName.Name, rootTagType);
					if (xamlMember != null)
					{
						return xamlMember;
					}
				}
			}
			XamlTypeName typeName = new XamlTypeName(text, propName.Owner.Name);
			XamlType xamlType = this.GetXamlType(typeName, true);
			bool flag2 = tagType.CanAssignTo(xamlType);
			if (flag2)
			{
				xamlMember = this.GetInstanceOrAttachableProperty(xamlType, propName.Name, rootTagType);
			}
			else
			{
				xamlMember = this.GetXamlAttachableProperty(xamlType, propName.Name);
			}
			if (xamlMember == null)
			{
				XamlType declaringType = flag ? tagType : xamlType;
				if (flag || flag2)
				{
					xamlMember = this.CreateUnknownMember(declaringType, propName.Name);
				}
				else
				{
					xamlMember = this.CreateUnknownAttachableMember(declaringType, propName.Name);
				}
			}
			return xamlMember;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00033D28 File Offset: 0x00032B28
		public string GetAttributeNamespace(XamlPropertyName propName, string tagNamespace)
		{
			string result;
			if (string.IsNullOrEmpty(propName.Prefix) && !propName.IsDotted)
			{
				result = tagNamespace;
			}
			else
			{
				result = this.ResolveXamlNameNS(propName);
			}
			return result;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00033D5C File Offset: 0x00032B5C
		public XamlMember GetNoDotAttributeProperty(XamlType tagType, XamlPropertyName propName, string tagNamespace, string propUsageNamespace, bool tagIsRoot)
		{
			XamlMember xamlMember = null;
			if (propUsageNamespace == tagNamespace || (tagNamespace == null && propUsageNamespace != null && tagType.GetXamlNamespaces().Contains(propUsageNamespace)))
			{
				XamlType rootObjectType = tagIsRoot ? tagType : null;
				xamlMember = this.GetXamlProperty(tagType, propName.Name, rootObjectType);
				if (xamlMember == null)
				{
					xamlMember = this.GetXamlAttachableProperty(tagType, propName.Name);
				}
			}
			if (xamlMember == null && propUsageNamespace != null)
			{
				XamlDirective xamlDirective = this.SchemaContext.GetXamlDirective(propUsageNamespace, propName.Name);
				if (xamlDirective != null)
				{
					if ((xamlDirective.AllowedLocation & AllowedMemberLocations.Attribute) == AllowedMemberLocations.None)
					{
						xamlDirective = new XamlDirective(propUsageNamespace, propName.Name);
					}
					xamlMember = xamlDirective;
				}
			}
			if (xamlMember == null)
			{
				if (tagNamespace == propUsageNamespace)
				{
					xamlMember = new XamlMember(propName.Name, tagType, false);
				}
				else
				{
					xamlMember = new XamlDirective(propUsageNamespace, propName.Name);
				}
			}
			return xamlMember;
		}

		// Token: 0x060007A9 RID: 1961
		public abstract void AddNamespacePrefix(string prefix, string xamlNamespace);

		// Token: 0x060007AA RID: 1962
		public abstract string FindNamespaceByPrefix(string prefix);

		// Token: 0x060007AB RID: 1963
		public abstract IEnumerable<NamespaceDeclaration> GetNamespacePrefixes();

		// Token: 0x060007AC RID: 1964 RVA: 0x00033E30 File Offset: 0x00032C30
		private XamlType GetXamlTypeOrUnknown(XamlTypeName typeName)
		{
			return this.GetXamlType(typeName, true);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00033E3A File Offset: 0x00032C3A
		internal XamlType GetXamlType(XamlName typeName)
		{
			return this.GetXamlType(typeName, false);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00033E44 File Offset: 0x00032C44
		internal XamlType GetXamlType(XamlName typeName, bool returnUnknownTypesOnFailure)
		{
			XamlTypeName xamlTypeName = this.GetXamlTypeName(typeName);
			return this.GetXamlType(xamlTypeName, returnUnknownTypesOnFailure);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00033E64 File Offset: 0x00032C64
		internal XamlTypeName GetXamlTypeName(XamlName typeName)
		{
			string text = this.ResolveXamlNameNS(typeName);
			if (text == null)
			{
				throw new XamlParseException(SR.Get("PrefixNotFound", new object[]
				{
					typeName.Prefix
				}));
			}
			return new XamlTypeName(text, typeName.Name);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00033EA7 File Offset: 0x00032CA7
		internal XamlType GetXamlType(XamlTypeName typeName)
		{
			return this.GetXamlType(typeName, false, false);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00033EB2 File Offset: 0x00032CB2
		internal XamlType GetXamlType(XamlTypeName typeName, bool returnUnknownTypesOnFailure)
		{
			return this.GetXamlType(typeName, returnUnknownTypesOnFailure, false);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00033EC0 File Offset: 0x00032CC0
		internal XamlType GetXamlType(XamlTypeName typeName, bool returnUnknownTypesOnFailure, bool skipVisibilityCheck)
		{
			XamlType xamlType = this._schemaContext.GetXamlType(typeName);
			if (xamlType != null && !skipVisibilityCheck && !xamlType.IsVisibleTo(this.LocalAssembly))
			{
				xamlType = null;
			}
			if (xamlType == null && returnUnknownTypesOnFailure)
			{
				XamlType[] typeArguments = null;
				if (typeName.HasTypeArgs)
				{
					typeArguments = ArrayHelper.ConvertArrayType<XamlTypeName, XamlType>(typeName.TypeArguments, new Func<XamlTypeName, XamlType>(this.GetXamlTypeOrUnknown));
				}
				xamlType = new XamlType(typeName.Namespace, typeName.Name, typeArguments, this.SchemaContext);
			}
			return xamlType;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00033F3D File Offset: 0x00032D3D
		internal Func<string, string> ResolvePrefixCachedDelegate
		{
			get
			{
				if (this._resolvePrefixCachedDelegate == null)
				{
					this._resolvePrefixCachedDelegate = new Func<string, string>(this.FindNamespaceByPrefix);
				}
				return this._resolvePrefixCachedDelegate;
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00033F60 File Offset: 0x00032D60
		private string ResolveXamlNameNS(XamlName name)
		{
			return name.Namespace ?? this.FindNamespaceByPrefix(name.Prefix);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00033F78 File Offset: 0x00032D78
		internal XamlType ResolveXamlType(string qName, bool skipVisibilityCheck)
		{
			string message;
			XamlTypeName xamlTypeName = XamlTypeName.ParseInternal(qName, this.ResolvePrefixCachedDelegate, out message);
			if (xamlTypeName == null)
			{
				throw new XamlParseException(message);
			}
			return this.GetXamlType(xamlTypeName, false, skipVisibilityCheck);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00033FA7 File Offset: 0x00032DA7
		internal XamlMember ResolveDirectiveProperty(string xamlNS, string name)
		{
			if (xamlNS != null)
			{
				return this.SchemaContext.GetXamlDirective(xamlNS, name);
			}
			return null;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001AAB5 File Offset: 0x000198B5
		internal virtual bool IsVisible(XamlMember member, XamlType rootObjectType)
		{
			return true;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00033FBB File Offset: 0x00032DBB
		private XamlMember CreateUnknownMember(XamlType declaringType, string name)
		{
			return new XamlMember(name, declaringType, false);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00033FC5 File Offset: 0x00032DC5
		private XamlMember CreateUnknownAttachableMember(XamlType declaringType, string name)
		{
			return new XamlMember(name, declaringType, true);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00033FD0 File Offset: 0x00032DD0
		private bool PropertyTypeMatchesGenericTagType(XamlType tagType, string tagNs, string propNs, string propTypeName)
		{
			if (tagNs != propNs && tagType.Name != propTypeName && !tagType.GetXamlNamespaces().Contains(propNs))
			{
				return false;
			}
			XamlType xamlType = this.GetXamlType(propNs, propTypeName, tagType.TypeArguments);
			return tagType == xamlType;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0003401C File Offset: 0x00032E1C
		private XamlMember GetInstanceOrAttachableProperty(XamlType tagType, string propName, XamlType rootTagType)
		{
			XamlMember xamlMember = this.GetXamlProperty(tagType, propName, rootTagType);
			if (xamlMember == null)
			{
				xamlMember = this.GetXamlAttachableProperty(tagType, propName);
			}
			return xamlMember;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00034048 File Offset: 0x00032E48
		private XamlType GetXamlType(string ns, string name, IList<XamlType> typeArguments)
		{
			XamlType[] array = new XamlType[typeArguments.Count];
			typeArguments.CopyTo(array, 0);
			XamlType xamlType = this._schemaContext.GetXamlType(ns, name, array);
			if (xamlType != null && !xamlType.IsVisibleTo(this.LocalAssembly))
			{
				xamlType = null;
			}
			return xamlType;
		}

		// Token: 0x040003CB RID: 971
		private XamlSchemaContext _schemaContext;

		// Token: 0x040003CC RID: 972
		private Func<string, string> _resolvePrefixCachedDelegate;

		// Token: 0x040003CD RID: 973
		protected Assembly _localAssembly;
	}
}
