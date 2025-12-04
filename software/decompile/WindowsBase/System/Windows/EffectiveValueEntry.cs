using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000151 RID: 337
	[FriendAccessAllowed]
	internal struct EffectiveValueEntry
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x0004F060 File Offset: 0x0004D660
		internal static EffectiveValueEntry CreateDefaultValueEntry(DependencyProperty dp, object value)
		{
			return new EffectiveValueEntry(dp, BaseValueSourceInternal.Default)
			{
				Value = value
			};
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0004F07F File Offset: 0x0004D67F
		internal EffectiveValueEntry(DependencyProperty dp)
		{
			this._propertyIndex = (short)dp.GlobalIndex;
			this._value = null;
			this._source = (FullValueSource)0;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0004F09C File Offset: 0x0004D69C
		internal EffectiveValueEntry(DependencyProperty dp, BaseValueSourceInternal valueSource)
		{
			this._propertyIndex = (short)dp.GlobalIndex;
			this._value = DependencyProperty.UnsetValue;
			this._source = (FullValueSource)valueSource;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0004F09C File Offset: 0x0004D69C
		internal EffectiveValueEntry(DependencyProperty dp, FullValueSource fullValueSource)
		{
			this._propertyIndex = (short)dp.GlobalIndex;
			this._value = DependencyProperty.UnsetValue;
			this._source = fullValueSource;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0004F0BD File Offset: 0x0004D6BD
		internal void SetExpressionValue(object value, object baseValue)
		{
			this.EnsureModifiedValue(false).ExpressionValue = value;
			this.IsExpression = true;
			this.IsDeferredReference = (value is DeferredReference);
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0004F0E2 File Offset: 0x0004D6E2
		internal void SetAnimatedValue(object value, object baseValue)
		{
			this.EnsureModifiedValue(false).AnimatedValue = value;
			this.IsAnimated = true;
			this.IsDeferredReference = false;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0004F100 File Offset: 0x0004D700
		internal void SetCoercedValue(object value, object baseValue, bool skipBaseValueChecks, bool coerceWithCurrentValue)
		{
			if (this.IsCoercedWithCurrentValue)
			{
				baseValue = this.ModifiedValue.BaseValue;
			}
			this.EnsureModifiedValue(coerceWithCurrentValue).CoercedValue = value;
			this.IsCoerced = true;
			this.IsCoercedWithCurrentValue = coerceWithCurrentValue;
			if (coerceWithCurrentValue)
			{
				this.IsDeferredReference = (value is DeferredReference);
				return;
			}
			this.IsDeferredReference = false;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0004F15C File Offset: 0x0004D75C
		internal void ResetAnimatedValue()
		{
			if (this.IsAnimated)
			{
				ModifiedValue modifiedValue = this.ModifiedValue;
				modifiedValue.AnimatedValue = null;
				this.IsAnimated = false;
				if (!this.HasModifiers)
				{
					this.Value = modifiedValue.BaseValue;
					return;
				}
				this.ComputeIsDeferred();
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0004F1A4 File Offset: 0x0004D7A4
		internal void ResetCoercedValue()
		{
			if (this.IsCoerced)
			{
				ModifiedValue modifiedValue = this.ModifiedValue;
				modifiedValue.CoercedValue = null;
				this.IsCoerced = false;
				if (!this.HasModifiers)
				{
					this.Value = modifiedValue.BaseValue;
					return;
				}
				this.ComputeIsDeferred();
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0004F1E9 File Offset: 0x0004D7E9
		internal void ResetValue(object value, bool hasExpressionMarker)
		{
			this._source &= FullValueSource.ValueSourceMask;
			this._value = value;
			if (hasExpressionMarker)
			{
				this.HasExpressionMarker = true;
				return;
			}
			this.ComputeIsDeferred();
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0004F214 File Offset: 0x0004D814
		internal void RestoreExpressionMarker()
		{
			if (this.HasModifiers)
			{
				ModifiedValue modifiedValue = this.ModifiedValue;
				modifiedValue.ExpressionValue = modifiedValue.BaseValue;
				modifiedValue.BaseValue = DependencyObject.ExpressionInAlternativeStore;
				this._source |= (FullValueSource)272;
				this.ComputeIsDeferred();
				return;
			}
			object value = this.Value;
			this.Value = DependencyObject.ExpressionInAlternativeStore;
			this.SetExpressionValue(value, DependencyObject.ExpressionInAlternativeStore);
			this._source |= FullValueSource.HasExpressionMarker;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0004F290 File Offset: 0x0004D890
		private void ComputeIsDeferred()
		{
			bool isDeferredReference = false;
			if (!this.HasModifiers)
			{
				isDeferredReference = (this.Value is DeferredReference);
			}
			else if (this.ModifiedValue != null)
			{
				if (this.IsCoercedWithCurrentValue)
				{
					isDeferredReference = (this.ModifiedValue.CoercedValue is DeferredReference);
				}
				else if (this.IsExpression)
				{
					isDeferredReference = (this.ModifiedValue.ExpressionValue is DeferredReference);
				}
			}
			this.IsDeferredReference = isDeferredReference;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0004F301 File Offset: 0x0004D901
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x0004F309 File Offset: 0x0004D909
		public int PropertyIndex
		{
			get
			{
				return (int)this._propertyIndex;
			}
			set
			{
				this._propertyIndex = (short)value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x0004F313 File Offset: 0x0004D913
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0004F31B File Offset: 0x0004D91B
		internal object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
				this.IsDeferredReference = (value is DeferredReference);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0004F333 File Offset: 0x0004D933
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x0004F33E File Offset: 0x0004D93E
		internal BaseValueSourceInternal BaseValueSourceInternal
		{
			get
			{
				return (BaseValueSourceInternal)(this._source & FullValueSource.ValueSourceMask);
			}
			set
			{
				this._source = ((this._source & (FullValueSource)(-16)) | (FullValueSource)value);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0004F354 File Offset: 0x0004D954
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x0004F383 File Offset: 0x0004D983
		internal bool IsDeferredReference
		{
			get
			{
				bool flag = this.ReadPrivateFlag(FullValueSource.IsPotentiallyADeferredReference);
				if (flag)
				{
					this.ComputeIsDeferred();
					flag = this.ReadPrivateFlag(FullValueSource.IsPotentiallyADeferredReference);
				}
				return flag;
			}
			private set
			{
				this.WritePrivateFlag(FullValueSource.IsPotentiallyADeferredReference, value);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0004F391 File Offset: 0x0004D991
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x0004F39B File Offset: 0x0004D99B
		internal bool IsExpression
		{
			get
			{
				return this.ReadPrivateFlag(FullValueSource.IsExpression);
			}
			private set
			{
				this.WritePrivateFlag(FullValueSource.IsExpression, value);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0004F3A6 File Offset: 0x0004D9A6
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0004F3B0 File Offset: 0x0004D9B0
		internal bool IsAnimated
		{
			get
			{
				return this.ReadPrivateFlag(FullValueSource.IsAnimated);
			}
			private set
			{
				this.WritePrivateFlag(FullValueSource.IsAnimated, value);
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0004F3BB File Offset: 0x0004D9BB
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x0004F3C5 File Offset: 0x0004D9C5
		internal bool IsCoerced
		{
			get
			{
				return this.ReadPrivateFlag(FullValueSource.IsCoerced);
			}
			private set
			{
				this.WritePrivateFlag(FullValueSource.IsCoerced, value);
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0004F3D0 File Offset: 0x0004D9D0
		internal bool HasModifiers
		{
			get
			{
				return (this._source & FullValueSource.ModifiersMask) > (FullValueSource)0;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0004F3DE File Offset: 0x0004D9DE
		internal FullValueSource FullValueSource
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0004F3E6 File Offset: 0x0004D9E6
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0004F3F3 File Offset: 0x0004D9F3
		internal bool HasExpressionMarker
		{
			get
			{
				return this.ReadPrivateFlag(FullValueSource.HasExpressionMarker);
			}
			set
			{
				this.WritePrivateFlag(FullValueSource.HasExpressionMarker, value);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0004F401 File Offset: 0x0004DA01
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x0004F40E File Offset: 0x0004DA0E
		internal bool IsCoercedWithCurrentValue
		{
			get
			{
				return this.ReadPrivateFlag(FullValueSource.IsCoercedWithCurrentValue);
			}
			set
			{
				this.WritePrivateFlag(FullValueSource.IsCoercedWithCurrentValue, value);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0004F41C File Offset: 0x0004DA1C
		internal EffectiveValueEntry GetFlattenedEntry(RequestFlags requests)
		{
			if ((this._source & (FullValueSource)368) == (FullValueSource)0)
			{
				return this;
			}
			if (!this.HasModifiers)
			{
				return new EffectiveValueEntry
				{
					BaseValueSourceInternal = this.BaseValueSourceInternal,
					PropertyIndex = this.PropertyIndex
				};
			}
			EffectiveValueEntry result = default(EffectiveValueEntry);
			result.BaseValueSourceInternal = this.BaseValueSourceInternal;
			result.PropertyIndex = this.PropertyIndex;
			result.IsDeferredReference = this.IsDeferredReference;
			ModifiedValue modifiedValue = this.ModifiedValue;
			if (this.IsCoerced)
			{
				if ((requests & RequestFlags.CoercionBaseValue) == RequestFlags.FullyResolved)
				{
					result.Value = modifiedValue.CoercedValue;
				}
				else if (this.IsCoercedWithCurrentValue)
				{
					result.Value = modifiedValue.CoercedValue;
				}
				else if (this.IsAnimated && (requests & RequestFlags.AnimationBaseValue) == RequestFlags.FullyResolved)
				{
					result.Value = modifiedValue.AnimatedValue;
				}
				else if (this.IsExpression)
				{
					result.Value = modifiedValue.ExpressionValue;
				}
				else
				{
					result.Value = modifiedValue.BaseValue;
				}
			}
			else if (this.IsAnimated)
			{
				if ((requests & RequestFlags.AnimationBaseValue) == RequestFlags.FullyResolved)
				{
					result.Value = modifiedValue.AnimatedValue;
				}
				else if (this.IsExpression)
				{
					result.Value = modifiedValue.ExpressionValue;
				}
				else
				{
					result.Value = modifiedValue.BaseValue;
				}
			}
			else
			{
				object expressionValue = modifiedValue.ExpressionValue;
				result.Value = expressionValue;
			}
			return result;
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0004F570 File Offset: 0x0004DB70
		internal void SetAnimationBaseValue(object animationBaseValue)
		{
			if (!this.HasModifiers)
			{
				this.Value = animationBaseValue;
				return;
			}
			ModifiedValue modifiedValue = this.ModifiedValue;
			if (this.IsExpression)
			{
				modifiedValue.ExpressionValue = animationBaseValue;
			}
			else
			{
				modifiedValue.BaseValue = animationBaseValue;
			}
			this.ComputeIsDeferred();
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0004F5B4 File Offset: 0x0004DBB4
		internal void SetCoersionBaseValue(object coersionBaseValue)
		{
			if (!this.HasModifiers)
			{
				this.Value = coersionBaseValue;
				return;
			}
			ModifiedValue modifiedValue = this.ModifiedValue;
			if (this.IsAnimated)
			{
				modifiedValue.AnimatedValue = coersionBaseValue;
			}
			else if (this.IsExpression)
			{
				modifiedValue.ExpressionValue = coersionBaseValue;
			}
			else
			{
				modifiedValue.BaseValue = coersionBaseValue;
			}
			this.ComputeIsDeferred();
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0004F607 File Offset: 0x0004DC07
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x0004F633 File Offset: 0x0004DC33
		internal object LocalValue
		{
			get
			{
				if (this.BaseValueSourceInternal != BaseValueSourceInternal.Local)
				{
					return DependencyProperty.UnsetValue;
				}
				if (!this.HasModifiers)
				{
					return this.Value;
				}
				return this.ModifiedValue.BaseValue;
			}
			set
			{
				if (!this.HasModifiers)
				{
					this.Value = value;
					return;
				}
				this.ModifiedValue.BaseValue = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0004F651 File Offset: 0x0004DC51
		internal ModifiedValue ModifiedValue
		{
			get
			{
				if (this._value != null)
				{
					return this._value as ModifiedValue;
				}
				return null;
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0004F668 File Offset: 0x0004DC68
		private ModifiedValue EnsureModifiedValue(bool useWeakReferenceForBaseValue = false)
		{
			ModifiedValue modifiedValue;
			if (this._value == null)
			{
				modifiedValue = (this._value = new ModifiedValue());
			}
			else
			{
				modifiedValue = (this._value as ModifiedValue);
				if (modifiedValue == null)
				{
					modifiedValue = new ModifiedValue();
					modifiedValue.SetBaseValue(this._value, useWeakReferenceForBaseValue);
					this._value = modifiedValue;
				}
			}
			return modifiedValue;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0004F6B8 File Offset: 0x0004DCB8
		internal void Clear()
		{
			this._propertyIndex = -1;
			this._value = null;
			this._source = (FullValueSource)0;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0004F6CF File Offset: 0x0004DCCF
		private void WritePrivateFlag(FullValueSource bit, bool value)
		{
			if (value)
			{
				this._source |= bit;
				return;
			}
			this._source &= ~bit;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0004F6F3 File Offset: 0x0004DCF3
		private bool ReadPrivateFlag(FullValueSource bit)
		{
			return (this._source & bit) > (FullValueSource)0;
		}

		// Token: 0x040011BD RID: 4541
		private object _value;

		// Token: 0x040011BE RID: 4542
		private short _propertyIndex;

		// Token: 0x040011BF RID: 4543
		private FullValueSource _source;
	}
}
