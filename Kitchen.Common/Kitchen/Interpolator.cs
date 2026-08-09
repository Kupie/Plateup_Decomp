using System;
using Kitchen.NetworkSupport;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200053F RID: 1343
	public abstract class Interpolator<T>
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0004262D File Offset: 0x0004082D
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x00042635 File Offset: 0x00040835
		public RemoteTime LastUpdateRemote { get; protected set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0004263E File Offset: 0x0004083E
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x00042646 File Offset: 0x00040846
		public float LastUpdateLocal { get; protected set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0004264F File Offset: 0x0004084F
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x00042657 File Offset: 0x00040857
		public T Value { get; private set; }

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00042660 File Offset: 0x00040860
		public Interpolator(IValueInterpolator<T> value_interpolator)
		{
			this.ValueInterpolator = value_interpolator;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0004267A File Offset: 0x0004087A
		protected float TimeSinceLastLocal
		{
			get
			{
				return Time.time - this.LastUpdateLocal;
			}
		}

		// Token: 0x06000FEB RID: 4075
		public abstract T GetUpdate(T current);

		// Token: 0x06000FEC RID: 4076
		public abstract void Report(T value, RemoteTime time, bool force = false);

		// Token: 0x06000FED RID: 4077 RVA: 0x00042688 File Offset: 0x00040888
		protected void UpdateValue(T value, RemoteTime time)
		{
			this.Value = value;
			this.LastUpdateRemote = time;
			this.LastUpdateLocal = Time.time;
		}

		// Token: 0x04000D64 RID: 3428
		public IValueInterpolator<T> ValueInterpolator;

		// Token: 0x04000D65 RID: 3429
		public float MaxInterpolationTime = 1f;
	}
}
