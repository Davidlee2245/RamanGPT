using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004F6 RID: 1270
	public class MouseActionConverter : TypeConverter
	{
		// Token: 0x060033F7 RID: 13303 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00137C20 File Offset: 0x00136220
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) && context != null && context.Instance != null && MouseActionConverter.IsDefinedMouseAction((MouseAction)context.Instance);
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x00137C54 File Offset: 0x00136254
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			if (source == null || !(source is string))
			{
				throw base.GetConvertFromException(source);
			}
			string text = ((string)source).Trim();
			text = text.ToUpper(CultureInfo.InvariantCulture);
			if (text == string.Empty)
			{
				return MouseAction.None;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			MouseAction mouseAction;
			if (num <= 1645369192U)
			{
				if (num != 992238400U)
				{
					if (num != 1060535247U)
					{
						if (num == 1645369192U)
						{
							if (text == "LEFTCLICK")
							{
								mouseAction = MouseAction.LeftClick;
								goto IL_13F;
							}
						}
					}
					else if (text == "RIGHTCLICK")
					{
						mouseAction = MouseAction.RightClick;
						goto IL_13F;
					}
				}
				else if (text == "RIGHTDOUBLECLICK")
				{
					mouseAction = MouseAction.RightDoubleClick;
					goto IL_13F;
				}
			}
			else if (num <= 2489465264U)
			{
				if (num != 2077277671U)
				{
					if (num == 2489465264U)
					{
						if (text == "MIDDLECLICK")
						{
							mouseAction = MouseAction.MiddleClick;
							goto IL_13F;
						}
					}
				}
				else if (text == "LEFTDOUBLECLICK")
				{
					mouseAction = MouseAction.LeftDoubleClick;
					goto IL_13F;
				}
			}
			else if (num != 3445007316U)
			{
				if (num == 3554986863U)
				{
					if (text == "MIDDLEDOUBLECLICK")
					{
						mouseAction = MouseAction.MiddleDoubleClick;
						goto IL_13F;
					}
				}
			}
			else if (text == "WHEELCLICK")
			{
				mouseAction = MouseAction.WheelClick;
				goto IL_13F;
			}
			throw new NotSupportedException(SR.Get("Unsupported_MouseAction", new object[]
			{
				text
			}));
			IL_13F:
			return mouseAction;
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x00137DB0 File Offset: 0x001363B0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null)
			{
				MouseAction mouseAction = (MouseAction)value;
				if (MouseActionConverter.IsDefinedMouseAction(mouseAction))
				{
					string text = null;
					switch (mouseAction)
					{
					case MouseAction.None:
						text = string.Empty;
						break;
					case MouseAction.LeftClick:
						text = "LeftClick";
						break;
					case MouseAction.RightClick:
						text = "RightClick";
						break;
					case MouseAction.MiddleClick:
						text = "MiddleClick";
						break;
					case MouseAction.WheelClick:
						text = "WheelClick";
						break;
					case MouseAction.LeftDoubleClick:
						text = "LeftDoubleClick";
						break;
					case MouseAction.RightDoubleClick:
						text = "RightDoubleClick";
						break;
					case MouseAction.MiddleDoubleClick:
						text = "MiddleDoubleClick";
						break;
					}
					if (text != null)
					{
						return text;
					}
				}
				throw new InvalidEnumArgumentException("value", (int)mouseAction, typeof(MouseAction));
			}
			throw base.GetConvertToException(value, destinationType);
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00137E89 File Offset: 0x00136489
		internal static bool IsDefinedMouseAction(MouseAction mouseAction)
		{
			return mouseAction >= MouseAction.None && mouseAction <= MouseAction.MiddleDoubleClick;
		}
	}
}
