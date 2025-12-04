using System;
using MS.Internal.KnownBoxes;

namespace System.Windows.Automation
{
	// Token: 0x02000577 RID: 1399
	public static class AutomationProperties
	{
		// Token: 0x06003856 RID: 14422 RVA: 0x0014A1E7 File Offset: 0x001487E7
		public static void SetAutomationId(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.AutomationIdProperty, value);
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x0014A203 File Offset: 0x00148803
		public static string GetAutomationId(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.AutomationIdProperty);
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x0014A223 File Offset: 0x00148823
		public static void SetName(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.NameProperty, value);
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x0014A23F File Offset: 0x0014883F
		public static string GetName(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.NameProperty);
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x0014A25F File Offset: 0x0014885F
		public static void SetHelpText(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.HelpTextProperty, value);
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x0014A27B File Offset: 0x0014887B
		public static string GetHelpText(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.HelpTextProperty);
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x0014A29B File Offset: 0x0014889B
		public static void SetAcceleratorKey(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.AcceleratorKeyProperty, value);
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x0014A2B7 File Offset: 0x001488B7
		public static string GetAcceleratorKey(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.AcceleratorKeyProperty);
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x0014A2D7 File Offset: 0x001488D7
		public static void SetAccessKey(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.AccessKeyProperty, value);
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x0014A2F3 File Offset: 0x001488F3
		public static string GetAccessKey(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.AccessKeyProperty);
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x0014A313 File Offset: 0x00148913
		public static void SetItemStatus(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.ItemStatusProperty, value);
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x0014A32F File Offset: 0x0014892F
		public static string GetItemStatus(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.ItemStatusProperty);
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x0014A34F File Offset: 0x0014894F
		public static void SetItemType(DependencyObject element, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.ItemTypeProperty, value);
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x0014A36B File Offset: 0x0014896B
		public static string GetItemType(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (string)element.GetValue(AutomationProperties.ItemTypeProperty);
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x0014A38B File Offset: 0x0014898B
		public static void SetIsColumnHeader(DependencyObject element, bool value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.IsColumnHeaderProperty, value);
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x0014A3A7 File Offset: 0x001489A7
		public static bool GetIsColumnHeader(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (bool)element.GetValue(AutomationProperties.IsColumnHeaderProperty);
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x0014A3C7 File Offset: 0x001489C7
		public static void SetIsRowHeader(DependencyObject element, bool value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.IsRowHeaderProperty, value);
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x0014A3E3 File Offset: 0x001489E3
		public static bool GetIsRowHeader(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (bool)element.GetValue(AutomationProperties.IsRowHeaderProperty);
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x0014A403 File Offset: 0x00148A03
		public static void SetIsRequiredForForm(DependencyObject element, bool value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.IsRequiredForFormProperty, value);
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x0014A41F File Offset: 0x00148A1F
		public static bool GetIsRequiredForForm(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (bool)element.GetValue(AutomationProperties.IsRequiredForFormProperty);
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x0014A43F File Offset: 0x00148A3F
		public static void SetLabeledBy(DependencyObject element, UIElement value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.LabeledByProperty, value);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x0014A45B File Offset: 0x00148A5B
		public static UIElement GetLabeledBy(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (UIElement)element.GetValue(AutomationProperties.LabeledByProperty);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x0014A47B File Offset: 0x00148A7B
		public static void SetIsOffscreenBehavior(DependencyObject element, IsOffscreenBehavior value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.IsOffscreenBehaviorProperty, value);
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x0014A49C File Offset: 0x00148A9C
		public static IsOffscreenBehavior GetIsOffscreenBehavior(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (IsOffscreenBehavior)element.GetValue(AutomationProperties.IsOffscreenBehaviorProperty);
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x0014A4BC File Offset: 0x00148ABC
		public static void SetLiveSetting(DependencyObject element, AutomationLiveSetting value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.LiveSettingProperty, value);
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x0014A4DD File Offset: 0x00148ADD
		public static AutomationLiveSetting GetLiveSetting(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (AutomationLiveSetting)element.GetValue(AutomationProperties.LiveSettingProperty);
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x0014A4FD File Offset: 0x00148AFD
		public static void SetPositionInSet(DependencyObject element, int value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.PositionInSetProperty, value);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x0014A51E File Offset: 0x00148B1E
		public static int GetPositionInSet(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (int)element.GetValue(AutomationProperties.PositionInSetProperty);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x0014A53E File Offset: 0x00148B3E
		public static void SetSizeOfSet(DependencyObject element, int value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(AutomationProperties.SizeOfSetProperty, value);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x0014A55F File Offset: 0x00148B5F
		public static int GetSizeOfSet(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (int)element.GetValue(AutomationProperties.SizeOfSetProperty);
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x0014A57F File Offset: 0x00148B7F
		private static bool IsNotNull(object value)
		{
			return value != null;
		}

		// Token: 0x0400246B RID: 9323
		public static readonly DependencyProperty AutomationIdProperty = DependencyProperty.RegisterAttached("AutomationId", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x0400246C RID: 9324
		public static readonly DependencyProperty NameProperty = DependencyProperty.RegisterAttached("Name", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x0400246D RID: 9325
		public static readonly DependencyProperty HelpTextProperty = DependencyProperty.RegisterAttached("HelpText", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x0400246E RID: 9326
		public static readonly DependencyProperty AcceleratorKeyProperty = DependencyProperty.RegisterAttached("AcceleratorKey", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x0400246F RID: 9327
		public static readonly DependencyProperty AccessKeyProperty = DependencyProperty.RegisterAttached("AccessKey", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x04002470 RID: 9328
		public static readonly DependencyProperty ItemStatusProperty = DependencyProperty.RegisterAttached("ItemStatus", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x04002471 RID: 9329
		public static readonly DependencyProperty ItemTypeProperty = DependencyProperty.RegisterAttached("ItemType", typeof(string), typeof(AutomationProperties), new UIPropertyMetadata(string.Empty), new ValidateValueCallback(AutomationProperties.IsNotNull));

		// Token: 0x04002472 RID: 9330
		public static readonly DependencyProperty IsColumnHeaderProperty = DependencyProperty.RegisterAttached("IsColumnHeader", typeof(bool), typeof(AutomationProperties), new UIPropertyMetadata(BooleanBoxes.FalseBox));

		// Token: 0x04002473 RID: 9331
		public static readonly DependencyProperty IsRowHeaderProperty = DependencyProperty.RegisterAttached("IsRowHeader", typeof(bool), typeof(AutomationProperties), new UIPropertyMetadata(BooleanBoxes.FalseBox));

		// Token: 0x04002474 RID: 9332
		public static readonly DependencyProperty IsRequiredForFormProperty = DependencyProperty.RegisterAttached("IsRequiredForForm", typeof(bool), typeof(AutomationProperties), new UIPropertyMetadata(BooleanBoxes.FalseBox));

		// Token: 0x04002475 RID: 9333
		public static readonly DependencyProperty LabeledByProperty = DependencyProperty.RegisterAttached("LabeledBy", typeof(UIElement), typeof(AutomationProperties), new UIPropertyMetadata(null));

		// Token: 0x04002476 RID: 9334
		public static readonly DependencyProperty IsOffscreenBehaviorProperty = DependencyProperty.RegisterAttached("IsOffscreenBehavior", typeof(IsOffscreenBehavior), typeof(AutomationProperties), new UIPropertyMetadata(IsOffscreenBehavior.Default));

		// Token: 0x04002477 RID: 9335
		public static readonly DependencyProperty LiveSettingProperty = DependencyProperty.RegisterAttached("LiveSetting", typeof(AutomationLiveSetting), typeof(AutomationProperties), new UIPropertyMetadata(AutomationLiveSetting.Off));

		// Token: 0x04002478 RID: 9336
		public static readonly DependencyProperty PositionInSetProperty = DependencyProperty.RegisterAttached("PositionInSet", typeof(int), typeof(AutomationProperties), new UIPropertyMetadata(-1));

		// Token: 0x04002479 RID: 9337
		public static readonly DependencyProperty SizeOfSetProperty = DependencyProperty.RegisterAttached("SizeOfSet", typeof(int), typeof(AutomationProperties), new UIPropertyMetadata(-1));

		// Token: 0x0400247A RID: 9338
		internal const int AutomationPositionInSetDefault = -1;

		// Token: 0x0400247B RID: 9339
		internal const int AutomationSizeOfSetDefault = -1;
	}
}
