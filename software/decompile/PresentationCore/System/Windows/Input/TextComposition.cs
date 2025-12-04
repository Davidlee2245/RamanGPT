using System;
using System.ComponentModel;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200047D RID: 1149
	public class TextComposition : DispatcherObject
	{
		// Token: 0x0600304F RID: 12367 RVA: 0x0012CEBF File Offset: 0x0012B4BF
		public TextComposition(InputManager inputManager, IInputElement source, string resultText) : this(inputManager, source, resultText, TextCompositionAutoComplete.On)
		{
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x0012CECB File Offset: 0x0012B4CB
		public TextComposition(InputManager inputManager, IInputElement source, string resultText, TextCompositionAutoComplete autoComplete) : this(inputManager, source, resultText, autoComplete, InputManager.Current.PrimaryKeyboardDevice)
		{
			if (autoComplete != TextCompositionAutoComplete.Off && autoComplete != TextCompositionAutoComplete.On)
			{
				throw new InvalidEnumArgumentException("autoComplete", (int)autoComplete, typeof(TextCompositionAutoComplete));
			}
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x0012CF04 File Offset: 0x0012B504
		internal TextComposition(InputManager inputManager, IInputElement source, string resultText, TextCompositionAutoComplete autoComplete, InputDevice inputDevice)
		{
			this._inputManager = inputManager;
			this._inputDevice = inputDevice;
			if (resultText == null)
			{
				throw new ArgumentException(SR.Get("TextComposition_NullResultText"));
			}
			this._resultText = resultText;
			this._compositionText = "";
			this._systemText = "";
			this._systemCompositionText = "";
			this._controlText = "";
			this._autoComplete = autoComplete;
			this._stage = TextCompositionStage.None;
			this._source = source;
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x0012CF82 File Offset: 0x0012B582
		public virtual void Complete()
		{
			TextCompositionManager.CompleteComposition(this);
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x0012CF8B File Offset: 0x0012B58B
		// (set) Token: 0x06003054 RID: 12372 RVA: 0x0012CF93 File Offset: 0x0012B593
		[CLSCompliant(false)]
		public string Text
		{
			get
			{
				return this._resultText;
			}
			protected set
			{
				this._resultText = value;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x0012CF9C File Offset: 0x0012B59C
		// (set) Token: 0x06003056 RID: 12374 RVA: 0x0012CFA4 File Offset: 0x0012B5A4
		[CLSCompliant(false)]
		public string CompositionText
		{
			get
			{
				return this._compositionText;
			}
			protected set
			{
				this._compositionText = value;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x0012CFAD File Offset: 0x0012B5AD
		// (set) Token: 0x06003058 RID: 12376 RVA: 0x0012CFB5 File Offset: 0x0012B5B5
		[CLSCompliant(false)]
		public string SystemText
		{
			get
			{
				return this._systemText;
			}
			protected set
			{
				this._systemText = value;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x0012CFBE File Offset: 0x0012B5BE
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x0012CFC6 File Offset: 0x0012B5C6
		[CLSCompliant(false)]
		public string ControlText
		{
			get
			{
				return this._controlText;
			}
			protected set
			{
				this._controlText = value;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x0012CFCF File Offset: 0x0012B5CF
		// (set) Token: 0x0600305C RID: 12380 RVA: 0x0012CFD7 File Offset: 0x0012B5D7
		[CLSCompliant(false)]
		public string SystemCompositionText
		{
			get
			{
				return this._systemCompositionText;
			}
			protected set
			{
				this._systemCompositionText = value;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x0012CFE0 File Offset: 0x0012B5E0
		public TextCompositionAutoComplete AutoComplete
		{
			get
			{
				return this._autoComplete;
			}
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x0012CF93 File Offset: 0x0012B593
		internal void SetText(string resultText)
		{
			this._resultText = resultText;
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x0012CFA4 File Offset: 0x0012B5A4
		internal void SetCompositionText(string compositionText)
		{
			this._compositionText = compositionText;
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x0012CFE8 File Offset: 0x0012B5E8
		internal void MakeSystem()
		{
			this._systemText = this._resultText;
			this._systemCompositionText = this._compositionText;
			this._resultText = "";
			this._compositionText = "";
			this._controlText = "";
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x0012D023 File Offset: 0x0012B623
		internal void MakeControl()
		{
			this._controlText = this._resultText;
			this._resultText = "";
			this._systemText = "";
			this._compositionText = "";
			this._systemCompositionText = "";
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x0012D05D File Offset: 0x0012B65D
		internal void ClearTexts()
		{
			this._resultText = "";
			this._compositionText = "";
			this._systemText = "";
			this._systemCompositionText = "";
			this._controlText = "";
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x0012D096 File Offset: 0x0012B696
		internal IInputElement Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x0012D09E File Offset: 0x0012B69E
		internal InputDevice _InputDevice
		{
			get
			{
				return this._inputDevice;
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x0012D0A6 File Offset: 0x0012B6A6
		internal InputManager _InputManager
		{
			get
			{
				return this._inputManager;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x0012D0AE File Offset: 0x0012B6AE
		// (set) Token: 0x06003067 RID: 12391 RVA: 0x0012D0B6 File Offset: 0x0012B6B6
		internal TextCompositionStage Stage
		{
			get
			{
				return this._stage;
			}
			set
			{
				this._stage = value;
			}
		}

		// Token: 0x04001F70 RID: 8048
		private readonly InputManager _inputManager;

		// Token: 0x04001F71 RID: 8049
		private readonly InputDevice _inputDevice;

		// Token: 0x04001F72 RID: 8050
		private string _resultText;

		// Token: 0x04001F73 RID: 8051
		private string _compositionText;

		// Token: 0x04001F74 RID: 8052
		private string _systemText;

		// Token: 0x04001F75 RID: 8053
		private string _controlText;

		// Token: 0x04001F76 RID: 8054
		private string _systemCompositionText;

		// Token: 0x04001F77 RID: 8055
		private readonly TextCompositionAutoComplete _autoComplete;

		// Token: 0x04001F78 RID: 8056
		private TextCompositionStage _stage;

		// Token: 0x04001F79 RID: 8057
		private IInputElement _source;
	}
}
