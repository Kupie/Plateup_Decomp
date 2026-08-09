using System;

namespace Kitchen
{
	// Token: 0x0200053B RID: 1339
	public interface IValueInterpolator<T>
	{
		// Token: 0x06000FDB RID: 4059
		T Lerp(T t1, T t2, float f);

		// Token: 0x06000FDC RID: 4060
		float Distance(T t1, T t2);
	}
}
