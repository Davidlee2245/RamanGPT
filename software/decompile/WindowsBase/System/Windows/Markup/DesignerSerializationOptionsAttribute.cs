using System;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001AA RID: 426
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class DesignerSerializationOptionsAttribute : Attribute
	{
		// Token: 0x0600107D RID: 4221 RVA: 0x0005BF01 File Offset: 0x0005A501
		public DesignerSerializationOptionsAttribute(DesignerSerializationOptions designerSerializationOptions)
		{
			if (DesignerSerializationOptions.SerializeAsAttribute == designerSerializationOptions)
			{
				this._designerSerializationOptions = designerSerializationOptions;
				return;
			}
			throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
			{
				"DesignerSerializationOptions"
			}));
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0005BF32 File Offset: 0x0005A532
		public DesignerSerializationOptions DesignerSerializationOptions
		{
			get
			{
				return this._designerSerializationOptions;
			}
		}

		// Token: 0x040013B1 RID: 5041
		private DesignerSerializationOptions _designerSerializationOptions;
	}
}
