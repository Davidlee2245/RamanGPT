using System;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020001E2 RID: 482
	public class UIPropertyMetadata : PropertyMetadata
	{
		// Token: 0x0600179F RID: 6047 RVA: 0x000CA0D8 File Offset: 0x000C86D8
		public UIPropertyMetadata()
		{
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x000CA0E0 File Offset: 0x000C86E0
		public UIPropertyMetadata(object defaultValue) : base(defaultValue)
		{
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000CA0E9 File Offset: 0x000C86E9
		public UIPropertyMetadata(PropertyChangedCallback propertyChangedCallback) : base(propertyChangedCallback)
		{
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x000CA0F2 File Offset: 0x000C86F2
		public UIPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback) : base(defaultValue, propertyChangedCallback)
		{
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000CA0FC File Offset: 0x000C86FC
		public UIPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback) : base(defaultValue, propertyChangedCallback, coerceValueCallback)
		{
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000CA107 File Offset: 0x000C8707
		public UIPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback, bool isAnimationProhibited) : base(defaultValue, propertyChangedCallback, coerceValueCallback)
		{
			base.WriteFlag(PropertyMetadata.MetadataFlags.UI_IsAnimationProhibitedID, isAnimationProhibited);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000CA11C File Offset: 0x000C871C
		internal override PropertyMetadata CreateInstance()
		{
			return new UIPropertyMetadata();
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x000CA123 File Offset: 0x000C8723
		// (set) Token: 0x060017A7 RID: 6055 RVA: 0x000CA12D File Offset: 0x000C872D
		public bool IsAnimationProhibited
		{
			get
			{
				return base.ReadFlag(PropertyMetadata.MetadataFlags.UI_IsAnimationProhibitedID);
			}
			set
			{
				if (base.Sealed)
				{
					throw new InvalidOperationException(SR.Get("TypeMetadataCannotChangeAfterUse"));
				}
				base.WriteFlag(PropertyMetadata.MetadataFlags.UI_IsAnimationProhibitedID, value);
			}
		}
	}
}
