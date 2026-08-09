using System;

namespace Kitchen.Modules
{
	// Token: 0x020005E3 RID: 1507
	public interface IInput<T>
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600120B RID: 4619
		// (remove) Token: 0x0600120C RID: 4620
		event Action<T> OnOptionHighlighted;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600120D RID: 4621
		// (remove) Token: 0x0600120E RID: 4622
		event Action<T> OnOptionChosen;

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600120F RID: 4623
		// (set) Token: 0x06001210 RID: 4624
		T Value { get; set; }
	}
}
