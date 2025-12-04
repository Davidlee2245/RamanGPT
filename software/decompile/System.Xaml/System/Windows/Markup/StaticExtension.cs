using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200009E RID: 158
	[MarkupExtensionReturnType(typeof(object))]
	[TypeConverter(typeof(StaticExtensionConverter))]
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class StaticExtension : MarkupExtension
	{
		// Token: 0x06000708 RID: 1800 RVA: 0x000324E4 File Offset: 0x000312E4
		public StaticExtension()
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00032559 File Offset: 0x00031359
		public StaticExtension(string member)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this._member = member;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00032578 File Offset: 0x00031378
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			if (this._member == null)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionStaticMember"));
			}
			Type type = this.MemberType;
			string text;
			string text2;
			if (type != null)
			{
				text = this._member;
				text2 = type.FullName + "." + this._member;
			}
			else
			{
				text2 = this._member;
				int num = this._member.IndexOf('.');
				if (num < 0)
				{
					throw new ArgumentException(SR.Get("MarkupExtensionBadStatic", new object[]
					{
						this._member
					}));
				}
				string text3 = this._member.Substring(0, num);
				if (string.IsNullOrEmpty(text3))
				{
					throw new ArgumentException(SR.Get("MarkupExtensionBadStatic", new object[]
					{
						this._member
					}));
				}
				if (serviceProvider == null)
				{
					throw new ArgumentNullException("serviceProvider");
				}
				IXamlTypeResolver xamlTypeResolver = serviceProvider.GetService(typeof(IXamlTypeResolver)) as IXamlTypeResolver;
				if (xamlTypeResolver == null)
				{
					throw new ArgumentException(SR.Get("MarkupExtensionNoContext", new object[]
					{
						base.GetType().Name,
						"IXamlTypeResolver"
					}));
				}
				type = xamlTypeResolver.Resolve(text3);
				text = this._member.Substring(num + 1, this._member.Length - num - 1);
				if (string.IsNullOrEmpty(text3))
				{
					throw new ArgumentException(SR.Get("MarkupExtensionBadStatic", new object[]
					{
						this._member
					}));
				}
			}
			if (type.IsEnum)
			{
				return Enum.Parse(type, text);
			}
			object result;
			if (this.GetFieldOrPropertyValue(type, text, out result))
			{
				return result;
			}
			throw new ArgumentException(SR.Get("MarkupExtensionBadStatic", new object[]
			{
				text2
			}));
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00032724 File Offset: 0x00031524
		private bool GetFieldOrPropertyValue(Type type, string name, out object value)
		{
			Type type2 = type;
			FieldInfo field;
			for (;;)
			{
				field = type2.GetField(name, BindingFlags.Static | BindingFlags.Public);
				if (field != null)
				{
					break;
				}
				type2 = type2.BaseType;
				if (!(type2 != null))
				{
					goto Block_2;
				}
			}
			value = field.GetValue(null);
			return true;
			Block_2:
			type2 = type;
			PropertyInfo property;
			for (;;)
			{
				property = type2.GetProperty(name, BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					break;
				}
				type2 = type2.BaseType;
				if (!(type2 != null))
				{
					goto Block_4;
				}
			}
			value = property.GetValue(null, null);
			return true;
			Block_4:
			value = null;
			return false;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0003279A File Offset: 0x0003159A
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x000327A2 File Offset: 0x000315A2
		[ConstructorArgument("member")]
		public string Member
		{
			get
			{
				return this._member;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._member = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000327BA File Offset: 0x000315BA
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000327C2 File Offset: 0x000315C2
		[DefaultValue(null)]
		public Type MemberType
		{
			get
			{
				return this._memberType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._memberType = value;
			}
		}

		// Token: 0x040003A5 RID: 933
		private string _member;

		// Token: 0x040003A6 RID: 934
		private Type _memberType;
	}
}
