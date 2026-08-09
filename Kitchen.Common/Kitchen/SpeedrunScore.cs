using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000463 RID: 1123
	[MessagePackObject(false)]
	[Serializable]
	public struct SpeedrunScore
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00037A08 File Offset: 0x00035C08
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00037A10 File Offset: 0x00035C10
		[Key(0)]
		public TimeSpan Duration { readonly get; private set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00037A1C File Offset: 0x00035C1C
		[IgnoreMember]
		public int Milliseconds
		{
			get
			{
				double totalMilliseconds = this.Duration.TotalMilliseconds;
				if (totalMilliseconds > 2147483647.0 || totalMilliseconds < -2147483648.0)
				{
					return int.MaxValue;
				}
				return (int)totalMilliseconds;
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00037A58 File Offset: 0x00035C58
		public static SpeedrunScore FromSeconds(float seconds)
		{
			return new SpeedrunScore(new TimeSpan((long)(seconds * 10000000f)));
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00037A6C File Offset: 0x00035C6C
		public static SpeedrunScore FromMilliseconds(int milliseconds)
		{
			return new SpeedrunScore(new TimeSpan((long)milliseconds * 10000L));
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00037A81 File Offset: 0x00035C81
		public SpeedrunScore(TimeSpan ts)
		{
			this.Duration = ts;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00037A8C File Offset: 0x00035C8C
		public override string ToString()
		{
			return string.Format("{0:00}:{1:00}:{2:00}", Math.Floor(this.Duration.TotalHours), this.Duration.Minutes, this.Duration.Seconds);
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00037AE4 File Offset: 0x00035CE4
		public string ToMonospacedString()
		{
			return string.Format("<mspace=0.8em>{0:00}</mspace>:<mspace=0.8em>{1:00}</mspace>:<mspace=0.8em>{2:00}</mspace>", Math.Floor(this.Duration.TotalHours), this.Duration.Minutes, this.Duration.Seconds);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00037B3C File Offset: 0x00035D3C
		public bool Equals(SpeedrunScore other)
		{
			return this.Duration.Equals(other.Duration);
		}
	}
}
