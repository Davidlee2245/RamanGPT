using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000167 RID: 359
	internal sealed class TextViewRoleSet : ITextViewRoleSet, IEnumerable<string>, IEnumerable
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00037148 File Offset: 0x00035348
		public TextViewRoleSet(IEnumerable<string> textViewRoles)
		{
			if (textViewRoles == null)
			{
				throw new ArgumentNullException("textViewRoles");
			}
			this.roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string s in textViewRoles)
			{
				if (s == null)
				{
					throw new ArgumentNullException("textViewRoles");
				}
				this.roles.Add(s.ToUpperInvariant());
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000371D0 File Offset: 0x000353D0
		private TextViewRoleSet(HashSet<string> roles)
		{
			this.roles = roles;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x000371DF File Offset: 0x000353DF
		public bool Contains(string textViewRole)
		{
			if (textViewRole == null)
			{
				throw new ArgumentNullException("textViewRole");
			}
			return this.roles.Contains(textViewRole);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x000371FC File Offset: 0x000353FC
		public bool ContainsAll(IEnumerable<string> textViewRoles)
		{
			if (textViewRoles == null)
			{
				throw new ArgumentNullException("textViewRoles");
			}
			foreach (string s in textViewRoles)
			{
				if (!this.roles.Contains(s))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00037260 File Offset: 0x00035460
		public bool ContainsAny(IEnumerable<string> textViewRoles)
		{
			if (textViewRoles == null)
			{
				throw new ArgumentNullException("textViewRoles");
			}
			foreach (string s in textViewRoles)
			{
				if (this.roles.Contains(s))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x000372C4 File Offset: 0x000354C4
		public ITextViewRoleSet UnionWith(ITextViewRoleSet roleSet)
		{
			if (roleSet == null)
			{
				throw new ArgumentNullException("roleSet");
			}
			if (this == roleSet)
			{
				return this;
			}
			return new TextViewRoleSet(new HashSet<string>(this.roles, StringComparer.OrdinalIgnoreCase));
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x000372EF File Offset: 0x000354EF
		public IEnumerator<string> GetEnumerator()
		{
			return this.roles.GetEnumerator();
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00037301 File Offset: 0x00035501
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00037309 File Offset: 0x00035509
		public override string ToString()
		{
			return string.Join(",", this.roles);
		}

		// Token: 0x0400041F RID: 1055
		private readonly HashSet<string> roles;
	}
}
