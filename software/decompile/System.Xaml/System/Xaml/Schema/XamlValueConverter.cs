using System;
using System.ComponentModel;
using System.Threading;

namespace System.Xaml.Schema
{
	// Token: 0x02000081 RID: 129
	public class XamlValueConverter<TConverterBase> : IEquatable<XamlValueConverter<TConverterBase>> where TConverterBase : class
	{
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x000317E3 File Offset: 0x000305E3
		public string Name { get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x000317EB File Offset: 0x000305EB
		public Type ConverterType { get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000317F3 File Offset: 0x000305F3
		public XamlType TargetType { get; }

		// Token: 0x0600068F RID: 1679 RVA: 0x000317FB File Offset: 0x000305FB
		public XamlValueConverter(Type converterType, XamlType targetType) : this(converterType, targetType, null)
		{
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00031808 File Offset: 0x00030608
		public XamlValueConverter(Type converterType, XamlType targetType, string name)
		{
			if (converterType == null && targetType == null && name == null)
			{
				throw new ArgumentException(SR.Get("ArgumentRequired", new object[]
				{
					"converterType, targetType, name"
				}));
			}
			this.ConverterType = converterType;
			this.TargetType = targetType;
			this.Name = (name ?? this.GetDefaultName());
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00031870 File Offset: 0x00030670
		public TConverterBase ConverterInstance
		{
			get
			{
				if (!this._instanceIsSet)
				{
					Interlocked.CompareExchange<TConverterBase>(ref this._instance, this.CreateInstance(), default(TConverterBase));
					this._instanceIsSet = true;
				}
				return this._instance;
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000318B1 File Offset: 0x000306B1
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x000318B9 File Offset: 0x000306B9
		internal virtual bool IsPublic
		{
			get
			{
				if (this._isPublic == ThreeValuedBool.NotSet)
				{
					this._isPublic = ((this.ConverterType == null || this.ConverterType.IsVisible) ? ThreeValuedBool.True : ThreeValuedBool.False);
				}
				return this._isPublic == ThreeValuedBool.True;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000318F4 File Offset: 0x000306F4
		protected virtual TConverterBase CreateInstance()
		{
			if (this.ConverterType == typeof(EnumConverter) && this.TargetType.UnderlyingType != null && this.TargetType.UnderlyingType.IsEnum)
			{
				return (TConverterBase)((object)new EnumConverter(this.TargetType.UnderlyingType));
			}
			if (!(this.ConverterType != null))
			{
				return default(TConverterBase);
			}
			if (!typeof(TConverterBase).IsAssignableFrom(this.ConverterType))
			{
				throw new XamlSchemaException(SR.Get("ConverterMustDeriveFromBase", new object[]
				{
					this.ConverterType,
					typeof(TConverterBase)
				}));
			}
			return (TConverterBase)((object)SafeReflectionInvoker.CreateInstance(this.ConverterType, null));
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000319C0 File Offset: 0x000307C0
		private string GetDefaultName()
		{
			if (!(this.ConverterType != null))
			{
				return this.TargetType.Name;
			}
			if (this.TargetType != null)
			{
				return this.ConverterType.Name + "(" + this.TargetType.Name + ")";
			}
			return this.ConverterType.Name;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00031A28 File Offset: 0x00030828
		public override bool Equals(object obj)
		{
			XamlValueConverter<TConverterBase> xamlValueConverter = obj as XamlValueConverter<TConverterBase>;
			return xamlValueConverter != null && this == xamlValueConverter;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00031A48 File Offset: 0x00030848
		public override int GetHashCode()
		{
			int num = this.Name.GetHashCode();
			if (this.ConverterType != null)
			{
				num ^= this.ConverterType.GetHashCode();
			}
			if (this.TargetType != null)
			{
				num ^= this.TargetType.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00031A9A File Offset: 0x0003089A
		public bool Equals(XamlValueConverter<TConverterBase> other)
		{
			return this == other;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00031AA4 File Offset: 0x000308A4
		public static bool operator ==(XamlValueConverter<TConverterBase> converter1, XamlValueConverter<TConverterBase> converter2)
		{
			if (converter1 == null)
			{
				return converter2 == null;
			}
			return converter2 != null && (converter1.ConverterType == converter2.ConverterType && converter1.TargetType == converter2.TargetType) && converter1.Name == converter2.Name;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00031AF7 File Offset: 0x000308F7
		public static bool operator !=(XamlValueConverter<TConverterBase> converter1, XamlValueConverter<TConverterBase> converter2)
		{
			return !(converter1 == converter2);
		}

		// Token: 0x04000388 RID: 904
		private TConverterBase _instance;

		// Token: 0x04000389 RID: 905
		private ThreeValuedBool _isPublic;

		// Token: 0x0400038A RID: 906
		private volatile bool _instanceIsSet;
	}
}
