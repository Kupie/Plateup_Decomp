using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000555 RID: 1365
	public class MessageQueue
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x000439D2 File Offset: 0x00041BD2
		public int Count
		{
			get
			{
				return this.Messages.Count;
			}
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x000439DF File Offset: 0x00041BDF
		public void Add(INetworkData message)
		{
			this.Messages.Add(message);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x000439ED File Offset: 0x00041BED
		public void Clear()
		{
			this.Messages.Clear();
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x000439FA File Offset: 0x00041BFA
		public void RemoveCount(int parts_sent)
		{
			this.Messages.RemoveRange(0, parts_sent);
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00043A09 File Offset: 0x00041C09
		public List<INetworkData> GetAllMessages()
		{
			return this.Messages;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00043A14 File Offset: 0x00041C14
		public List<INetworkData> RollUpMessages()
		{
			this.RolledUpMessages.Clear();
			this.UpToDateMessages.Clear();
			bool flag = false;
			foreach (INetworkData networkData in this.Messages)
			{
				MessageIdentifier messageIdentifier;
				IRollUp rollUp;
				INetworkData networkData2;
				if (!networkData.GetRollUp(out messageIdentifier, out rollUp))
				{
					this.UpToDateMessages.Add(networkData);
					if (flag)
					{
						Debug.LogWarning(" -> Not rolled up");
					}
				}
				else if (this.RolledUpMessages.TryGetValue(messageIdentifier, out networkData2))
				{
					IRollUpCombine rollUpCombine = rollUp as IRollUpCombine;
					if (rollUpCombine != null)
					{
						MessageIdentifier messageIdentifier2;
						IRollUp rollUp2;
						networkData2.GetRollUp(out messageIdentifier2, out rollUp2);
						if (!rollUpCombine.CombineWith(rollUp2))
						{
							this.UpToDateMessages.Add(networkData2);
							this.RolledUpMessages[messageIdentifier] = networkData;
							if (flag)
							{
								Debug.LogWarning(" -> Unable to roll up, sending previous and continuing");
							}
						}
						else
						{
							networkData.SetRollUp(rollUpCombine);
							this.RolledUpMessages[messageIdentifier] = networkData;
							if (flag)
							{
								Debug.LogWarning(" -> Rolled up successfully");
							}
						}
					}
					else
					{
						this.RolledUpMessages[messageIdentifier] = networkData;
						if (flag)
						{
							Debug.LogWarning(" -> Replacement roll up used");
						}
					}
				}
				else
				{
					this.RolledUpMessages[messageIdentifier] = networkData;
					if (flag)
					{
						Debug.LogWarning(" -> First of type");
					}
				}
			}
			foreach (KeyValuePair<MessageIdentifier, INetworkData> keyValuePair in this.RolledUpMessages)
			{
				this.UpToDateMessages.Add(keyValuePair.Value);
			}
			float unscaledTime = Time.unscaledTime;
			float num = (float)(this.Messages.Count - this.UpToDateMessages.Count);
			StatTracker.Main.Report<float, float>(StatType.NetworkFilteredPacketCount, unscaledTime, num);
			StatTracker.Main.Report<float, float>(StatType.NetworkFilteredPacketRatio, unscaledTime, num / (float)this.Messages.Count);
			return this.UpToDateMessages;
		}

		// Token: 0x04000DA4 RID: 3492
		private List<INetworkData> UpToDateMessages = new List<INetworkData>();

		// Token: 0x04000DA5 RID: 3493
		private List<INetworkData> Messages = new List<INetworkData>();

		// Token: 0x04000DA6 RID: 3494
		private Dictionary<MessageIdentifier, IRollUp> SeenIdentifiers = new Dictionary<MessageIdentifier, IRollUp>();

		// Token: 0x04000DA7 RID: 3495
		private Dictionary<MessageIdentifier, INetworkData> RolledUpMessages = new Dictionary<MessageIdentifier, INetworkData>();
	}
}
