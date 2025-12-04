using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using System.Xaml;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml
{
	// Token: 0x020000B6 RID: 182
	internal class ServiceProviderContext : ITypeDescriptorContext, IServiceProvider, IXamlTypeResolver, IUriContext, IAmbientProvider, IXamlSchemaContextProvider, IRootObjectProvider, IXamlNamespaceResolver, IProvideValueTarget, IXamlNameResolver, IDestinationTypeProvider, IXamlLineInfo
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x00033563 File Offset: 0x00032363
		public ServiceProviderContext(ObjectWriterContext context)
		{
			this._xamlContext = context;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00033574 File Offset: 0x00032374
		object IServiceProvider.GetService(Type serviceType)
		{
			if (serviceType == typeof(IXamlTypeResolver))
			{
				return this;
			}
			if (serviceType == typeof(IUriContext))
			{
				return this;
			}
			if (serviceType == typeof(IAmbientProvider))
			{
				return this;
			}
			if (serviceType == typeof(IXamlSchemaContextProvider))
			{
				return this;
			}
			if (serviceType == typeof(IProvideValueTarget))
			{
				return this;
			}
			if (serviceType == typeof(IRootObjectProvider))
			{
				return this;
			}
			if (serviceType == typeof(IXamlNamespaceResolver))
			{
				return this;
			}
			if (serviceType == typeof(IXamlNameResolver))
			{
				return this;
			}
			if (serviceType == typeof(IXamlObjectWriterFactory))
			{
				return new XamlObjectWriterFactory(this._xamlContext);
			}
			if (serviceType == typeof(IDestinationTypeProvider))
			{
				return this;
			}
			if (serviceType == typeof(IXamlLineInfo))
			{
				return this;
			}
			return null;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002A836 File Offset: 0x00029636
		void ITypeDescriptorContext.OnComponentChanged()
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00019ACB File Offset: 0x000188CB
		bool ITypeDescriptorContext.OnComponentChanging()
		{
			return false;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00020633 File Offset: 0x0001F433
		IContainer ITypeDescriptorContext.Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00020633 File Offset: 0x0001F433
		object ITypeDescriptorContext.Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00020633 File Offset: 0x0001F433
		PropertyDescriptor ITypeDescriptorContext.PropertyDescriptor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00033668 File Offset: 0x00032468
		Type IXamlTypeResolver.Resolve(string qName)
		{
			return this._xamlContext.ServiceProvider_Resolve(qName);
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00033676 File Offset: 0x00032476
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00033683 File Offset: 0x00032483
		Uri IUriContext.BaseUri
		{
			get
			{
				return this._xamlContext.BaseUri;
			}
			set
			{
				throw new InvalidOperationException(SR.Get("MustNotCallSetter"));
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00033694 File Offset: 0x00032494
		AmbientPropertyValue IAmbientProvider.GetFirstAmbientValue(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			for (int i = 0; i < properties.Length; i++)
			{
				if (properties[i] == null)
				{
					throw new ArgumentException(SR.Get("ValueInArrayIsNull", new object[]
					{
						"properties"
					}));
				}
			}
			return this._xamlContext.ServiceProvider_GetFirstAmbientValue(ceilingTypes, properties);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000336F8 File Offset: 0x000324F8
		object IAmbientProvider.GetFirstAmbientValue(params XamlType[] types)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentException(SR.Get("ValueInArrayIsNull", new object[]
					{
						"types"
					}));
				}
			}
			return this._xamlContext.ServiceProvider_GetFirstAmbientValue(types);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00033758 File Offset: 0x00032558
		IEnumerable<AmbientPropertyValue> IAmbientProvider.GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			for (int i = 0; i < properties.Length; i++)
			{
				if (properties[i] == null)
				{
					throw new ArgumentException(SR.Get("ValueInArrayIsNull", new object[]
					{
						"properties"
					}));
				}
			}
			return this._xamlContext.ServiceProvider_GetAllAmbientValues(ceilingTypes, properties);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000337BC File Offset: 0x000325BC
		IEnumerable<object> IAmbientProvider.GetAllAmbientValues(params XamlType[] types)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentException(SR.Get("ValueInArrayIsNull", new object[]
					{
						"types"
					}));
				}
			}
			return this._xamlContext.ServiceProvider_GetAllAmbientValues(types);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0003381C File Offset: 0x0003261C
		IEnumerable<AmbientPropertyValue> IAmbientProvider.GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, bool searchLiveStackOnly, IEnumerable<XamlType> types, params XamlMember[] properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			for (int i = 0; i < properties.Length; i++)
			{
				if (properties[i] == null)
				{
					throw new ArgumentException(SR.Get("ValueInArrayIsNull", new object[]
					{
						"properties"
					}));
				}
			}
			return this._xamlContext.ServiceProvider_GetAllAmbientValues(ceilingTypes, searchLiveStackOnly, types, properties);
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00033882 File Offset: 0x00032682
		XamlSchemaContext IXamlSchemaContextProvider.SchemaContext
		{
			get
			{
				return this._xamlContext.SchemaContext;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0003388F File Offset: 0x0003268F
		object IProvideValueTarget.TargetObject
		{
			get
			{
				return this._xamlContext.ParentInstance;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0003389C File Offset: 0x0003269C
		object IProvideValueTarget.TargetProperty
		{
			get
			{
				return ContextServices.GetTargetProperty(this._xamlContext);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x000338A9 File Offset: 0x000326A9
		object IRootObjectProvider.RootObject
		{
			get
			{
				return this._xamlContext.RootInstance;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000338B6 File Offset: 0x000326B6
		string IXamlNamespaceResolver.GetNamespace(string prefix)
		{
			return this._xamlContext.FindNamespaceByPrefix(prefix);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000338C4 File Offset: 0x000326C4
		IEnumerable<NamespaceDeclaration> IXamlNamespaceResolver.GetNamespacePrefixes()
		{
			return this._xamlContext.GetNamespacePrefixes();
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x000338D1 File Offset: 0x000326D1
		bool IXamlNameResolver.IsFixupTokenAvailable
		{
			get
			{
				return !this._xamlContext.NameResolutionComplete;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000338E4 File Offset: 0x000326E4
		object IXamlNameResolver.Resolve(string name)
		{
			bool flag;
			return this._xamlContext.ResolveName(name, out flag);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000338FF File Offset: 0x000326FF
		object IXamlNameResolver.Resolve(string name, out bool isFullyInitialized)
		{
			return this._xamlContext.ResolveName(name, out isFullyInitialized);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0003390E File Offset: 0x0003270E
		object IXamlNameResolver.GetFixupToken(IEnumerable<string> names)
		{
			return ((IXamlNameResolver)this).GetFixupToken(names, false);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00033918 File Offset: 0x00032718
		object IXamlNameResolver.GetFixupToken(IEnumerable<string> names, bool canAssignDirectly)
		{
			if (this._xamlContext.NameResolutionComplete)
			{
				return null;
			}
			NameFixupToken nameFixupToken = new NameFixupToken();
			nameFixupToken.CanAssignDirectly = canAssignDirectly;
			nameFixupToken.NeededNames.AddRange(names);
			if (nameFixupToken.CanAssignDirectly && nameFixupToken.NeededNames.Count != 1)
			{
				throw new ArgumentException(SR.Get("SimpleFixupsMustHaveOneName"), "names");
			}
			if (this._xamlContext.CurrentType == null)
			{
				if (this._xamlContext.ParentProperty == XamlLanguage.Initialization)
				{
					nameFixupToken.FixupType = FixupType.ObjectInitializationValue;
					nameFixupToken.Target.Instance = this._xamlContext.GrandParentInstance;
					nameFixupToken.Target.InstanceWasGotten = this._xamlContext.GrandParentIsObjectFromMember;
					nameFixupToken.Target.InstanceType = this._xamlContext.GrandParentType;
					nameFixupToken.Target.Property = this._xamlContext.GrandParentProperty;
				}
				else
				{
					nameFixupToken.FixupType = FixupType.PropertyValue;
					nameFixupToken.Target.Instance = this._xamlContext.ParentInstance;
					nameFixupToken.Target.InstanceWasGotten = this._xamlContext.ParentIsObjectFromMember;
					nameFixupToken.Target.InstanceType = this._xamlContext.ParentType;
					nameFixupToken.Target.Property = this._xamlContext.ParentProperty;
				}
			}
			else
			{
				nameFixupToken.FixupType = FixupType.MarkupExtensionRerun;
				nameFixupToken.Target.Instance = this._xamlContext.ParentInstance;
				nameFixupToken.Target.InstanceWasGotten = this._xamlContext.ParentIsObjectFromMember;
				nameFixupToken.Target.InstanceType = this._xamlContext.ParentType;
				nameFixupToken.Target.Property = this._xamlContext.ParentProperty;
			}
			if (nameFixupToken.CanAssignDirectly)
			{
				nameFixupToken.NameScopeDictionaryList.AddRange(this._xamlContext.StackWalkOfNameScopes);
			}
			else
			{
				nameFixupToken.SavedContext = this._xamlContext.GetSavedContext((nameFixupToken.FixupType == FixupType.MarkupExtensionRerun) ? SavedContextType.ReparseMarkupExtension : SavedContextType.ReparseValue);
			}
			return nameFixupToken;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00033B08 File Offset: 0x00032908
		IEnumerable<KeyValuePair<string, object>> IXamlNameResolver.GetAllNamesAndValuesInScope()
		{
			return this._xamlContext.GetAllNamesAndValuesInScope();
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600079A RID: 1946 RVA: 0x00033B15 File Offset: 0x00032915
		// (remove) Token: 0x0600079B RID: 1947 RVA: 0x00033B23 File Offset: 0x00032923
		event EventHandler IXamlNameResolver.OnNameScopeInitializationComplete
		{
			add
			{
				this._xamlContext.AddNameScopeInitializationCompleteSubscriber(value);
			}
			remove
			{
				this._xamlContext.RemoveNameScopeInitializationCompleteSubscriber(value);
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00033B31 File Offset: 0x00032931
		public Type GetDestinationType()
		{
			return this._xamlContext.GetDestinationType().UnderlyingType;
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00033B43 File Offset: 0x00032943
		public bool HasLineInfo
		{
			get
			{
				return this._xamlContext.LineNumber != 0 || this._xamlContext.LinePosition != 0;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00033B62 File Offset: 0x00032962
		public int LineNumber
		{
			get
			{
				return this._xamlContext.LineNumber;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00033B6F File Offset: 0x0003296F
		public int LinePosition
		{
			get
			{
				return this._xamlContext.LinePosition;
			}
		}

		// Token: 0x040003CA RID: 970
		private ObjectWriterContext _xamlContext;
	}
}
