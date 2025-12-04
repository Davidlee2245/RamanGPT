using System;
using System.Collections.Generic;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Animation
{
	// Token: 0x020003A3 RID: 931
	internal class AnimationStorage
	{
		// Token: 0x06002692 RID: 9874 RVA: 0x0010B0F8 File Offset: 0x001096F8
		protected AnimationStorage()
		{
			this._currentTimeInvalidatedHandler = new EventHandler(this.OnCurrentTimeInvalidated);
			this._removeRequestedHandler = new EventHandler(this.OnRemoveRequested);
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x0010B145 File Offset: 0x00109745
		internal bool IsEmpty
		{
			get
			{
				return this._animationClocks == null && this._propertyTriggerLayers == null && this._snapshotValue == DependencyProperty.UnsetValue;
			}
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x0010B166 File Offset: 0x00109766
		internal void AttachAnimationClock(AnimationClock animationClock, EventHandler removeRequestedHandler)
		{
			animationClock.CurrentTimeInvalidated += this._currentTimeInvalidatedHandler;
			if (animationClock.HasControllableRoot)
			{
				animationClock.RemoveRequested += removeRequestedHandler;
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0010B183 File Offset: 0x00109783
		internal void DetachAnimationClock(AnimationClock animationClock, EventHandler removeRequestedHandler)
		{
			animationClock.CurrentTimeInvalidated -= this._currentTimeInvalidatedHandler;
			if (animationClock.HasControllableRoot)
			{
				animationClock.RemoveRequested -= removeRequestedHandler;
			}
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x0010B1A0 File Offset: 0x001097A0
		internal void Initialize(DependencyObject d, DependencyProperty dp)
		{
			Animatable animatable = d as Animatable;
			if (animatable != null)
			{
				this._dependencyObject = animatable.GetWeakReference();
			}
			else
			{
				this._dependencyObject = new WeakReference(d);
			}
			this._dependencyProperty = dp;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x0010B1D8 File Offset: 0x001097D8
		internal void RemoveLayer(AnimationLayer layer)
		{
			int index = this._propertyTriggerLayers.IndexOfValue(layer);
			this._propertyTriggerLayers.RemoveAt(index);
			if (this._propertyTriggerLayers.Count == 0)
			{
				this._propertyTriggerLayers = null;
			}
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0010B214 File Offset: 0x00109814
		internal void WritePostscript()
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			FrugalMap value = AnimationStorage.AnimatedPropertyMapField.GetValue(dependencyObject);
			if (value.Count == 0 || value[this._dependencyProperty.GlobalIndex] == DependencyProperty.UnsetValue)
			{
				if (this.IsEmpty)
				{
					goto IL_1F7;
				}
				value[this._dependencyProperty.GlobalIndex] = this;
				AnimationStorage.AnimatedPropertyMapField.SetValue(dependencyObject, value);
				if (value.Count == 1)
				{
					dependencyObject.IAnimatable_HasAnimatedProperties = true;
				}
				Animatable animatable = dependencyObject as Animatable;
				if (animatable != null)
				{
					animatable.RegisterForAsyncUpdateResource();
				}
				DUCE.IResource resource = this as DUCE.IResource;
				if (resource == null)
				{
					goto IL_1F7;
				}
				DUCE.IResource resource2 = dependencyObject as DUCE.IResource;
				if (resource2 == null)
				{
					goto IL_1F7;
				}
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource2.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource2.GetChannel(i);
						if (!resource2.GetHandle(channel).IsNull)
						{
							resource.AddRefOnChannel(channel);
						}
					}
					goto IL_1F7;
				}
			}
			if (this.IsEmpty)
			{
				DUCE.IResource resource3 = this as DUCE.IResource;
				if (resource3 != null)
				{
					DUCE.IResource resource4 = dependencyObject as DUCE.IResource;
					if (resource4 != null)
					{
						using (CompositionEngineLock.Acquire())
						{
							int channelCount2 = resource4.GetChannelCount();
							for (int j = 0; j < channelCount2; j++)
							{
								DUCE.Channel channel2 = resource4.GetChannel(j);
								if (!resource4.GetHandle(channel2).IsNull)
								{
									resource3.ReleaseOnChannel(channel2);
								}
							}
						}
					}
				}
				Animatable animatable2 = dependencyObject as Animatable;
				if (animatable2 != null)
				{
					animatable2.RegisterForAsyncUpdateResource();
				}
				value[this._dependencyProperty.GlobalIndex] = DependencyProperty.UnsetValue;
				if (value.Count == 0)
				{
					AnimationStorage.AnimatedPropertyMapField.ClearValue(dependencyObject);
					dependencyObject.IAnimatable_HasAnimatedProperties = false;
				}
				else
				{
					AnimationStorage.AnimatedPropertyMapField.SetValue(dependencyObject, value);
				}
				if (this._baseValue != DependencyProperty.UnsetValue)
				{
					dependencyObject.SetValue(this._dependencyProperty, this._baseValue);
				}
			}
			IL_1F7:
			dependencyObject.InvalidateProperty(this._dependencyProperty);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0010B440 File Offset: 0x00109A40
		internal void EvaluateAnimatedValue(PropertyMetadata metadata, ref EffectiveValueEntry entry)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			object value = entry.GetFlattenedEntry(RequestFlags.FullyResolved).Value;
			if (entry.IsDeferredReference)
			{
				value = ((DeferredReference)value).GetValue(entry.BaseValueSourceInternal);
				entry.SetAnimationBaseValue(value);
			}
			object currentPropertyValue = AnimationStorage.GetCurrentPropertyValue(this, dependencyObject, this._dependencyProperty, metadata, value);
			if (!this._dependencyProperty.IsValidValueInternal(currentPropertyValue))
			{
				string name = "Animation_CalculatedValueIsInvalidForProperty";
				object[] array = new object[2];
				array[0] = this._dependencyProperty.Name;
				throw new InvalidOperationException(SR.Get(name, array));
			}
			entry.SetAnimatedValue(currentPropertyValue, value);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x0010B4E0 File Offset: 0x00109AE0
		private void OnCurrentTimeInvalidated(object sender, EventArgs args)
		{
			object target = this._dependencyObject.Target;
			if (target == null)
			{
				this.DetachAnimationClock((AnimationClock)sender, this._removeRequestedHandler);
				return;
			}
			try
			{
				DependencyObject dependencyObject = (DependencyObject)target;
				EffectiveValueEntry valueEntry = dependencyObject.GetValueEntry(dependencyObject.LookupEntry(this._dependencyProperty.GlobalIndex), this._dependencyProperty, null, RequestFlags.RawEntry);
				EffectiveValueEntry effectiveValueEntry;
				object obj;
				if (!valueEntry.HasModifiers)
				{
					effectiveValueEntry = valueEntry;
					obj = effectiveValueEntry.Value;
					if (effectiveValueEntry.IsDeferredReference)
					{
						obj = ((DeferredReference)obj).GetValue(effectiveValueEntry.BaseValueSourceInternal);
						effectiveValueEntry.Value = obj;
					}
				}
				else
				{
					effectiveValueEntry = default(EffectiveValueEntry);
					effectiveValueEntry.BaseValueSourceInternal = valueEntry.BaseValueSourceInternal;
					effectiveValueEntry.PropertyIndex = valueEntry.PropertyIndex;
					effectiveValueEntry.HasExpressionMarker = valueEntry.HasExpressionMarker;
					obj = valueEntry.ModifiedValue.BaseValue;
					if (valueEntry.IsDeferredReference)
					{
						DeferredReference deferredReference = obj as DeferredReference;
						if (deferredReference != null)
						{
							obj = deferredReference.GetValue(effectiveValueEntry.BaseValueSourceInternal);
						}
					}
					effectiveValueEntry.Value = obj;
					if (valueEntry.IsExpression)
					{
						obj = valueEntry.ModifiedValue.ExpressionValue;
						if (valueEntry.IsDeferredReference)
						{
							DeferredReference deferredReference2 = obj as DeferredReference;
							if (deferredReference2 != null)
							{
								obj = deferredReference2.GetValue(effectiveValueEntry.BaseValueSourceInternal);
							}
						}
						effectiveValueEntry.SetExpressionValue(obj, effectiveValueEntry.Value);
					}
				}
				PropertyMetadata metadata = this._dependencyProperty.GetMetadata(dependencyObject.DependencyObjectType);
				object currentPropertyValue = AnimationStorage.GetCurrentPropertyValue(this, dependencyObject, this._dependencyProperty, metadata, obj);
				if (this._dependencyProperty.IsValidValueInternal(currentPropertyValue))
				{
					effectiveValueEntry.SetAnimatedValue(currentPropertyValue, obj);
					dependencyObject.UpdateEffectiveValue(dependencyObject.LookupEntry(this._dependencyProperty.GlobalIndex), this._dependencyProperty, metadata, valueEntry, ref effectiveValueEntry, false, false, OperationType.Unknown);
					if (this._hadValidationError && TraceAnimation.IsEnabled)
					{
						TraceAnimation.TraceActivityItem(TraceAnimation.AnimateStorageValidationNoLongerFailing, new object[]
						{
							this,
							currentPropertyValue,
							target,
							this._dependencyProperty
						});
						this._hadValidationError = false;
					}
				}
				else if (!this._hadValidationError)
				{
					if (TraceAnimation.IsEnabled)
					{
						TraceAnimation.TraceActivityItem(TraceAnimation.AnimateStorageValidationFailed, new object[]
						{
							this,
							currentPropertyValue,
							target,
							this._dependencyProperty
						});
					}
					this._hadValidationError = true;
				}
			}
			catch (Exception innerException)
			{
				throw new AnimationException((AnimationClock)sender, this._dependencyProperty, (IAnimatable)target, SR.Get("Animation_Exception", new object[]
				{
					this._dependencyProperty.Name,
					target.GetType().FullName,
					((AnimationClock)sender).Timeline.GetType().FullName
				}), innerException);
			}
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x0010B798 File Offset: 0x00109D98
		private void OnRemoveRequested(object sender, EventArgs args)
		{
			AnimationClock animationClock = (AnimationClock)sender;
			int num = this._animationClocks.IndexOf(animationClock);
			this._animationClocks.RemoveAt(num);
			if (this._hasStickySnapshotValue && num == 0)
			{
				this._hasStickySnapshotValue = false;
				animationClock.CurrentStateInvalidated -= this.OnCurrentStateInvalidated;
			}
			if (this._animationClocks.Count == 0)
			{
				this._animationClocks = null;
				this._snapshotValue = DependencyProperty.UnsetValue;
			}
			this.DetachAnimationClock(animationClock, this._removeRequestedHandler);
			this.WritePostscript();
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x0010B81B File Offset: 0x00109E1B
		private void OnCurrentStateInvalidated(object sender, EventArgs args)
		{
			this._hasStickySnapshotValue = false;
			((AnimationClock)sender).CurrentStateInvalidated -= this.OnCurrentStateInvalidated;
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0010B83C File Offset: 0x00109E3C
		private void ClearAnimations()
		{
			if (this._animationClocks != null)
			{
				for (int i = 0; i < this._animationClocks.Count; i++)
				{
					this.DetachAnimationClock(this._animationClocks[i], this._removeRequestedHandler);
				}
				this._animationClocks = null;
			}
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x0010B886 File Offset: 0x00109E86
		internal static void ApplyAnimationClock(DependencyObject d, DependencyProperty dp, AnimationClock animationClock, HandoffBehavior handoffBehavior)
		{
			if (animationClock == null)
			{
				AnimationStorage.BeginAnimation(d, dp, null, handoffBehavior);
				return;
			}
			AnimationStorage.ApplyAnimationClocks(d, dp, new AnimationClock[]
			{
				animationClock
			}, handoffBehavior);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x0010B8A8 File Offset: 0x00109EA8
		[FriendAccessAllowed]
		internal static void ApplyAnimationClocks(DependencyObject d, DependencyProperty dp, IList<AnimationClock> animationClocks, HandoffBehavior handoffBehavior)
		{
			AnimationStorage animationStorage = AnimationStorage.GetStorage(d, dp);
			if (handoffBehavior == HandoffBehavior.SnapshotAndReplace || animationStorage == null || animationStorage._animationClocks == null)
			{
				if (animationStorage != null)
				{
					EventHandler value = new EventHandler(animationStorage.OnCurrentStateInvalidated);
					if (animationStorage._hasStickySnapshotValue)
					{
						animationStorage._animationClocks[0].CurrentStateInvalidated -= value;
					}
					else
					{
						animationStorage._snapshotValue = d.GetValue(dp);
					}
					if (animationClocks[0].CurrentState == ClockState.Stopped)
					{
						animationStorage._hasStickySnapshotValue = true;
						animationClocks[0].CurrentStateInvalidated += animationStorage.OnCurrentStateInvalidated;
					}
					else
					{
						animationStorage._hasStickySnapshotValue = false;
					}
					animationStorage.ClearAnimations();
				}
				else
				{
					animationStorage = AnimationStorage.CreateStorage(d, dp);
				}
				animationStorage._animationClocks = new FrugalObjectList<AnimationClock>(animationClocks.Count);
				for (int i = 0; i < animationClocks.Count; i++)
				{
					animationStorage._animationClocks.Add(animationClocks[i]);
					animationStorage.AttachAnimationClock(animationClocks[i], animationStorage._removeRequestedHandler);
				}
			}
			else
			{
				FrugalObjectList<AnimationClock> frugalObjectList = new FrugalObjectList<AnimationClock>(animationStorage._animationClocks.Count + animationClocks.Count);
				for (int j = 0; j < animationStorage._animationClocks.Count; j++)
				{
					frugalObjectList.Add(animationStorage._animationClocks[j]);
				}
				animationStorage._animationClocks = frugalObjectList;
				for (int k = 0; k < animationClocks.Count; k++)
				{
					frugalObjectList.Add(animationClocks[k]);
					animationStorage.AttachAnimationClock(animationClocks[k], animationStorage._removeRequestedHandler);
				}
			}
			animationStorage.WritePostscript();
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x0010BA28 File Offset: 0x0010A028
		[FriendAccessAllowed]
		internal static void ApplyAnimationClocksToLayer(DependencyObject d, DependencyProperty dp, IList<AnimationClock> animationClocks, HandoffBehavior handoffBehavior, long propertyTriggerLayerIndex)
		{
			if (propertyTriggerLayerIndex == 1L)
			{
				AnimationStorage.ApplyAnimationClocks(d, dp, animationClocks, handoffBehavior);
				return;
			}
			AnimationStorage animationStorage = AnimationStorage.GetStorage(d, dp);
			if (animationStorage == null)
			{
				animationStorage = AnimationStorage.CreateStorage(d, dp);
			}
			SortedList<long, AnimationLayer> sortedList = animationStorage._propertyTriggerLayers;
			if (sortedList == null)
			{
				sortedList = new SortedList<long, AnimationLayer>(1);
				animationStorage._propertyTriggerLayers = sortedList;
			}
			AnimationLayer animationLayer;
			if (sortedList.ContainsKey(propertyTriggerLayerIndex))
			{
				animationLayer = sortedList[propertyTriggerLayerIndex];
			}
			else
			{
				animationLayer = new AnimationLayer(animationStorage);
				sortedList[propertyTriggerLayerIndex] = animationLayer;
			}
			object defaultDestinationValue = DependencyProperty.UnsetValue;
			if (handoffBehavior == HandoffBehavior.SnapshotAndReplace)
			{
				defaultDestinationValue = ((IAnimatable)d).GetAnimationBaseValue(dp);
				int count = sortedList.Count;
				if (count > 1)
				{
					IList<long> keys = sortedList.Keys;
					int num = 0;
					while (num < count && keys[num] < propertyTriggerLayerIndex)
					{
						AnimationLayer animationLayer2;
						sortedList.TryGetValue(keys[num], out animationLayer2);
						defaultDestinationValue = animationLayer2.GetCurrentValue(defaultDestinationValue);
						num++;
					}
				}
			}
			animationLayer.ApplyAnimationClocks(animationClocks, handoffBehavior, defaultDestinationValue);
			animationStorage.WritePostscript();
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0010BB08 File Offset: 0x0010A108
		internal static void BeginAnimation(DependencyObject d, DependencyProperty dp, AnimationTimeline animation, HandoffBehavior handoffBehavior)
		{
			AnimationStorage storage = AnimationStorage.GetStorage(d, dp);
			if (animation == null)
			{
				if (storage == null || handoffBehavior == HandoffBehavior.Compose)
				{
					return;
				}
				if (storage._hasStickySnapshotValue)
				{
					storage._hasStickySnapshotValue = false;
					storage._animationClocks[0].CurrentStateInvalidated -= storage.OnCurrentStateInvalidated;
				}
				storage._snapshotValue = DependencyProperty.UnsetValue;
				storage.ClearAnimations();
			}
			else
			{
				if (animation.BeginTime != null)
				{
					AnimationClock animationClock = animation.CreateClock();
					AnimationStorage.ApplyAnimationClocks(d, dp, new AnimationClock[]
					{
						animationClock
					}, handoffBehavior);
					return;
				}
				if (storage == null)
				{
					return;
				}
				if (handoffBehavior == HandoffBehavior.SnapshotAndReplace)
				{
					if (storage._hasStickySnapshotValue)
					{
						storage._hasStickySnapshotValue = false;
						storage._animationClocks[0].CurrentStateInvalidated -= storage.OnCurrentStateInvalidated;
					}
					else
					{
						storage._snapshotValue = d.GetValue(dp);
					}
					storage.ClearAnimations();
				}
			}
			storage.WritePostscript();
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0010BBE0 File Offset: 0x0010A1E0
		internal static AnimationStorage EnsureStorage(DependencyObject d, DependencyProperty dp)
		{
			object obj = AnimationStorage.AnimatedPropertyMapField.GetValue(d)[dp.GlobalIndex];
			if (obj == DependencyProperty.UnsetValue)
			{
				return AnimationStorage.CreateStorage(d, dp);
			}
			return (AnimationStorage)obj;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x0010BC20 File Offset: 0x0010A220
		internal static object GetCurrentPropertyValue(AnimationStorage storage, DependencyObject d, DependencyProperty dp, PropertyMetadata metadata, object baseValue)
		{
			if (storage._hasStickySnapshotValue && storage._animationClocks[0].CurrentState == ClockState.Stopped)
			{
				return storage._snapshotValue;
			}
			if (storage._animationClocks == null && storage._propertyTriggerLayers == null)
			{
				return storage._snapshotValue;
			}
			object obj = baseValue;
			if (obj == DependencyProperty.UnsetValue)
			{
				obj = metadata.GetDefaultValue(d, dp);
			}
			if (storage._propertyTriggerLayers != null)
			{
				int count = storage._propertyTriggerLayers.Count;
				IList<AnimationLayer> values = storage._propertyTriggerLayers.Values;
				for (int i = 0; i < count; i++)
				{
					obj = values[i].GetCurrentValue(obj);
				}
			}
			if (storage._animationClocks != null)
			{
				FrugalObjectList<AnimationClock> animationClocks = storage._animationClocks;
				int count2 = animationClocks.Count;
				bool flag = false;
				object defaultDestinationValue = obj;
				object obj2 = obj;
				if (storage._snapshotValue != DependencyProperty.UnsetValue)
				{
					obj2 = storage._snapshotValue;
				}
				for (int j = 0; j < count2; j++)
				{
					if (animationClocks[j].CurrentState != ClockState.Stopped)
					{
						flag = true;
						obj2 = animationClocks[j].GetCurrentValue(obj2, defaultDestinationValue);
						if (obj2 == DependencyProperty.UnsetValue)
						{
							throw new InvalidOperationException(SR.Get("Animation_ReturnedUnsetValueInstance", new object[]
							{
								animationClocks[j].Timeline.GetType().FullName,
								dp.Name,
								d.GetType().FullName
							}));
						}
					}
				}
				if (flag)
				{
					obj = obj2;
				}
			}
			if (DependencyProperty.IsValidType(obj, dp.PropertyType))
			{
				return obj;
			}
			throw new InvalidOperationException(SR.Get("Animation_CalculatedValueIsInvalidForProperty", new object[]
			{
				dp.Name,
				(obj == null) ? "null" : obj.ToString()
			}));
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x0010BDC4 File Offset: 0x0010A3C4
		[FriendAccessAllowed]
		internal static bool IsPropertyAnimatable(DependencyObject d, DependencyProperty dp)
		{
			if (dp.PropertyType != typeof(Visual3DCollection) && dp.ReadOnly)
			{
				return false;
			}
			UIPropertyMetadata uipropertyMetadata = dp.GetMetadata(d.DependencyObjectType) as UIPropertyMetadata;
			return uipropertyMetadata == null || !uipropertyMetadata.IsAnimationProhibited;
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0010BE12 File Offset: 0x0010A412
		internal static bool IsAnimationValid(DependencyProperty dp, AnimationTimeline animation)
		{
			return dp.PropertyType.IsAssignableFrom(animation.TargetPropertyType) || animation.TargetPropertyType == typeof(object);
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0010BE3E File Offset: 0x0010A43E
		[FriendAccessAllowed]
		internal static bool IsAnimationClockValid(DependencyProperty dp, AnimationClock animation)
		{
			return AnimationStorage.IsAnimationValid(dp, animation.Timeline);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x0010BE4C File Offset: 0x0010A44C
		internal static FrugalMap GetAnimatedPropertiesMap(DependencyObject d)
		{
			return AnimationStorage.AnimatedPropertyMapField.GetValue(d);
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0010BE5C File Offset: 0x0010A45C
		internal static AnimationStorage GetStorage(DependencyObject d, DependencyProperty dp)
		{
			return AnimationStorage.AnimatedPropertyMapField.GetValue(d)[dp.GlobalIndex] as AnimationStorage;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0010BE88 File Offset: 0x0010A488
		private static AnimationStorage CreateStorage(DependencyObject d, DependencyProperty dp)
		{
			AnimationStorage animationStorage;
			if (dp.GetMetadata(d.DependencyObjectType) is IndependentlyAnimatedPropertyMetadata)
			{
				animationStorage = AnimationStorage.CreateIndependentAnimationStorageForType(dp.PropertyType);
			}
			else
			{
				animationStorage = new AnimationStorage();
			}
			animationStorage.Initialize(d, dp);
			return animationStorage;
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0010BEC8 File Offset: 0x0010A4C8
		private static IndependentAnimationStorage CreateIndependentAnimationStorageForType(Type type)
		{
			if (type == typeof(double))
			{
				return new DoubleIndependentAnimationStorage();
			}
			if (type == typeof(Color))
			{
				return new ColorIndependentAnimationStorage();
			}
			if (type == typeof(Matrix))
			{
				return new MatrixIndependentAnimationStorage();
			}
			if (type == typeof(Point3D))
			{
				return new Point3DIndependentAnimationStorage();
			}
			if (type == typeof(Point))
			{
				return new PointIndependentAnimationStorage();
			}
			if (type == typeof(Quaternion))
			{
				return new QuaternionIndependentAnimationStorage();
			}
			if (type == typeof(Rect))
			{
				return new RectIndependentAnimationStorage();
			}
			if (type == typeof(Size))
			{
				return new SizeIndependentAnimationStorage();
			}
			return new Vector3DIndependentAnimationStorage();
		}

		// Token: 0x04001C0B RID: 7179
		private static readonly UncommonField<FrugalMap> AnimatedPropertyMapField = new UncommonField<FrugalMap>();

		// Token: 0x04001C0C RID: 7180
		protected WeakReference _dependencyObject;

		// Token: 0x04001C0D RID: 7181
		protected DependencyProperty _dependencyProperty;

		// Token: 0x04001C0E RID: 7182
		protected FrugalObjectList<AnimationClock> _animationClocks;

		// Token: 0x04001C0F RID: 7183
		private SortedList<long, AnimationLayer> _propertyTriggerLayers;

		// Token: 0x04001C10 RID: 7184
		private EventHandler _currentTimeInvalidatedHandler;

		// Token: 0x04001C11 RID: 7185
		private EventHandler _removeRequestedHandler;

		// Token: 0x04001C12 RID: 7186
		private object _snapshotValue = DependencyProperty.UnsetValue;

		// Token: 0x04001C13 RID: 7187
		private bool _hasStickySnapshotValue;

		// Token: 0x04001C14 RID: 7188
		private bool _hadValidationError;

		// Token: 0x04001C15 RID: 7189
		internal object _baseValue = DependencyProperty.UnsetValue;
	}
}
