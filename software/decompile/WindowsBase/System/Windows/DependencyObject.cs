using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Markup;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.ComponentModel;
using MS.Internal.KnownBoxes;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x02000142 RID: 322
	[NameScopeProperty("NameScope", typeof(NameScope))]
	[TypeDescriptionProvider(typeof(DependencyObjectProvider))]
	public class DependencyObject : DispatcherObject
	{
		// Token: 0x06000B38 RID: 2872 RVA: 0x0004ABF7 File Offset: 0x000491F7
		public DependencyObject()
		{
			this.Initialize();
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0004AC05 File Offset: 0x00049205
		public DependencyObjectType DependencyObjectType
		{
			get
			{
				if (this._dType == null)
				{
					this._dType = DependencyObjectType.FromSystemTypeInternal(base.GetType());
				}
				return this._dType;
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0004AC26 File Offset: 0x00049226
		private void Initialize()
		{
			this.CanBeInheritanceContext = true;
			this.CanModifyEffectiveValues = true;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0004AC36 File Offset: 0x00049236
		[FriendAccessAllowed]
		internal virtual void Seal()
		{
			PropertyMetadata.PromoteAllCachedDefaultValues(this);
			DependencyObject.DependentListMapField.ClearValue(this);
			this.DO_Sealed = true;
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x0004AC50 File Offset: 0x00049250
		public bool IsSealed
		{
			get
			{
				return this.DO_Sealed;
			}
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0004AC58 File Offset: 0x00049258
		public sealed override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0004AC61 File Offset: 0x00049261
		public sealed override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0004AC6C File Offset: 0x0004926C
		public object GetValue(DependencyProperty dp)
		{
			base.VerifyAccess();
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			return this.GetValueEntry(this.LookupEntry(dp.GlobalIndex), dp, null, RequestFlags.FullyResolved).Value;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0004ACAC File Offset: 0x000492AC
		[FriendAccessAllowed]
		internal EffectiveValueEntry GetValueEntry(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata, RequestFlags requests)
		{
			EffectiveValueEntry result;
			if (dp.ReadOnly)
			{
				if (metadata == null)
				{
					metadata = dp.GetMetadata(this.DependencyObjectType);
				}
				GetReadOnlyValueCallback getReadOnlyValueCallback = metadata.GetReadOnlyValueCallback;
				if (getReadOnlyValueCallback != null)
				{
					BaseValueSourceInternal baseValueSourceInternal;
					result = new EffectiveValueEntry(dp)
					{
						Value = getReadOnlyValueCallback(this, out baseValueSourceInternal),
						BaseValueSourceInternal = baseValueSourceInternal
					};
					return result;
				}
			}
			if (entryIndex.Found)
			{
				if ((requests & RequestFlags.RawEntry) != RequestFlags.FullyResolved)
				{
					result = this._effectiveValues[(int)entryIndex.Index];
				}
				else
				{
					result = this.GetEffectiveValue(entryIndex, dp, requests);
				}
			}
			else
			{
				result = new EffectiveValueEntry(dp, BaseValueSourceInternal.Unknown);
			}
			if (result.Value == DependencyProperty.UnsetValue)
			{
				if (dp.IsPotentiallyInherited)
				{
					if (metadata == null)
					{
						metadata = dp.GetMetadata(this.DependencyObjectType);
					}
					if (metadata.IsInherited)
					{
						DependencyObject inheritanceParent = this.InheritanceParent;
						if (inheritanceParent != null)
						{
							entryIndex = inheritanceParent.LookupEntry(dp.GlobalIndex);
							if (entryIndex.Found)
							{
								result = inheritanceParent.GetEffectiveValue(entryIndex, dp, requests & RequestFlags.DeferredReferences);
								result.BaseValueSourceInternal = BaseValueSourceInternal.Inherited;
							}
						}
					}
					if (result.Value != DependencyProperty.UnsetValue)
					{
						return result;
					}
				}
				if ((requests & RequestFlags.SkipDefault) == RequestFlags.FullyResolved)
				{
					if (dp.IsPotentiallyUsingDefaultValueFactory)
					{
						if (metadata == null)
						{
							metadata = dp.GetMetadata(this.DependencyObjectType);
						}
						if ((requests & (RequestFlags)20) != RequestFlags.FullyResolved && metadata.UsingDefaultValueFactory)
						{
							result.BaseValueSourceInternal = BaseValueSourceInternal.Default;
							result.Value = new DeferredMutableDefaultReference(metadata, this, dp);
							return result;
						}
					}
					else if (!dp.IsDefaultValueChanged)
					{
						return EffectiveValueEntry.CreateDefaultValueEntry(dp, dp.DefaultMetadata.DefaultValue);
					}
					if (metadata == null)
					{
						metadata = dp.GetMetadata(this.DependencyObjectType);
					}
					return EffectiveValueEntry.CreateDefaultValueEntry(dp, metadata.GetDefaultValue(this, dp));
				}
			}
			return result;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0004AE34 File Offset: 0x00049434
		private EffectiveValueEntry GetEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, RequestFlags requests)
		{
			EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			EffectiveValueEntry flattenedEntry = effectiveValueEntry.GetFlattenedEntry(requests);
			if ((requests & (RequestFlags)20) != RequestFlags.FullyResolved || !flattenedEntry.IsDeferredReference)
			{
				return flattenedEntry;
			}
			if (!effectiveValueEntry.HasModifiers)
			{
				if (!effectiveValueEntry.HasExpressionMarker)
				{
					object value = ((DeferredReference)effectiveValueEntry.Value).GetValue(effectiveValueEntry.BaseValueSourceInternal);
					if (!dp.IsValidValue(value))
					{
						throw new InvalidOperationException(SR.Get("InvalidPropertyValue", new object[]
						{
							value,
							dp.Name
						}));
					}
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
					effectiveValueEntry.Value = value;
					this._effectiveValues[(int)entryIndex.Index] = effectiveValueEntry;
					return effectiveValueEntry;
				}
			}
			else
			{
				ModifiedValue modifiedValue = effectiveValueEntry.ModifiedValue;
				DeferredReference deferredReference = null;
				bool flag = false;
				if (effectiveValueEntry.IsCoercedWithCurrentValue && !effectiveValueEntry.IsAnimated)
				{
					deferredReference = (modifiedValue.CoercedValue as DeferredReference);
				}
				if (deferredReference == null && effectiveValueEntry.IsExpression && !effectiveValueEntry.IsAnimated && !effectiveValueEntry.IsCoerced)
				{
					deferredReference = (DeferredReference)modifiedValue.ExpressionValue;
					flag = true;
				}
				if (deferredReference == null)
				{
					return flattenedEntry;
				}
				object value2 = deferredReference.GetValue(effectiveValueEntry.BaseValueSourceInternal);
				if (!dp.IsValidValue(value2))
				{
					throw new InvalidOperationException(SR.Get("InvalidPropertyValue", new object[]
					{
						value2,
						dp.Name
					}));
				}
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
				if (flag)
				{
					effectiveValueEntry.SetExpressionValue(value2, modifiedValue.BaseValue);
				}
				else
				{
					effectiveValueEntry.SetCoercedValue(value2, null, true, effectiveValueEntry.IsCoercedWithCurrentValue);
				}
				this._effectiveValues[(int)entryIndex.Index] = effectiveValueEntry;
				flattenedEntry.Value = value2;
			}
			return flattenedEntry;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0004AFE8 File Offset: 0x000495E8
		public void SetValue(DependencyProperty dp, object value)
		{
			base.VerifyAccess();
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, value, metadata, false, false, OperationType.Unknown, false);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0004B010 File Offset: 0x00049610
		public void SetCurrentValue(DependencyProperty dp, object value)
		{
			base.VerifyAccess();
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, value, metadata, false, true, OperationType.Unknown, false);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0004B038 File Offset: 0x00049638
		[FriendAccessAllowed]
		internal void SetValue(DependencyProperty dp, bool value)
		{
			this.SetValue(dp, BooleanBoxes.Box(value));
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0004B047 File Offset: 0x00049647
		[FriendAccessAllowed]
		internal void SetCurrentValue(DependencyProperty dp, bool value)
		{
			this.SetCurrentValue(dp, BooleanBoxes.Box(value));
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0004B058 File Offset: 0x00049658
		[FriendAccessAllowed]
		internal void SetValueInternal(DependencyProperty dp, object value)
		{
			base.VerifyAccess();
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, value, metadata, false, false, OperationType.Unknown, true);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0004B080 File Offset: 0x00049680
		[FriendAccessAllowed]
		internal void SetCurrentValueInternal(DependencyProperty dp, object value)
		{
			base.VerifyAccess();
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, value, metadata, false, true, OperationType.Unknown, true);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0004B0A8 File Offset: 0x000496A8
		[FriendAccessAllowed]
		internal void SetDeferredValue(DependencyProperty dp, DeferredReference deferredReference)
		{
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, deferredReference, metadata, true, false, OperationType.Unknown, false);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0004B0CC File Offset: 0x000496CC
		[FriendAccessAllowed]
		internal void SetCurrentDeferredValue(DependencyProperty dp, DeferredReference deferredReference)
		{
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, deferredReference, metadata, true, true, OperationType.Unknown, false);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0004B0F0 File Offset: 0x000496F0
		[FriendAccessAllowed]
		internal void SetMutableDefaultValue(DependencyProperty dp, object value)
		{
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			this.SetValueCommon(dp, value, metadata, false, false, OperationType.ChangeMutableDefaultValue, false);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0004B112 File Offset: 0x00049712
		[FriendAccessAllowed]
		internal void SetValue(DependencyPropertyKey dp, bool value)
		{
			this.SetValue(dp, BooleanBoxes.Box(value));
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0004B124 File Offset: 0x00049724
		public void SetValue(DependencyPropertyKey key, object value)
		{
			base.VerifyAccess();
			DependencyProperty dp;
			PropertyMetadata metadata = this.SetupPropertyChange(key, out dp);
			this.SetValueCommon(dp, value, metadata, false, false, OperationType.Unknown, false);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0004B150 File Offset: 0x00049750
		private PropertyMetadata SetupPropertyChange(DependencyProperty dp)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!dp.ReadOnly)
			{
				return dp.GetMetadata(this.DependencyObjectType);
			}
			throw new InvalidOperationException(SR.Get("ReadOnlyChangeNotAllowed", new object[]
			{
				dp.Name
			}));
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0004B19E File Offset: 0x0004979E
		private PropertyMetadata SetupPropertyChange(DependencyPropertyKey key, out DependencyProperty dp)
		{
			if (key != null)
			{
				dp = key.DependencyProperty;
				dp.VerifyReadOnlyKey(key);
				return dp.GetMetadata(this.DependencyObjectType);
			}
			throw new ArgumentNullException("key");
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0004B1CC File Offset: 0x000497CC
		private void SetValueCommon(DependencyProperty dp, object value, PropertyMetadata metadata, bool coerceWithDeferredReference, bool coerceWithCurrentValue, OperationType operationType, bool isInternal)
		{
			if (this.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("SetOnReadOnlyObjectNotAllowed", new object[]
				{
					this
				}));
			}
			Expression expression = null;
			DependencySource[] array = null;
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			if (value == DependencyProperty.UnsetValue)
			{
				this.ClearValueCommon(entryIndex, dp, metadata);
				return;
			}
			bool flag = false;
			bool flag2 = value == DependencyObject.ExpressionInAlternativeStore;
			if (!flag2)
			{
				bool flag3 = isInternal ? dp.IsValidValueInternal(value) : dp.IsValidValue(value);
				if (!flag3 || dp.IsObjectType)
				{
					expression = (value as Expression);
					if (expression != null)
					{
						if (!expression.Attachable)
						{
							throw new ArgumentException(SR.Get("SharingNonSharableExpression"));
						}
						array = expression.GetSources();
						DependencyObject.ValidateSources(this, array, expression);
					}
					else
					{
						flag = (value is DeferredReference);
						if (!flag && !flag3)
						{
							throw new ArgumentException(SR.Get("InvalidPropertyValue", new object[]
							{
								value,
								dp.Name
							}));
						}
					}
				}
			}
			EffectiveValueEntry valueEntry;
			if (operationType == OperationType.ChangeMutableDefaultValue)
			{
				valueEntry = new EffectiveValueEntry(dp, BaseValueSourceInternal.Default);
				valueEntry.Value = value;
			}
			else
			{
				valueEntry = this.GetValueEntry(entryIndex, dp, metadata, RequestFlags.RawEntry);
			}
			Expression expression2 = valueEntry.HasExpressionMarker ? DependencyObject._getExpressionCore(this, dp, metadata) : (valueEntry.IsExpression ? (valueEntry.LocalValue as Expression) : null);
			bool flag4 = false;
			if (expression2 != null && expression == null)
			{
				if (flag)
				{
					value = ((DeferredReference)value).GetValue(BaseValueSourceInternal.Local);
				}
				flag4 = expression2.SetValue(this, dp, value);
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
			}
			EffectiveValueEntry effectiveValueEntry;
			if (flag4)
			{
				if (entryIndex.Found)
				{
					effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
				}
				else
				{
					effectiveValueEntry = EffectiveValueEntry.CreateDefaultValueEntry(dp, metadata.GetDefaultValue(this, dp));
				}
				coerceWithCurrentValue = false;
			}
			else
			{
				if (coerceWithCurrentValue && expression2 != null)
				{
					expression2 = null;
				}
				effectiveValueEntry = new EffectiveValueEntry(dp, BaseValueSourceInternal.Local);
				if (expression2 != null)
				{
					DependencySource[] sources = expression2.GetSources();
					DependencyObject.UpdateSourceDependentLists(this, dp, sources, expression2, false);
					expression2.OnDetach(this, dp);
					expression2.MarkDetached();
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
				}
				if (expression == null)
				{
					effectiveValueEntry.HasExpressionMarker = flag2;
					effectiveValueEntry.Value = value;
				}
				else
				{
					this.SetEffectiveValue(entryIndex, dp, dp.GlobalIndex, metadata, expression, BaseValueSourceInternal.Local);
					object defaultValue = metadata.GetDefaultValue(this, dp);
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
					this.SetExpressionValue(entryIndex, defaultValue, expression);
					DependencyObject.UpdateSourceDependentLists(this, dp, array, expression, true);
					expression.MarkAttached();
					expression.OnAttach(this, dp);
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
					effectiveValueEntry = this.EvaluateExpression(entryIndex, dp, expression, metadata, valueEntry, this._effectiveValues[(int)entryIndex.Index]);
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
				}
			}
			this.UpdateEffectiveValue(entryIndex, dp, metadata, valueEntry, ref effectiveValueEntry, coerceWithDeferredReference, coerceWithCurrentValue, operationType);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0004B484 File Offset: 0x00049A84
		[FriendAccessAllowed]
		internal bool ProvideSelfAsInheritanceContext(object value, DependencyProperty dp)
		{
			DependencyObject dependencyObject = value as DependencyObject;
			return dependencyObject != null && this.ProvideSelfAsInheritanceContext(dependencyObject, dp);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0004B4A8 File Offset: 0x00049AA8
		[FriendAccessAllowed]
		internal bool ProvideSelfAsInheritanceContext(DependencyObject doValue, DependencyProperty dp)
		{
			if (doValue != null && this.ShouldProvideInheritanceContext(doValue, dp) && (doValue is Freezable || (this.CanBeInheritanceContext && !doValue.IsInheritanceContextSealed)))
			{
				DependencyObject inheritanceContext = doValue.InheritanceContext;
				doValue.AddInheritanceContext(this, dp);
				return this == doValue.InheritanceContext && this != inheritanceContext;
			}
			return false;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0004B500 File Offset: 0x00049B00
		[FriendAccessAllowed]
		internal bool RemoveSelfAsInheritanceContext(object value, DependencyProperty dp)
		{
			DependencyObject dependencyObject = value as DependencyObject;
			return dependencyObject != null && this.RemoveSelfAsInheritanceContext(dependencyObject, dp);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0004B524 File Offset: 0x00049B24
		[FriendAccessAllowed]
		internal bool RemoveSelfAsInheritanceContext(DependencyObject doValue, DependencyProperty dp)
		{
			if (doValue != null && this.ShouldProvideInheritanceContext(doValue, dp) && (doValue is Freezable || (this.CanBeInheritanceContext && !doValue.IsInheritanceContextSealed)))
			{
				DependencyObject inheritanceContext = doValue.InheritanceContext;
				doValue.RemoveInheritanceContext(this, dp);
				return this == inheritanceContext && doValue.InheritanceContext != inheritanceContext;
			}
			return false;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0004B57C File Offset: 0x00049B7C
		public void ClearValue(DependencyProperty dp)
		{
			base.VerifyAccess();
			PropertyMetadata metadata = this.SetupPropertyChange(dp);
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			this.ClearValueCommon(entryIndex, dp, metadata);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0004B5B0 File Offset: 0x00049BB0
		public void ClearValue(DependencyPropertyKey key)
		{
			base.VerifyAccess();
			DependencyProperty dependencyProperty;
			PropertyMetadata metadata = this.SetupPropertyChange(key, out dependencyProperty);
			EntryIndex entryIndex = this.LookupEntry(dependencyProperty.GlobalIndex);
			this.ClearValueCommon(entryIndex, dependencyProperty, metadata);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0004B5E4 File Offset: 0x00049BE4
		private void ClearValueCommon(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata)
		{
			if (this.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("ClearOnReadOnlyObjectNotAllowed", new object[]
				{
					this
				}));
			}
			EffectiveValueEntry valueEntry = this.GetValueEntry(entryIndex, dp, metadata, RequestFlags.RawEntry);
			object localValue = valueEntry.LocalValue;
			Expression expression = valueEntry.IsExpression ? (localValue as Expression) : null;
			if (expression != null)
			{
				DependencySource[] sources = expression.GetSources();
				DependencyObject.UpdateSourceDependentLists(this, dp, sources, expression, false);
				expression.OnDetach(this, dp);
				expression.MarkDetached();
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
			}
			EffectiveValueEntry effectiveValueEntry = new EffectiveValueEntry(dp, BaseValueSourceInternal.Local);
			this.UpdateEffectiveValue(entryIndex, dp, metadata, valueEntry, ref effectiveValueEntry, false, false, OperationType.Unknown);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0004B688 File Offset: 0x00049C88
		internal bool ContainsValue(DependencyProperty dp)
		{
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			if (!entryIndex.Found)
			{
				return false;
			}
			EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			return (effectiveValueEntry.IsCoercedWithCurrentValue ? effectiveValueEntry.ModifiedValue.CoercedValue : effectiveValueEntry.LocalValue) != DependencyProperty.UnsetValue;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0004B6E8 File Offset: 0x00049CE8
		internal static void ChangeExpressionSources(Expression expr, DependencyObject d, DependencyProperty dp, DependencySource[] newSources)
		{
			if (!expr.ForwardsInvalidations)
			{
				EntryIndex entryIndex = d.LookupEntry(dp.GlobalIndex);
				if (!entryIndex.Found || d._effectiveValues[(int)entryIndex.Index].LocalValue != expr)
				{
					throw new ArgumentException(SR.Get("SourceChangeExpressionMismatch"));
				}
			}
			DependencySource[] sources = expr.GetSources();
			if (sources != null)
			{
				DependencyObject.UpdateSourceDependentLists(d, dp, sources, expr, false);
			}
			if (newSources != null)
			{
				DependencyObject.UpdateSourceDependentLists(d, dp, newSources, expr, true);
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0004B760 File Offset: 0x00049D60
		public void CoerceValue(DependencyProperty dp)
		{
			base.VerifyAccess();
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			PropertyMetadata metadata = dp.GetMetadata(this.DependencyObjectType);
			if (entryIndex.Found)
			{
				EffectiveValueEntry valueEntry = this.GetValueEntry(entryIndex, dp, metadata, RequestFlags.RawEntry);
				if (valueEntry.IsCoercedWithCurrentValue)
				{
					this.SetCurrentValue(dp, valueEntry.ModifiedValue.CoercedValue);
					return;
				}
			}
			EffectiveValueEntry effectiveValueEntry = new EffectiveValueEntry(dp, FullValueSource.IsCoerced);
			this.UpdateEffectiveValue(entryIndex, dp, metadata, default(EffectiveValueEntry), ref effectiveValueEntry, false, false, OperationType.Unknown);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0004B7E2 File Offset: 0x00049DE2
		[FriendAccessAllowed]
		internal void InvalidateSubProperty(DependencyProperty dp)
		{
			this.NotifyPropertyChange(new DependencyPropertyChangedEventArgs(dp, dp.GetMetadata(this.DependencyObjectType), this.GetValue(dp)));
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0004B804 File Offset: 0x00049E04
		[FriendAccessAllowed]
		internal void NotifySubPropertyChange(DependencyProperty dp)
		{
			this.InvalidateSubProperty(dp);
			Freezable freezable = this as Freezable;
			if (freezable != null)
			{
				freezable.FireChanged();
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0004B828 File Offset: 0x00049E28
		public void InvalidateProperty(DependencyProperty dp)
		{
			this.InvalidateProperty(dp, false);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0004B834 File Offset: 0x00049E34
		internal void InvalidateProperty(DependencyProperty dp, bool preserveCurrentValue)
		{
			base.VerifyAccess();
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			EffectiveValueEntry effectiveValueEntry = new EffectiveValueEntry(dp, BaseValueSourceInternal.Unknown);
			effectiveValueEntry.IsCoercedWithCurrentValue = preserveCurrentValue;
			this.UpdateEffectiveValue(this.LookupEntry(dp.GlobalIndex), dp, dp.GetMetadata(this.DependencyObjectType), default(EffectiveValueEntry), ref effectiveValueEntry, false, false, OperationType.Unknown);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0004B894 File Offset: 0x00049E94
		[FriendAccessAllowed]
		internal UpdateResult UpdateEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata, EffectiveValueEntry oldEntry, ref EffectiveValueEntry newEntry, bool coerceWithDeferredReference, bool coerceWithCurrentValue, OperationType operationType)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			int globalIndex = dp.GlobalIndex;
			if (oldEntry.BaseValueSourceInternal == BaseValueSourceInternal.Unknown)
			{
				oldEntry = this.GetValueEntry(entryIndex, dp, metadata, RequestFlags.RawEntry);
			}
			object value = oldEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value;
			object controlValue = null;
			if (coerceWithCurrentValue)
			{
				controlValue = newEntry.Value;
				newEntry = new EffectiveValueEntry(dp, FullValueSource.IsCoerced);
			}
			if (newEntry.BaseValueSourceInternal != BaseValueSourceInternal.Unknown && newEntry.BaseValueSourceInternal < oldEntry.BaseValueSourceInternal)
			{
				return (UpdateResult)0;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (newEntry.Value == DependencyProperty.UnsetValue)
			{
				flag2 = (newEntry.FullValueSource == FullValueSource.IsCoerced);
				flag = true;
				if (newEntry.BaseValueSourceInternal == BaseValueSourceInternal.Local)
				{
					flag3 = true;
				}
			}
			if (flag || (!newEntry.IsAnimated && (oldEntry.IsAnimated || (oldEntry.IsExpression && newEntry.IsExpression && newEntry.ModifiedValue.BaseValue == oldEntry.ModifiedValue.BaseValue))))
			{
				if (!flag2)
				{
					newEntry = this.EvaluateEffectiveValue(entryIndex, dp, metadata, oldEntry, newEntry, operationType);
					entryIndex = this.CheckEntryIndex(entryIndex, globalIndex);
					bool flag4 = newEntry.Value != DependencyProperty.UnsetValue;
					if (!flag4 && metadata.IsInherited)
					{
						DependencyObject inheritanceParent = this.InheritanceParent;
						if (inheritanceParent != null)
						{
							EntryIndex entryIndex2 = inheritanceParent.LookupEntry(dp.GlobalIndex);
							if (entryIndex2.Found)
							{
								flag4 = true;
								newEntry = inheritanceParent._effectiveValues[(int)entryIndex2.Index].GetFlattenedEntry(RequestFlags.FullyResolved);
								newEntry.BaseValueSourceInternal = BaseValueSourceInternal.Inherited;
							}
						}
					}
					if (!flag4)
					{
						newEntry = EffectiveValueEntry.CreateDefaultValueEntry(dp, metadata.GetDefaultValue(this, dp));
					}
				}
				else if (!oldEntry.HasModifiers)
				{
					newEntry = oldEntry;
				}
				else
				{
					newEntry = new EffectiveValueEntry(dp, oldEntry.BaseValueSourceInternal);
					ModifiedValue modifiedValue = oldEntry.ModifiedValue;
					object baseValue = modifiedValue.BaseValue;
					newEntry.Value = baseValue;
					newEntry.HasExpressionMarker = oldEntry.HasExpressionMarker;
					if (oldEntry.IsExpression)
					{
						newEntry.SetExpressionValue(modifiedValue.ExpressionValue, baseValue);
					}
					if (oldEntry.IsAnimated)
					{
						newEntry.SetAnimatedValue(modifiedValue.AnimatedValue, baseValue);
					}
				}
			}
			if (coerceWithCurrentValue)
			{
				object value2 = newEntry.GetFlattenedEntry(RequestFlags.CoercionBaseValue).Value;
				this.ProcessCoerceValue(dp, metadata, ref entryIndex, ref globalIndex, ref newEntry, ref oldEntry, ref value, value2, controlValue, null, coerceWithDeferredReference, coerceWithCurrentValue, false);
				entryIndex = this.CheckEntryIndex(entryIndex, globalIndex);
			}
			if (metadata.CoerceValueCallback != null && (!flag3 || newEntry.FullValueSource != (FullValueSource)1))
			{
				object value3 = newEntry.GetFlattenedEntry(RequestFlags.CoercionBaseValue).Value;
				this.ProcessCoerceValue(dp, metadata, ref entryIndex, ref globalIndex, ref newEntry, ref oldEntry, ref value, value3, null, metadata.CoerceValueCallback, coerceWithDeferredReference, false, false);
				entryIndex = this.CheckEntryIndex(entryIndex, globalIndex);
			}
			if (dp.DesignerCoerceValueCallback != null)
			{
				this.ProcessCoerceValue(dp, metadata, ref entryIndex, ref globalIndex, ref newEntry, ref oldEntry, ref value, newEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value, null, dp.DesignerCoerceValueCallback, false, false, true);
				entryIndex = this.CheckEntryIndex(entryIndex, globalIndex);
			}
			UpdateResult updateResult = (UpdateResult)0;
			if (newEntry.FullValueSource != (FullValueSource)1)
			{
				bool flag5 = false;
				if (newEntry.BaseValueSourceInternal == BaseValueSourceInternal.Inherited)
				{
					if (DependencyObject.IsTreeWalkOperation(operationType) && (newEntry.IsCoerced || newEntry.IsAnimated))
					{
						operationType = OperationType.Unknown;
						updateResult |= UpdateResult.InheritedValueOverridden;
					}
					else if (!this.IsSelfInheritanceParent)
					{
						flag5 = true;
					}
				}
				if (flag5)
				{
					this.UnsetEffectiveValue(entryIndex, dp, metadata);
				}
				else
				{
					this.SetEffectiveValue(entryIndex, dp, metadata, newEntry, oldEntry);
				}
			}
			else
			{
				this.UnsetEffectiveValue(entryIndex, dp, metadata);
			}
			bool flag6 = !this.Equals(dp, value, newEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value);
			if (flag6)
			{
				updateResult |= UpdateResult.ValueChanged;
			}
			if (flag6 || (operationType == OperationType.ChangeMutableDefaultValue && oldEntry.BaseValueSourceInternal != newEntry.BaseValueSourceInternal) || (metadata.IsInherited && oldEntry.BaseValueSourceInternal != newEntry.BaseValueSourceInternal && operationType != OperationType.AddChild && operationType != OperationType.RemoveChild && operationType != OperationType.Inherit))
			{
				updateResult |= UpdateResult.NotificationSent;
				this.NotifyPropertyChange(new DependencyPropertyChangedEventArgs(dp, metadata, flag6, oldEntry, newEntry, operationType));
			}
			bool flag7 = oldEntry.FullValueSource == (FullValueSource)11;
			bool flag8 = newEntry.FullValueSource == (FullValueSource)11;
			if (updateResult != (UpdateResult)0 || flag7 != flag8)
			{
				if (flag7)
				{
					this.RemoveSelfAsInheritanceContext(oldEntry.LocalValue, dp);
				}
				if (flag8)
				{
					this.ProvideSelfAsInheritanceContext(newEntry.LocalValue, dp);
				}
			}
			return updateResult;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0004BCEC File Offset: 0x0004A2EC
		private void ProcessCoerceValue(DependencyProperty dp, PropertyMetadata metadata, ref EntryIndex entryIndex, ref int targetIndex, ref EffectiveValueEntry newEntry, ref EffectiveValueEntry oldEntry, ref object oldValue, object baseValue, object controlValue, CoerceValueCallback coerceValueCallback, bool coerceWithDeferredReference, bool coerceWithCurrentValue, bool skipBaseValueChecks)
		{
			if (newEntry.IsDeferredReference && (!coerceWithDeferredReference || dp.OwnerType != metadata.CoerceValueCallback.Method.DeclaringType))
			{
				baseValue = ((DeferredReference)baseValue).GetValue(newEntry.BaseValueSourceInternal);
				newEntry.SetCoersionBaseValue(baseValue);
				entryIndex = this.CheckEntryIndex(entryIndex, targetIndex);
			}
			object obj = coerceWithCurrentValue ? controlValue : coerceValueCallback(this, baseValue);
			entryIndex = this.CheckEntryIndex(entryIndex, targetIndex);
			if (!this.Equals(dp, obj, baseValue))
			{
				if (obj == DependencyProperty.UnsetValue)
				{
					if (oldEntry.IsDeferredReference)
					{
						DeferredReference deferredReference = (DeferredReference)oldValue;
						oldValue = deferredReference.GetValue(oldEntry.BaseValueSourceInternal);
						entryIndex = this.CheckEntryIndex(entryIndex, targetIndex);
					}
					obj = oldValue;
				}
				if (!dp.IsValidValue(obj) && (!coerceWithCurrentValue || !(obj is DeferredReference)))
				{
					throw new ArgumentException(SR.Get("InvalidPropertyValue", new object[]
					{
						obj,
						dp.Name
					}));
				}
				newEntry.SetCoercedValue(obj, baseValue, skipBaseValueChecks, coerceWithCurrentValue);
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0004BE18 File Offset: 0x0004A418
		[FriendAccessAllowed]
		internal void NotifyPropertyChange(DependencyPropertyChangedEventArgs args)
		{
			this.OnPropertyChanged(args);
			if (args.IsAValueChange || args.IsASubPropertyChange)
			{
				DependencyProperty dependencyProperty = args.Property;
				object value = DependencyObject.DependentListMapField.GetValue(this);
				if (value != null)
				{
					FrugalMap frugalMap = (FrugalMap)value;
					object obj = frugalMap[dependencyProperty.GlobalIndex];
					if (obj != DependencyProperty.UnsetValue)
					{
						if (((DependentList)obj).IsEmpty)
						{
							frugalMap[dependencyProperty.GlobalIndex] = DependencyProperty.UnsetValue;
						}
						else
						{
							((DependentList)obj).InvalidateDependents(this, args);
						}
					}
					dependencyProperty = DependencyObject.DirectDependencyProperty;
					obj = frugalMap[dependencyProperty.GlobalIndex];
					if (obj != DependencyProperty.UnsetValue)
					{
						if (((DependentList)obj).IsEmpty)
						{
							frugalMap[dependencyProperty.GlobalIndex] = DependencyProperty.UnsetValue;
							return;
						}
						((DependentList)obj).InvalidateDependents(this, new DependencyPropertyChangedEventArgs(dependencyProperty, null, null));
					}
				}
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0004BEF8 File Offset: 0x0004A4F8
		private EffectiveValueEntry EvaluateExpression(EntryIndex entryIndex, DependencyProperty dp, Expression expr, PropertyMetadata metadata, EffectiveValueEntry oldEntry, EffectiveValueEntry newEntry)
		{
			object obj = expr.GetValue(this, dp);
			if (obj != DependencyProperty.UnsetValue && obj != Expression.NoValue)
			{
				if (!(obj is DeferredReference) && !dp.IsValidValue(obj))
				{
					throw new InvalidOperationException(SR.Get("InvalidPropertyValue", new object[]
					{
						obj,
						dp.Name
					}));
				}
			}
			else
			{
				if (obj == Expression.NoValue)
				{
					newEntry.SetExpressionValue(Expression.NoValue, expr);
					if (!dp.ReadOnly)
					{
						this.EvaluateBaseValueCore(dp, metadata, ref newEntry);
						obj = newEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value;
					}
					else
					{
						obj = DependencyProperty.UnsetValue;
					}
				}
				if (obj == DependencyProperty.UnsetValue)
				{
					obj = metadata.GetDefaultValue(this, dp);
				}
			}
			newEntry.SetExpressionValue(obj, expr);
			return newEntry;
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0004BFB4 File Offset: 0x0004A5B4
		private EffectiveValueEntry EvaluateEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata, EffectiveValueEntry oldEntry, EffectiveValueEntry newEntry, OperationType operationType)
		{
			object obj = DependencyProperty.UnsetValue;
			bool flag = newEntry.BaseValueSourceInternal == BaseValueSourceInternal.Local;
			bool flag2 = flag && newEntry.Value == DependencyProperty.UnsetValue;
			bool flag3 = false;
			bool flag4;
			if (newEntry.BaseValueSourceInternal == BaseValueSourceInternal.Unknown && newEntry.IsCoercedWithCurrentValue)
			{
				flag4 = true;
				newEntry.IsCoercedWithCurrentValue = false;
			}
			else
			{
				flag4 = false;
			}
			if (flag2)
			{
				newEntry.BaseValueSourceInternal = BaseValueSourceInternal.Unknown;
			}
			else
			{
				obj = (flag ? newEntry.LocalValue : oldEntry.LocalValue);
				if (obj == DependencyObject.ExpressionInAlternativeStore)
				{
					obj = DependencyProperty.UnsetValue;
				}
				else
				{
					flag3 = (flag ? newEntry.IsExpression : oldEntry.IsExpression);
				}
			}
			if (obj != DependencyProperty.UnsetValue)
			{
				newEntry = new EffectiveValueEntry(dp, BaseValueSourceInternal.Local);
				newEntry.Value = obj;
				if (flag3)
				{
					newEntry = this.EvaluateExpression(entryIndex, dp, (Expression)obj, metadata, oldEntry, newEntry);
					entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
					obj = newEntry.ModifiedValue.ExpressionValue;
				}
			}
			if (!dp.ReadOnly)
			{
				this.EvaluateBaseValueCore(dp, metadata, ref newEntry);
				if (newEntry.BaseValueSourceInternal == BaseValueSourceInternal.Unknown)
				{
					newEntry = EffectiveValueEntry.CreateDefaultValueEntry(dp, metadata.GetDefaultValue(this, dp));
				}
				obj = newEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value;
				if (flag4 && oldEntry.IsCoercedWithCurrentValue && oldEntry.BaseValueSourceInternal == newEntry.BaseValueSourceInternal && this.Equals(dp, oldEntry.ModifiedValue.BaseValue, obj))
				{
					object coercedValue = oldEntry.ModifiedValue.CoercedValue;
					newEntry.SetCoercedValue(coercedValue, obj, true, true);
					obj = coercedValue;
				}
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
				if (oldEntry.IsAnimated)
				{
					newEntry.ResetCoercedValue();
					this.EvaluateAnimatedValueCore(dp, metadata, ref newEntry);
					obj = newEntry.GetFlattenedEntry(RequestFlags.FullyResolved).Value;
				}
			}
			if (obj == DependencyProperty.UnsetValue)
			{
				newEntry = EffectiveValueEntry.CreateDefaultValueEntry(dp, metadata.GetDefaultValue(this, dp));
			}
			return newEntry;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void EvaluateBaseValueCore(DependencyProperty dp, PropertyMetadata metadata, ref EffectiveValueEntry newEntry)
		{
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void EvaluateAnimatedValueCore(DependencyProperty dp, PropertyMetadata metadata, ref EffectiveValueEntry newEntry)
		{
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0004C180 File Offset: 0x0004A780
		protected virtual void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			if (e.Property == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"e.Property"
				}), "e");
			}
			if (e.IsAValueChange || e.IsASubPropertyChange || e.OperationType == OperationType.ChangeMutableDefaultValue)
			{
				PropertyMetadata metadata = e.Metadata;
				if (metadata != null && metadata.PropertyChangedCallback != null)
				{
					metadata.PropertyChangedCallback(this, e);
				}
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0004C1F5 File Offset: 0x0004A7F5
		protected internal virtual bool ShouldSerializeProperty(DependencyProperty dp)
		{
			return this.ContainsValue(dp);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0004C200 File Offset: 0x0004A800
		[FriendAccessAllowed]
		internal BaseValueSourceInternal GetValueSource(DependencyProperty dp, PropertyMetadata metadata, out bool hasModifiers)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			return this.GetValueSource(dp, metadata, out hasModifiers, out flag, out flag2, out flag3, out flag4);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0004C220 File Offset: 0x0004A820
		[FriendAccessAllowed]
		internal BaseValueSourceInternal GetValueSource(DependencyProperty dp, PropertyMetadata metadata, out bool hasModifiers, out bool isExpression, out bool isAnimated, out bool isCoerced, out bool isCurrent)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			if (entryIndex.Found)
			{
				EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
				hasModifiers = effectiveValueEntry.HasModifiers;
				isExpression = effectiveValueEntry.IsExpression;
				isAnimated = effectiveValueEntry.IsAnimated;
				isCoerced = effectiveValueEntry.IsCoerced;
				isCurrent = effectiveValueEntry.IsCoercedWithCurrentValue;
				return effectiveValueEntry.BaseValueSourceInternal;
			}
			isExpression = false;
			isAnimated = false;
			isCoerced = false;
			isCurrent = false;
			if (dp.ReadOnly)
			{
				if (metadata == null)
				{
					metadata = dp.GetMetadata(this.DependencyObjectType);
				}
				GetReadOnlyValueCallback getReadOnlyValueCallback = metadata.GetReadOnlyValueCallback;
				if (getReadOnlyValueCallback != null)
				{
					BaseValueSourceInternal result;
					getReadOnlyValueCallback(this, out result);
					hasModifiers = false;
					return result;
				}
			}
			if (dp.IsPotentiallyInherited)
			{
				if (metadata == null)
				{
					metadata = dp.GetMetadata(this.DependencyObjectType);
				}
				if (metadata.IsInherited)
				{
					DependencyObject inheritanceParent = this.InheritanceParent;
					if (inheritanceParent != null && inheritanceParent.LookupEntry(dp.GlobalIndex).Found)
					{
						hasModifiers = false;
						return BaseValueSourceInternal.Inherited;
					}
				}
			}
			hasModifiers = false;
			return BaseValueSourceInternal.Default;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0004C330 File Offset: 0x0004A930
		public object ReadLocalValue(DependencyProperty dp)
		{
			base.VerifyAccess();
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			EntryIndex entryIndex = this.LookupEntry(dp.GlobalIndex);
			return this.ReadLocalValueEntry(entryIndex, dp, false);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0004C368 File Offset: 0x0004A968
		internal object ReadLocalValueEntry(EntryIndex entryIndex, DependencyProperty dp, bool allowDeferredReferences)
		{
			if (!entryIndex.Found)
			{
				return DependencyProperty.UnsetValue;
			}
			EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			object obj = effectiveValueEntry.IsCoercedWithCurrentValue ? effectiveValueEntry.ModifiedValue.CoercedValue : effectiveValueEntry.LocalValue;
			if (!allowDeferredReferences && effectiveValueEntry.IsDeferredReference)
			{
				DeferredReference deferredReference = obj as DeferredReference;
				if (deferredReference != null)
				{
					obj = deferredReference.GetValue(effectiveValueEntry.BaseValueSourceInternal);
				}
			}
			if (obj == DependencyObject.ExpressionInAlternativeStore)
			{
				obj = DependencyProperty.UnsetValue;
			}
			return obj;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0004C3EC File Offset: 0x0004A9EC
		public LocalValueEnumerator GetLocalValueEnumerator()
		{
			base.VerifyAccess();
			uint effectiveValuesCount = this.EffectiveValuesCount;
			LocalValueEntry[] array = new LocalValueEntry[effectiveValuesCount];
			int count = 0;
			for (uint num = 0U; num < effectiveValuesCount; num += 1U)
			{
				DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[this._effectiveValues[(int)num].PropertyIndex];
				if (dependencyProperty != null)
				{
					object obj = this.ReadLocalValueEntry(new EntryIndex(num), dependencyProperty, false);
					if (obj != DependencyProperty.UnsetValue)
					{
						array[count++] = new LocalValueEntry(dependencyProperty, obj);
					}
				}
			}
			return new LocalValueEnumerator(array, count);
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0004C472 File Offset: 0x0004AA72
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x0004C483 File Offset: 0x0004AA83
		private bool CanModifyEffectiveValues
		{
			get
			{
				return (this._packedData & 524288U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 524288U;
					return;
				}
				this._packedData &= 4294443007U;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0004C4AD File Offset: 0x0004AAAD
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x0004C4BE File Offset: 0x0004AABE
		[FriendAccessAllowed]
		internal bool IsInheritanceContextSealed
		{
			get
			{
				return (this._packedData & 16777216U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 16777216U;
					return;
				}
				this._packedData &= 4278190079U;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0004C4E8 File Offset: 0x0004AAE8
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0004C4F9 File Offset: 0x0004AAF9
		private bool DO_Sealed
		{
			get
			{
				return (this._packedData & 4194304U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 4194304U;
					return;
				}
				this._packedData &= 4290772991U;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0004AC50 File Offset: 0x00049250
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0004C523 File Offset: 0x0004AB23
		internal bool Freezable_Frozen
		{
			get
			{
				return this.DO_Sealed;
			}
			set
			{
				this.DO_Sealed = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0004C52C File Offset: 0x0004AB2C
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0004C53D File Offset: 0x0004AB3D
		internal bool Freezable_HasMultipleInheritanceContexts
		{
			get
			{
				return (this._packedData & 33554432U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 33554432U;
					return;
				}
				this._packedData &= 4261412863U;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0004C567 File Offset: 0x0004AB67
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0004C578 File Offset: 0x0004AB78
		internal bool Freezable_UsingHandlerList
		{
			get
			{
				return (this._packedData & 67108864U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 67108864U;
					return;
				}
				this._packedData &= 4227858431U;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0004C5A2 File Offset: 0x0004ABA2
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x0004C5B3 File Offset: 0x0004ABB3
		internal bool Freezable_UsingContextList
		{
			get
			{
				return (this._packedData & 134217728U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 134217728U;
					return;
				}
				this._packedData &= 4160749567U;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0004C5DD File Offset: 0x0004ABDD
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x0004C5EE File Offset: 0x0004ABEE
		internal bool Freezable_UsingSingletonHandler
		{
			get
			{
				return (this._packedData & 268435456U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 268435456U;
					return;
				}
				this._packedData &= 4026531839U;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0004C618 File Offset: 0x0004AC18
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x0004C629 File Offset: 0x0004AC29
		internal bool Freezable_UsingSingletonContext
		{
			get
			{
				return (this._packedData & 536870912U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 536870912U;
					return;
				}
				this._packedData &= 3758096383U;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0004C653 File Offset: 0x0004AC53
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x0004C664 File Offset: 0x0004AC64
		internal bool Animatable_IsResourceInvalidationNecessary
		{
			[FriendAccessAllowed]
			get
			{
				return (this._packedData & 1073741824U) > 0U;
			}
			[FriendAccessAllowed]
			set
			{
				if (value)
				{
					this._packedData |= 1073741824U;
					return;
				}
				this._packedData &= 3221225471U;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0004C68E File Offset: 0x0004AC8E
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x0004C69F File Offset: 0x0004AC9F
		internal bool IAnimatable_HasAnimatedProperties
		{
			[FriendAccessAllowed]
			get
			{
				return (this._packedData & 2147483648U) > 0U;
			}
			[FriendAccessAllowed]
			set
			{
				if (value)
				{
					this._packedData |= 2147483648U;
					return;
				}
				this._packedData &= 2147483647U;
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0004C6CC File Offset: 0x0004ACCC
		internal static void UpdateSourceDependentLists(DependencyObject d, DependencyProperty dp, DependencySource[] sources, Expression expr, bool add)
		{
			if (sources != null)
			{
				if (expr.ForwardsInvalidations)
				{
					d = null;
					dp = null;
				}
				foreach (DependencySource dependencySource in sources)
				{
					if (!dependencySource.DependencyObject.IsSealed)
					{
						object value = DependencyObject.DependentListMapField.GetValue(dependencySource.DependencyObject);
						FrugalMap frugalMap;
						if (value != null)
						{
							frugalMap = (FrugalMap)value;
						}
						else
						{
							frugalMap = default(FrugalMap);
						}
						object obj = frugalMap[dependencySource.DependencyProperty.GlobalIndex];
						if (add)
						{
							DependentList dependentList;
							if (obj == DependencyProperty.UnsetValue)
							{
								dependentList = (frugalMap[dependencySource.DependencyProperty.GlobalIndex] = new DependentList());
							}
							else
							{
								dependentList = (DependentList)obj;
							}
							dependentList.Add(d, dp, expr);
						}
						else if (obj != DependencyProperty.UnsetValue)
						{
							DependentList dependentList2 = (DependentList)obj;
							dependentList2.Remove(d, dp, expr);
							if (dependentList2.IsEmpty)
							{
								frugalMap[dependencySource.DependencyProperty.GlobalIndex] = DependencyProperty.UnsetValue;
							}
						}
						DependencyObject.DependentListMapField.SetValue(dependencySource.DependencyObject, frugalMap);
					}
				}
			}
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0004C7DC File Offset: 0x0004ADDC
		internal static void ValidateSources(DependencyObject d, DependencySource[] newSources, Expression expr)
		{
			if (newSources != null)
			{
				Dispatcher dispatcher = d.Dispatcher;
				for (int i = 0; i < newSources.Length; i++)
				{
					Dispatcher dispatcher2 = newSources[i].DependencyObject.Dispatcher;
					if (dispatcher2 != dispatcher && (!expr.SupportsUnboundSources || dispatcher2 != null))
					{
						throw new ArgumentException(SR.Get("SourcesMustBeInSameThread"));
					}
				}
			}
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0004C82E File Offset: 0x0004AE2E
		[FriendAccessAllowed]
		internal static void RegisterForAlternativeExpressionStorage(AlternativeExpressionStorageCallback getExpressionCore, out AlternativeExpressionStorageCallback getExpression)
		{
			DependencyObject._getExpressionCore = getExpressionCore;
			getExpression = new AlternativeExpressionStorageCallback(DependencyObject.GetExpression);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0004C844 File Offset: 0x0004AE44
		internal bool HasAnyExpression()
		{
			EffectiveValueEntry[] effectiveValues = this.EffectiveValues;
			uint effectiveValuesCount = this.EffectiveValuesCount;
			bool result = false;
			for (uint num = 0U; num < effectiveValuesCount; num += 1U)
			{
				DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[effectiveValues[(int)num].PropertyIndex];
				if (dependencyProperty != null)
				{
					EntryIndex entryIndex = new EntryIndex(num);
					if (this.HasExpression(entryIndex, dependencyProperty))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0004C8A4 File Offset: 0x0004AEA4
		[FriendAccessAllowed]
		internal bool HasExpression(EntryIndex entryIndex, DependencyProperty dp)
		{
			if (!entryIndex.Found)
			{
				return false;
			}
			EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			object localValue = effectiveValueEntry.LocalValue;
			return effectiveValueEntry.HasExpressionMarker || localValue is Expression;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0004C8EC File Offset: 0x0004AEEC
		private static Expression GetExpression(DependencyObject d, DependencyProperty dp, PropertyMetadata metadata)
		{
			EntryIndex entryIndex = d.LookupEntry(dp.GlobalIndex);
			if (!entryIndex.Found)
			{
				return null;
			}
			EffectiveValueEntry effectiveValueEntry = d._effectiveValues[(int)entryIndex.Index];
			if (effectiveValueEntry.HasExpressionMarker)
			{
				if (DependencyObject._getExpressionCore != null)
				{
					return DependencyObject._getExpressionCore(d, dp, metadata);
				}
				return null;
			}
			else
			{
				if (effectiveValueEntry.IsExpression)
				{
					return (Expression)effectiveValueEntry.LocalValue;
				}
				return null;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0004C95B File Offset: 0x0004AF5B
		internal virtual DependencyObject InheritanceContext
		{
			[FriendAccessAllowed]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void AddInheritanceContext(DependencyObject context, DependencyProperty property)
		{
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void RemoveInheritanceContext(DependencyObject context, DependencyProperty property)
		{
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0002537C File Offset: 0x0002397C
		internal virtual bool ShouldProvideInheritanceContext(DependencyObject target, DependencyProperty property)
		{
			return true;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0004C960 File Offset: 0x0004AF60
		[FriendAccessAllowed]
		internal void OnInheritanceContextChanged(EventArgs args)
		{
			EventHandler value = DependencyObject.InheritanceContextChangedHandlersField.GetValue(this);
			if (value != null)
			{
				value(this, args);
			}
			this.CanModifyEffectiveValues = false;
			try
			{
				uint effectiveValuesCount = this.EffectiveValuesCount;
				for (uint num = 0U; num < effectiveValuesCount; num += 1U)
				{
					DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[this._effectiveValues[(int)num].PropertyIndex];
					if (dependencyProperty != null)
					{
						object obj = this.ReadLocalValueEntry(new EntryIndex(num), dependencyProperty, true);
						if (obj != DependencyProperty.UnsetValue)
						{
							DependencyObject dependencyObject = obj as DependencyObject;
							if (dependencyObject != null && dependencyObject.InheritanceContext == this)
							{
								dependencyObject.OnInheritanceContextChanged(args);
							}
						}
					}
				}
			}
			finally
			{
				this.CanModifyEffectiveValues = true;
			}
			this.OnInheritanceContextChangedCore(args);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0002771B File Offset: 0x00025D1B
		[FriendAccessAllowed]
		internal virtual void OnInheritanceContextChangedCore(EventArgs args)
		{
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000B8E RID: 2958 RVA: 0x0004CA18 File Offset: 0x0004B018
		// (remove) Token: 0x06000B8F RID: 2959 RVA: 0x0004CA54 File Offset: 0x0004B054
		internal event EventHandler InheritanceContextChanged
		{
			[FriendAccessAllowed]
			add
			{
				EventHandler eventHandler = DependencyObject.InheritanceContextChangedHandlersField.GetValue(this);
				if (eventHandler != null)
				{
					eventHandler = (EventHandler)Delegate.Combine(eventHandler, value);
				}
				else
				{
					eventHandler = value;
				}
				DependencyObject.InheritanceContextChangedHandlersField.SetValue(this, eventHandler);
			}
			[FriendAccessAllowed]
			remove
			{
				EventHandler eventHandler = DependencyObject.InheritanceContextChangedHandlersField.GetValue(this);
				if (eventHandler != null)
				{
					eventHandler = (EventHandler)Delegate.Remove(eventHandler, value);
					if (eventHandler == null)
					{
						DependencyObject.InheritanceContextChangedHandlersField.ClearValue(this);
						return;
					}
					DependencyObject.InheritanceContextChangedHandlersField.SetValue(this, eventHandler);
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x000312DA File Offset: 0x0002F8DA
		internal virtual bool HasMultipleInheritanceContexts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0004CA98 File Offset: 0x0004B098
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x0004CAA9 File Offset: 0x0004B0A9
		internal bool CanBeInheritanceContext
		{
			[FriendAccessAllowed]
			get
			{
				return (this._packedData & 2097152U) > 0U;
			}
			[FriendAccessAllowed]
			set
			{
				if (value)
				{
					this._packedData |= 2097152U;
					return;
				}
				this._packedData &= 4292870143U;
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0004CAD3 File Offset: 0x0004B0D3
		[FriendAccessAllowed]
		internal static bool IsTreeWalkOperation(OperationType operation)
		{
			return operation == OperationType.AddChild || operation == OperationType.RemoveChild || operation == OperationType.Inherit;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0002771B File Offset: 0x00025D1B
		[Conditional("DEBUG")]
		internal void Debug_AssertNoInheritanceContextListeners()
		{
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0004CAE3 File Offset: 0x0004B0E3
		internal EffectiveValueEntry[] EffectiveValues
		{
			[FriendAccessAllowed]
			get
			{
				return this._effectiveValues;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x0004CAEB File Offset: 0x0004B0EB
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x0004CAF9 File Offset: 0x0004B0F9
		internal uint EffectiveValuesCount
		{
			[FriendAccessAllowed]
			get
			{
				return this._packedData & 1023U;
			}
			private set
			{
				this._packedData = ((this._packedData & 4294966272U) | (value & 1023U));
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0004CB15 File Offset: 0x0004B115
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x0004CB26 File Offset: 0x0004B126
		internal uint InheritableEffectiveValuesCount
		{
			[FriendAccessAllowed]
			get
			{
				return this._packedData >> 10 & 511U;
			}
			set
			{
				this._packedData = ((value & 511U) << 10 | (this._packedData & 4294444031U));
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0004CB45 File Offset: 0x0004B145
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0004CB56 File Offset: 0x0004B156
		private bool IsInPropertyInitialization
		{
			get
			{
				return (this._packedData & 8388608U) > 0U;
			}
			set
			{
				if (value)
				{
					this._packedData |= 8388608U;
					return;
				}
				this._packedData &= 4286578687U;
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0004CB80 File Offset: 0x0004B180
		[FriendAccessAllowed]
		internal void BeginPropertyInitialization()
		{
			this.IsInPropertyInitialization = true;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0004CB8C File Offset: 0x0004B18C
		[FriendAccessAllowed]
		internal void EndPropertyInitialization()
		{
			this.IsInPropertyInitialization = false;
			if (this._effectiveValues != null)
			{
				uint effectiveValuesCount = this.EffectiveValuesCount;
				if (effectiveValuesCount != 0U)
				{
					uint num = effectiveValuesCount;
					if ((double)(num / (float)this._effectiveValues.Length) < 0.8)
					{
						EffectiveValueEntry[] array = new EffectiveValueEntry[num];
						Array.Copy(this._effectiveValues, 0L, array, 0L, (long)((ulong)effectiveValuesCount));
						this._effectiveValues = array;
					}
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0004CBED File Offset: 0x0004B1ED
		internal DependencyObject InheritanceParent
		{
			[FriendAccessAllowed]
			get
			{
				if ((this._packedData & 1041235968U) == 0U)
				{
					return (DependencyObject)this._contextStorage;
				}
				return null;
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0004CC0A File Offset: 0x0004B20A
		private void SetInheritanceParent(DependencyObject newParent)
		{
			if (this._contextStorage != null)
			{
				this._contextStorage = newParent;
				return;
			}
			if (newParent != null)
			{
				if (this.IsSelfInheritanceParent)
				{
					this.MergeInheritableProperties(newParent);
					return;
				}
				this._contextStorage = newParent;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0004CC36 File Offset: 0x0004B236
		internal bool IsSelfInheritanceParent
		{
			[FriendAccessAllowed]
			get
			{
				return (this._packedData & 1048576U) > 0U;
			}
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0004CC48 File Offset: 0x0004B248
		[FriendAccessAllowed]
		internal void SetIsSelfInheritanceParent()
		{
			DependencyObject inheritanceParent = this.InheritanceParent;
			if (inheritanceParent != null)
			{
				this.MergeInheritableProperties(inheritanceParent);
				this.SetInheritanceParent(null);
			}
			this._packedData |= 1048576U;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0004CC7F File Offset: 0x0004B27F
		[FriendAccessAllowed]
		internal void SynchronizeInheritanceParent(DependencyObject parent)
		{
			if (!this.IsSelfInheritanceParent)
			{
				if (parent != null)
				{
					if (!parent.IsSelfInheritanceParent)
					{
						this.SetInheritanceParent(parent.InheritanceParent);
						return;
					}
					this.SetInheritanceParent(parent);
					return;
				}
				else
				{
					this.SetInheritanceParent(null);
				}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0004CCB0 File Offset: 0x0004B2B0
		private void MergeInheritableProperties(DependencyObject inheritanceParent)
		{
			EffectiveValueEntry[] effectiveValues = inheritanceParent.EffectiveValues;
			uint effectiveValuesCount = inheritanceParent.EffectiveValuesCount;
			for (uint num = 0U; num < effectiveValuesCount; num += 1U)
			{
				EffectiveValueEntry effectiveValueEntry = effectiveValues[(int)num];
				DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[effectiveValueEntry.PropertyIndex];
				if (dependencyProperty != null)
				{
					PropertyMetadata metadata = dependencyProperty.GetMetadata(this.DependencyObjectType);
					if (metadata.IsInherited)
					{
						object value = inheritanceParent.GetValueEntry(new EntryIndex(num), dependencyProperty, metadata, (RequestFlags)12).Value;
						if (value != DependencyProperty.UnsetValue)
						{
							EntryIndex entryIndex = this.LookupEntry(dependencyProperty.GlobalIndex);
							this.SetEffectiveValue(entryIndex, dependencyProperty, dependencyProperty.GlobalIndex, metadata, value, BaseValueSourceInternal.Inherited);
						}
					}
				}
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0004CD60 File Offset: 0x0004B360
		private EntryIndex CheckEntryIndex(EntryIndex entryIndex, int targetIndex)
		{
			if (this.EffectiveValuesCount > 0U && (long)this._effectiveValues.Length > (long)((ulong)entryIndex.Index))
			{
				EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
				if (effectiveValueEntry.PropertyIndex == targetIndex)
				{
					return new EntryIndex(entryIndex.Index);
				}
			}
			return this.LookupEntry(targetIndex);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0004CDBC File Offset: 0x0004B3BC
		[FriendAccessAllowed]
		internal EntryIndex LookupEntry(int targetIndex)
		{
			uint num = 0U;
			uint num2 = this.EffectiveValuesCount;
			if (num2 <= 0U)
			{
				return new EntryIndex(0U, false);
			}
			while (num2 - num > 3U)
			{
				uint num3 = (num2 + num) / 2U;
				int propertyIndex = this._effectiveValues[(int)num3].PropertyIndex;
				if (targetIndex == propertyIndex)
				{
					return new EntryIndex(num3);
				}
				if (targetIndex <= propertyIndex)
				{
					num2 = num3;
				}
				else
				{
					num = num3 + 1U;
				}
			}
			for (;;)
			{
				int propertyIndex = this._effectiveValues[(int)num].PropertyIndex;
				if (propertyIndex == targetIndex)
				{
					break;
				}
				if (propertyIndex > targetIndex)
				{
					goto IL_73;
				}
				num += 1U;
				if (num >= num2)
				{
					goto IL_73;
				}
			}
			return new EntryIndex(num);
			IL_73:
			return new EntryIndex(num, false);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0004CE44 File Offset: 0x0004B444
		private void InsertEntry(EffectiveValueEntry entry, uint entryIndex)
		{
			if (!this.CanModifyEffectiveValues)
			{
				throw new InvalidOperationException(SR.Get("LocalValueEnumerationInvalidated"));
			}
			uint effectiveValuesCount = this.EffectiveValuesCount;
			if (effectiveValuesCount > 0U)
			{
				if ((long)this._effectiveValues.Length == (long)((ulong)effectiveValuesCount))
				{
					int num = (int)(effectiveValuesCount * (this.IsInPropertyInitialization ? 2.0 : 1.2));
					if ((long)num == (long)((ulong)effectiveValuesCount))
					{
						num++;
					}
					EffectiveValueEntry[] array = new EffectiveValueEntry[num];
					Array.Copy(this._effectiveValues, 0L, array, 0L, (long)((ulong)entryIndex));
					array[(int)entryIndex] = entry;
					Array.Copy(this._effectiveValues, (long)((ulong)entryIndex), array, (long)((ulong)(entryIndex + 1U)), (long)((ulong)(effectiveValuesCount - entryIndex)));
					this._effectiveValues = array;
				}
				else
				{
					Array.Copy(this._effectiveValues, (long)((ulong)entryIndex), this._effectiveValues, (long)((ulong)(entryIndex + 1U)), (long)((ulong)(effectiveValuesCount - entryIndex)));
					this._effectiveValues[(int)entryIndex] = entry;
				}
			}
			else
			{
				if (this._effectiveValues == null)
				{
					this._effectiveValues = new EffectiveValueEntry[this.EffectiveValuesInitialSize];
				}
				this._effectiveValues[0] = entry;
			}
			this.EffectiveValuesCount = effectiveValuesCount + 1U;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0004CF4C File Offset: 0x0004B54C
		private void RemoveEntry(uint entryIndex, DependencyProperty dp)
		{
			if (!this.CanModifyEffectiveValues)
			{
				throw new InvalidOperationException(SR.Get("LocalValueEnumerationInvalidated"));
			}
			uint num = this.EffectiveValuesCount;
			Array.Copy(this._effectiveValues, (long)((ulong)(entryIndex + 1U)), this._effectiveValues, (long)((ulong)entryIndex), (long)((ulong)(num - entryIndex - 1U)));
			num -= 1U;
			this.EffectiveValuesCount = num;
			this._effectiveValues[(int)num].Clear();
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0004CFB1 File Offset: 0x0004B5B1
		[FriendAccessAllowed]
		internal virtual int EffectiveValuesInitialSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0004CFB4 File Offset: 0x0004B5B4
		internal void SetEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata, EffectiveValueEntry newEntry, EffectiveValueEntry oldEntry)
		{
			if (metadata != null && metadata.IsInherited && (newEntry.BaseValueSourceInternal != BaseValueSourceInternal.Inherited || newEntry.IsCoerced || newEntry.IsAnimated) && !this.IsSelfInheritanceParent)
			{
				this.SetIsSelfInheritanceParent();
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
			}
			bool flag = false;
			if (oldEntry.HasExpressionMarker && !newEntry.HasExpressionMarker)
			{
				BaseValueSourceInternal baseValueSourceInternal = newEntry.BaseValueSourceInternal;
				flag = (baseValueSourceInternal == BaseValueSourceInternal.ThemeStyle || baseValueSourceInternal == BaseValueSourceInternal.ThemeStyleTrigger || baseValueSourceInternal == BaseValueSourceInternal.Style || baseValueSourceInternal == BaseValueSourceInternal.TemplateTrigger || baseValueSourceInternal == BaseValueSourceInternal.StyleTrigger || baseValueSourceInternal == BaseValueSourceInternal.ParentTemplate || baseValueSourceInternal == BaseValueSourceInternal.ParentTemplateTrigger);
			}
			if (flag)
			{
				newEntry.RestoreExpressionMarker();
			}
			else if (oldEntry.IsExpression && oldEntry.ModifiedValue.ExpressionValue == Expression.NoValue)
			{
				newEntry.SetExpressionValue(newEntry.Value, oldEntry.ModifiedValue.BaseValue);
			}
			if (entryIndex.Found)
			{
				this._effectiveValues[(int)entryIndex.Index] = newEntry;
				return;
			}
			this.InsertEntry(newEntry, entryIndex.Index);
			if (metadata != null && metadata.IsInherited)
			{
				uint inheritableEffectiveValuesCount = this.InheritableEffectiveValuesCount;
				this.InheritableEffectiveValuesCount = inheritableEffectiveValuesCount + 1U;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0004D0D0 File Offset: 0x0004B6D0
		[FriendAccessAllowed]
		internal void SetEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, int targetIndex, PropertyMetadata metadata, object value, BaseValueSourceInternal valueSource)
		{
			if (metadata != null && metadata.IsInherited && valueSource != BaseValueSourceInternal.Inherited && !this.IsSelfInheritanceParent)
			{
				this.SetIsSelfInheritanceParent();
				entryIndex = this.CheckEntryIndex(entryIndex, dp.GlobalIndex);
			}
			EffectiveValueEntry effectiveValueEntry;
			if (entryIndex.Found)
			{
				effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			}
			else
			{
				effectiveValueEntry = new EffectiveValueEntry
				{
					PropertyIndex = targetIndex
				};
				this.InsertEntry(effectiveValueEntry, entryIndex.Index);
				if (metadata != null && metadata.IsInherited)
				{
					uint inheritableEffectiveValuesCount = this.InheritableEffectiveValuesCount;
					this.InheritableEffectiveValuesCount = inheritableEffectiveValuesCount + 1U;
				}
			}
			bool flag = value == DependencyObject.ExpressionInAlternativeStore;
			if (!flag && effectiveValueEntry.HasExpressionMarker && (valueSource == BaseValueSourceInternal.ThemeStyle || valueSource == BaseValueSourceInternal.ThemeStyleTrigger || valueSource == BaseValueSourceInternal.Style || valueSource == BaseValueSourceInternal.TemplateTrigger || valueSource == BaseValueSourceInternal.StyleTrigger || valueSource == BaseValueSourceInternal.ParentTemplate || valueSource == BaseValueSourceInternal.ParentTemplateTrigger))
			{
				effectiveValueEntry.BaseValueSourceInternal = valueSource;
				effectiveValueEntry.SetExpressionValue(value, DependencyObject.ExpressionInAlternativeStore);
				effectiveValueEntry.ResetAnimatedValue();
				effectiveValueEntry.ResetCoercedValue();
			}
			else if (effectiveValueEntry.IsExpression && effectiveValueEntry.ModifiedValue.ExpressionValue == Expression.NoValue)
			{
				effectiveValueEntry.SetExpressionValue(value, effectiveValueEntry.ModifiedValue.BaseValue);
			}
			else
			{
				effectiveValueEntry.BaseValueSourceInternal = valueSource;
				effectiveValueEntry.ResetValue(value, flag);
			}
			this._effectiveValues[(int)entryIndex.Index] = effectiveValueEntry;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0004D220 File Offset: 0x0004B820
		internal void UnsetEffectiveValue(EntryIndex entryIndex, DependencyProperty dp, PropertyMetadata metadata)
		{
			if (entryIndex.Found)
			{
				this.RemoveEntry(entryIndex.Index, dp);
				if (metadata != null && metadata.IsInherited)
				{
					uint inheritableEffectiveValuesCount = this.InheritableEffectiveValuesCount;
					this.InheritableEffectiveValuesCount = inheritableEffectiveValuesCount - 1U;
				}
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0004D260 File Offset: 0x0004B860
		private void SetExpressionValue(EntryIndex entryIndex, object value, object baseValue)
		{
			EffectiveValueEntry effectiveValueEntry = this._effectiveValues[(int)entryIndex.Index];
			effectiveValueEntry.SetExpressionValue(value, baseValue);
			effectiveValueEntry.ResetAnimatedValue();
			effectiveValueEntry.ResetCoercedValue();
			this._effectiveValues[(int)entryIndex.Index] = effectiveValueEntry;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0004D2AA File Offset: 0x0004B8AA
		private bool Equals(DependencyProperty dp, object value1, object value2)
		{
			if (dp.IsValueType || dp.IsStringType)
			{
				return object.Equals(value1, value2);
			}
			return value1 == value2;
		}

		// Token: 0x0400117E RID: 4478
		[FriendAccessAllowed]
		internal static readonly DependencyProperty DirectDependencyProperty = DependencyProperty.Register("__Direct", typeof(object), typeof(DependencyProperty));

		// Token: 0x0400117F RID: 4479
		private static readonly UncommonField<EventHandler> InheritanceContextChangedHandlersField = new UncommonField<EventHandler>();

		// Token: 0x04001180 RID: 4480
		private DependencyObjectType _dType;

		// Token: 0x04001181 RID: 4481
		internal object _contextStorage;

		// Token: 0x04001182 RID: 4482
		private EffectiveValueEntry[] _effectiveValues;

		// Token: 0x04001183 RID: 4483
		private uint _packedData;

		// Token: 0x04001184 RID: 4484
		[FriendAccessAllowed]
		internal static readonly object ExpressionInAlternativeStore = new NamedObject("ExpressionInAlternativeStore");

		// Token: 0x04001185 RID: 4485
		private static AlternativeExpressionStorageCallback _getExpressionCore;

		// Token: 0x04001186 RID: 4486
		internal static readonly UncommonField<object> DependentListMapField = new UncommonField<object>();

		// Token: 0x04001187 RID: 4487
		internal static DependencyObjectType DType = DependencyObjectType.FromSystemTypeInternal(typeof(DependencyObject));

		// Token: 0x04001188 RID: 4488
		private const int NestedOperationMaximum = 153;
	}
}
