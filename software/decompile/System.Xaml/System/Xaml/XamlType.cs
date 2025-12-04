using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Markup;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x0200004D RID: 77
	public class XamlType : IEquatable<XamlType>
	{
		// Token: 0x0600034D RID: 845 RVA: 0x000250D2 File Offset: 0x00023ED2
		protected XamlType(string typeName, IList<XamlType> typeArguments, XamlSchemaContext schemaContext)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this._name = typeName;
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._schemaContext = schemaContext;
			this._typeArguments = XamlType.GetTypeArguments(typeArguments);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00025114 File Offset: 0x00023F14
		public XamlType(string unknownTypeNamespace, string unknownTypeName, IList<XamlType> typeArguments, XamlSchemaContext schemaContext)
		{
			if (unknownTypeNamespace == null)
			{
				throw new ArgumentNullException("unknownTypeNamespace");
			}
			if (unknownTypeName == null)
			{
				throw new ArgumentNullException("unknownTypeName");
			}
			this._name = unknownTypeName;
			this._namespaces = new ReadOnlyCollection<string>(new string[]
			{
				unknownTypeNamespace
			});
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._schemaContext = schemaContext;
			this._typeArguments = XamlType.GetTypeArguments(typeArguments);
			this._reflector = TypeReflector.UnknownReflector;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0002518E File Offset: 0x00023F8E
		public XamlType(Type underlyingType, XamlSchemaContext schemaContext) : this(underlyingType, schemaContext, null)
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00025199 File Offset: 0x00023F99
		public XamlType(Type underlyingType, XamlSchemaContext schemaContext, XamlTypeInvoker invoker) : this(null, underlyingType, schemaContext, invoker, null)
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000251A8 File Offset: 0x00023FA8
		internal XamlType(string alias, Type underlyingType, XamlSchemaContext schemaContext, XamlTypeInvoker invoker, TypeReflector reflector)
		{
			if (underlyingType == null)
			{
				throw new ArgumentNullException("underlyingType");
			}
			this._reflector = (reflector ?? new TypeReflector(underlyingType));
			this._name = (alias ?? XamlType.GetTypeName(underlyingType));
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._schemaContext = schemaContext;
			this._typeArguments = XamlType.GetTypeArguments(underlyingType, schemaContext);
			this._underlyingType.Value = underlyingType;
			this._reflector.Invoker = invoker;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0002522E File Offset: 0x0002402E
		public XamlType BaseType
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.BaseTypeIsSet)
				{
					this._reflector.BaseType = this.LookupBaseType();
				}
				return this._reflector.BaseType;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0002525F File Offset: 0x0002405F
		public XamlTypeInvoker Invoker
		{
			get
			{
				this.EnsureReflector();
				if (this._reflector.Invoker == null)
				{
					this._reflector.Invoker = (this.LookupInvoker() ?? XamlTypeInvoker.UnknownInvoker);
				}
				return this._reflector.Invoker;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00025299 File Offset: 0x00024099
		public bool IsNameValid
		{
			get
			{
				if (this._isNameValid == ThreeValuedBool.NotSet)
				{
					this._isNameValid = (XamlName.IsValidXamlName(this._name) ? ThreeValuedBool.True : ThreeValuedBool.False);
				}
				return this._isNameValid == ThreeValuedBool.True;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000252C3 File Offset: 0x000240C3
		public bool IsUnknown
		{
			get
			{
				this.EnsureReflector();
				return this._reflector.IsUnknown;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000356 RID: 854 RVA: 0x000252D6 File Offset: 0x000240D6
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000357 RID: 855 RVA: 0x000252E0 File Offset: 0x000240E0
		public string PreferredXamlNamespace
		{
			get
			{
				IList<string> xamlNamespaces = this.GetXamlNamespaces();
				if (xamlNamespaces.Count > 0)
				{
					return xamlNamespaces[0];
				}
				return null;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00025306 File Offset: 0x00024106
		public IList<XamlType> TypeArguments
		{
			get
			{
				return this._typeArguments;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0002530E File Offset: 0x0002410E
		public Type UnderlyingType
		{
			get
			{
				if (!this._underlyingType.IsSet)
				{
					this._underlyingType.SetIfNull(this.LookupUnderlyingType());
				}
				return this._underlyingType.Value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00025339 File Offset: 0x00024139
		internal NullableReference<Type> UnderlyingTypeInternal
		{
			get
			{
				return this._underlyingType;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00025341 File Offset: 0x00024141
		public bool ConstructionRequiresArguments
		{
			get
			{
				return this.GetFlag(BoolTypeBits.ConstructionRequiresArguments);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0002534B File Offset: 0x0002414B
		public bool IsArray
		{
			get
			{
				return this.GetCollectionKind() == XamlCollectionKind.Array;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00025356 File Offset: 0x00024156
		public bool IsCollection
		{
			get
			{
				return this.GetCollectionKind() == XamlCollectionKind.Collection;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00025361 File Offset: 0x00024161
		public bool IsConstructible
		{
			get
			{
				return this.GetFlag(BoolTypeBits.Constructible);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0002536A File Offset: 0x0002416A
		public bool IsDictionary
		{
			get
			{
				return this.GetCollectionKind() == XamlCollectionKind.Dictionary;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00025375 File Offset: 0x00024175
		public bool IsGeneric
		{
			get
			{
				return this.TypeArguments != null;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00025380 File Offset: 0x00024180
		public bool IsMarkupExtension
		{
			get
			{
				return this.GetFlag(BoolTypeBits.MarkupExtension);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00025389 File Offset: 0x00024189
		public bool IsNameScope
		{
			get
			{
				return this.GetFlag(BoolTypeBits.NameScope);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00025393 File Offset: 0x00024193
		public bool IsNullable
		{
			get
			{
				return this.GetFlag(BoolTypeBits.Nullable);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0002539C File Offset: 0x0002419C
		public bool IsPublic
		{
			get
			{
				return this.GetFlag(BoolTypeBits.Public);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000253A6 File Offset: 0x000241A6
		public bool IsUsableDuringInitialization
		{
			get
			{
				return this.GetFlag(BoolTypeBits.UsableDuringInitialization);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000253B3 File Offset: 0x000241B3
		public bool IsWhitespaceSignificantCollection
		{
			get
			{
				return this.GetFlag(BoolTypeBits.WhitespaceSignificantCollection);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000253C0 File Offset: 0x000241C0
		public bool IsXData
		{
			get
			{
				return this.GetFlag(BoolTypeBits.XmlData);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000368 RID: 872 RVA: 0x000253C9 File Offset: 0x000241C9
		public bool TrimSurroundingWhitespace
		{
			get
			{
				return this.GetFlag(BoolTypeBits.TrimSurroundingWhitespace);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000253D6 File Offset: 0x000241D6
		public bool IsAmbient
		{
			get
			{
				return this.GetFlag(BoolTypeBits.Ambient);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000253E4 File Offset: 0x000241E4
		public XamlType KeyType
		{
			get
			{
				if (!this.IsDictionary)
				{
					return null;
				}
				if (this._reflector.KeyType == null)
				{
					this._reflector.KeyType = (this.LookupKeyType() ?? XamlLanguage.Object);
				}
				return this._reflector.KeyType;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00025434 File Offset: 0x00024234
		public XamlType ItemType
		{
			get
			{
				if (this.GetCollectionKind() == XamlCollectionKind.None)
				{
					return null;
				}
				if (this._reflector.ItemType == null)
				{
					this._reflector.ItemType = (this.LookupItemType() ?? XamlLanguage.Object);
				}
				return this._reflector.ItemType;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00025484 File Offset: 0x00024284
		public IList<XamlType> AllowedContentTypes
		{
			get
			{
				XamlCollectionKind collectionKind = this.GetCollectionKind();
				if (collectionKind != XamlCollectionKind.Collection && collectionKind != XamlCollectionKind.Dictionary)
				{
					return null;
				}
				if (this._reflector.AllowedContentTypes == null)
				{
					this._reflector.AllowedContentTypes = (this.LookupAllowedContentTypes() ?? XamlType.EmptyList<XamlType>.Value);
				}
				return this._reflector.AllowedContentTypes;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000254D4 File Offset: 0x000242D4
		public IList<XamlType> ContentWrappers
		{
			get
			{
				if (!this.IsCollection)
				{
					return null;
				}
				if (this._reflector.ContentWrappers == null)
				{
					this._reflector.ContentWrappers = (this.LookupContentWrappers() ?? XamlType.EmptyList<XamlType>.Value);
				}
				return this._reflector.ContentWrappers;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00025512 File Offset: 0x00024312
		public XamlValueConverter<TypeConverter> TypeConverter
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.TypeConverterIsSet)
				{
					this._reflector.TypeConverter = this.LookupTypeConverter();
				}
				return this._reflector.TypeConverter;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00025543 File Offset: 0x00024343
		public XamlValueConverter<ValueSerializer> ValueSerializer
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.ValueSerializerIsSet)
				{
					this._reflector.ValueSerializer = this.LookupValueSerializer();
				}
				return this._reflector.ValueSerializer;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00025574 File Offset: 0x00024374
		public XamlMember ContentProperty
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.ContentPropertyIsSet)
				{
					this._reflector.ContentProperty = this.LookupContentProperty();
				}
				return this._reflector.ContentProperty;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000255A5 File Offset: 0x000243A5
		public XamlValueConverter<XamlDeferringLoader> DeferringLoader
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.DeferringLoaderIsSet)
				{
					this._reflector.DeferringLoader = this.LookupDeferringLoader();
				}
				return this._reflector.DeferringLoader;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000255D8 File Offset: 0x000243D8
		public XamlType MarkupExtensionReturnType
		{
			get
			{
				if (!this.IsMarkupExtension)
				{
					return null;
				}
				if (this._reflector.MarkupExtensionReturnType == null)
				{
					this._reflector.MarkupExtensionReturnType = (this.LookupMarkupExtensionReturnType() ?? XamlLanguage.Object);
				}
				return this._reflector.MarkupExtensionReturnType;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00025627 File Offset: 0x00024427
		public XamlSchemaContext SchemaContext
		{
			get
			{
				return this._schemaContext;
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00025630 File Offset: 0x00024430
		public XamlMember GetMember(string name)
		{
			this.EnsureReflector();
			XamlMember xamlMember;
			if (!this._reflector.Members.TryGetValue(name, out xamlMember) && !this._reflector.Members.IsComplete)
			{
				xamlMember = this.LookupMember(name, false);
				xamlMember = this._reflector.Members.TryAdd(name, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00025688 File Offset: 0x00024488
		public ICollection<XamlMember> GetAllMembers()
		{
			this.EnsureReflector();
			if (!this._reflector.Members.IsComplete)
			{
				IEnumerable<XamlMember> enumerable = this.LookupAllMembers();
				if (enumerable != null)
				{
					foreach (XamlMember xamlMember in enumerable)
					{
						this._reflector.Members.TryAdd(xamlMember.Name, xamlMember);
					}
					this._reflector.Members.IsComplete = true;
				}
			}
			return this._reflector.Members.Values;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00025724 File Offset: 0x00024524
		public XamlMember GetAliasedProperty(XamlDirective directive)
		{
			this.EnsureReflector();
			XamlMember xamlMember;
			if (!this._reflector.TryGetAliasedProperty(directive, out xamlMember))
			{
				xamlMember = this.LookupAliasedProperty(directive);
				this._reflector.TryAddAliasedProperty(directive, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00025760 File Offset: 0x00024560
		public XamlMember GetAttachableMember(string name)
		{
			this.EnsureReflector();
			XamlMember xamlMember;
			if (!this._reflector.AttachableMembers.TryGetValue(name, out xamlMember) && !this._reflector.AttachableMembers.IsComplete)
			{
				xamlMember = this.LookupAttachableMember(name);
				xamlMember = this._reflector.AttachableMembers.TryAdd(name, xamlMember);
			}
			return xamlMember;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000257B8 File Offset: 0x000245B8
		public ICollection<XamlMember> GetAllAttachableMembers()
		{
			this.EnsureReflector();
			if (!this._reflector.AttachableMembers.IsComplete)
			{
				IEnumerable<XamlMember> enumerable = this.LookupAllAttachableMembers();
				if (enumerable != null)
				{
					foreach (XamlMember xamlMember in enumerable)
					{
						this._reflector.AttachableMembers.TryAdd(xamlMember.Name, xamlMember);
					}
				}
				this._reflector.AttachableMembers.IsComplete = true;
			}
			return this._reflector.AttachableMembers.Values;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00025854 File Offset: 0x00024654
		public virtual bool CanAssignTo(XamlType xamlType)
		{
			if (xamlType == null)
			{
				return false;
			}
			Type underlyingType = xamlType.UnderlyingType;
			XamlType xamlType2 = this;
			Type underlyingType2;
			for (;;)
			{
				underlyingType2 = xamlType2.UnderlyingType;
				if (underlyingType != null && underlyingType2 != null)
				{
					break;
				}
				if (xamlType2 == xamlType)
				{
					return true;
				}
				xamlType2 = xamlType2.BaseType;
				if (!(xamlType2 != null))
				{
					return false;
				}
			}
			if (underlyingType2.Assembly.ReflectionOnly && underlyingType.Assembly == typeof(XamlType).Assembly)
			{
				return LooseTypeExtensions.IsAssemblyQualifiedNameAssignableFrom(underlyingType, underlyingType2);
			}
			return underlyingType.IsAssignableFrom(underlyingType2);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000258E0 File Offset: 0x000246E0
		public IList<XamlType> GetPositionalParameters(int parameterCount)
		{
			this.EnsureReflector();
			IList<XamlType> list;
			if (!this._reflector.TryGetPositionalParameters(parameterCount, out list))
			{
				list = this.LookupPositionalParameters(parameterCount);
				list = this._reflector.TryAddPositionalParameters(parameterCount, list);
			}
			return list;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0002591C File Offset: 0x0002471C
		public virtual IList<string> GetXamlNamespaces()
		{
			if (this._namespaces == null)
			{
				this._namespaces = this._schemaContext.GetXamlNamespaces(this);
				if (this._namespaces == null)
				{
					this._namespaces = new ReadOnlyCollection<string>(new string[]
					{
						string.Empty
					});
				}
			}
			return this._namespaces;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0002596C File Offset: 0x0002476C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AppendTypeName(stringBuilder, false);
			return stringBuilder.ToString();
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00025990 File Offset: 0x00024790
		internal bool IsUsableAsReadOnly
		{
			get
			{
				XamlCollectionKind collectionKind = this.GetCollectionKind();
				return collectionKind == XamlCollectionKind.Collection || collectionKind == XamlCollectionKind.Dictionary || this.IsXData;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000259B4 File Offset: 0x000247B4
		internal MethodInfo IsReadOnlyMethod
		{
			get
			{
				if (this.ItemType == null || this.UnderlyingType == null)
				{
					return null;
				}
				if (!this._reflector.IsReadOnlyMethodIsSet)
				{
					if (this.UnderlyingType != null && this.ItemType.UnderlyingType != null)
					{
						this._reflector.IsReadOnlyMethod = CollectionReflector.GetIsReadOnlyMethod(this.UnderlyingType, this.ItemType.UnderlyingType);
					}
					else
					{
						this._reflector.IsReadOnlyMethod = null;
					}
				}
				return this._reflector.IsReadOnlyMethod;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00025A47 File Offset: 0x00024847
		internal EventHandler<XamlSetMarkupExtensionEventArgs> SetMarkupExtensionHandler
		{
			get
			{
				if (!this._reflector.XamlSetMarkupExtensionHandlerIsSet)
				{
					this._reflector.XamlSetMarkupExtensionHandler = this.LookupSetMarkupExtensionHandler();
				}
				return this._reflector.XamlSetMarkupExtensionHandler;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00025A72 File Offset: 0x00024872
		internal EventHandler<XamlSetTypeConverterEventArgs> SetTypeConverterHandler
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.XamlSetTypeConverterHandlerIsSet)
				{
					this._reflector.XamlSetTypeConverterHandler = this.LookupSetTypeConverterHandler();
				}
				return this._reflector.XamlSetTypeConverterHandler;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00025AA4 File Offset: 0x000248A4
		internal MethodInfo AddMethod
		{
			get
			{
				if (this.UnderlyingType == null)
				{
					return null;
				}
				this.EnsureReflector();
				if (!this._reflector.AddMethodIsSet)
				{
					XamlCollectionKind collectionKind = this.GetCollectionKind();
					this._reflector.AddMethod = CollectionReflector.LookupAddMethod(this.UnderlyingType, collectionKind);
				}
				return this._reflector.AddMethod;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00025B00 File Offset: 0x00024900
		internal MethodInfo GetEnumeratorMethod
		{
			get
			{
				if (this.GetCollectionKind() == XamlCollectionKind.None || this.UnderlyingType == null)
				{
					return null;
				}
				if (!this._reflector.GetEnumeratorMethodIsSet)
				{
					this._reflector.GetEnumeratorMethod = CollectionReflector.GetEnumeratorMethod(this.UnderlyingType);
				}
				return this._reflector.GetEnumeratorMethod;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00025B54 File Offset: 0x00024954
		internal string GetQualifiedName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AppendTypeName(stringBuilder, true);
			return stringBuilder.ToString();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00025B78 File Offset: 0x00024978
		internal bool IsVisibleTo(Assembly accessingAssembly)
		{
			if (this.IsPublic)
			{
				return true;
			}
			Type underlyingType = this.UnderlyingType;
			return accessingAssembly != null && underlyingType != null && TypeReflector.IsVisibleTo(underlyingType, accessingAssembly, this.SchemaContext);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00025BB7 File Offset: 0x000249B7
		internal ICollection<XamlMember> GetAllExcludedReadOnlyMembers()
		{
			this.EnsureReflector();
			if (this._reflector.ExcludedReadOnlyMembers == null)
			{
				this._reflector.ExcludedReadOnlyMembers = (this.LookupAllExcludedReadOnlyMembers() ?? XamlType.EmptyList<XamlMember>.Value);
			}
			return this._reflector.ExcludedReadOnlyMembers;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00025BF1 File Offset: 0x000249F1
		internal IEnumerable<ConstructorInfo> GetConstructors()
		{
			if (this.UnderlyingType == null)
			{
				return XamlType.EmptyList<ConstructorInfo>.Value;
			}
			if (this.IsPublic)
			{
				return this.UnderlyingType.GetConstructors();
			}
			return this.GetPublicAndInternalConstructors();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00025C24 File Offset: 0x00024A24
		internal ConstructorInfo GetConstructor(Type[] paramTypes)
		{
			if (this.UnderlyingType == null)
			{
				return null;
			}
			IEnumerable<ConstructorInfo> constructors = this.GetConstructors();
			ConstructorInfo[] array = constructors as ConstructorInfo[];
			if (array == null)
			{
				array = new List<ConstructorInfo>(constructors).ToArray();
			}
			Binder defaultBinder = Type.DefaultBinder;
			BindingFlags constructorBindingFlags = this.ConstructorBindingFlags;
			MethodBase[] match = array;
			return (ConstructorInfo)defaultBinder.SelectMethod(constructorBindingFlags, match, paramTypes, null);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00025C78 File Offset: 0x00024A78
		protected virtual XamlMember LookupAliasedProperty(XamlDirective directive)
		{
			if (this.AreAttributesAvailable)
			{
				Type type = null;
				bool skipReadOnlyCheck = false;
				if (directive == XamlLanguage.Key)
				{
					type = typeof(DictionaryKeyPropertyAttribute);
					skipReadOnlyCheck = true;
				}
				else if (directive == XamlLanguage.Name)
				{
					type = typeof(RuntimeNamePropertyAttribute);
				}
				else if (directive == XamlLanguage.Uid)
				{
					type = typeof(UidPropertyAttribute);
				}
				else if (directive == XamlLanguage.Lang)
				{
					type = typeof(XmlLangPropertyAttribute);
				}
				string text;
				if (type != null && this.TryGetAttributeString(type, out text))
				{
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					return this.GetPropertyOrUnknown(text, skipReadOnlyCheck);
				}
			}
			if (this.BaseType != null)
			{
				return this.BaseType.GetAliasedProperty(directive);
			}
			return null;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00025D40 File Offset: 0x00024B40
		protected virtual IList<XamlType> LookupAllowedContentTypes()
		{
			IList<XamlType> list = this.ContentWrappers ?? XamlType.EmptyList<XamlType>.Value;
			List<XamlType> list2 = new List<XamlType>(list.Count + 1);
			list2.Add(this.ItemType);
			foreach (XamlType xamlType in list)
			{
				if (xamlType.ContentProperty != null && !xamlType.ContentProperty.IsUnknown)
				{
					XamlType type = xamlType.ContentProperty.Type;
					if (!list2.Contains(type))
					{
						list2.Add(type);
					}
				}
			}
			return list2.AsReadOnly();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00025DE8 File Offset: 0x00024BE8
		protected virtual XamlType LookupBaseType()
		{
			Type underlyingType = this.UnderlyingType;
			if (underlyingType == null)
			{
				return XamlLanguage.Object;
			}
			if (underlyingType.BaseType != null)
			{
				return this.SchemaContext.GetXamlType(underlyingType.BaseType);
			}
			return null;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00025E2C File Offset: 0x00024C2C
		protected virtual XamlCollectionKind LookupCollectionKind()
		{
			if (!(this.UnderlyingType == null))
			{
				MethodInfo methodInfo = null;
				XamlCollectionKind result = CollectionReflector.LookupCollectionKind(this.UnderlyingType, out methodInfo);
				if (methodInfo != null)
				{
					this._reflector.AddMethod = methodInfo;
				}
				return result;
			}
			if (!(this.BaseType != null))
			{
				return XamlCollectionKind.None;
			}
			return this.BaseType.GetCollectionKind();
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00025E88 File Offset: 0x00024C88
		protected virtual bool LookupConstructionRequiresArguments()
		{
			Type underlyingType = this.UnderlyingType;
			if (underlyingType == null)
			{
				return XamlType.GetDefaultFlag(BoolTypeBits.ConstructionRequiresArguments);
			}
			if (underlyingType.IsValueType)
			{
				return false;
			}
			ConstructorInfo constructor = underlyingType.GetConstructor(this.ConstructorBindingFlags, null, Type.EmptyTypes, null);
			return constructor == null || !TypeReflector.IsPublicOrInternal(constructor);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00025EE0 File Offset: 0x00024CE0
		protected virtual XamlMember LookupContentProperty()
		{
			string text;
			if (this.TryGetAttributeString(typeof(ContentPropertyAttribute), out text))
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return this.GetPropertyOrUnknown(text, false);
			}
			else
			{
				if (this.BaseType != null)
				{
					return this.BaseType.ContentProperty;
				}
				return null;
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00025F30 File Offset: 0x00024D30
		protected virtual IList<XamlType> LookupContentWrappers()
		{
			List<XamlType> list = null;
			if (this.AreAttributesAvailable)
			{
				List<Type> allAttributeContents = this._reflector.GetAllAttributeContents<Type>(typeof(ContentWrapperAttribute));
				if (allAttributeContents != null)
				{
					list = new List<XamlType>(allAttributeContents.Count);
					foreach (Type type in allAttributeContents)
					{
						list.Add(this.SchemaContext.GetXamlType(type));
					}
				}
			}
			if (this.BaseType != null)
			{
				IList<XamlType> contentWrappers = this.BaseType.ContentWrappers;
				if (list == null)
				{
					return contentWrappers;
				}
				if (contentWrappers != null)
				{
					list.AddRange(contentWrappers);
				}
			}
			return XamlType.GetReadOnly<XamlType>(list);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00020633 File Offset: 0x0001F433
		protected virtual ICustomAttributeProvider LookupCustomAttributeProvider()
		{
			return null;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00025FEC File Offset: 0x00024DEC
		protected virtual XamlValueConverter<XamlDeferringLoader> LookupDeferringLoader()
		{
			if (this.AreAttributesAvailable)
			{
				Type[] attributeTypes = this._reflector.GetAttributeTypes(typeof(XamlDeferLoadAttribute), 2);
				if (attributeTypes != null)
				{
					return this.SchemaContext.GetValueConverter<XamlDeferringLoader>(attributeTypes[0], null);
				}
			}
			if (this.BaseType != null)
			{
				return this.BaseType.DeferringLoader;
			}
			return null;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00026048 File Offset: 0x00024E48
		protected virtual bool LookupIsConstructible()
		{
			Type underlyingType = this.UnderlyingType;
			if (underlyingType == null)
			{
				return XamlType.GetDefaultFlag(BoolTypeBits.Constructible);
			}
			if (underlyingType.IsAbstract || underlyingType.IsInterface || underlyingType.IsNested || underlyingType.IsGenericParameter || underlyingType.IsGenericTypeDefinition)
			{
				return false;
			}
			if (underlyingType.IsValueType)
			{
				return true;
			}
			if (!this.ConstructionRequiresArguments)
			{
				return true;
			}
			using (IEnumerator<ConstructorInfo> enumerator = this.GetConstructors().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					ConstructorInfo constructorInfo = enumerator.Current;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000260EC File Offset: 0x00024EEC
		protected virtual XamlTypeInvoker LookupInvoker()
		{
			if (!(this.UnderlyingType != null))
			{
				return null;
			}
			return new XamlTypeInvoker(this);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00026104 File Offset: 0x00024F04
		protected virtual bool LookupIsMarkupExtension()
		{
			return this.CanAssignTo(XamlLanguage.MarkupExtension);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00026111 File Offset: 0x00024F11
		protected virtual bool LookupIsNameScope()
		{
			return this.CanAssignTo(XamlLanguage.INameScope);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0002611E File Offset: 0x00024F1E
		protected virtual bool LookupIsNullable()
		{
			if (this.UnderlyingType != null)
			{
				return !this.UnderlyingType.IsValueType || this.IsNullableGeneric();
			}
			return XamlType.GetDefaultFlag(BoolTypeBits.Nullable);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0002614A File Offset: 0x00024F4A
		protected virtual bool LookupIsUnknown()
		{
			if (this._reflector != null)
			{
				return this._reflector.IsUnknown;
			}
			return this.UnderlyingType == null;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0002616C File Offset: 0x00024F6C
		protected virtual bool LookupIsWhitespaceSignificantCollection()
		{
			if (this.AreAttributesAvailable && this._reflector.IsAttributePresent(typeof(WhitespaceSignificantCollectionAttribute)))
			{
				return true;
			}
			if (this.BaseType != null)
			{
				return this.BaseType.IsWhitespaceSignificantCollection;
			}
			if (this.IsUnknown)
			{
				return this._reflector.GetFlag(BoolTypeBits.WhitespaceSignificantCollection).Value;
			}
			return XamlType.GetDefaultFlag(BoolTypeBits.WhitespaceSignificantCollection);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000261E0 File Offset: 0x00024FE0
		protected virtual XamlType LookupKeyType()
		{
			MethodInfo addMethod = this.AddMethod;
			if (addMethod != null)
			{
				ParameterInfo[] parameters = addMethod.GetParameters();
				if (parameters.Length == 2)
				{
					return this.SchemaContext.GetXamlType(parameters[0].ParameterType);
				}
			}
			else if (this.UnderlyingType == null && this.BaseType != null)
			{
				return this.BaseType.KeyType;
			}
			return null;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00026248 File Offset: 0x00025048
		protected virtual XamlType LookupItemType()
		{
			Type type = null;
			MethodInfo addMethod = this.AddMethod;
			if (addMethod != null)
			{
				ParameterInfo[] parameters = addMethod.GetParameters();
				if (parameters.Length == 2)
				{
					type = parameters[1].ParameterType;
				}
				else if (parameters.Length == 1)
				{
					type = parameters[0].ParameterType;
				}
			}
			else if (this.UnderlyingType != null)
			{
				if (this.UnderlyingType.IsArray)
				{
					type = this.UnderlyingType.GetElementType();
				}
			}
			else if (this.BaseType != null)
			{
				return this.BaseType.ItemType;
			}
			if (!(type != null))
			{
				return null;
			}
			return this.SchemaContext.GetXamlType(type);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000262EC File Offset: 0x000250EC
		protected virtual XamlType LookupMarkupExtensionReturnType()
		{
			if (this.AreAttributesAvailable)
			{
				Type attributeType = this._reflector.GetAttributeType(typeof(MarkupExtensionReturnTypeAttribute));
				if (attributeType != null)
				{
					return this.SchemaContext.GetXamlType(attributeType);
				}
			}
			if (this.BaseType != null)
			{
				return this.BaseType.MarkupExtensionReturnType;
			}
			return null;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00026348 File Offset: 0x00025148
		protected virtual IEnumerable<XamlMember> LookupAllAttachableMembers()
		{
			if (!(this.UnderlyingType == null))
			{
				this.EnsureReflector();
				return this._reflector.LookupAllAttachableMembers(this.SchemaContext);
			}
			if (!(this.BaseType != null))
			{
				return null;
			}
			return this.BaseType.GetAllAttachableMembers();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00026398 File Offset: 0x00025198
		protected virtual IEnumerable<XamlMember> LookupAllMembers()
		{
			if (!(this.UnderlyingType == null))
			{
				this.EnsureReflector();
				ICollection<PropertyInfo> collection;
				ICollection<EventInfo> collection2;
				List<XamlMember> list;
				this._reflector.LookupAllMembers(out collection, out collection2, out list);
				if (collection != null)
				{
					foreach (PropertyInfo pi in collection)
					{
						XamlMember property = this.SchemaContext.GetProperty(pi);
						if (!property.IsReadOnly || property.Type.IsUsableAsReadOnly)
						{
							list.Add(property);
						}
					}
				}
				if (collection2 != null)
				{
					foreach (EventInfo ei in collection2)
					{
						XamlMember @event = this.SchemaContext.GetEvent(ei);
						list.Add(@event);
					}
				}
				return list;
			}
			if (!(this.BaseType != null))
			{
				return null;
			}
			return this.BaseType.GetAllMembers();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000264A0 File Offset: 0x000252A0
		protected virtual XamlMember LookupMember(string name, bool skipReadOnlyCheck)
		{
			if (this.UnderlyingType == null)
			{
				if (!(this.BaseType != null))
				{
					return null;
				}
				if (!skipReadOnlyCheck)
				{
					return this.BaseType.GetMember(name);
				}
				return this.BaseType.LookupMember(name, true);
			}
			else
			{
				this.EnsureReflector();
				PropertyInfo propertyInfo = this._reflector.LookupProperty(name);
				if (propertyInfo != null)
				{
					XamlMember property = this.SchemaContext.GetProperty(propertyInfo);
					if (!skipReadOnlyCheck && property.IsReadOnly && !property.Type.IsUsableAsReadOnly)
					{
						return null;
					}
					return property;
				}
				else
				{
					EventInfo eventInfo = this._reflector.LookupEvent(name);
					if (eventInfo != null)
					{
						return this.SchemaContext.GetEvent(eventInfo);
					}
					return null;
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00026554 File Offset: 0x00025354
		protected virtual XamlMember LookupAttachableMember(string name)
		{
			if (this.UnderlyingType == null)
			{
				if (!(this.BaseType != null))
				{
					return null;
				}
				return this.BaseType.GetAttachableMember(name);
			}
			else
			{
				this.EnsureReflector();
				MethodInfo getter;
				MethodInfo methodInfo;
				if (this._reflector.LookupAttachableProperty(name, out getter, out methodInfo))
				{
					XamlMember attachableProperty = this.SchemaContext.GetAttachableProperty(name, getter, methodInfo);
					if (attachableProperty.IsReadOnly && !attachableProperty.Type.IsUsableAsReadOnly)
					{
						return null;
					}
					return attachableProperty;
				}
				else
				{
					methodInfo = this._reflector.LookupAttachableEvent(name);
					if (methodInfo != null)
					{
						return this.SchemaContext.GetAttachableEvent(name, methodInfo);
					}
					return null;
				}
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000265F4 File Offset: 0x000253F4
		protected virtual IList<XamlType> LookupPositionalParameters(int parameterCount)
		{
			if (this.UnderlyingType == null)
			{
				return null;
			}
			this.EnsureReflector();
			if (this._reflector.ReflectedPositionalParameters == null)
			{
				this._reflector.ReflectedPositionalParameters = this.LookupAllPositionalParameters();
			}
			IList<XamlType> result;
			this._reflector.ReflectedPositionalParameters.TryGetValue(parameterCount, out result);
			return result;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0002664C File Offset: 0x0002544C
		protected virtual Type LookupUnderlyingType()
		{
			return this.UnderlyingTypeInternal.Value;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00026668 File Offset: 0x00025468
		protected virtual bool LookupIsPublic()
		{
			Type underlyingType = this.UnderlyingType;
			if (underlyingType == null)
			{
				return XamlType.GetDefaultFlag(BoolTypeBits.Public);
			}
			return underlyingType.IsVisible;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00026693 File Offset: 0x00025493
		protected virtual bool LookupIsXData()
		{
			return this.CanAssignTo(XamlLanguage.IXmlSerializable);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000266A0 File Offset: 0x000254A0
		protected virtual bool LookupIsAmbient()
		{
			if (this.AreAttributesAvailable && this._reflector.IsAttributePresent(typeof(AmbientAttribute)))
			{
				return true;
			}
			if (this.BaseType != null)
			{
				return this.BaseType.IsAmbient;
			}
			if (this.IsUnknown)
			{
				return this._reflector.GetFlag(BoolTypeBits.Ambient).Value;
			}
			return XamlType.GetDefaultFlag(BoolTypeBits.Ambient);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00026714 File Offset: 0x00025514
		protected virtual XamlValueConverter<TypeConverter> LookupTypeConverter()
		{
			if (this.AreAttributesAvailable)
			{
				Type attributeType = this._reflector.GetAttributeType(typeof(TypeConverterAttribute));
				if (attributeType != null)
				{
					return this.SchemaContext.GetValueConverter<TypeConverter>(attributeType, null);
				}
			}
			if (this.BaseType != null)
			{
				XamlValueConverter<TypeConverter> typeConverter = this.BaseType.TypeConverter;
				if (typeConverter != null && typeConverter.TargetType != XamlLanguage.Object)
				{
					return typeConverter;
				}
			}
			Type underlyingType = this.UnderlyingType;
			if (underlyingType != null)
			{
				if (underlyingType.IsEnum)
				{
					return this.SchemaContext.GetValueConverter<TypeConverter>(typeof(EnumConverter), this);
				}
				XamlValueConverter<TypeConverter> typeConverter2 = BuiltInValueConverter.GetTypeConverter(underlyingType);
				if (typeConverter2 != null)
				{
					return typeConverter2;
				}
				if (this.IsNullableGeneric())
				{
					Type[] genericArguments = underlyingType.GetGenericArguments();
					return this.SchemaContext.GetXamlType(genericArguments[0]).TypeConverter;
				}
			}
			return null;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000267F4 File Offset: 0x000255F4
		protected virtual XamlValueConverter<ValueSerializer> LookupValueSerializer()
		{
			if (this.AreAttributesAvailable)
			{
				Type attributeType = this._reflector.GetAttributeType(typeof(ValueSerializerAttribute));
				if (attributeType != null)
				{
					return this.SchemaContext.GetValueConverter<ValueSerializer>(attributeType, null);
				}
			}
			if (this.BaseType != null)
			{
				XamlValueConverter<ValueSerializer> valueSerializer = this.BaseType.ValueSerializer;
				if (valueSerializer != null)
				{
					return valueSerializer;
				}
			}
			Type underlyingType = this.UnderlyingType;
			if (underlyingType != null)
			{
				XamlValueConverter<ValueSerializer> valueSerializer2 = BuiltInValueConverter.GetValueSerializer(underlyingType);
				if (valueSerializer2 != null)
				{
					return valueSerializer2;
				}
				if (this.IsNullableGeneric())
				{
					Type[] genericArguments = underlyingType.GetGenericArguments();
					return this.SchemaContext.GetXamlType(genericArguments[0]).ValueSerializer;
				}
			}
			return null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000268A4 File Offset: 0x000256A4
		protected virtual bool LookupTrimSurroundingWhitespace()
		{
			if (this.AreAttributesAvailable && this._reflector.IsAttributePresent(typeof(TrimSurroundingWhitespaceAttribute)))
			{
				return true;
			}
			if (this.BaseType != null)
			{
				return this.BaseType.TrimSurroundingWhitespace;
			}
			return XamlType.GetDefaultFlag(BoolTypeBits.TrimSurroundingWhitespace);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000268F8 File Offset: 0x000256F8
		protected virtual bool LookupUsableDuringInitialization()
		{
			if (this.AreAttributesAvailable)
			{
				bool? attributeValue = this._reflector.GetAttributeValue<bool>(typeof(UsableDuringInitializationAttribute));
				if (attributeValue != null)
				{
					return attributeValue.Value;
				}
			}
			if (this.BaseType != null)
			{
				return this.BaseType.IsUsableDuringInitialization;
			}
			return XamlType.GetDefaultFlag(BoolTypeBits.UsableDuringInitialization);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00026958 File Offset: 0x00025758
		protected virtual EventHandler<XamlSetMarkupExtensionEventArgs> LookupSetMarkupExtensionHandler()
		{
			string text;
			if (this.UnderlyingType != null && this.TryGetAttributeString(typeof(XamlSetMarkupExtensionAttribute), out text))
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return (EventHandler<XamlSetMarkupExtensionEventArgs>)SafeReflectionInvoker.CreateDelegate(typeof(EventHandler<XamlSetMarkupExtensionEventArgs>), this.UnderlyingType, text);
			}
			else
			{
				if (this.BaseType != null)
				{
					return this.BaseType.SetMarkupExtensionHandler;
				}
				return null;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000269C8 File Offset: 0x000257C8
		protected virtual EventHandler<XamlSetTypeConverterEventArgs> LookupSetTypeConverterHandler()
		{
			string text;
			if (this.UnderlyingType != null && this.TryGetAttributeString(typeof(XamlSetTypeConverterAttribute), out text))
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return (EventHandler<XamlSetTypeConverterEventArgs>)SafeReflectionInvoker.CreateDelegate(typeof(EventHandler<XamlSetTypeConverterEventArgs>), this.UnderlyingType, text);
			}
			else
			{
				if (this.BaseType != null)
				{
					return this.BaseType.SetTypeConverterHandler;
				}
				return null;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00026A38 File Offset: 0x00025838
		private bool AreAttributesAvailable
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.CustomAttributeProviderIsSet)
				{
					this._reflector.CustomAttributeProvider = this.LookupCustomAttributeProvider();
				}
				return this._reflector.CustomAttributeProvider != null || this.UnderlyingTypeInternal.Value != null;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00026A8C File Offset: 0x0002588C
		private BindingFlags ConstructorBindingFlags
		{
			get
			{
				BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
				if (!this.IsPublic)
				{
					bindingFlags |= BindingFlags.NonPublic;
				}
				return bindingFlags;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00026AAC File Offset: 0x000258AC
		private void AppendTypeName(StringBuilder sb, bool forceNsInitialization)
		{
			string value = null;
			if (forceNsInitialization)
			{
				value = this.PreferredXamlNamespace;
			}
			else if (this._namespaces != null && this._namespaces.Count > 0)
			{
				value = this._namespaces[0];
			}
			if (!string.IsNullOrEmpty(value))
			{
				sb.Append("{");
				sb.Append(this.PreferredXamlNamespace);
				sb.Append("}");
			}
			else if (this.UnderlyingTypeInternal.Value != null)
			{
				sb.Append(this.UnderlyingTypeInternal.Value.Namespace);
				sb.Append(".");
			}
			sb.Append(this.Name);
			if (this.IsGeneric)
			{
				sb.Append("(");
				for (int i = 0; i < this.TypeArguments.Count; i++)
				{
					this.TypeArguments[i].AppendTypeName(sb, forceNsInitialization);
					if (i < this.TypeArguments.Count - 1)
					{
						sb.Append(", ");
					}
				}
				sb.Append(")");
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00026BC8 File Offset: 0x000259C8
		private void CreateReflector()
		{
			TypeReflector value;
			if (this.LookupIsUnknown())
			{
				value = TypeReflector.UnknownReflector;
			}
			else
			{
				value = new TypeReflector(this.UnderlyingType);
			}
			Interlocked.CompareExchange<TypeReflector>(ref this._reflector, value, null);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00026BFF File Offset: 0x000259FF
		private void EnsureReflector()
		{
			if (this._reflector == null)
			{
				this.CreateReflector();
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00026C0F File Offset: 0x00025A0F
		private XamlCollectionKind GetCollectionKind()
		{
			this.EnsureReflector();
			if (!this._reflector.CollectionKindIsSet)
			{
				this._reflector.CollectionKind = this.LookupCollectionKind();
			}
			return this._reflector.CollectionKind;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00026C40 File Offset: 0x00025A40
		private bool GetFlag(BoolTypeBits flagBit)
		{
			this.EnsureReflector();
			bool? flag = this._reflector.GetFlag(flagBit);
			if (flag == null)
			{
				flag = new bool?(this.LookupBooleanValue(flagBit));
				this._reflector.SetFlag(flagBit, flag.Value);
			}
			return flag.Value;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00026C94 File Offset: 0x00025A94
		private XamlMember GetPropertyOrUnknown(string propertyName, bool skipReadOnlyCheck)
		{
			XamlMember xamlMember = skipReadOnlyCheck ? this.LookupMember(propertyName, true) : this.GetMember(propertyName);
			if (xamlMember == null)
			{
				xamlMember = new XamlMember(propertyName, this, false);
			}
			return xamlMember;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00026CC9 File Offset: 0x00025AC9
		private static bool GetDefaultFlag(BoolTypeBits flagBit)
		{
			return (BoolTypeBits.Default & flagBit) == flagBit;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00026CD2 File Offset: 0x00025AD2
		private IEnumerable<ConstructorInfo> GetPublicAndInternalConstructors()
		{
			foreach (ConstructorInfo constructorInfo in this.UnderlyingType.GetConstructors(this.ConstructorBindingFlags))
			{
				if (TypeReflector.IsPublicOrInternal(constructorInfo))
				{
					yield return constructorInfo;
				}
			}
			ConstructorInfo[] array = null;
			yield break;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00026CE2 File Offset: 0x00025AE2
		internal static ReadOnlyCollection<T> GetReadOnly<T>(IList<T> list)
		{
			if (list == null)
			{
				return null;
			}
			if (list.Count > 0)
			{
				return new ReadOnlyCollection<T>(list);
			}
			return XamlType.EmptyList<T>.Value;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00026D00 File Offset: 0x00025B00
		private static ReadOnlyCollection<XamlType> GetTypeArguments(IList<XamlType> typeArguments)
		{
			if (typeArguments == null || typeArguments.Count == 0)
			{
				return null;
			}
			using (IEnumerator<XamlType> enumerator = typeArguments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						throw new ArgumentException(SR.Get("CollectionCannotContainNulls", new object[]
						{
							"typeArguments"
						}));
					}
				}
			}
			return new List<XamlType>(typeArguments).AsReadOnly();
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00026D80 File Offset: 0x00025B80
		private static ReadOnlyCollection<XamlType> GetTypeArguments(Type type, XamlSchemaContext schemaContext)
		{
			Type type2 = type;
			while (type2.IsArray)
			{
				type2 = type2.GetElementType();
			}
			if (!type2.IsGenericType)
			{
				return null;
			}
			Type[] genericArguments = type2.GetGenericArguments();
			XamlType[] array = new XamlType[genericArguments.Length];
			for (int i = 0; i < genericArguments.Length; i++)
			{
				array[i] = schemaContext.GetXamlType(genericArguments[i]);
			}
			return XamlType.GetReadOnly<XamlType>(array);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00026DDC File Offset: 0x00025BDC
		private static string GetTypeName(Type type)
		{
			string text = type.Name;
			int num = text.IndexOf('`');
			if (num >= 0)
			{
				string str;
				text = GenericTypeNameScanner.StripSubscript(text, out str);
				text = text.Substring(0, num) + str;
			}
			if (type.IsNested)
			{
				text = XamlType.GetTypeName(type.DeclaringType) + "+" + text;
			}
			return text;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00026E38 File Offset: 0x00025C38
		private bool IsNullableGeneric()
		{
			return this.UnderlyingType != null && (KS.Eq(this.UnderlyingType.Name, "Nullable`1") && this.UnderlyingType.Assembly == typeof(Nullable<>).Assembly) && this.UnderlyingType.Namespace == typeof(Nullable<>).Namespace;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00026EB0 File Offset: 0x00025CB0
		private ICollection<XamlMember> LookupAllExcludedReadOnlyMembers()
		{
			if (this.UnderlyingType == null)
			{
				return null;
			}
			this.GetAllMembers();
			IList<PropertyInfo> list = this._reflector.LookupRemainingProperties();
			if (list == null)
			{
				return null;
			}
			List<XamlMember> list2 = new List<XamlMember>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				XamlMember xamlMember = new XamlMember(list[i], this.SchemaContext);
				if (xamlMember.IsReadOnly && !xamlMember.Type.IsUsableAsReadOnly)
				{
					list2.Add(xamlMember);
				}
			}
			return new ReadOnlyCollection<XamlMember>(list2);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00026F38 File Offset: 0x00025D38
		private Dictionary<int, IList<XamlType>> LookupAllPositionalParameters()
		{
			if (this.UnderlyingType == XamlLanguage.Type.UnderlyingType)
			{
				Dictionary<int, IList<XamlType>> dictionary = new Dictionary<int, IList<XamlType>>();
				XamlType xamlType = this.SchemaContext.GetXamlType(typeof(Type));
				XamlType[] list = new XamlType[]
				{
					xamlType
				};
				dictionary.Add(1, XamlType.GetReadOnly<XamlType>(list));
				return dictionary;
			}
			Dictionary<int, IList<XamlType>> dictionary2 = new Dictionary<int, IList<XamlType>>();
			foreach (ConstructorInfo constructorInfo in this.GetConstructors())
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				XamlType[] array = new XamlType[parameters.Length];
				for (int i = 0; i < parameters.Length; i++)
				{
					Type parameterType = parameters[i].ParameterType;
					XamlType xamlType2 = this.SchemaContext.GetXamlType(parameterType);
					array[i] = xamlType2;
				}
				if (dictionary2.ContainsKey(array.Length))
				{
					if (!this.SchemaContext.SupportMarkupExtensionsWithDuplicateArity)
					{
						throw new XamlSchemaException(SR.Get("MarkupExtensionWithDuplicateArity", new object[]
						{
							this.UnderlyingType,
							array.Length
						}));
					}
				}
				else
				{
					dictionary2.Add(array.Length, XamlType.GetReadOnly<XamlType>(array));
				}
			}
			return dictionary2;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00027078 File Offset: 0x00025E78
		private bool LookupBooleanValue(BoolTypeBits typeBit)
		{
			bool flag;
			if (typeBit <= BoolTypeBits.ConstructionRequiresArguments)
			{
				if (typeBit <= BoolTypeBits.Nullable)
				{
					switch (typeBit)
					{
					case BoolTypeBits.Constructible:
						return this.LookupIsConstructible();
					case BoolTypeBits.XmlData:
						return this.LookupIsXData();
					case BoolTypeBits.Constructible | BoolTypeBits.XmlData:
						break;
					case BoolTypeBits.MarkupExtension:
						return this.LookupIsMarkupExtension();
					default:
						if (typeBit == BoolTypeBits.Nullable)
						{
							return this.LookupIsNullable();
						}
						break;
					}
				}
				else
				{
					if (typeBit == BoolTypeBits.NameScope)
					{
						return this.LookupIsNameScope();
					}
					if (typeBit == BoolTypeBits.ConstructionRequiresArguments)
					{
						return this.LookupConstructionRequiresArguments();
					}
				}
			}
			else if (typeBit <= BoolTypeBits.TrimSurroundingWhitespace)
			{
				if (typeBit == BoolTypeBits.Public)
				{
					return this.LookupIsPublic();
				}
				if (typeBit == BoolTypeBits.TrimSurroundingWhitespace)
				{
					return this.LookupTrimSurroundingWhitespace();
				}
			}
			else
			{
				if (typeBit == BoolTypeBits.WhitespaceSignificantCollection)
				{
					return this.LookupIsWhitespaceSignificantCollection();
				}
				if (typeBit != BoolTypeBits.UsableDuringInitialization)
				{
					if (typeBit == BoolTypeBits.Ambient)
					{
						return this.LookupIsAmbient();
					}
				}
				else
				{
					flag = this.LookupUsableDuringInitialization();
					if (flag && this.IsMarkupExtension)
					{
						throw new XamlSchemaException(SR.Get("UsableDuringInitializationOnME", new object[]
						{
							this
						}));
					}
					return flag;
				}
			}
			flag = XamlType.GetDefaultFlag(typeBit);
			return flag;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0002718C File Offset: 0x00025F8C
		private bool TryGetAttributeString(Type attributeType, out string result)
		{
			if (!this.AreAttributesAvailable)
			{
				result = null;
				return false;
			}
			bool flag;
			result = this._reflector.GetAttributeString(attributeType, out flag);
			if (flag || result != null)
			{
				return true;
			}
			XamlType baseType = this.BaseType;
			return !(baseType != null) || baseType.TryGetAttributeString(attributeType, out result);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000271DC File Offset: 0x00025FDC
		public override bool Equals(object obj)
		{
			XamlType xamlType = obj as XamlType;
			return this == xamlType;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x000271F8 File Offset: 0x00025FF8
		public override int GetHashCode()
		{
			if (this.IsUnknown)
			{
				int num = this._name.GetHashCode() ^ this._namespaces[0].GetHashCode();
				if (this._typeArguments != null && this._typeArguments.Count > 0)
				{
					foreach (XamlType xamlType in this._typeArguments)
					{
						num ^= xamlType.GetHashCode();
					}
				}
				return num;
			}
			if (this.UnderlyingType != null)
			{
				return this.UnderlyingType.GetHashCode() ^ 8;
			}
			return base.GetHashCode();
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000272A8 File Offset: 0x000260A8
		public bool Equals(XamlType other)
		{
			return this == other;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000272B4 File Offset: 0x000260B4
		public static bool operator ==(XamlType xamlType1, XamlType xamlType2)
		{
			if (xamlType1 == xamlType2)
			{
				return true;
			}
			if (xamlType1 == null || xamlType2 == null)
			{
				return false;
			}
			if (xamlType1.IsUnknown)
			{
				return xamlType2.IsUnknown && (xamlType1._name == xamlType2._name && xamlType1._namespaces[0] == xamlType2._namespaces[0]) && XamlType.typeArgumentsAreEqual(xamlType1, xamlType2);
			}
			return !xamlType2.IsUnknown && xamlType1.UnderlyingType == xamlType2.UnderlyingType;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00027338 File Offset: 0x00026138
		public static bool operator !=(XamlType xamlType1, XamlType xamlType2)
		{
			return !(xamlType1 == xamlType2);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00027344 File Offset: 0x00026144
		private static bool typeArgumentsAreEqual(XamlType xamlType1, XamlType xamlType2)
		{
			if (!xamlType1.IsGeneric)
			{
				return !xamlType2.IsGeneric;
			}
			if (!xamlType2.IsGeneric)
			{
				return false;
			}
			if (xamlType1._typeArguments.Count != xamlType2._typeArguments.Count)
			{
				return false;
			}
			for (int i = 0; i < xamlType1._typeArguments.Count; i++)
			{
				if (xamlType1._typeArguments[i] != xamlType2._typeArguments[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000288 RID: 648
		private readonly string _name;

		// Token: 0x04000289 RID: 649
		private XamlSchemaContext _schemaContext;

		// Token: 0x0400028A RID: 650
		private readonly IList<XamlType> _typeArguments;

		// Token: 0x0400028B RID: 651
		private TypeReflector _reflector;

		// Token: 0x0400028C RID: 652
		private NullableReference<Type> _underlyingType;

		// Token: 0x0400028D RID: 653
		private ReadOnlyCollection<string> _namespaces;

		// Token: 0x0400028E RID: 654
		private ThreeValuedBool _isNameValid;

		// Token: 0x02000112 RID: 274
		internal static class EmptyList<T>
		{
			// Token: 0x04000549 RID: 1353
			public static readonly ReadOnlyCollection<T> Value = new ReadOnlyCollection<T>(Array.Empty<T>());
		}
	}
}
