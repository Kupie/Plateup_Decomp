using System;

namespace Kitchen.Layouts
{
	// Token: 0x0200000A RID: 10
	public class LayoutFailureException : Exception
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002DD7 File Offset: 0x00000FD7
		public LayoutFailureException()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002DDF File Offset: 0x00000FDF
		public LayoutFailureException(string message)
			: base(message)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public LayoutFailureException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
