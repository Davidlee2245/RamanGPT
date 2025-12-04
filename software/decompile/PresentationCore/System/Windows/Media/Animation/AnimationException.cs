using System;
using System.Runtime.Serialization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000753 RID: 1875
	[Serializable]
	public sealed class AnimationException : SystemException
	{
		// Token: 0x06004879 RID: 18553 RVA: 0x001787BE File Offset: 0x00176DBE
		internal AnimationException(AnimationClock clock, DependencyProperty property, IAnimatable target, string message, Exception innerException) : base(message, innerException)
		{
			this._clock = clock;
			this._property = property;
			this._targetElement = target;
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x0008696D File Offset: 0x00084F6D
		private AnimationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x0600487B RID: 18555 RVA: 0x001787DF File Offset: 0x00176DDF
		public AnimationClock Clock
		{
			get
			{
				return this._clock;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x0600487C RID: 18556 RVA: 0x001787E7 File Offset: 0x00176DE7
		public DependencyProperty Property
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x0600487D RID: 18557 RVA: 0x001787EF File Offset: 0x00176DEF
		public IAnimatable Target
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04002D2E RID: 11566
		[NonSerialized]
		private AnimationClock _clock;

		// Token: 0x04002D2F RID: 11567
		[NonSerialized]
		private DependencyProperty _property;

		// Token: 0x04002D30 RID: 11568
		[NonSerialized]
		private IAnimatable _targetElement;
	}
}
