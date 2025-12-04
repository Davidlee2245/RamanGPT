using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Windows.Markup;
using System.Xaml.MS.Impl;

namespace System.Xaml.Schema
{
	// Token: 0x0200007B RID: 123
	internal class TypeReflector : Reflector
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x0002F794 File Offset: 0x0002E594
		private TypeReflector()
		{
			this._nonAttachableMemberCache = new TypeReflector.ThreadSafeDictionary<string, XamlMember>();
			this._nonAttachableMemberCache.IsComplete = true;
			this._attachableMemberCache = new TypeReflector.ThreadSafeDictionary<string, XamlMember>();
			this._attachableMemberCache.IsComplete = true;
			this._baseType.Value = XamlLanguage.Object;
			this._boolTypeBits = -57015;
			this._collectionKind = XamlCollectionKind.None;
			this._addMethod.Value = null;
			this._contentProperty.Value = null;
			this._deferringLoader.Value = null;
			this._dictionaryKeyProperty.Value = null;
			this._getEnumeratorMethod.Value = null;
			this._isReadOnlyMethod.Value = null;
			this._runtimeNameProperty.Value = null;
			this._typeConverter.Value = null;
			this._uidProperty.Value = null;
			this._valueSerializer.Value = null;
			this._xamlSetMarkupExtensionHandler.Value = null;
			this._xamlSetTypeConverterHandler.Value = null;
			this._xmlLangProperty.Value = null;
			base.CustomAttributeProvider = null;
			this.Invoker = XamlTypeInvoker.UnknownInvoker;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0002F8A5 File Offset: 0x0002E6A5
		public TypeReflector(Type underlyingType)
		{
			this.UnderlyingType = underlyingType;
			this._collectionKind = (XamlCollectionKind)255;
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0002F8BF File Offset: 0x0002E6BF
		internal static TypeReflector UnknownReflector
		{
			get
			{
				if (TypeReflector.s_UnknownReflector == null)
				{
					TypeReflector.s_UnknownReflector = new TypeReflector();
				}
				return TypeReflector.s_UnknownReflector;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0002F8D8 File Offset: 0x0002E6D8
		internal static bool IsVisibleTo(Type type, Assembly accessingAssembly, XamlSchemaContext schemaContext)
		{
			TypeReflector.TypeVisibility visibility = TypeReflector.GetVisibility(type);
			if (visibility == TypeReflector.TypeVisibility.NotVisible)
			{
				return false;
			}
			if (visibility == TypeReflector.TypeVisibility.Internal && !schemaContext.AreInternalsVisibleTo(type.Assembly, accessingAssembly))
			{
				return false;
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (!TypeReflector.IsVisibleTo(genericArguments[i], accessingAssembly, schemaContext))
					{
						return false;
					}
				}
			}
			else if (type.HasElementType)
			{
				return TypeReflector.IsVisibleTo(type.GetElementType(), accessingAssembly, schemaContext);
			}
			return true;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0002F94A File Offset: 0x0002E74A
		internal static bool IsInternal(Type type)
		{
			return TypeReflector.GetVisibility(type) == TypeReflector.TypeVisibility.Internal;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0002F955 File Offset: 0x0002E755
		internal static bool IsPublicOrInternal(MethodBase method)
		{
			return method.IsPublic || method.IsAssembly || method.IsFamilyOrAssembly;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0002F96F File Offset: 0x0002E76F
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0002F977 File Offset: 0x0002E777
		internal IList<XamlType> AllowedContentTypes { get; set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0002F980 File Offset: 0x0002E780
		internal TypeReflector.ThreadSafeDictionary<string, XamlMember> AttachableMembers
		{
			get
			{
				if (this._attachableMemberCache == null)
				{
					Interlocked.CompareExchange<TypeReflector.ThreadSafeDictionary<string, XamlMember>>(ref this._attachableMemberCache, new TypeReflector.ThreadSafeDictionary<string, XamlMember>(), null);
				}
				return this._attachableMemberCache;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0002F9A2 File Offset: 0x0002E7A2
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0002F9AF File Offset: 0x0002E7AF
		internal XamlType BaseType
		{
			get
			{
				return this._baseType.Value;
			}
			set
			{
				this._baseType.Value = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0002F9BD File Offset: 0x0002E7BD
		internal bool BaseTypeIsSet
		{
			get
			{
				return this._baseType.IsSet;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0002F9CA File Offset: 0x0002E7CA
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0002F9D2 File Offset: 0x0002E7D2
		internal XamlCollectionKind CollectionKind
		{
			get
			{
				return this._collectionKind;
			}
			set
			{
				this._collectionKind = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0002F9DB File Offset: 0x0002E7DB
		internal bool CollectionKindIsSet
		{
			get
			{
				return this._collectionKind != (XamlCollectionKind)255;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0002F9ED File Offset: 0x0002E7ED
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0002F9FA File Offset: 0x0002E7FA
		internal XamlMember ContentProperty
		{
			get
			{
				return this._contentProperty.Value;
			}
			set
			{
				this._contentProperty.Value = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0002FA08 File Offset: 0x0002E808
		internal bool ContentPropertyIsSet
		{
			get
			{
				return this._contentProperty.IsSet;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0002FA15 File Offset: 0x0002E815
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0002FA1D File Offset: 0x0002E81D
		internal IList<XamlType> ContentWrappers { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0002FA26 File Offset: 0x0002E826
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0002FA33 File Offset: 0x0002E833
		internal XamlValueConverter<XamlDeferringLoader> DeferringLoader
		{
			get
			{
				return this._deferringLoader.Value;
			}
			set
			{
				this._deferringLoader.Value = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0002FA41 File Offset: 0x0002E841
		internal bool DeferringLoaderIsSet
		{
			get
			{
				return this._deferringLoader.IsSet;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0002FA4E File Offset: 0x0002E84E
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0002FA56 File Offset: 0x0002E856
		internal ICollection<XamlMember> ExcludedReadOnlyMembers { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0002FA5F File Offset: 0x0002E85F
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x0002FA67 File Offset: 0x0002E867
		internal XamlType KeyType { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0002FA70 File Offset: 0x0002E870
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x0002FA78 File Offset: 0x0002E878
		internal XamlTypeInvoker Invoker { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0002FA81 File Offset: 0x0002E881
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0002FA8E File Offset: 0x0002E88E
		internal MethodInfo IsReadOnlyMethod
		{
			get
			{
				return this._isReadOnlyMethod.Value;
			}
			set
			{
				this._isReadOnlyMethod.Value = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0002FA9C File Offset: 0x0002E89C
		internal bool IsReadOnlyMethodIsSet
		{
			get
			{
				return this._isReadOnlyMethod.IsSet;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0002FAA9 File Offset: 0x0002E8A9
		internal bool IsUnknown
		{
			get
			{
				return (this._boolTypeBits & 256) != 0;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0002FABA File Offset: 0x0002E8BA
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0002FAC2 File Offset: 0x0002E8C2
		internal XamlType ItemType { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0002FACB File Offset: 0x0002E8CB
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0002FAD3 File Offset: 0x0002E8D3
		internal XamlType MarkupExtensionReturnType { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0002FADC File Offset: 0x0002E8DC
		internal TypeReflector.ThreadSafeDictionary<string, XamlMember> Members
		{
			get
			{
				if (this._nonAttachableMemberCache == null)
				{
					Interlocked.CompareExchange<TypeReflector.ThreadSafeDictionary<string, XamlMember>>(ref this._nonAttachableMemberCache, new TypeReflector.ThreadSafeDictionary<string, XamlMember>(), null);
				}
				return this._nonAttachableMemberCache;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0002FAFE File Offset: 0x0002E8FE
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0002FB06 File Offset: 0x0002E906
		internal Dictionary<int, IList<XamlType>> ReflectedPositionalParameters { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0002FB0F File Offset: 0x0002E90F
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0002FB1C File Offset: 0x0002E91C
		internal XamlValueConverter<TypeConverter> TypeConverter
		{
			get
			{
				return this._typeConverter.Value;
			}
			set
			{
				this._typeConverter.Value = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0002FB2A File Offset: 0x0002E92A
		internal bool TypeConverterIsSet
		{
			get
			{
				return this._typeConverter.IsSet;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0002FB37 File Offset: 0x0002E937
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0002FB3F File Offset: 0x0002E93F
		internal Type UnderlyingType { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0002FB48 File Offset: 0x0002E948
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0002FB55 File Offset: 0x0002E955
		internal XamlValueConverter<ValueSerializer> ValueSerializer
		{
			get
			{
				return this._valueSerializer.Value;
			}
			set
			{
				this._valueSerializer.Value = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0002FB63 File Offset: 0x0002E963
		internal bool ValueSerializerIsSet
		{
			get
			{
				return this._valueSerializer.IsSet;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0002FB70 File Offset: 0x0002E970
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0002FB7D File Offset: 0x0002E97D
		internal EventHandler<XamlSetMarkupExtensionEventArgs> XamlSetMarkupExtensionHandler
		{
			get
			{
				return this._xamlSetMarkupExtensionHandler.Value;
			}
			set
			{
				this._xamlSetMarkupExtensionHandler.Value = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002FB8B File Offset: 0x0002E98B
		internal bool XamlSetMarkupExtensionHandlerIsSet
		{
			get
			{
				return this._xamlSetMarkupExtensionHandler.IsSet;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0002FB98 File Offset: 0x0002E998
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0002FBA5 File Offset: 0x0002E9A5
		internal EventHandler<XamlSetTypeConverterEventArgs> XamlSetTypeConverterHandler
		{
			get
			{
				return this._xamlSetTypeConverterHandler.Value;
			}
			set
			{
				this._xamlSetTypeConverterHandler.Value = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0002FBB3 File Offset: 0x0002E9B3
		internal bool XamlSetTypeConverterHandlerIsSet
		{
			get
			{
				return this._xamlSetTypeConverterHandler.IsSet;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0002FBC0 File Offset: 0x0002E9C0
		internal bool TryGetPositionalParameters(int paramCount, out IList<XamlType> result)
		{
			result = null;
			if (this._positionalParameterTypes == null)
			{
				if (this.IsUnknown)
				{
					return true;
				}
				Interlocked.CompareExchange<TypeReflector.ThreadSafeDictionary<int, IList<XamlType>>>(ref this._positionalParameterTypes, new TypeReflector.ThreadSafeDictionary<int, IList<XamlType>>(), null);
			}
			return this._positionalParameterTypes.TryGetValue(paramCount, out result);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0002FBF6 File Offset: 0x0002E9F6
		internal IList<XamlType> TryAddPositionalParameters(int paramCount, IList<XamlType> paramList)
		{
			return this._positionalParameterTypes.TryAdd(paramCount, paramList);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0002FC08 File Offset: 0x0002EA08
		internal bool TryGetAliasedProperty(XamlDirective directive, out XamlMember member)
		{
			member = null;
			if (this.IsUnknown)
			{
				return true;
			}
			bool result = false;
			if (directive == XamlLanguage.Key)
			{
				result = this._dictionaryKeyProperty.IsSet;
				member = this._dictionaryKeyProperty.Value;
			}
			else if (directive == XamlLanguage.Name)
			{
				result = this._runtimeNameProperty.IsSet;
				member = this._runtimeNameProperty.Value;
			}
			else if (directive == XamlLanguage.Uid)
			{
				result = this._uidProperty.IsSet;
				member = this._uidProperty.Value;
			}
			else if (directive == XamlLanguage.Lang)
			{
				result = this._xmlLangProperty.IsSet;
				member = this._xmlLangProperty.Value;
			}
			else if (this._aliasedProperties != null)
			{
				result = this._aliasedProperties.TryGetValue(directive, out member);
			}
			return result;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0002FCE0 File Offset: 0x0002EAE0
		internal void TryAddAliasedProperty(XamlDirective directive, XamlMember member)
		{
			if (directive == XamlLanguage.Key)
			{
				this._dictionaryKeyProperty.Value = member;
				return;
			}
			if (directive == XamlLanguage.Name)
			{
				this._runtimeNameProperty.Value = member;
				return;
			}
			if (directive == XamlLanguage.Uid)
			{
				this._uidProperty.Value = member;
				return;
			}
			if (directive == XamlLanguage.Lang)
			{
				this._xmlLangProperty.Value = member;
				return;
			}
			if (this._aliasedProperties == null)
			{
				ConcurrentDictionary<XamlDirective, XamlMember> value = XamlSchemaContext.CreateDictionary<XamlDirective, XamlMember>();
				Interlocked.CompareExchange<ConcurrentDictionary<XamlDirective, XamlMember>>(ref this._aliasedProperties, value, null);
			}
			this._aliasedProperties.TryAdd(directive, member);
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0002FD7F File Offset: 0x0002EB7F
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0002FD8C File Offset: 0x0002EB8C
		internal MethodInfo AddMethod
		{
			get
			{
				return this._addMethod.Value;
			}
			set
			{
				this._addMethod.Value = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0002FD9A File Offset: 0x0002EB9A
		internal bool AddMethodIsSet
		{
			get
			{
				return this._addMethod.IsSet;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0002FDA7 File Offset: 0x0002EBA7
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0002FDB4 File Offset: 0x0002EBB4
		internal MethodInfo GetEnumeratorMethod
		{
			get
			{
				return this._getEnumeratorMethod.Value;
			}
			set
			{
				this._getEnumeratorMethod.Value = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0002FDC2 File Offset: 0x0002EBC2
		internal bool GetEnumeratorMethodIsSet
		{
			get
			{
				return this._getEnumeratorMethod.IsSet;
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0002FDD0 File Offset: 0x0002EBD0
		internal static XamlMember LookupNameScopeProperty(XamlType xamlType)
		{
			if (xamlType.UnderlyingType == null)
			{
				return null;
			}
			NameScopePropertyAttribute nameScopePropertyAttribute = TypeReflector.GetCustomAttribute(typeof(NameScopePropertyAttribute), xamlType.UnderlyingType) as NameScopePropertyAttribute;
			if (nameScopePropertyAttribute != null)
			{
				Type type = nameScopePropertyAttribute.Type;
				string name = nameScopePropertyAttribute.Name;
				XamlMember result;
				if (type != null)
				{
					result = xamlType.SchemaContext.GetXamlType(type).GetAttachableMember(name);
				}
				else
				{
					result = xamlType.GetMember(name);
				}
				return result;
			}
			return null;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0002FE44 File Offset: 0x0002EC44
		internal PropertyInfo LookupProperty(string name)
		{
			PropertyInfo propertyInfo = this.GetNonIndexerProperty(name);
			if (propertyInfo != null && TypeReflector.IsPrivate(propertyInfo))
			{
				propertyInfo = null;
			}
			return propertyInfo;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0002FE70 File Offset: 0x0002EC70
		internal EventInfo LookupEvent(string name)
		{
			EventInfo eventInfo = this.UnderlyingType.GetEvent(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (eventInfo != null && TypeReflector.IsPrivate(eventInfo))
			{
				eventInfo = null;
			}
			return eventInfo;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0002FEA0 File Offset: 0x0002ECA0
		internal void LookupAllMembers(out ICollection<PropertyInfo> newProperties, out ICollection<EventInfo> newEvents, out List<XamlMember> knownMembers)
		{
			PropertyInfo[] properties = this.UnderlyingType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			EventInfo[] events = this.UnderlyingType.GetEvents(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			knownMembers = new List<XamlMember>(properties.Length + events.Length);
			newProperties = this.FilterProperties(properties, knownMembers, true);
			newEvents = this.FilterEvents(events, knownMembers);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0002FEF0 File Offset: 0x0002ECF0
		internal IList<PropertyInfo> LookupRemainingProperties()
		{
			PropertyInfo[] properties = this.UnderlyingType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return this.FilterProperties(properties, null, false);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0002FF14 File Offset: 0x0002ED14
		private IList<PropertyInfo> FilterProperties(PropertyInfo[] propList, List<XamlMember> knownMembers, bool skipKnownNegatives)
		{
			Dictionary<string, PropertyInfo> dictionary = new Dictionary<string, PropertyInfo>(propList.Length);
			foreach (PropertyInfo propertyInfo in propList)
			{
				if (propertyInfo.GetIndexParameters().Length == 0)
				{
					XamlMember xamlMember;
					if (this._nonAttachableMemberCache.TryGetValue(propertyInfo.Name, out xamlMember))
					{
						if (xamlMember != null)
						{
							if (knownMembers != null)
							{
								knownMembers.Add(xamlMember);
								goto IL_8C;
							}
							goto IL_8C;
						}
						else if (skipKnownNegatives)
						{
							goto IL_8C;
						}
					}
					PropertyInfo propertyInfo2;
					if (dictionary.TryGetValue(propertyInfo.Name, out propertyInfo2))
					{
						if (propertyInfo2.DeclaringType.IsAssignableFrom(propertyInfo.DeclaringType))
						{
							dictionary[propertyInfo.Name] = propertyInfo;
						}
					}
					else
					{
						dictionary.Add(propertyInfo.Name, propertyInfo);
					}
				}
				IL_8C:;
			}
			if (dictionary.Count == 0)
			{
				return null;
			}
			List<PropertyInfo> list = new List<PropertyInfo>(dictionary.Count);
			foreach (PropertyInfo propertyInfo3 in dictionary.Values)
			{
				if (!TypeReflector.IsPrivate(propertyInfo3))
				{
					list.Add(propertyInfo3);
				}
			}
			return list;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00030024 File Offset: 0x0002EE24
		private ICollection<EventInfo> FilterEvents(EventInfo[] eventList, List<XamlMember> knownMembers)
		{
			Dictionary<string, EventInfo> dictionary = new Dictionary<string, EventInfo>(eventList.Length);
			foreach (EventInfo eventInfo in eventList)
			{
				XamlMember xamlMember;
				EventInfo eventInfo2;
				if (this._nonAttachableMemberCache.TryGetValue(eventInfo.Name, out xamlMember))
				{
					if (xamlMember != null)
					{
						knownMembers.Add(xamlMember);
					}
				}
				else if (dictionary.TryGetValue(eventInfo.Name, out eventInfo2))
				{
					if (eventInfo2.DeclaringType.IsAssignableFrom(eventInfo.DeclaringType))
					{
						dictionary[eventInfo.Name] = eventInfo;
					}
				}
				else
				{
					dictionary.Add(eventInfo.Name, eventInfo);
				}
			}
			if (dictionary.Count == 0)
			{
				return null;
			}
			List<EventInfo> list = new List<EventInfo>(dictionary.Count);
			foreach (EventInfo eventInfo3 in dictionary.Values)
			{
				if (!TypeReflector.IsPrivate(eventInfo3))
				{
					list.Add(eventInfo3);
				}
			}
			return list;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00030120 File Offset: 0x0002EF20
		private PropertyInfo GetNonIndexerProperty(string name)
		{
			PropertyInfo propertyInfo = null;
			foreach (PropertyInfo propertyInfo2 in this.UnderlyingType.GetMember(name, MemberTypes.Property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (propertyInfo2.GetIndexParameters().Length == 0 && (propertyInfo == null || propertyInfo.DeclaringType.IsAssignableFrom(propertyInfo2.DeclaringType)))
				{
					propertyInfo = propertyInfo2;
				}
			}
			return propertyInfo;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0003017F File Offset: 0x0002EF7F
		private static bool IsPrivate(PropertyInfo pi)
		{
			return TypeReflector.IsPrivateOrNull(pi.GetGetMethod(true)) && TypeReflector.IsPrivateOrNull(pi.GetSetMethod(true));
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0003019D File Offset: 0x0002EF9D
		private static bool IsPrivate(EventInfo ei)
		{
			return TypeReflector.IsPrivateOrNull(ei.GetAddMethod(true));
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000301AB File Offset: 0x0002EFAB
		private static bool IsPrivateOrNull(MethodInfo mi)
		{
			return mi == null || mi.IsPrivate;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000301C0 File Offset: 0x0002EFC0
		private void PickAttachablePropertyAccessors(List<MethodInfo> getters, List<MethodInfo> setters, out MethodInfo getter, out MethodInfo setter)
		{
			List<KeyValuePair<MethodInfo, MethodInfo>> list = new List<KeyValuePair<MethodInfo, MethodInfo>>();
			if (setters != null && getters != null)
			{
				foreach (MethodInfo methodInfo in setters)
				{
					foreach (MethodInfo methodInfo2 in getters)
					{
						ParameterInfo[] parameters = methodInfo2.GetParameters();
						ParameterInfo[] parameters2 = methodInfo.GetParameters();
						if (parameters[0].ParameterType == parameters2[0].ParameterType && methodInfo2.ReturnType == parameters2[1].ParameterType)
						{
							list.Add(new KeyValuePair<MethodInfo, MethodInfo>(methodInfo2, methodInfo));
						}
					}
				}
			}
			if (list.Count > 0)
			{
				getter = list[0].Key;
				setter = list[0].Value;
				return;
			}
			if (setters == null || setters.Count == 0 || (getters != null && getters.Count > 0 && this.UnderlyingType.IsVisible && getters[0].IsPublic && !setters[0].IsPublic))
			{
				getter = getters[0];
				setter = null;
				return;
			}
			getter = null;
			setter = setters[0];
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00030328 File Offset: 0x0002F128
		private MethodInfo PickAttachableEventAdder(IEnumerable<MethodInfo> adders)
		{
			if (adders != null)
			{
				foreach (MethodInfo methodInfo in adders)
				{
					if (!methodInfo.IsPrivate)
					{
						return methodInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0003037C File Offset: 0x0002F17C
		internal bool LookupAttachableProperty(string name, out MethodInfo getter, out MethodInfo setter)
		{
			List<MethodInfo> list = this.LookupStaticSetters(name);
			List<MethodInfo> list2 = this.LookupStaticGetters(name);
			if ((list == null || list.Count == 0) && (list2 == null || list2.Count == 0))
			{
				getter = null;
				setter = null;
				return false;
			}
			this.PickAttachablePropertyAccessors(list2, list, out getter, out setter);
			return true;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000303C4 File Offset: 0x0002F1C4
		internal MethodInfo LookupAttachableEvent(string name)
		{
			List<MethodInfo> list = this.LookupStaticAdders(name);
			if (list == null || list.Count == 0)
			{
				return null;
			}
			return this.PickAttachableEventAdder(list);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000303F0 File Offset: 0x0002F1F0
		private void LookupAllStaticAccessors(out Dictionary<string, List<MethodInfo>> getters, out Dictionary<string, List<MethodInfo>> setters, out Dictionary<string, List<MethodInfo>> adders)
		{
			getters = new Dictionary<string, List<MethodInfo>>();
			setters = new Dictionary<string, List<MethodInfo>>();
			adders = new Dictionary<string, List<MethodInfo>>();
			MethodInfo[] methods = this.UnderlyingType.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			if (this.UnderlyingType.IsVisible)
			{
				this.LookupAllStaticAccessorsHelper(methods, getters, setters, adders, true);
				return;
			}
			this.LookupAllStaticAccessorsHelper(methods, getters, setters, adders, false);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0003044C File Offset: 0x0002F24C
		private void LookupAllStaticAccessorsHelper(MethodInfo[] allMethods, Dictionary<string, List<MethodInfo>> getters, Dictionary<string, List<MethodInfo>> setters, Dictionary<string, List<MethodInfo>> adders, bool isUnderlyingTypePublic)
		{
			foreach (MethodInfo methodInfo in allMethods)
			{
				if (!methodInfo.IsPrivate)
				{
					string name;
					if (this.IsAttachablePropertyGetter(methodInfo, out name))
					{
						TypeReflector.AddToMultiDict(getters, name, methodInfo, isUnderlyingTypePublic);
					}
					else if (this.IsAttachablePropertySetter(methodInfo, out name))
					{
						TypeReflector.AddToMultiDict(setters, name, methodInfo, isUnderlyingTypePublic);
					}
					else if (this.IsAttachableEventAdder(methodInfo, out name))
					{
						TypeReflector.AddToMultiDict(adders, name, methodInfo, isUnderlyingTypePublic);
					}
				}
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000304BC File Offset: 0x0002F2BC
		private List<MethodInfo> LookupStaticAdders(string name)
		{
			string name2 = "Add" + name + "Handler";
			MemberInfo[] member = this.UnderlyingType.GetMember(name2, MemberTypes.Method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			List<MethodInfo> list;
			List<MethodInfo> list2;
			this.PrioritizeAccessors(member, true, false, out list, out list2);
			return list ?? list2;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00030500 File Offset: 0x0002F300
		private List<MethodInfo> LookupStaticGetters(string name)
		{
			MemberInfo[] member = this.UnderlyingType.GetMember("Get" + name, MemberTypes.Method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			List<MethodInfo> list;
			List<MethodInfo> list2;
			this.PrioritizeAccessors(member, false, true, out list, out list2);
			return list ?? list2;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0003053C File Offset: 0x0002F33C
		private List<MethodInfo> LookupStaticSetters(string name)
		{
			MemberInfo[] member = this.UnderlyingType.GetMember("Set" + name, MemberTypes.Method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			List<MethodInfo> list;
			List<MethodInfo> list2;
			this.PrioritizeAccessors(member, false, false, out list, out list2);
			return list ?? list2;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00030578 File Offset: 0x0002F378
		private void PrioritizeAccessors(MemberInfo[] accessors, bool isEvent, bool isGetter, out List<MethodInfo> preferredAccessors, out List<MethodInfo> otherAccessors)
		{
			preferredAccessors = null;
			otherAccessors = null;
			if (this.UnderlyingType.IsVisible)
			{
				foreach (MethodInfo methodInfo in accessors)
				{
					if (methodInfo.IsPublic && this.IsAttachablePropertyAccessor(isEvent, isGetter, methodInfo))
					{
						if (preferredAccessors == null)
						{
							preferredAccessors = new List<MethodInfo>();
						}
						preferredAccessors.Add(methodInfo);
					}
					else if (!methodInfo.IsPrivate && this.IsAttachablePropertyAccessor(isEvent, isGetter, methodInfo))
					{
						if (otherAccessors == null)
						{
							otherAccessors = new List<MethodInfo>();
						}
						otherAccessors.Add(methodInfo);
					}
				}
				return;
			}
			foreach (MethodInfo methodInfo2 in accessors)
			{
				if (!methodInfo2.IsPrivate && this.IsAttachablePropertyAccessor(isEvent, isGetter, methodInfo2))
				{
					if (preferredAccessors == null)
					{
						preferredAccessors = new List<MethodInfo>();
					}
					preferredAccessors.Add(methodInfo2);
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0003064A File Offset: 0x0002F44A
		private bool IsAttachablePropertyAccessor(bool isEvent, bool isGetter, MethodInfo accessor)
		{
			if (isEvent)
			{
				return this.IsAttachableEventAdder(accessor);
			}
			if (isGetter)
			{
				return this.IsAttachablePropertyGetter(accessor);
			}
			return this.IsAttachablePropertySetter(accessor);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0003066C File Offset: 0x0002F46C
		private static void AddToMultiDict(Dictionary<string, List<MethodInfo>> dict, string name, MethodInfo value, bool isUnderlyingTypePublic)
		{
			List<MethodInfo> list;
			if (dict.TryGetValue(name, out list))
			{
				if (!isUnderlyingTypePublic)
				{
					list.Add(value);
					return;
				}
				if (value.IsPublic)
				{
					if (!list[0].IsPublic)
					{
						list.Clear();
					}
					list.Add(value);
					return;
				}
				if (!list[0].IsPublic)
				{
					list.Add(value);
					return;
				}
			}
			else
			{
				list = new List<MethodInfo>();
				dict.Add(name, list);
				list.Add(value);
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000306DE File Offset: 0x0002F4DE
		private bool IsAttachablePropertyGetter(MethodInfo mi, out string name)
		{
			name = null;
			if (!KS.StartsWith(mi.Name, "Get"))
			{
				return false;
			}
			if (!this.IsAttachablePropertyGetter(mi))
			{
				return false;
			}
			name = mi.Name.Substring("Get".Length);
			return true;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0003071A File Offset: 0x0002F51A
		private bool IsAttachablePropertyGetter(MethodInfo mi)
		{
			return mi.GetParameters().Length == 1 && mi.ReturnType != typeof(void);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0003073E File Offset: 0x0002F53E
		private bool IsAttachablePropertySetter(MethodInfo mi, out string name)
		{
			name = null;
			if (!KS.StartsWith(mi.Name, "Set"))
			{
				return false;
			}
			if (!this.IsAttachablePropertySetter(mi))
			{
				return false;
			}
			name = mi.Name.Substring("Set".Length);
			return true;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0003077A File Offset: 0x0002F57A
		private bool IsAttachablePropertySetter(MethodInfo mi)
		{
			return mi.GetParameters().Length == 2;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00030788 File Offset: 0x0002F588
		private bool IsAttachableEventAdder(MethodInfo mi, out string name)
		{
			name = null;
			if (!KS.StartsWith(mi.Name, "Add") || !KS.EndsWith(mi.Name, "Handler"))
			{
				return false;
			}
			if (!this.IsAttachableEventAdder(mi))
			{
				return false;
			}
			name = mi.Name.Substring("Add".Length, mi.Name.Length - "Add".Length - "Handler".Length);
			return true;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00030804 File Offset: 0x0002F604
		private bool IsAttachableEventAdder(MethodInfo mi)
		{
			ParameterInfo[] parameters = mi.GetParameters();
			return parameters.Length == 2 && typeof(Delegate).IsAssignableFrom(parameters[1].ParameterType);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00030838 File Offset: 0x0002F638
		internal IList<XamlMember> LookupAllAttachableMembers(XamlSchemaContext schemaContext)
		{
			List<XamlMember> result = new List<XamlMember>();
			Dictionary<string, List<MethodInfo>> getters;
			Dictionary<string, List<MethodInfo>> setters;
			Dictionary<string, List<MethodInfo>> adders;
			this.LookupAllStaticAccessors(out getters, out setters, out adders);
			this.GetOrCreateAttachableProperties(schemaContext, result, getters, setters);
			this.GetOrCreateAttachableEvents(schemaContext, result, adders);
			return result;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0003086C File Offset: 0x0002F66C
		private void GetOrCreateAttachableProperties(XamlSchemaContext schemaContext, List<XamlMember> result, Dictionary<string, List<MethodInfo>> getters, Dictionary<string, List<MethodInfo>> setters)
		{
			foreach (KeyValuePair<string, List<MethodInfo>> keyValuePair in setters)
			{
				string key = keyValuePair.Key;
				XamlMember xamlMember = null;
				if (!this._attachableMemberCache.TryGetValue(key, out xamlMember))
				{
					List<MethodInfo> getters2;
					getters.TryGetValue(key, out getters2);
					getters.Remove(key);
					MethodInfo getter;
					MethodInfo setter;
					this.PickAttachablePropertyAccessors(getters2, keyValuePair.Value, out getter, out setter);
					xamlMember = schemaContext.GetAttachableProperty(key, getter, setter);
					if (xamlMember.IsReadOnly && !xamlMember.Type.IsUsableAsReadOnly)
					{
						xamlMember = null;
					}
				}
				if (xamlMember != null)
				{
					result.Add(xamlMember);
				}
			}
			foreach (KeyValuePair<string, List<MethodInfo>> keyValuePair2 in getters)
			{
				string key2 = keyValuePair2.Key;
				XamlMember item = null;
				if (!this._attachableMemberCache.TryGetValue(key2, out item))
				{
					item = schemaContext.GetAttachableProperty(key2, keyValuePair2.Value[0], null);
				}
				result.Add(item);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000309A0 File Offset: 0x0002F7A0
		private void GetOrCreateAttachableEvents(XamlSchemaContext schemaContext, List<XamlMember> result, Dictionary<string, List<MethodInfo>> adders)
		{
			foreach (KeyValuePair<string, List<MethodInfo>> keyValuePair in adders)
			{
				string key = keyValuePair.Key;
				XamlMember xamlMember = null;
				if (!this._attachableMemberCache.TryGetValue(key, out xamlMember))
				{
					MethodInfo adder = this.PickAttachableEventAdder(keyValuePair.Value);
					xamlMember = schemaContext.GetAttachableEvent(key, adder);
				}
				if (xamlMember != null)
				{
					result.Add(xamlMember);
				}
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00030A2C File Offset: 0x0002F82C
		internal bool? GetFlag(BoolTypeBits typeBit)
		{
			return Reflector.GetFlag(this._boolTypeBits, (int)typeBit);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00030A3A File Offset: 0x0002F83A
		internal void SetFlag(BoolTypeBits typeBit, bool value)
		{
			Reflector.SetFlag(ref this._boolTypeBits, (int)typeBit, value);
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00030A49 File Offset: 0x0002F849
		protected override MemberInfo Member
		{
			get
			{
				return this.UnderlyingType;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00030A54 File Offset: 0x0002F854
		private static object GetCustomAttribute(Type attrType, Type reflectedType)
		{
			object[] customAttributes = reflectedType.GetCustomAttributes(attrType, true);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			if (customAttributes.Length > 1)
			{
				throw new XamlSchemaException(SR.Get("TooManyAttributesOnType", new object[]
				{
					reflectedType.Name,
					attrType.Name
				}));
			}
			return customAttributes[0];
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00030AA4 File Offset: 0x0002F8A4
		private static TypeReflector.TypeVisibility GetVisibility(Type type)
		{
			bool flag = false;
			while (type.IsNested)
			{
				if (type.IsNestedAssembly || type.IsNestedFamORAssem)
				{
					flag = true;
				}
				else if (!type.IsNestedPublic)
				{
					return TypeReflector.TypeVisibility.NotVisible;
				}
				type = type.DeclaringType;
			}
			if (!type.IsNotPublic && !flag)
			{
				return TypeReflector.TypeVisibility.Public;
			}
			return TypeReflector.TypeVisibility.Internal;
		}

		// Token: 0x0400034C RID: 844
		private const XamlCollectionKind XamlCollectionKindInvalid = (XamlCollectionKind)255;

		// Token: 0x0400034D RID: 845
		private const BindingFlags AllProperties_BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x0400034E RID: 846
		private const BindingFlags AttachableProperties_BF = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

		// Token: 0x0400034F RID: 847
		private static TypeReflector s_UnknownReflector;

		// Token: 0x04000350 RID: 848
		private TypeReflector.ThreadSafeDictionary<string, XamlMember> _nonAttachableMemberCache;

		// Token: 0x04000351 RID: 849
		private TypeReflector.ThreadSafeDictionary<string, XamlMember> _attachableMemberCache;

		// Token: 0x04000352 RID: 850
		private int _boolTypeBits;

		// Token: 0x04000353 RID: 851
		private TypeReflector.ThreadSafeDictionary<int, IList<XamlType>> _positionalParameterTypes;

		// Token: 0x04000354 RID: 852
		private ConcurrentDictionary<XamlDirective, XamlMember> _aliasedProperties;

		// Token: 0x04000355 RID: 853
		private XamlCollectionKind _collectionKind;

		// Token: 0x04000356 RID: 854
		private NullableReference<XamlMember> _contentProperty;

		// Token: 0x04000357 RID: 855
		private NullableReference<XamlMember> _runtimeNameProperty;

		// Token: 0x04000358 RID: 856
		private NullableReference<XamlMember> _xmlLangProperty;

		// Token: 0x04000359 RID: 857
		private NullableReference<XamlMember> _dictionaryKeyProperty;

		// Token: 0x0400035A RID: 858
		private NullableReference<XamlMember> _uidProperty;

		// Token: 0x0400035B RID: 859
		private NullableReference<MethodInfo> _isReadOnlyMethod;

		// Token: 0x0400035C RID: 860
		private NullableReference<XamlValueConverter<TypeConverter>> _typeConverter;

		// Token: 0x0400035D RID: 861
		private NullableReference<XamlValueConverter<ValueSerializer>> _valueSerializer;

		// Token: 0x0400035E RID: 862
		private NullableReference<XamlValueConverter<XamlDeferringLoader>> _deferringLoader;

		// Token: 0x0400035F RID: 863
		private NullableReference<EventHandler<XamlSetMarkupExtensionEventArgs>> _xamlSetMarkupExtensionHandler;

		// Token: 0x04000360 RID: 864
		private NullableReference<EventHandler<XamlSetTypeConverterEventArgs>> _xamlSetTypeConverterHandler;

		// Token: 0x04000361 RID: 865
		private NullableReference<MethodInfo> _addMethod;

		// Token: 0x04000362 RID: 866
		private NullableReference<XamlType> _baseType;

		// Token: 0x04000363 RID: 867
		private NullableReference<MethodInfo> _getEnumeratorMethod;

		// Token: 0x02000133 RID: 307
		private enum TypeVisibility
		{
			// Token: 0x040005BC RID: 1468
			NotVisible,
			// Token: 0x040005BD RID: 1469
			Internal,
			// Token: 0x040005BE RID: 1470
			Public
		}

		// Token: 0x02000134 RID: 308
		internal class ThreadSafeDictionary<K, V> : Dictionary<K, V> where V : class
		{
			// Token: 0x06000D40 RID: 3392 RVA: 0x00044D4A File Offset: 0x00043B4A
			internal ThreadSafeDictionary()
			{
			}

			// Token: 0x17000397 RID: 919
			// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00044D52 File Offset: 0x00043B52
			// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00044D5C File Offset: 0x00043B5C
			public bool IsComplete
			{
				get
				{
					return this._isComplete;
				}
				set
				{
					lock (this)
					{
						this.SetComplete();
					}
				}
			}

			// Token: 0x06000D43 RID: 3395 RVA: 0x00044D98 File Offset: 0x00043B98
			public new bool TryGetValue(K name, out V member)
			{
				bool result;
				lock (this)
				{
					result = base.TryGetValue(name, out member);
				}
				return result;
			}

			// Token: 0x06000D44 RID: 3396 RVA: 0x00044DD8 File Offset: 0x00043BD8
			public new V TryAdd(K name, V member)
			{
				V result;
				lock (this)
				{
					V v;
					if (!base.TryGetValue(name, out v))
					{
						if (!this.IsComplete)
						{
							base.Add(name, member);
						}
						v = member;
					}
					result = v;
				}
				return result;
			}

			// Token: 0x06000D45 RID: 3397 RVA: 0x00044E30 File Offset: 0x00043C30
			private void SetComplete()
			{
				List<K> list = null;
				foreach (KeyValuePair<K, V> keyValuePair in this)
				{
					if (keyValuePair.Value == null)
					{
						if (list == null)
						{
							list = new List<K>();
						}
						list.Add(keyValuePair.Key);
					}
				}
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						base.Remove(list[i]);
					}
				}
				this._isComplete = true;
			}

			// Token: 0x040005BF RID: 1471
			private bool _isComplete;
		}
	}
}
