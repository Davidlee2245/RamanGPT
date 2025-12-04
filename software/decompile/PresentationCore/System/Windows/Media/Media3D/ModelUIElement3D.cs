using System;
using System.Windows.Automation.Peers;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000718 RID: 1816
	[ContentProperty("Model")]
	public sealed class ModelUIElement3D : UIElement3D
	{
		// Token: 0x0600467D RID: 18045 RVA: 0x00173190 File Offset: 0x00171790
		private static void ModelPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ModelUIElement3D modelUIElement3D = (ModelUIElement3D)d;
			if (!e.IsASubPropertyChange)
			{
				modelUIElement3D.Visual3DModel = (Model3D)e.NewValue;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600467E RID: 18046 RVA: 0x001731BF File Offset: 0x001717BF
		// (set) Token: 0x0600467F RID: 18047 RVA: 0x001731D1 File Offset: 0x001717D1
		public Model3D Model
		{
			get
			{
				return (Model3D)base.GetValue(ModelUIElement3D.ModelProperty);
			}
			set
			{
				base.SetValue(ModelUIElement3D.ModelProperty, value);
			}
		}

		// Token: 0x06004680 RID: 18048 RVA: 0x0016F5F1 File Offset: 0x0016DBF1
		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new UIElement3DAutomationPeer(this);
		}

		// Token: 0x04002C31 RID: 11313
		public static readonly DependencyProperty ModelProperty = DependencyProperty.Register("Model", typeof(Model3D), typeof(ModelUIElement3D), new PropertyMetadata(new PropertyChangedCallback(ModelUIElement3D.ModelPropertyChanged)), (object <p0>) => MediaContext.CurrentMediaContext.WriteAccessEnabled);
	}
}
