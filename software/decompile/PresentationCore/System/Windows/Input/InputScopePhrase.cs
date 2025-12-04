using System;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004B1 RID: 1201
	[ContentProperty("Name")]
	public class InputScopePhrase : IAddChild
	{
		// Token: 0x06003199 RID: 12697 RVA: 0x00084533 File Offset: 0x00082B33
		public InputScopePhrase()
		{
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x001311C1 File Offset: 0x0012F7C1
		public InputScopePhrase(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this._phraseName = name;
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x00088FFD File Offset: 0x000875FD
		public void AddChild(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x001311DE File Offset: 0x0012F7DE
		public void AddText(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this._phraseName = name;
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600319D RID: 12701 RVA: 0x001311F5 File Offset: 0x0012F7F5
		// (set) Token: 0x0600319E RID: 12702 RVA: 0x001311FD File Offset: 0x0012F7FD
		public string Name
		{
			get
			{
				return this._phraseName;
			}
			set
			{
				this._phraseName = value;
			}
		}

		// Token: 0x04002022 RID: 8226
		private string _phraseName;
	}
}
