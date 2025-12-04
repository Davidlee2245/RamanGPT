using System;
using System.ComponentModel;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x020004EC RID: 1260
	public class InputBinding : Freezable, ICommandSource
	{
		// Token: 0x060033A4 RID: 13220 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected InputBinding()
		{
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x00136C53 File Offset: 0x00135253
		public InputBinding(ICommand command, InputGesture gesture)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (gesture == null)
			{
				throw new ArgumentNullException("gesture");
			}
			this.Command = command;
			this._gesture = gesture;
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060033A6 RID: 13222 RVA: 0x00136C85 File Offset: 0x00135285
		// (set) Token: 0x060033A7 RID: 13223 RVA: 0x00136C97 File Offset: 0x00135297
		[Localizability(LocalizationCategory.NeverLocalize)]
		[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
		public ICommand Command
		{
			get
			{
				return (ICommand)base.GetValue(InputBinding.CommandProperty);
			}
			set
			{
				base.SetValue(InputBinding.CommandProperty, value);
			}
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x00087B63 File Offset: 0x00086163
		private static void OnCommandPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060033A9 RID: 13225 RVA: 0x00136CA5 File Offset: 0x001352A5
		// (set) Token: 0x060033AA RID: 13226 RVA: 0x00136CB2 File Offset: 0x001352B2
		public object CommandParameter
		{
			get
			{
				return base.GetValue(InputBinding.CommandParameterProperty);
			}
			set
			{
				base.SetValue(InputBinding.CommandParameterProperty, value);
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x00136CC0 File Offset: 0x001352C0
		// (set) Token: 0x060033AC RID: 13228 RVA: 0x00136CD2 File Offset: 0x001352D2
		public IInputElement CommandTarget
		{
			get
			{
				return (IInputElement)base.GetValue(InputBinding.CommandTargetProperty);
			}
			set
			{
				base.SetValue(InputBinding.CommandTargetProperty, value);
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060033AD RID: 13229 RVA: 0x00136CE0 File Offset: 0x001352E0
		// (set) Token: 0x060033AE RID: 13230 RVA: 0x00136CF0 File Offset: 0x001352F0
		public virtual InputGesture Gesture
		{
			get
			{
				base.ReadPreamble();
				return this._gesture;
			}
			set
			{
				base.WritePreamble();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				object dataLock = InputBinding._dataLock;
				lock (dataLock)
				{
					this._gesture = value;
				}
				base.WritePostscript();
			}
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x00136D4C File Offset: 0x0013534C
		protected override Freezable CreateInstanceCore()
		{
			return new InputBinding();
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x00136D53 File Offset: 0x00135353
		protected override void CloneCore(Freezable sourceFreezable)
		{
			base.CloneCore(sourceFreezable);
			this._gesture = ((InputBinding)sourceFreezable).Gesture;
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x00136D6D File Offset: 0x0013536D
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			base.CloneCurrentValueCore(sourceFreezable);
			this._gesture = ((InputBinding)sourceFreezable).Gesture;
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x00136D87 File Offset: 0x00135387
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetAsFrozenCore(sourceFreezable);
			this._gesture = ((InputBinding)sourceFreezable).Gesture;
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x00136DA1 File Offset: 0x001353A1
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this._gesture = ((InputBinding)sourceFreezable).Gesture;
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x00136DBB File Offset: 0x001353BB
		internal override DependencyObject InheritanceContext
		{
			get
			{
				return this._inheritanceContext;
			}
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x00136DC3 File Offset: 0x001353C3
		internal override void AddInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			InheritanceContextHelper.AddInheritanceContext(context, this, ref this._hasMultipleInheritanceContexts, ref this._inheritanceContext);
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x00136DD8 File Offset: 0x001353D8
		internal override void RemoveInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			InheritanceContextHelper.RemoveInheritanceContext(context, this, ref this._hasMultipleInheritanceContexts, ref this._inheritanceContext);
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060033B7 RID: 13239 RVA: 0x00136DED File Offset: 0x001353ED
		internal override bool HasMultipleInheritanceContexts
		{
			get
			{
				return this._hasMultipleInheritanceContexts;
			}
		}

		// Token: 0x04002171 RID: 8561
		public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(InputBinding), new UIPropertyMetadata(null, new PropertyChangedCallback(InputBinding.OnCommandPropertyChanged)));

		// Token: 0x04002172 RID: 8562
		public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(InputBinding));

		// Token: 0x04002173 RID: 8563
		public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(InputBinding));

		// Token: 0x04002174 RID: 8564
		private InputGesture _gesture;

		// Token: 0x04002175 RID: 8565
		internal static object _dataLock = new object();

		// Token: 0x04002176 RID: 8566
		private DependencyObject _inheritanceContext;

		// Token: 0x04002177 RID: 8567
		private bool _hasMultipleInheritanceContexts;
	}
}
