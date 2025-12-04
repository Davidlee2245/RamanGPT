using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000A1 RID: 161
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[TypeConverter(typeof(TypeExtensionConverter))]
	[MarkupExtensionReturnType(typeof(Type))]
	public class TypeExtension : MarkupExtension
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x000324E4 File Offset: 0x000312E4
		public TypeExtension()
		{
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0003288A File Offset: 0x0003168A
		public TypeExtension(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this._typeName = typeName;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000328A8 File Offset: 0x000316A8
		public TypeExtension(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._type = type;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000328C8 File Offset: 0x000316C8
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			if (this._type != null)
			{
				return this._type;
			}
			if (this._typeName == null)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionTypeName"));
			}
			if (serviceProvider == null)
			{
				throw new ArgumentNullException("serviceProvider");
			}
			IXamlTypeResolver xamlTypeResolver = serviceProvider.GetService(typeof(IXamlTypeResolver)) as IXamlTypeResolver;
			if (xamlTypeResolver == null)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionNoContext", new object[]
				{
					base.GetType().Name,
					"IXamlTypeResolver"
				}));
			}
			this._type = xamlTypeResolver.Resolve(this._typeName);
			if (this._type == null)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionTypeNameBad", new object[]
				{
					this._typeName
				}));
			}
			return this._type;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0003299A File Offset: 0x0003179A
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x000329A2 File Offset: 0x000317A2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._typeName = value;
				this._type = null;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x000329C1 File Offset: 0x000317C1
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x000329C9 File Offset: 0x000317C9
		[ConstructorArgument("type")]
		[DefaultValue(null)]
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._type = value;
				this._typeName = null;
			}
		}

		// Token: 0x040003A7 RID: 935
		private string _typeName;

		// Token: 0x040003A8 RID: 936
		private Type _type;
	}
}
