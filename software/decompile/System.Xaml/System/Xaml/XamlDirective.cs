using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Xaml.Schema;

namespace System.Xaml
{
	// Token: 0x02000039 RID: 57
	public class XamlDirective : XamlMember
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x000204B1 File Offset: 0x0001F2B1
		internal XamlDirective(IEnumerable<string> xamlNamespaces, string name, AllowedMemberLocations allowedLocation, MemberReflector reflector) : base(name, reflector)
		{
			this._xamlNamespaces = XamlDirective.GetReadOnly(xamlNamespaces);
			this._allowedLocation = allowedLocation;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000204CF File Offset: 0x0001F2CF
		public XamlDirective(IEnumerable<string> xamlNamespaces, string name, XamlType xamlType, XamlValueConverter<TypeConverter> typeConverter, AllowedMemberLocations allowedLocation) : base(name, new MemberReflector(xamlType, typeConverter))
		{
			if (xamlType == null)
			{
				throw new ArgumentNullException("xamlType");
			}
			this._xamlNamespaces = XamlDirective.GetReadOnly(xamlNamespaces);
			this._allowedLocation = allowedLocation;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00020508 File Offset: 0x0001F308
		public XamlDirective(string xamlNamespace, string name) : base(name, null)
		{
			this._xamlNamespaces = XamlDirective.GetReadOnly(xamlNamespace);
			this._allowedLocation = AllowedMemberLocations.Any;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00020525 File Offset: 0x0001F325
		public AllowedMemberLocations AllowedLocation
		{
			get
			{
				return this._allowedLocation;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00020530 File Offset: 0x0001F330
		public override int GetHashCode()
		{
			int num = (base.Name == null) ? 0 : base.Name.GetHashCode();
			foreach (string text in this._xamlNamespaces)
			{
				num ^= text.GetHashCode();
			}
			return num;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00020598 File Offset: 0x0001F398
		public override string ToString()
		{
			if (this._xamlNamespaces.Count > 0)
			{
				return "{" + this._xamlNamespaces[0] + "}" + base.Name;
			}
			return base.Name;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000205D0 File Offset: 0x0001F3D0
		public override IList<string> GetXamlNamespaces()
		{
			return this._xamlNamespaces;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000205D8 File Offset: 0x0001F3D8
		internal static bool NamespacesAreEqual(XamlDirective directive1, XamlDirective directive2)
		{
			IList<string> xamlNamespaces = directive1._xamlNamespaces;
			IList<string> xamlNamespaces2 = directive2._xamlNamespaces;
			if (xamlNamespaces.Count != xamlNamespaces2.Count)
			{
				return false;
			}
			for (int i = 0; i < xamlNamespaces.Count; i++)
			{
				if (xamlNamespaces[i] != xamlNamespaces2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0002062C File Offset: 0x0001F42C
		protected sealed override XamlMemberInvoker LookupInvoker()
		{
			return XamlMemberInvoker.DirectiveInvoker;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override ICustomAttributeProvider LookupCustomAttributeProvider()
		{
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override IList<XamlMember> LookupDependsOn()
		{
			return null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override XamlValueConverter<XamlDeferringLoader> LookupDeferringLoader()
		{
			return null;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00019ACB File Offset: 0x000188CB
		protected sealed override bool LookupIsAmbient()
		{
			return false;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00019ACB File Offset: 0x000188CB
		protected sealed override bool LookupIsEvent()
		{
			return false;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00019ACB File Offset: 0x000188CB
		protected sealed override bool LookupIsReadOnly()
		{
			return false;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001AAB5 File Offset: 0x000198B5
		protected sealed override bool LookupIsReadPublic()
		{
			return true;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00020636 File Offset: 0x0001F436
		protected sealed override bool LookupIsUnknown()
		{
			return base.IsUnknown;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00019ACB File Offset: 0x000188CB
		protected sealed override bool LookupIsWriteOnly()
		{
			return false;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001AAB5 File Offset: 0x000198B5
		protected sealed override bool LookupIsWritePublic()
		{
			return true;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override XamlType LookupTargetType()
		{
			return null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0002063E File Offset: 0x0001F43E
		protected sealed override XamlValueConverter<TypeConverter> LookupTypeConverter()
		{
			return base.TypeConverter;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00020646 File Offset: 0x0001F446
		protected sealed override XamlType LookupType()
		{
			return base.Type;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override MethodInfo LookupUnderlyingGetter()
		{
			return null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override MemberInfo LookupUnderlyingMember()
		{
			return null;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00020633 File Offset: 0x0001F433
		protected sealed override MethodInfo LookupUnderlyingSetter()
		{
			return null;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0002064E File Offset: 0x0001F44E
		private static ReadOnlyCollection<string> GetReadOnly(string xamlNamespace)
		{
			if (xamlNamespace == null)
			{
				throw new ArgumentNullException("xamlNamespace");
			}
			return new ReadOnlyCollection<string>(new string[]
			{
				xamlNamespace
			});
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00020670 File Offset: 0x0001F470
		private static ReadOnlyCollection<string> GetReadOnly(IEnumerable<string> xamlNamespaces)
		{
			if (xamlNamespaces == null)
			{
				throw new ArgumentNullException("xamlNamespaces");
			}
			List<string> list = new List<string>(xamlNamespaces);
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						throw new ArgumentException(SR.Get("CollectionCannotContainNulls", new object[]
						{
							"xamlNamespaces"
						}));
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x04000200 RID: 512
		private AllowedMemberLocations _allowedLocation;

		// Token: 0x04000201 RID: 513
		private readonly IList<string> _xamlNamespaces;
	}
}
