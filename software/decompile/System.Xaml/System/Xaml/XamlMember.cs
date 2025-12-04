using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Windows.Markup;
using System.Xaml.Schema;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x02000046 RID: 70
	public class XamlMember : IEquatable<XamlMember>
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00022028 File Offset: 0x00020E28
		public XamlMember(string name, XamlType declaringType, bool isAttachable)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
			if (declaringType == null)
			{
				throw new ArgumentNullException("declaringType");
			}
			this._declaringType = declaringType;
			this._memberType = (isAttachable ? XamlMember.MemberType.Attachable : XamlMember.MemberType.Instance);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00022074 File Offset: 0x00020E74
		public XamlMember(PropertyInfo propertyInfo, XamlSchemaContext schemaContext) : this(propertyInfo, schemaContext, null)
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0002207F File Offset: 0x00020E7F
		public XamlMember(PropertyInfo propertyInfo, XamlSchemaContext schemaContext, XamlMemberInvoker invoker) : this(propertyInfo, schemaContext, invoker, new MemberReflector(false))
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00022090 File Offset: 0x00020E90
		internal XamlMember(PropertyInfo propertyInfo, XamlSchemaContext schemaContext, XamlMemberInvoker invoker, MemberReflector reflector)
		{
			if (propertyInfo == null)
			{
				throw new ArgumentNullException("propertyInfo");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._name = propertyInfo.Name;
			this._declaringType = schemaContext.GetXamlType(propertyInfo.DeclaringType);
			this._memberType = XamlMember.MemberType.Instance;
			this._reflector = reflector;
			this._reflector.Invoker = invoker;
			this._underlyingMember.Value = propertyInfo;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002210A File Offset: 0x00020F0A
		public XamlMember(EventInfo eventInfo, XamlSchemaContext schemaContext) : this(eventInfo, schemaContext, null)
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00022115 File Offset: 0x00020F15
		public XamlMember(EventInfo eventInfo, XamlSchemaContext schemaContext, XamlMemberInvoker invoker) : this(eventInfo, schemaContext, invoker, new MemberReflector(true))
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00022128 File Offset: 0x00020F28
		internal XamlMember(EventInfo eventInfo, XamlSchemaContext schemaContext, XamlMemberInvoker invoker, MemberReflector reflector)
		{
			if (eventInfo == null)
			{
				throw new ArgumentNullException("eventInfo");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._name = eventInfo.Name;
			this._declaringType = schemaContext.GetXamlType(eventInfo.DeclaringType);
			this._memberType = XamlMember.MemberType.Instance;
			this._reflector = reflector;
			this._reflector.Invoker = invoker;
			this._underlyingMember.Value = eventInfo;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000221A2 File Offset: 0x00020FA2
		public XamlMember(string attachablePropertyName, MethodInfo getter, MethodInfo setter, XamlSchemaContext schemaContext) : this(attachablePropertyName, getter, setter, schemaContext, null)
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000221B0 File Offset: 0x00020FB0
		public XamlMember(string attachablePropertyName, MethodInfo getter, MethodInfo setter, XamlSchemaContext schemaContext, XamlMemberInvoker invoker) : this(attachablePropertyName, getter, setter, schemaContext, invoker, new MemberReflector(getter, setter, false))
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000221D4 File Offset: 0x00020FD4
		internal XamlMember(string attachablePropertyName, MethodInfo getter, MethodInfo setter, XamlSchemaContext schemaContext, XamlMemberInvoker invoker, MemberReflector reflector)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			MethodInfo methodInfo = getter ?? setter;
			if (methodInfo == null)
			{
				throw new ArgumentNullException(SR.Get("GetterOrSetterRequired"), null);
			}
			if (attachablePropertyName == null)
			{
				throw new ArgumentNullException("attachablePropertyName");
			}
			this._name = attachablePropertyName;
			XamlMember.ValidateGetter(getter, "getter");
			XamlMember.ValidateSetter(setter, "setter");
			this._declaringType = schemaContext.GetXamlType(methodInfo.DeclaringType);
			this._reflector = reflector;
			this._memberType = XamlMember.MemberType.Attachable;
			this._reflector.Invoker = invoker;
			this._underlyingMember.Value = (getter ?? setter);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00022283 File Offset: 0x00021083
		public XamlMember(string attachableEventName, MethodInfo adder, XamlSchemaContext schemaContext) : this(attachableEventName, adder, schemaContext, null)
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0002228F File Offset: 0x0002108F
		public XamlMember(string attachableEventName, MethodInfo adder, XamlSchemaContext schemaContext, XamlMemberInvoker invoker) : this(attachableEventName, adder, schemaContext, invoker, new MemberReflector(null, adder, true))
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000222A4 File Offset: 0x000210A4
		internal XamlMember(string attachableEventName, MethodInfo adder, XamlSchemaContext schemaContext, XamlMemberInvoker invoker, MemberReflector reflector)
		{
			if (adder == null)
			{
				throw new ArgumentNullException("adder");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			XamlMember.ValidateSetter(adder, "adder");
			if (attachableEventName == null)
			{
				throw new ArgumentNullException("attachableEventName");
			}
			this._name = attachableEventName;
			this._declaringType = schemaContext.GetXamlType(adder.DeclaringType);
			this._reflector = reflector;
			this._memberType = XamlMember.MemberType.Attachable;
			this._reflector.Invoker = invoker;
			this._underlyingMember.Value = adder;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00022334 File Offset: 0x00021134
		internal XamlMember(string name, MemberReflector reflector)
		{
			this._name = name;
			this._declaringType = null;
			this._reflector = (reflector ?? MemberReflector.UnknownReflector);
			this._memberType = XamlMember.MemberType.Directive;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00022361 File Offset: 0x00021161
		public XamlType DeclaringType
		{
			get
			{
				return this._declaringType;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00022369 File Offset: 0x00021169
		public XamlMemberInvoker Invoker
		{
			get
			{
				this.EnsureReflector();
				if (this._reflector.Invoker == null)
				{
					this._reflector.Invoker = (this.LookupInvoker() ?? XamlMemberInvoker.UnknownInvoker);
				}
				return this._reflector.Invoker;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000290 RID: 656 RVA: 0x000223A3 File Offset: 0x000211A3
		public bool IsUnknown
		{
			get
			{
				this.EnsureReflector();
				return this._reflector.IsUnknown;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000223B6 File Offset: 0x000211B6
		public bool IsReadPublic
		{
			get
			{
				return this.IsReadPublicIgnoringType && (this._declaringType == null || this._declaringType.IsPublic);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000223DD File Offset: 0x000211DD
		public bool IsWritePublic
		{
			get
			{
				return this.IsWritePublicIgnoringType && (this._declaringType == null || this._declaringType.IsPublic);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00022404 File Offset: 0x00021204
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0002240C File Offset: 0x0002120C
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00022438 File Offset: 0x00021238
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00022460 File Offset: 0x00021260
		public XamlType TargetType
		{
			get
			{
				if (!this.IsAttachable)
				{
					return this._declaringType;
				}
				this.EnsureReflector();
				if (this._reflector.TargetType == null)
				{
					if (this._reflector.IsUnknown)
					{
						return XamlLanguage.Object;
					}
					this._reflector.TargetType = (this.LookupTargetType() ?? XamlLanguage.Object);
				}
				return this._reflector.TargetType;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000297 RID: 663 RVA: 0x000224CD File Offset: 0x000212CD
		public XamlType Type
		{
			get
			{
				this.EnsureReflector();
				if (this._reflector.Type == null)
				{
					this._reflector.Type = (this.LookupType() ?? XamlLanguage.Object);
				}
				return this._reflector.Type;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0002250D File Offset: 0x0002130D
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0002253E File Offset: 0x0002133E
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0002256F File Offset: 0x0002136F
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600029B RID: 667 RVA: 0x000225A0 File Offset: 0x000213A0
		public MemberInfo UnderlyingMember
		{
			get
			{
				if (!this._underlyingMember.IsSet)
				{
					this._underlyingMember.SetIfNull(this.LookupUnderlyingMember());
				}
				return this._underlyingMember.Value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000225CB File Offset: 0x000213CB
		internal NullableReference<MemberInfo> UnderlyingMemberInternal
		{
			get
			{
				return this._underlyingMember;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600029D RID: 669 RVA: 0x000225D3 File Offset: 0x000213D3
		public bool IsReadOnly
		{
			get
			{
				return this.GetFlag(BoolMemberBits.ReadOnly);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000225DC File Offset: 0x000213DC
		public bool IsWriteOnly
		{
			get
			{
				return this.GetFlag(BoolMemberBits.WriteOnly);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600029F RID: 671 RVA: 0x000225E5 File Offset: 0x000213E5
		public bool IsAttachable
		{
			get
			{
				return this._memberType == XamlMember.MemberType.Attachable;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000225F0 File Offset: 0x000213F0
		public bool IsEvent
		{
			get
			{
				return this.GetFlag(BoolMemberBits.Event);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x000225F9 File Offset: 0x000213F9
		public bool IsDirective
		{
			get
			{
				return this._memberType == XamlMember.MemberType.Directive;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00022604 File Offset: 0x00021404
		public virtual IList<string> GetXamlNamespaces()
		{
			return this.DeclaringType.GetXamlNamespaces();
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00022611 File Offset: 0x00021411
		public override string ToString()
		{
			return this._declaringType.ToString() + "." + this.Name;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0002262E File Offset: 0x0002142E
		public IList<XamlMember> DependsOn
		{
			get
			{
				this.EnsureReflector();
				if (this._reflector.DependsOn == null)
				{
					this._reflector.DependsOn = (this.LookupDependsOn() ?? XamlType.EmptyList<XamlMember>.Value);
				}
				return this._reflector.DependsOn;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00022668 File Offset: 0x00021468
		public bool IsAmbient
		{
			get
			{
				return this.GetFlag(BoolMemberBits.Ambient);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00022674 File Offset: 0x00021474
		public DesignerSerializationVisibility SerializationVisibility
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.DesignerSerializationVisibilityIsSet)
				{
					this._reflector.SerializationVisibility = this.LookupSerializationVisibility();
				}
				DesignerSerializationVisibility? serializationVisibility = this._reflector.SerializationVisibility;
				if (serializationVisibility == null)
				{
					return DesignerSerializationVisibility.Visible;
				}
				return serializationVisibility.GetValueOrDefault();
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000226C3 File Offset: 0x000214C3
		public IReadOnlyDictionary<char, char> MarkupExtensionBracketCharacters
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.MarkupExtensionBracketCharactersArgumentIsSet)
				{
					this._reflector.MarkupExtensionBracketCharactersArgument = this.LookupMarkupExtensionBracketCharacters();
					this._reflector.MarkupExtensionBracketCharactersArgumentIsSet = true;
				}
				return this._reflector.MarkupExtensionBracketCharactersArgument;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00022700 File Offset: 0x00021500
		internal string ConstructorArgument
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.ConstructorArgumentIsSet)
				{
					this._reflector.ConstructorArgument = this.LookupConstructorArgument();
				}
				return this._reflector.ConstructorArgument;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00022731 File Offset: 0x00021531
		internal object DefaultValue
		{
			get
			{
				this.EnsureDefaultValue();
				return this._reflector.DefaultValue;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00022744 File Offset: 0x00021544
		internal MethodInfo Getter
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.GetterIsSet)
				{
					this._reflector.Getter = this.LookupUnderlyingGetter();
				}
				return this._reflector.Getter;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00022775 File Offset: 0x00021575
		internal bool HasDefaultValue
		{
			get
			{
				this.EnsureDefaultValue();
				return !this._reflector.DefaultValueIsNotPresent;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0002278C File Offset: 0x0002158C
		internal bool HasSerializationVisibility
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.DesignerSerializationVisibilityIsSet)
				{
					this._reflector.SerializationVisibility = this.LookupSerializationVisibility();
				}
				return this._reflector.SerializationVisibility != null;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000227D0 File Offset: 0x000215D0
		internal MethodInfo Setter
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.SetterIsSet)
				{
					this._reflector.Setter = this.LookupUnderlyingSetter();
				}
				return this._reflector.Setter;
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00022804 File Offset: 0x00021604
		internal bool IsReadVisibleTo(Assembly accessingAssembly, Type accessingType)
		{
			if (this.IsReadPublicIgnoringType)
			{
				return true;
			}
			MethodInfo getter = this.Getter;
			return getter != null && MemberReflector.GenericArgumentsAreVisibleTo(getter, accessingAssembly, this.SchemaContext) && (MemberReflector.IsInternalVisibleTo(getter, accessingAssembly, this.SchemaContext) || MemberReflector.IsProtectedVisibleTo(getter, accessingType, this.SchemaContext));
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0002285C File Offset: 0x0002165C
		internal bool IsWriteVisibleTo(Assembly accessingAssembly, Type accessingType)
		{
			if (this.IsWritePublicIgnoringType)
			{
				return true;
			}
			MethodInfo setter = this.Setter;
			return setter != null && MemberReflector.GenericArgumentsAreVisibleTo(setter, accessingAssembly, this.SchemaContext) && (MemberReflector.IsInternalVisibleTo(setter, accessingAssembly, this.SchemaContext) || MemberReflector.IsProtectedVisibleTo(setter, accessingType, this.SchemaContext));
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000228B4 File Offset: 0x000216B4
		protected virtual XamlMemberInvoker LookupInvoker()
		{
			if (this.UnderlyingMember != null)
			{
				return new XamlMemberInvoker(this);
			}
			return null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00020633 File Offset: 0x0001F433
		protected virtual ICustomAttributeProvider LookupCustomAttributeProvider()
		{
			return null;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000228CC File Offset: 0x000216CC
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
			if (this.Type != null)
			{
				return this.Type.DeferringLoader;
			}
			return null;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00022928 File Offset: 0x00021728
		protected virtual IList<XamlMember> LookupDependsOn()
		{
			if (!this.AreAttributesAvailable)
			{
				return null;
			}
			List<string> allAttributeContents = this._reflector.GetAllAttributeContents<string>(typeof(DependsOnAttribute));
			if (allAttributeContents == null || allAttributeContents.Count == 0)
			{
				return null;
			}
			List<XamlMember> list = new List<XamlMember>();
			foreach (string name in allAttributeContents)
			{
				XamlMember member = this._declaringType.GetMember(name);
				if (member != null)
				{
					list.Add(member);
				}
			}
			return XamlType.GetReadOnly<XamlMember>(list);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000229C8 File Offset: 0x000217C8
		private DesignerSerializationVisibility? LookupSerializationVisibility()
		{
			DesignerSerializationVisibility? result = null;
			if (this.AreAttributesAvailable)
			{
				result = this._reflector.GetAttributeValue<DesignerSerializationVisibility>(typeof(DesignerSerializationVisibilityAttribute));
			}
			return result;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000229FC File Offset: 0x000217FC
		protected virtual bool LookupIsAmbient()
		{
			if (this.AreAttributesAvailable)
			{
				return this._reflector.IsAttributePresent(typeof(AmbientAttribute));
			}
			return XamlMember.GetDefaultFlag(BoolMemberBits.Ambient);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00022A23 File Offset: 0x00021823
		protected virtual bool LookupIsEvent()
		{
			return this.UnderlyingMember is EventInfo;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00022A34 File Offset: 0x00021834
		protected virtual bool LookupIsReadPublic()
		{
			MethodInfo getter = this.Getter;
			return (!(getter != null) || getter.IsPublic) && !this.IsWriteOnly;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00022A64 File Offset: 0x00021864
		protected virtual bool LookupIsReadOnly()
		{
			if (this.UnderlyingMember != null)
			{
				return this.Setter == null;
			}
			return XamlMember.GetDefaultFlag(BoolMemberBits.ReadOnly);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00022A87 File Offset: 0x00021887
		protected virtual bool LookupIsUnknown()
		{
			if (this._reflector != null)
			{
				return this._reflector.IsUnknown;
			}
			return this.UnderlyingMember == null;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00022AA9 File Offset: 0x000218A9
		protected virtual bool LookupIsWriteOnly()
		{
			if (this.UnderlyingMember != null)
			{
				return this.Getter == null;
			}
			return XamlMember.GetDefaultFlag(BoolMemberBits.WriteOnly);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00022ACC File Offset: 0x000218CC
		protected virtual bool LookupIsWritePublic()
		{
			MethodInfo setter = this.Setter;
			return (!(setter != null) || setter.IsPublic) && !this.IsReadOnly;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00022AFC File Offset: 0x000218FC
		protected virtual XamlType LookupTargetType()
		{
			if (this.IsAttachable)
			{
				MethodInfo methodInfo = this.UnderlyingMember as MethodInfo;
				if (methodInfo != null)
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length != 0)
					{
						Type parameterType = parameters[0].ParameterType;
						return this.SchemaContext.GetXamlType(parameterType);
					}
				}
				return XamlLanguage.Object;
			}
			return this._declaringType;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00022B54 File Offset: 0x00021954
		protected virtual XamlValueConverter<TypeConverter> LookupTypeConverter()
		{
			XamlValueConverter<TypeConverter> xamlValueConverter = null;
			if (this.AreAttributesAvailable)
			{
				Type attributeType = this._reflector.GetAttributeType(typeof(TypeConverterAttribute));
				if (attributeType != null)
				{
					xamlValueConverter = this.SchemaContext.GetValueConverter<TypeConverter>(attributeType, null);
				}
			}
			if (xamlValueConverter == null && this.Type != null)
			{
				xamlValueConverter = this.Type.TypeConverter;
			}
			return xamlValueConverter;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00022BBC File Offset: 0x000219BC
		protected virtual XamlValueConverter<ValueSerializer> LookupValueSerializer()
		{
			XamlValueConverter<ValueSerializer> xamlValueConverter = null;
			if (this.AreAttributesAvailable)
			{
				Type attributeType = this._reflector.GetAttributeType(typeof(ValueSerializerAttribute));
				if (attributeType != null)
				{
					xamlValueConverter = this.SchemaContext.GetValueConverter<ValueSerializer>(attributeType, null);
				}
			}
			if (xamlValueConverter == null && this.Type != null)
			{
				xamlValueConverter = this.Type.ValueSerializer;
			}
			return xamlValueConverter;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00022C24 File Offset: 0x00021A24
		protected virtual IReadOnlyDictionary<char, char> LookupMarkupExtensionBracketCharacters()
		{
			if (this.AreAttributesAvailable)
			{
				IReadOnlyDictionary<char, char> bracketCharacterAttributes = this._reflector.GetBracketCharacterAttributes(typeof(MarkupExtensionBracketCharactersAttribute));
				if (bracketCharacterAttributes != null)
				{
					this._reflector.MarkupExtensionBracketCharactersArgument = bracketCharacterAttributes;
				}
			}
			return this._reflector.MarkupExtensionBracketCharactersArgument;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00022C6C File Offset: 0x00021A6C
		protected virtual XamlType LookupType()
		{
			Type type = this.LookupSystemType();
			if (!(type != null))
			{
				return null;
			}
			return this.SchemaContext.GetXamlType(type);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00022C98 File Offset: 0x00021A98
		protected virtual MethodInfo LookupUnderlyingGetter()
		{
			this.EnsureReflector();
			if (this._reflector.Getter != null)
			{
				return this._reflector.Getter;
			}
			PropertyInfo propertyInfo = this.UnderlyingMember as PropertyInfo;
			if (!(propertyInfo != null))
			{
				return null;
			}
			return propertyInfo.GetGetMethod(true);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00022CE8 File Offset: 0x00021AE8
		protected virtual MethodInfo LookupUnderlyingSetter()
		{
			this.EnsureReflector();
			if (this._reflector.Setter != null)
			{
				return this._reflector.Setter;
			}
			PropertyInfo propertyInfo = this.UnderlyingMember as PropertyInfo;
			if (propertyInfo != null)
			{
				return propertyInfo.GetSetMethod(true);
			}
			EventInfo eventInfo = this.UnderlyingMember as EventInfo;
			if (!(eventInfo != null))
			{
				return null;
			}
			return eventInfo.GetAddMethod(true);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00022D58 File Offset: 0x00021B58
		protected virtual MemberInfo LookupUnderlyingMember()
		{
			return this.UnderlyingMemberInternal.Value;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00022D74 File Offset: 0x00021B74
		private bool IsReadPublicIgnoringType
		{
			get
			{
				this.EnsureReflector();
				bool? flag = this._reflector.GetFlag(BoolMemberBits.ReadPublic);
				if (flag == null)
				{
					flag = new bool?(this.LookupIsReadPublic());
					this._reflector.SetFlag(BoolMemberBits.ReadPublic, flag.Value);
				}
				return flag.Value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00022DC8 File Offset: 0x00021BC8
		private bool IsWritePublicIgnoringType
		{
			get
			{
				this.EnsureReflector();
				bool? flag = this._reflector.GetFlag(BoolMemberBits.WritePublic);
				if (flag == null)
				{
					flag = new bool?(this.LookupIsWritePublic());
					this._reflector.SetFlag(BoolMemberBits.WritePublic, flag.Value);
				}
				return flag.Value;
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00022E1A File Offset: 0x00021C1A
		private static void ValidateGetter(MethodInfo method, string argumentName)
		{
			if (method == null)
			{
				return;
			}
			if (method.GetParameters().Length != 1 || method.ReturnType == typeof(void))
			{
				throw new ArgumentException(SR.Get("IncorrectGetterParamNum"), argumentName);
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00022E59 File Offset: 0x00021C59
		private static void ValidateSetter(MethodInfo method, string argumentName)
		{
			if (method != null && method.GetParameters().Length != 2)
			{
				throw new ArgumentException(SR.Get("IncorrectSetterParamNum"), argumentName);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00022E80 File Offset: 0x00021C80
		private bool AreAttributesAvailable
		{
			get
			{
				this.EnsureReflector();
				if (!this._reflector.CustomAttributeProviderIsSetVolatile)
				{
					ICustomAttributeProvider customAttributeProvider = this.LookupCustomAttributeProvider();
					if (customAttributeProvider == null)
					{
						this._reflector.UnderlyingMember = this.UnderlyingMember;
					}
					this._reflector.SetCustomAttributeProviderVolatile(customAttributeProvider);
				}
				return this._reflector.CustomAttributeProvider != null || this.UnderlyingMemberInternal.Value != null;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00022EEA File Offset: 0x00021CEA
		private XamlSchemaContext SchemaContext
		{
			get
			{
				return this._declaringType.SchemaContext;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00022EF7 File Offset: 0x00021CF7
		private static bool GetDefaultFlag(BoolMemberBits flagBit)
		{
			return (BoolMemberBits.Default & flagBit) == flagBit;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00022F00 File Offset: 0x00021D00
		private void CreateReflector()
		{
			MemberReflector value = this.LookupIsUnknown() ? MemberReflector.UnknownReflector : new MemberReflector();
			Interlocked.CompareExchange<MemberReflector>(ref this._reflector, value, null);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00022F30 File Offset: 0x00021D30
		private void EnsureDefaultValue()
		{
			this.EnsureReflector();
			if (!this._reflector.DefaultValueIsSet)
			{
				DefaultValueAttribute defaultValueAttribute = null;
				if (this.AreAttributesAvailable)
				{
					object[] customAttributes = (this._reflector.CustomAttributeProvider ?? this.UnderlyingMember).GetCustomAttributes(typeof(DefaultValueAttribute), true);
					if (customAttributes.Length != 0)
					{
						defaultValueAttribute = (DefaultValueAttribute)customAttributes[0];
					}
				}
				if (defaultValueAttribute != null)
				{
					this._reflector.DefaultValue = defaultValueAttribute.Value;
					return;
				}
				this._reflector.DefaultValueIsNotPresent = true;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00022FAE File Offset: 0x00021DAE
		private void EnsureReflector()
		{
			if (this._reflector == null)
			{
				this.CreateReflector();
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00022FC0 File Offset: 0x00021DC0
		private bool GetFlag(BoolMemberBits flagBit)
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

		// Token: 0x060002CF RID: 719 RVA: 0x00023014 File Offset: 0x00021E14
		private bool LookupBooleanValue(BoolMemberBits flag)
		{
			if (flag <= BoolMemberBits.Ambient)
			{
				switch (flag)
				{
				case BoolMemberBits.ReadOnly:
					return this.LookupIsReadOnly();
				case BoolMemberBits.WriteOnly:
					return this.LookupIsWriteOnly();
				case BoolMemberBits.ReadOnly | BoolMemberBits.WriteOnly:
					break;
				case BoolMemberBits.Event:
					return this.LookupIsEvent();
				default:
					if (flag == BoolMemberBits.Ambient)
					{
						return this.LookupIsAmbient();
					}
					break;
				}
			}
			else
			{
				if (flag == BoolMemberBits.ReadPublic)
				{
					return this.LookupIsReadPublic();
				}
				if (flag == BoolMemberBits.WritePublic)
				{
					return this.LookupIsWritePublic();
				}
			}
			return XamlMember.GetDefaultFlag(flag);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00023090 File Offset: 0x00021E90
		private string LookupConstructorArgument()
		{
			string result = null;
			if (this.AreAttributesAvailable)
			{
				bool flag;
				result = this._reflector.GetAttributeString(typeof(ConstructorArgumentAttribute), out flag);
			}
			return result;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000230C0 File Offset: 0x00021EC0
		private Type LookupSystemType()
		{
			MemberInfo underlyingMember = this.UnderlyingMember;
			PropertyInfo propertyInfo = underlyingMember as PropertyInfo;
			if (propertyInfo != null)
			{
				return propertyInfo.PropertyType;
			}
			EventInfo eventInfo = underlyingMember as EventInfo;
			if (eventInfo != null)
			{
				return eventInfo.EventHandlerType;
			}
			MethodInfo methodInfo = underlyingMember as MethodInfo;
			if (methodInfo != null)
			{
				if (methodInfo.ReturnType != null && methodInfo.ReturnType != typeof(void))
				{
					return methodInfo.ReturnType;
				}
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == 2)
				{
					return parameters[1].ParameterType;
				}
			}
			return null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00023158 File Offset: 0x00021F58
		public override bool Equals(object obj)
		{
			XamlMember xamlMember = obj as XamlMember;
			return this == xamlMember;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00023173 File Offset: 0x00021F73
		public override int GetHashCode()
		{
			return ((this.Name == null) ? 0 : this.Name.GetHashCode()) ^ (int)this._memberType ^ this.DeclaringType.GetHashCode();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0002319E File Offset: 0x00021F9E
		public bool Equals(XamlMember other)
		{
			return this == other;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000231A8 File Offset: 0x00021FA8
		public static bool operator ==(XamlMember xamlMember1, XamlMember xamlMember2)
		{
			if (xamlMember1 == xamlMember2)
			{
				return true;
			}
			if (xamlMember1 == null || xamlMember2 == null)
			{
				return false;
			}
			if (xamlMember1._memberType != xamlMember2._memberType || xamlMember1.Name != xamlMember2.Name)
			{
				return false;
			}
			if (xamlMember1.IsDirective)
			{
				return XamlDirective.NamespacesAreEqual((XamlDirective)xamlMember1, (XamlDirective)xamlMember2);
			}
			return xamlMember1.DeclaringType == xamlMember2.DeclaringType && xamlMember1.IsUnknown == xamlMember2.IsUnknown;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00023223 File Offset: 0x00022023
		public static bool operator !=(XamlMember xamlMember1, XamlMember xamlMember2)
		{
			return !(xamlMember1 == xamlMember2);
		}

		// Token: 0x04000264 RID: 612
		private string _name;

		// Token: 0x04000265 RID: 613
		private XamlType _declaringType;

		// Token: 0x04000266 RID: 614
		private readonly XamlMember.MemberType _memberType;

		// Token: 0x04000267 RID: 615
		private ThreeValuedBool _isNameValid;

		// Token: 0x04000268 RID: 616
		private MemberReflector _reflector;

		// Token: 0x04000269 RID: 617
		private NullableReference<MemberInfo> _underlyingMember;

		// Token: 0x020000FB RID: 251
		private enum MemberType : byte
		{
			// Token: 0x0400051B RID: 1307
			Instance,
			// Token: 0x0400051C RID: 1308
			Attachable,
			// Token: 0x0400051D RID: 1309
			Directive
		}
	}
}
