using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Markup;

namespace System.Xaml.Schema
{
	// Token: 0x02000076 RID: 118
	internal class MemberReflector : Reflector
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0002E731 File Offset: 0x0002D531
		internal MemberReflector()
		{
			this._designerSerializationVisibility = (DesignerSerializationVisibility)2147483647;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002E744 File Offset: 0x0002D544
		internal MemberReflector(bool isEvent) : this()
		{
			if (isEvent)
			{
				this._memberBits = 4;
			}
			this._memberBits |= Reflector.GetValidMask(4);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0002E769 File Offset: 0x0002D569
		internal MemberReflector(MethodInfo getter, MethodInfo setter, bool isEvent) : this(isEvent)
		{
			this._getter.Value = getter;
			this._setter.Value = setter;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0002E78C File Offset: 0x0002D58C
		internal MemberReflector(XamlType type, XamlValueConverter<TypeConverter> typeConverter)
		{
			this.Type = type;
			this._typeConverter.Value = typeConverter;
			this._designerSerializationVisibility = DesignerSerializationVisibility.Visible;
			this._memberBits = -65440;
			this._deferringLoader.Value = null;
			this._getter.Value = null;
			this._setter.Value = null;
			this._valueSerializer.Value = null;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0002E7F4 File Offset: 0x0002D5F4
		internal static MemberReflector UnknownReflector
		{
			get
			{
				if (MemberReflector.s_UnknownReflector == null)
				{
					MemberReflector.s_UnknownReflector = new MemberReflector();
					MemberReflector.s_UnknownReflector._designerSerializationVisibility = DesignerSerializationVisibility.Visible;
					MemberReflector.s_UnknownReflector._memberBits = -65432;
					MemberReflector.s_UnknownReflector._deferringLoader.Value = null;
					MemberReflector.s_UnknownReflector._getter.Value = null;
					MemberReflector.s_UnknownReflector._setter.Value = null;
					MemberReflector.s_UnknownReflector._typeConverter.Value = null;
					MemberReflector.s_UnknownReflector._valueSerializer.Value = null;
					MemberReflector.s_UnknownReflector.DependsOn = XamlType.EmptyList<XamlMember>.Value;
					MemberReflector.s_UnknownReflector.Invoker = XamlMemberInvoker.UnknownInvoker;
					MemberReflector.s_UnknownReflector.Type = XamlLanguage.Object;
				}
				return MemberReflector.s_UnknownReflector;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0002E8B1 File Offset: 0x0002D6B1
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0002E8BE File Offset: 0x0002D6BE
		internal string ConstructorArgument
		{
			get
			{
				return this._constructorArgument.Value;
			}
			set
			{
				this._constructorArgument.Value = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0002E8CC File Offset: 0x0002D6CC
		internal bool ConstructorArgumentIsSet
		{
			get
			{
				return this._constructorArgument.IsSet;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0002E8D9 File Offset: 0x0002D6D9
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0002E8E1 File Offset: 0x0002D6E1
		internal IReadOnlyDictionary<char, char> MarkupExtensionBracketCharactersArgument { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0002E8EA File Offset: 0x0002D6EA
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0002E8F2 File Offset: 0x0002D6F2
		internal bool MarkupExtensionBracketCharactersArgumentIsSet { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0002E8FB File Offset: 0x0002D6FB
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0002E917 File Offset: 0x0002D717
		internal object DefaultValue
		{
			get
			{
				if (!this._defaultValue.IsNotPresent)
				{
					return this._defaultValue.Value;
				}
				return null;
			}
			set
			{
				this._defaultValue.Value = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0002E925 File Offset: 0x0002D725
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0002E932 File Offset: 0x0002D732
		internal bool DefaultValueIsNotPresent
		{
			get
			{
				return this._defaultValue.IsNotPresent;
			}
			set
			{
				this._defaultValue.IsNotPresent = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0002E940 File Offset: 0x0002D740
		internal bool DefaultValueIsSet
		{
			get
			{
				return this._defaultValue.IsSet;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0002E94D File Offset: 0x0002D74D
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0002E95A File Offset: 0x0002D75A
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0002E968 File Offset: 0x0002D768
		internal bool DeferringLoaderIsSet
		{
			get
			{
				return this._deferringLoader.IsSet;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0002E975 File Offset: 0x0002D775
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0002E97D File Offset: 0x0002D77D
		internal IList<XamlMember> DependsOn { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0002E988 File Offset: 0x0002D788
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0002E9B7 File Offset: 0x0002D7B7
		internal DesignerSerializationVisibility? SerializationVisibility
		{
			get
			{
				if (this._designerSerializationVisibility == (DesignerSerializationVisibility)2147483646)
				{
					return null;
				}
				return new DesignerSerializationVisibility?(this._designerSerializationVisibility);
			}
			set
			{
				this._designerSerializationVisibility = value.GetValueOrDefault((DesignerSerializationVisibility)2147483646);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0002E9CB File Offset: 0x0002D7CB
		internal bool DesignerSerializationVisibilityIsSet
		{
			get
			{
				return this._designerSerializationVisibility != (DesignerSerializationVisibility)2147483647;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0002E9DD File Offset: 0x0002D7DD
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0002E9EA File Offset: 0x0002D7EA
		internal MethodInfo Getter
		{
			get
			{
				return this._getter.Value;
			}
			set
			{
				this._getter.SetIfNull(value);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0002E9F8 File Offset: 0x0002D7F8
		internal bool GetterIsSet
		{
			get
			{
				return this._getter.IsSet;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0002EA05 File Offset: 0x0002D805
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0002EA0D File Offset: 0x0002D80D
		internal XamlMemberInvoker Invoker { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0002EA16 File Offset: 0x0002D816
		internal bool IsUnknown
		{
			get
			{
				return (this._memberBits & 8) != 0;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0002EA23 File Offset: 0x0002D823
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x0002EA30 File Offset: 0x0002D830
		internal MethodInfo Setter
		{
			get
			{
				return this._setter.Value;
			}
			set
			{
				this._setter.SetIfNull(value);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0002EA3E File Offset: 0x0002D83E
		internal bool SetterIsSet
		{
			get
			{
				return this._setter.IsSet;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0002EA4B File Offset: 0x0002D84B
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0002EA53 File Offset: 0x0002D853
		internal XamlType Type { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0002EA5C File Offset: 0x0002D85C
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0002EA64 File Offset: 0x0002D864
		internal XamlType TargetType { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0002EA6D File Offset: 0x0002D86D
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0002EA7A File Offset: 0x0002D87A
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0002EA88 File Offset: 0x0002D888
		internal bool TypeConverterIsSet
		{
			get
			{
				return this._typeConverter.IsSet;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0002EA95 File Offset: 0x0002D895
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0002EA9D File Offset: 0x0002D89D
		internal MemberInfo UnderlyingMember { get; set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0002EAA6 File Offset: 0x0002D8A6
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0002EAB3 File Offset: 0x0002D8B3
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0002EAC1 File Offset: 0x0002D8C1
		internal bool ValueSerializerIsSet
		{
			get
			{
				return this._valueSerializer.IsSet;
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002EACE File Offset: 0x0002D8CE
		internal bool? GetFlag(BoolMemberBits flag)
		{
			return Reflector.GetFlag(this._memberBits, (int)flag);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0002EADC File Offset: 0x0002D8DC
		internal void SetFlag(BoolMemberBits flag, bool value)
		{
			Reflector.SetFlag(ref this._memberBits, (int)flag, value);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002EAEB File Offset: 0x0002D8EB
		internal static bool IsInternalVisibleTo(MethodInfo method, Assembly accessingAssembly, XamlSchemaContext schemaContext)
		{
			return !(accessingAssembly == null) && (method.IsAssembly || method.IsFamilyOrAssembly) && (TypeReflector.IsInternal(method.DeclaringType) || schemaContext.AreInternalsVisibleTo(method.DeclaringType.Assembly, accessingAssembly));
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0002EB2C File Offset: 0x0002D92C
		internal static bool IsProtectedVisibleTo(MethodInfo method, Type derivedType, XamlSchemaContext schemaContext)
		{
			return !(derivedType == null) && (derivedType.Equals(method.DeclaringType) || derivedType.IsSubclassOf(method.DeclaringType)) && (method.IsFamily || method.IsFamilyOrAssembly || (method.IsFamilyAndAssembly && (TypeReflector.IsInternal(method.DeclaringType) || schemaContext.AreInternalsVisibleTo(method.DeclaringType.Assembly, derivedType.Assembly))));
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0002EBA4 File Offset: 0x0002D9A4
		internal static bool GenericArgumentsAreVisibleTo(MethodInfo method, Assembly accessingAssembly, XamlSchemaContext schemaContext)
		{
			if (method.IsGenericMethod)
			{
				Type[] genericArguments = method.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (!TypeReflector.IsVisibleTo(genericArguments[i], accessingAssembly, schemaContext))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0002EBDD File Offset: 0x0002D9DD
		protected override MemberInfo Member
		{
			get
			{
				return this.UnderlyingMember;
			}
		}

		// Token: 0x04000336 RID: 822
		private const DesignerSerializationVisibility VisibilityInvalid = (DesignerSerializationVisibility)2147483647;

		// Token: 0x04000337 RID: 823
		private const DesignerSerializationVisibility VisibilityNone = (DesignerSerializationVisibility)2147483646;

		// Token: 0x04000338 RID: 824
		private static MemberReflector s_UnknownReflector;

		// Token: 0x04000339 RID: 825
		private NullableReference<string> _constructorArgument;

		// Token: 0x0400033A RID: 826
		private NullableReference<XamlValueConverter<XamlDeferringLoader>> _deferringLoader;

		// Token: 0x0400033B RID: 827
		private NullableReference<object> _defaultValue;

		// Token: 0x0400033C RID: 828
		private NullableReference<MethodInfo> _getter;

		// Token: 0x0400033D RID: 829
		private NullableReference<MethodInfo> _setter;

		// Token: 0x0400033E RID: 830
		private NullableReference<XamlValueConverter<TypeConverter>> _typeConverter;

		// Token: 0x0400033F RID: 831
		private NullableReference<XamlValueConverter<ValueSerializer>> _valueSerializer;

		// Token: 0x04000340 RID: 832
		private DesignerSerializationVisibility _designerSerializationVisibility;

		// Token: 0x04000341 RID: 833
		private int _memberBits;
	}
}
