using System;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000157 RID: 343
	[TypeConverter(typeof(ExpressionConverter))]
	public class Expression
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x0004F7D8 File Offset: 0x0004DDD8
		internal Expression() : this(ExpressionMode.None)
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0004F7E4 File Offset: 0x0004DDE4
		internal Expression(ExpressionMode mode)
		{
			this._flags = Expression.InternalFlags.None;
			switch (mode)
			{
			case ExpressionMode.None:
				return;
			case ExpressionMode.NonSharable:
				this._flags |= Expression.InternalFlags.NonShareable;
				return;
			case ExpressionMode.ForwardsInvalidations:
				this._flags |= Expression.InternalFlags.ForwardsInvalidations;
				this._flags |= Expression.InternalFlags.NonShareable;
				return;
			case ExpressionMode.SupportsUnboundSources:
				this._flags |= Expression.InternalFlags.ForwardsInvalidations;
				this._flags |= Expression.InternalFlags.NonShareable;
				this._flags |= Expression.InternalFlags.SupportsUnboundSources;
				return;
			default:
				throw new ArgumentException(SR.Get("UnknownExpressionMode"));
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0004A70E File Offset: 0x00048D0E
		[FriendAccessAllowed]
		internal virtual Expression Copy(DependencyObject targetObject, DependencyProperty targetDP)
		{
			return this;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0004C95B File Offset: 0x0004AF5B
		internal virtual DependencySource[] GetSources()
		{
			return null;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0004F87D File Offset: 0x0004DE7D
		internal virtual object GetValue(DependencyObject d, DependencyProperty dp)
		{
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000312DA File Offset: 0x0002F8DA
		internal virtual bool SetValue(DependencyObject d, DependencyProperty dp, object value)
		{
			return false;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void OnAttach(DependencyObject d, DependencyProperty dp)
		{
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void OnDetach(DependencyObject d, DependencyProperty dp)
		{
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void OnPropertyInvalidation(DependencyObject d, DependencyPropertyChangedEventArgs args)
		{
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0004F884 File Offset: 0x0004DE84
		internal void ChangeSources(DependencyObject d, DependencyProperty dp, DependencySource[] newSources)
		{
			if (d == null && !this.ForwardsInvalidations)
			{
				throw new ArgumentNullException("d");
			}
			if (dp == null && !this.ForwardsInvalidations)
			{
				throw new ArgumentNullException("dp");
			}
			if (this.Shareable)
			{
				throw new InvalidOperationException(SR.Get("ShareableExpressionsCannotChangeSources"));
			}
			DependencyObject.ValidateSources(d, newSources, this);
			if (this.ForwardsInvalidations)
			{
				DependencyObject.ChangeExpressionSources(this, null, null, newSources);
				return;
			}
			DependencyObject.ChangeExpressionSources(this, d, dp, newSources);
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0004F8F8 File Offset: 0x0004DEF8
		internal bool Attachable
		{
			get
			{
				return this.Shareable || !this.HasBeenAttached;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0004F90D File Offset: 0x0004DF0D
		internal bool Shareable
		{
			get
			{
				return (this._flags & Expression.InternalFlags.NonShareable) == Expression.InternalFlags.None;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0004F91A File Offset: 0x0004DF1A
		internal bool ForwardsInvalidations
		{
			get
			{
				return (this._flags & Expression.InternalFlags.ForwardsInvalidations) > Expression.InternalFlags.None;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0004F927 File Offset: 0x0004DF27
		internal bool SupportsUnboundSources
		{
			get
			{
				return (this._flags & Expression.InternalFlags.SupportsUnboundSources) > Expression.InternalFlags.None;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0004F934 File Offset: 0x0004DF34
		internal bool HasBeenAttached
		{
			get
			{
				return (this._flags & Expression.InternalFlags.Attached) > Expression.InternalFlags.None;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0004F941 File Offset: 0x0004DF41
		internal bool HasBeenDetached
		{
			get
			{
				return (this._flags & Expression.InternalFlags.Detached) > Expression.InternalFlags.None;
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0004F94F File Offset: 0x0004DF4F
		internal void MarkAttached()
		{
			this._flags |= Expression.InternalFlags.Attached;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0004F95F File Offset: 0x0004DF5F
		internal void MarkDetached()
		{
			this._flags |= Expression.InternalFlags.Detached;
		}

		// Token: 0x040011E0 RID: 4576
		[FriendAccessAllowed]
		internal static readonly object NoValue = new object();

		// Token: 0x040011E1 RID: 4577
		private Expression.InternalFlags _flags;

		// Token: 0x02000318 RID: 792
		[Flags]
		private enum InternalFlags
		{
			// Token: 0x04001A1A RID: 6682
			None = 0,
			// Token: 0x04001A1B RID: 6683
			NonShareable = 1,
			// Token: 0x04001A1C RID: 6684
			ForwardsInvalidations = 2,
			// Token: 0x04001A1D RID: 6685
			SupportsUnboundSources = 4,
			// Token: 0x04001A1E RID: 6686
			Attached = 8,
			// Token: 0x04001A1F RID: 6687
			Detached = 16
		}
	}
}
