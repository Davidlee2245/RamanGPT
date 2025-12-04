using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Animation
{
	// Token: 0x020003CD RID: 973
	public abstract class Animatable : Freezable, IAnimatable, DUCE.IResource
	{
		// Token: 0x060028C7 RID: 10439 RVA: 0x00113B16 File Offset: 0x00112116
		public new Animatable Clone()
		{
			return (Animatable)base.Clone();
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x00113B24 File Offset: 0x00112124
		internal void PropertyChanged(DependencyProperty dp)
		{
			IndependentAnimationStorage independentAnimationStorage = AnimationStorage.GetStorage(this, dp) as IndependentAnimationStorage;
			if (independentAnimationStorage != null)
			{
				independentAnimationStorage.InvalidateResource();
				return;
			}
			this.RegisterForAsyncUpdateResource();
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x00113B50 File Offset: 0x00112150
		internal virtual void AddRefOnChannelAnimations(DUCE.Channel channel)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				FrugalMap animatedPropertiesMap = AnimationStorage.GetAnimatedPropertiesMap(this);
				for (int i = 0; i < animatedPropertiesMap.Count; i++)
				{
					int num;
					object obj;
					animatedPropertiesMap.GetKeyValuePair(i, out num, out obj);
					DUCE.IResource resource = obj as DUCE.IResource;
					if (resource != null)
					{
						resource.AddRefOnChannel(channel);
					}
				}
			}
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x00113BA0 File Offset: 0x001121A0
		internal virtual void ReleaseOnChannelAnimations(DUCE.Channel channel)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				FrugalMap animatedPropertiesMap = AnimationStorage.GetAnimatedPropertiesMap(this);
				for (int i = 0; i < animatedPropertiesMap.Count; i++)
				{
					int num;
					object obj;
					animatedPropertiesMap.GetKeyValuePair(i, out num, out obj);
					DUCE.IResource resource = obj as DUCE.IResource;
					if (resource != null)
					{
						resource.ReleaseOnChannel(channel);
					}
				}
			}
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x00113BF0 File Offset: 0x001121F0
		internal static DependencyProperty RegisterProperty(string name, Type propertyType, Type ownerType, object defaultValue, PropertyChangedCallback changed, ValidateValueCallback validate, bool isIndependentlyAnimated, CoerceValueCallback coerced)
		{
			UIPropertyMetadata uipropertyMetadata;
			if (isIndependentlyAnimated)
			{
				uipropertyMetadata = new IndependentlyAnimatedPropertyMetadata(defaultValue);
			}
			else
			{
				uipropertyMetadata = new UIPropertyMetadata(defaultValue);
			}
			uipropertyMetadata.PropertyChangedCallback = changed;
			if (coerced != null)
			{
				uipropertyMetadata.CoerceValueCallback = coerced;
			}
			return DependencyProperty.Register(name, propertyType, ownerType, uipropertyMetadata, validate);
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x00113C30 File Offset: 0x00112230
		internal void AddRefResource(DUCE.IResource resource, DUCE.Channel channel)
		{
			if (resource != null)
			{
				resource.AddRefOnChannel(channel);
			}
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x00113C3D File Offset: 0x0011223D
		internal void ReleaseResource(DUCE.IResource resource, DUCE.Channel channel)
		{
			if (resource != null)
			{
				resource.ReleaseOnChannel(channel);
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x00113C49 File Offset: 0x00112249
		protected override bool FreezeCore(bool isChecking)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				if (TraceFreezable.IsEnabled)
				{
					TraceFreezable.Trace(TraceEventType.Warning, TraceFreezable.UnableToFreezeAnimatedProperties, this);
				}
				return false;
			}
			return base.FreezeCore(isChecking);
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x00113C6F File Offset: 0x0011226F
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			return DUCE.ResourceHandle.Null;
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x00087B63 File Offset: 0x00086163
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x00113C6F File Offset: 0x0011226F
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			return DUCE.ResourceHandle.Null;
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000864F4 File Offset: 0x00084AF4
		int DUCE.IResource.GetChannelCount()
		{
			return 0;
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x000884F9 File Offset: 0x00086AF9
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return null;
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x00088FFD File Offset: 0x000875FD
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x00088FFD File Offset: 0x000875FD
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x00113C76 File Offset: 0x00112276
		internal DUCE.ResourceHandle GetAnimationResourceHandle(DependencyProperty dp, DUCE.Channel channel)
		{
			if (channel != null && base.IAnimatable_HasAnimatedProperties)
			{
				return IndependentAnimationStorage.GetResourceHandle(this, dp, channel);
			}
			return DUCE.ResourceHandle.Null;
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x00113C94 File Offset: 0x00112294
		internal WeakReference GetWeakReference()
		{
			object obj = Animatable.StoredWeakReferenceField.GetValue(this);
			if (obj == null)
			{
				obj = new WeakReference(this);
				Animatable.StoredWeakReferenceField.SetValue(this, (WeakReference)obj);
			}
			return (WeakReference)obj;
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x00113CCE File Offset: 0x001122CE
		internal bool IsBaseValueDefault(DependencyProperty dp)
		{
			return base.ReadLocalValue(dp) == DependencyProperty.UnsetValue;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x00113CE0 File Offset: 0x001122E0
		internal void RegisterForAsyncUpdateResource()
		{
			if (this != null && base.Dispatcher != null && base.Animatable_IsResourceInvalidationNecessary)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				if (!((DUCE.IResource)this).GetHandle(mediaContext.Channel).IsNull)
				{
					mediaContext.ResourcesUpdated += this.UpdateResource;
					base.Animatable_IsResourceInvalidationNecessary = false;
				}
			}
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x00113D3E File Offset: 0x0011233E
		internal virtual void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			base.Animatable_IsResourceInvalidationNecessary = true;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x00113D47 File Offset: 0x00112347
		internal void InternalWritePreamble()
		{
			base.WritePreamble();
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000864F4 File Offset: 0x00084AF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool ShouldSerializeStoredWeakReference(DependencyObject target)
		{
			return false;
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x00113D4F File Offset: 0x0011234F
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock)
		{
			this.ApplyAnimationClock(dp, clock, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x00090B0C File Offset: 0x0008F10C
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (clock != null && !AnimationStorage.IsAnimationValid(dp, clock.Timeline))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					clock.Timeline.GetType(),
					dp.Name,
					dp.PropertyType
				}), "clock");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.ApplyAnimationClock(this, dp, clock, handoffBehavior);
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x00113D5A File Offset: 0x0011235A
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation)
		{
			this.BeginAnimation(dp, animation, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x00090C00 File Offset: 0x0008F200
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (animation != null && !AnimationStorage.IsAnimationValid(dp, animation))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					animation.GetType(),
					dp.Name,
					dp.PropertyType
				}), "animation");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.BeginAnimation(this, dp, animation, handoffBehavior);
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x00090CDF File Offset: 0x0008F2DF
		public bool HasAnimatedProperties
		{
			get
			{
				base.VerifyAccess();
				return base.IAnimatable_HasAnimatedProperties;
			}
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x00090CF0 File Offset: 0x0008F2F0
		public object GetAnimationBaseValue(DependencyProperty dp)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			return base.GetValueEntry(base.LookupEntry(dp.GlobalIndex), dp, null, RequestFlags.AnimationBaseValue).Value;
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x00090D28 File Offset: 0x0008F328
		internal sealed override void EvaluateAnimatedValueCore(DependencyProperty dp, PropertyMetadata metadata, ref EffectiveValueEntry entry)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				AnimationStorage storage = AnimationStorage.GetStorage(this, dp);
				if (storage != null)
				{
					storage.EvaluateAnimatedValue(metadata, ref entry);
				}
			}
		}

		// Token: 0x04001CD6 RID: 7382
		private static readonly UncommonField<WeakReference> StoredWeakReferenceField = new UncommonField<WeakReference>();
	}
}
