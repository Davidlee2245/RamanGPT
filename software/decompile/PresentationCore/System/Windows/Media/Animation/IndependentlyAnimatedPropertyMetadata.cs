using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020005DA RID: 1498
	internal class IndependentlyAnimatedPropertyMetadata : UIPropertyMetadata
	{
		// Token: 0x06003C35 RID: 15413 RVA: 0x001555B6 File Offset: 0x00153BB6
		internal IndependentlyAnimatedPropertyMetadata(object defaultValue) : base(defaultValue)
		{
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x001555BF File Offset: 0x00153BBF
		internal IndependentlyAnimatedPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback) : base(defaultValue, propertyChangedCallback, coerceValueCallback)
		{
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x001555CA File Offset: 0x00153BCA
		internal override PropertyMetadata CreateInstance()
		{
			return new IndependentlyAnimatedPropertyMetadata(base.DefaultValue);
		}
	}
}
