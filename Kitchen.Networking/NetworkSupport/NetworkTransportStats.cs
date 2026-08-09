using System;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000024 RID: 36
	public class NetworkTransportStats
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00002E10 File Offset: 0x00001010
		public NetworkTransportStats()
		{
			this.LastUpdate = Time.realtimeSinceStartup;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002E70 File Offset: 0x00001070
		public void ReportPacket(int byte_count, bool is_up, int multiplicity = 1)
		{
			if (is_up)
			{
				this.BytesUp.Report((float)(byte_count * multiplicity));
				this.PacketsUp.Report((float)multiplicity);
				return;
			}
			this.BytesDown.Report((float)(byte_count * multiplicity));
			this.PacketsDown.Report((float)multiplicity);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002EAE File Offset: 0x000010AE
		public void ReportCompression(int bytes_raw, int bytes_compressed)
		{
			this.BytesRaw.Report((float)bytes_raw);
			this.BytesCompressed.Report((float)bytes_compressed);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002ECC File Offset: 0x000010CC
		public void Update()
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup - this.LastUpdate;
			this.BytesUp.Update(num);
			this.BytesDown.Update(num);
			this.PacketsUp.Update(num);
			this.PacketsDown.Update(num);
			this.BytesRaw.Update(num);
			this.BytesCompressed.Update(num);
			this.LastUpdate = realtimeSinceStartup;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002F38 File Offset: 0x00001138
		public string Summary
		{
			get
			{
				return string.Format("up {0}/{1}k, ", Math.Round((double)this.PacketsUp), Math.Round((double)(this.BytesUp / 1000f), 2)) + string.Format("down {0}/{1}k, ", Math.Round((double)this.PacketsDown), Math.Round((double)(this.BytesDown / 1000f), 2)) + string.Format("compress {0}%", Math.Round((double)((1f - this.BytesCompressed / this.BytesRaw) * 100f)));
			}
		}

		// Token: 0x04000064 RID: 100
		private readonly NetworkTransportStats.Statistic BytesUp = new NetworkTransportStats.Statistic();

		// Token: 0x04000065 RID: 101
		private readonly NetworkTransportStats.Statistic BytesDown = new NetworkTransportStats.Statistic();

		// Token: 0x04000066 RID: 102
		private readonly NetworkTransportStats.Statistic PacketsUp = new NetworkTransportStats.Statistic();

		// Token: 0x04000067 RID: 103
		private readonly NetworkTransportStats.Statistic PacketsDown = new NetworkTransportStats.Statistic();

		// Token: 0x04000068 RID: 104
		private readonly NetworkTransportStats.Statistic BytesRaw = new NetworkTransportStats.Statistic();

		// Token: 0x04000069 RID: 105
		private readonly NetworkTransportStats.Statistic BytesCompressed = new NetworkTransportStats.Statistic();

		// Token: 0x0400006A RID: 106
		private float LastUpdate;

		// Token: 0x02000025 RID: 37
		public class Statistic
		{
			// Token: 0x06000096 RID: 150 RVA: 0x00002FFC File Offset: 0x000011FC
			public void Report(float amount)
			{
				this.Counter += amount;
			}

			// Token: 0x06000097 RID: 151 RVA: 0x0000300C File Offset: 0x0000120C
			public void Update(float dt)
			{
				this.Value += 0.1f * (this.Counter / dt - this.Value);
				this.Counter = 0f;
			}

			// Token: 0x06000098 RID: 152 RVA: 0x0000303B File Offset: 0x0000123B
			public static implicit operator float(NetworkTransportStats.Statistic s)
			{
				return s.Value;
			}

			// Token: 0x0400006B RID: 107
			public float Value;

			// Token: 0x0400006C RID: 108
			public float Counter;
		}
	}
}
