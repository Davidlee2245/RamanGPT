using System;
using System.Collections;
using System.Diagnostics;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x0200016A RID: 362
	public class PropertyMetadata
	{
		// Token: 0x06000DCE RID: 3534 RVA: 0x00022FCE File Offset: 0x000215CE
		public PropertyMetadata()
		{
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x000527E7 File Offset: 0x00050DE7
		public PropertyMetadata(object defaultValue)
		{
			this.DefaultValue = defaultValue;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x000527F6 File Offset: 0x00050DF6
		public PropertyMetadata(PropertyChangedCallback propertyChangedCallback)
		{
			this.PropertyChangedCallback = propertyChangedCallback;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00052805 File Offset: 0x00050E05
		public PropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback)
		{
			this.DefaultValue = defaultValue;
			this.PropertyChangedCallback = propertyChangedCallback;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0005281B File Offset: 0x00050E1B
		public PropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
		{
			this.DefaultValue = defaultValue;
			this.PropertyChangedCallback = propertyChangedCallback;
			this.CoerceValueCallback = coerceValueCallback;
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00052838 File Offset: 0x00050E38
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x00052861 File Offset: 0x00050E61
		public object DefaultValue
		{
			get
			{
				DefaultValueFactory defaultValueFactory = this._defaultValue as DefaultValueFactory;
				if (defaultValueFactory == null)
				{
					return this._defaultValue;
				}
				return defaultValueFactory.DefaultValue;
			}
			set
			{
				if (this.Sealed)
				{
					throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
				}
				if (value == DependencyProperty.UnsetValue)
				{
					throw new ArgumentException(SR.Get("DefaultValueMayNotBeUnset"));
				}
				this._defaultValue = value;
				this.SetModified(PropertyMetadata.MetadataFlags.DefaultValueModifiedID);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x000528A1 File Offset: 0x00050EA1
		internal bool UsingDefaultValueFactory
		{
			get
			{
				return this._defaultValue is DefaultValueFactory;
			}
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x000528B4 File Offset: 0x00050EB4
		[FriendAccessAllowed]
		internal object GetDefaultValue(DependencyObject owner, DependencyProperty property)
		{
			DefaultValueFactory defaultValueFactory = this._defaultValue as DefaultValueFactory;
			if (defaultValueFactory == null)
			{
				return this._defaultValue;
			}
			if (owner.IsSealed)
			{
				return defaultValueFactory.DefaultValue;
			}
			object obj = this.GetCachedDefaultValue(owner, property);
			if (obj != DependencyProperty.UnsetValue)
			{
				return obj;
			}
			obj = defaultValueFactory.CreateDefaultValue(owner, property);
			property.ValidateFactoryDefaultValue(obj);
			this.SetCachedDefaultValue(owner, property, obj);
			return obj;
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00052914 File Offset: 0x00050F14
		private object GetCachedDefaultValue(DependencyObject owner, DependencyProperty property)
		{
			FrugalMapBase value = PropertyMetadata._defaultValueFactoryCache.GetValue(owner);
			if (value == null)
			{
				return DependencyProperty.UnsetValue;
			}
			return value.Search(property.GlobalIndex);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x00052944 File Offset: 0x00050F44
		private void SetCachedDefaultValue(DependencyObject owner, DependencyProperty property, object value)
		{
			FrugalMapBase frugalMapBase = PropertyMetadata._defaultValueFactoryCache.GetValue(owner);
			if (frugalMapBase == null)
			{
				frugalMapBase = new SingleObjectMap();
				PropertyMetadata._defaultValueFactoryCache.SetValue(owner, frugalMapBase);
			}
			else if (!(frugalMapBase is HashObjectMap))
			{
				FrugalMapBase frugalMapBase2 = new HashObjectMap();
				frugalMapBase.Promote(frugalMapBase2);
				frugalMapBase = frugalMapBase2;
				PropertyMetadata._defaultValueFactoryCache.SetValue(owner, frugalMapBase);
			}
			frugalMapBase.InsertEntry(property.GlobalIndex, value);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x000529A8 File Offset: 0x00050FA8
		internal void ClearCachedDefaultValue(DependencyObject owner, DependencyProperty property)
		{
			FrugalMapBase value = PropertyMetadata._defaultValueFactoryCache.GetValue(owner);
			if (value.Count == 1)
			{
				PropertyMetadata._defaultValueFactoryCache.ClearValue(owner);
				return;
			}
			value.RemoveEntry(property.GlobalIndex);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x000529E4 File Offset: 0x00050FE4
		internal static void PromoteAllCachedDefaultValues(DependencyObject owner)
		{
			FrugalMapBase value = PropertyMetadata._defaultValueFactoryCache.GetValue(owner);
			if (value != null)
			{
				value.Iterate(null, PropertyMetadata._promotionCallback);
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00052A0C File Offset: 0x0005100C
		internal static void RemoveAllCachedDefaultValues(Freezable owner)
		{
			FrugalMapBase value = PropertyMetadata._defaultValueFactoryCache.GetValue(owner);
			if (value != null)
			{
				value.Iterate(null, PropertyMetadata._removalCallback);
				PropertyMetadata._defaultValueFactoryCache.ClearValue(owner);
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00052A40 File Offset: 0x00051040
		private static void DefaultValueCacheRemovalCallback(ArrayList list, int key, object value)
		{
			Freezable freezable = value as Freezable;
			if (freezable != null)
			{
				freezable.ClearContextAndHandlers();
				freezable.Freeze();
			}
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00052A64 File Offset: 0x00051064
		private static void DefaultValueCachePromotionCallback(ArrayList list, int key, object value)
		{
			Freezable freezable = value as Freezable;
			if (freezable != null)
			{
				freezable.FireChanged();
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00052A81 File Offset: 0x00051081
		internal bool DefaultValueWasSet()
		{
			return this.IsModified(PropertyMetadata.MetadataFlags.DefaultValueModifiedID);
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00052A8A File Offset: 0x0005108A
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00052A92 File Offset: 0x00051092
		public PropertyChangedCallback PropertyChangedCallback
		{
			get
			{
				return this._propertyChangedCallback;
			}
			set
			{
				if (this.Sealed)
				{
					throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
				}
				this._propertyChangedCallback = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00052AB3 File Offset: 0x000510B3
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x00052ABB File Offset: 0x000510BB
		public CoerceValueCallback CoerceValueCallback
		{
			get
			{
				return this._coerceValueCallback;
			}
			set
			{
				if (this.Sealed)
				{
					throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
				}
				this._coerceValueCallback = value;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0004C95B File Offset: 0x0004AF5B
		[FriendAccessAllowed]
		internal virtual GetReadOnlyValueCallback GetReadOnlyValueCallback
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00052ADC File Offset: 0x000510DC
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00052AF2 File Offset: 0x000510F2
		[FriendAccessAllowed]
		internal FreezeValueCallback FreezeValueCallback
		{
			get
			{
				if (this._freezeValueCallback != null)
				{
					return this._freezeValueCallback;
				}
				return PropertyMetadata._defaultFreezeValueCallback;
			}
			set
			{
				if (this.Sealed)
				{
					throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
				}
				this._freezeValueCallback = value;
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00052B14 File Offset: 0x00051114
		private static bool DefaultFreezeValueCallback(DependencyObject d, DependencyProperty dp, EntryIndex entryIndex, PropertyMetadata metadata, bool isChecking)
		{
			if (isChecking && d.HasExpression(entryIndex, dp))
			{
				if (TraceFreezable.IsEnabled)
				{
					TraceFreezable.Trace(TraceEventType.Warning, TraceFreezable.UnableToFreezeExpression, d, dp, dp.OwnerType);
				}
				return false;
			}
			if (!dp.IsValueType)
			{
				object value = d.GetValueEntry(entryIndex, dp, metadata, RequestFlags.FullyResolved).Value;
				if (value != null)
				{
					Freezable freezable = value as Freezable;
					if (freezable != null)
					{
						if (!freezable.Freeze(isChecking))
						{
							if (TraceFreezable.IsEnabled)
							{
								TraceFreezable.Trace(TraceEventType.Warning, TraceFreezable.UnableToFreezeFreezableSubProperty, d, dp, dp.OwnerType);
							}
							return false;
						}
					}
					else
					{
						DispatcherObject dispatcherObject = value as DispatcherObject;
						if (dispatcherObject != null && dispatcherObject.Dispatcher != null)
						{
							if (TraceFreezable.IsEnabled)
							{
								TraceFreezable.Trace(TraceEventType.Warning, TraceFreezable.UnableToFreezeDispatcherObjectWithThreadAffinity, new object[]
								{
									d,
									dp,
									dp.OwnerType,
									dispatcherObject
								});
							}
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x00052BDE File Offset: 0x000511DE
		internal virtual PropertyMetadata CreateInstance()
		{
			return new PropertyMetadata();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x00052BE5 File Offset: 0x000511E5
		internal PropertyMetadata Copy(DependencyProperty dp)
		{
			PropertyMetadata propertyMetadata = this.CreateInstance();
			propertyMetadata.InvokeMerge(this, dp);
			return propertyMetadata;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00052BF8 File Offset: 0x000511F8
		protected virtual void Merge(PropertyMetadata baseMetadata, DependencyProperty dp)
		{
			if (baseMetadata == null)
			{
				throw new ArgumentNullException("baseMetadata");
			}
			if (this.Sealed)
			{
				throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
			}
			if (!this.IsModified(PropertyMetadata.MetadataFlags.DefaultValueModifiedID))
			{
				this._defaultValue = baseMetadata.DefaultValue;
			}
			if (baseMetadata.PropertyChangedCallback != null)
			{
				Delegate[] invocationList = baseMetadata.PropertyChangedCallback.GetInvocationList();
				if (invocationList.Length != 0)
				{
					PropertyChangedCallback propertyChangedCallback = (PropertyChangedCallback)invocationList[0];
					for (int i = 1; i < invocationList.Length; i++)
					{
						propertyChangedCallback = (PropertyChangedCallback)Delegate.Combine(propertyChangedCallback, (PropertyChangedCallback)invocationList[i]);
					}
					propertyChangedCallback = (PropertyChangedCallback)Delegate.Combine(propertyChangedCallback, this._propertyChangedCallback);
					this._propertyChangedCallback = propertyChangedCallback;
				}
			}
			if (this._coerceValueCallback == null)
			{
				this._coerceValueCallback = baseMetadata.CoerceValueCallback;
			}
			if (this._freezeValueCallback == null)
			{
				this._freezeValueCallback = baseMetadata.FreezeValueCallback;
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00052CC4 File Offset: 0x000512C4
		internal void InvokeMerge(PropertyMetadata baseMetadata, DependencyProperty dp)
		{
			this.Merge(baseMetadata, dp);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0002771B File Offset: 0x00025D1B
		protected virtual void OnApply(DependencyProperty dp, Type targetType)
		{
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00052CCE File Offset: 0x000512CE
		protected bool IsSealed
		{
			get
			{
				return this.Sealed;
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00052CD6 File Offset: 0x000512D6
		internal void Seal(DependencyProperty dp, Type targetType)
		{
			this.OnApply(dp, targetType);
			this.Sealed = true;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00052A81 File Offset: 0x00051081
		internal bool IsDefaultValueModified
		{
			get
			{
				return this.IsModified(PropertyMetadata.MetadataFlags.DefaultValueModifiedID);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00052CE7 File Offset: 0x000512E7
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x00052CF5 File Offset: 0x000512F5
		internal bool IsInherited
		{
			get
			{
				return (PropertyMetadata.MetadataFlags.Inherited & this._flags) > (PropertyMetadata.MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this._flags |= PropertyMetadata.MetadataFlags.Inherited;
					return;
				}
				this._flags &= (PropertyMetadata.MetadataFlags)4294967279U;
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00052D19 File Offset: 0x00051319
		private void SetModified(PropertyMetadata.MetadataFlags id)
		{
			this._flags |= id;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00052D29 File Offset: 0x00051329
		private bool IsModified(PropertyMetadata.MetadataFlags id)
		{
			return (id & this._flags) > (PropertyMetadata.MetadataFlags)0U;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00052D36 File Offset: 0x00051336
		[FriendAccessAllowed]
		internal void WriteFlag(PropertyMetadata.MetadataFlags id, bool value)
		{
			if (value)
			{
				this._flags |= id;
				return;
			}
			this._flags &= ~id;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00052D29 File Offset: 0x00051329
		[FriendAccessAllowed]
		internal bool ReadFlag(PropertyMetadata.MetadataFlags id)
		{
			return (id & this._flags) > (PropertyMetadata.MetadataFlags)0U;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x00052D59 File Offset: 0x00051359
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x00052D62 File Offset: 0x00051362
		internal bool Sealed
		{
			[FriendAccessAllowed]
			get
			{
				return this.ReadFlag(PropertyMetadata.MetadataFlags.SealedID);
			}
			set
			{
				this.WriteFlag(PropertyMetadata.MetadataFlags.SealedID, value);
			}
		}

		// Token: 0x040011FB RID: 4603
		private static FreezeValueCallback _defaultFreezeValueCallback = new FreezeValueCallback(PropertyMetadata.DefaultFreezeValueCallback);

		// Token: 0x040011FC RID: 4604
		private object _defaultValue;

		// Token: 0x040011FD RID: 4605
		private PropertyChangedCallback _propertyChangedCallback;

		// Token: 0x040011FE RID: 4606
		private CoerceValueCallback _coerceValueCallback;

		// Token: 0x040011FF RID: 4607
		private FreezeValueCallback _freezeValueCallback;

		// Token: 0x04001200 RID: 4608
		[FriendAccessAllowed]
		internal PropertyMetadata.MetadataFlags _flags;

		// Token: 0x04001201 RID: 4609
		private static readonly UncommonField<FrugalMapBase> _defaultValueFactoryCache = new UncommonField<FrugalMapBase>();

		// Token: 0x04001202 RID: 4610
		private static FrugalMapIterationCallback _removalCallback = new FrugalMapIterationCallback(PropertyMetadata.DefaultValueCacheRemovalCallback);

		// Token: 0x04001203 RID: 4611
		private static FrugalMapIterationCallback _promotionCallback = new FrugalMapIterationCallback(PropertyMetadata.DefaultValueCachePromotionCallback);

		// Token: 0x0200031C RID: 796
		[FriendAccessAllowed]
		internal enum MetadataFlags : uint
		{
			// Token: 0x04001A29 RID: 6697
			DefaultValueModifiedID = 1U,
			// Token: 0x04001A2A RID: 6698
			SealedID,
			// Token: 0x04001A2B RID: 6699
			Inherited = 16U,
			// Token: 0x04001A2C RID: 6700
			UI_IsAnimationProhibitedID = 32U,
			// Token: 0x04001A2D RID: 6701
			FW_AffectsMeasureID = 64U,
			// Token: 0x04001A2E RID: 6702
			FW_AffectsArrangeID = 128U,
			// Token: 0x04001A2F RID: 6703
			FW_AffectsParentMeasureID = 256U,
			// Token: 0x04001A30 RID: 6704
			FW_AffectsParentArrangeID = 512U,
			// Token: 0x04001A31 RID: 6705
			FW_AffectsRenderID = 1024U,
			// Token: 0x04001A32 RID: 6706
			FW_OverridesInheritanceBehaviorID = 2048U,
			// Token: 0x04001A33 RID: 6707
			FW_IsNotDataBindableID = 4096U,
			// Token: 0x04001A34 RID: 6708
			FW_BindsTwoWayByDefaultID = 8192U,
			// Token: 0x04001A35 RID: 6709
			FW_ShouldBeJournaledID = 16384U,
			// Token: 0x04001A36 RID: 6710
			FW_SubPropertiesDoNotAffectRenderID = 32768U,
			// Token: 0x04001A37 RID: 6711
			FW_SubPropertiesDoNotAffectRenderModifiedID = 65536U,
			// Token: 0x04001A38 RID: 6712
			FW_InheritsModifiedID = 1048576U,
			// Token: 0x04001A39 RID: 6713
			FW_OverridesInheritanceBehaviorModifiedID = 2097152U,
			// Token: 0x04001A3A RID: 6714
			FW_ShouldBeJournaledModifiedID = 16777216U,
			// Token: 0x04001A3B RID: 6715
			FW_UpdatesSourceOnLostFocusByDefaultID = 33554432U,
			// Token: 0x04001A3C RID: 6716
			FW_DefaultUpdateSourceTriggerModifiedID = 67108864U,
			// Token: 0x04001A3D RID: 6717
			FW_ReadOnlyID = 134217728U,
			// Token: 0x04001A3E RID: 6718
			FW_DefaultUpdateSourceTriggerEnumBit1 = 1073741824U,
			// Token: 0x04001A3F RID: 6719
			FW_DefaultUpdateSourceTriggerEnumBit2 = 2147483648U
		}
	}
}
