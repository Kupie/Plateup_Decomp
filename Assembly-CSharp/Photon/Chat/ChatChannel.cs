using System;
using System.Collections.Generic;
using System.Text;

namespace Photon.Chat
{
	// Token: 0x0200000B RID: 11
	public class ChatChannel
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000028EC File Offset: 0x00000AEC
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000028F4 File Offset: 0x00000AF4
		public bool IsPrivate { get; protected internal set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000028FD File Offset: 0x00000AFD
		public int MessageCount
		{
			get
			{
				return this.Messages.Count;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000290A File Offset: 0x00000B0A
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002912 File Offset: 0x00000B12
		public int LastMsgId { get; protected set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000291B File Offset: 0x00000B1B
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002923 File Offset: 0x00000B23
		public bool PublishSubscribers { get; protected set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000292C File Offset: 0x00000B2C
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002934 File Offset: 0x00000B34
		public int MaxSubscribers { get; protected set; }

		// Token: 0x06000028 RID: 40 RVA: 0x0000293D File Offset: 0x00000B3D
		public ChatChannel(string name)
		{
			this.Name = name;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000296D File Offset: 0x00000B6D
		public void Add(string sender, object message, int msgId)
		{
			this.Senders.Add(sender);
			this.Messages.Add(message);
			this.LastMsgId = msgId;
			this.TruncateMessages();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002994 File Offset: 0x00000B94
		public void Add(string[] senders, object[] messages, int lastMsgId)
		{
			this.Senders.AddRange(senders);
			this.Messages.AddRange(messages);
			this.LastMsgId = lastMsgId;
			this.TruncateMessages();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000029BC File Offset: 0x00000BBC
		public void TruncateMessages()
		{
			if (this.MessageLimit <= 0 || this.Messages.Count <= this.MessageLimit)
			{
				return;
			}
			int num = this.Messages.Count - this.MessageLimit;
			this.Senders.RemoveRange(0, num);
			this.Messages.RemoveRange(0, num);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A13 File Offset: 0x00000C13
		public void ClearMessages()
		{
			this.Senders.Clear();
			this.Messages.Clear();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002A2C File Offset: 0x00000C2C
		public string ToStringMessages()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Messages.Count; i++)
			{
				stringBuilder.AppendLine(string.Format("{0}: {1}", this.Senders[i], this.Messages[i]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002A84 File Offset: 0x00000C84
		internal void ReadChannelProperties(Dictionary<object, object> newProperties)
		{
			if (newProperties != null && newProperties.Count > 0)
			{
				if (this.properties == null)
				{
					this.properties = new Dictionary<object, object>(newProperties.Count);
				}
				foreach (KeyValuePair<object, object> keyValuePair in newProperties)
				{
					if (keyValuePair.Value == null)
					{
						this.properties.Remove(keyValuePair.Key);
					}
					else
					{
						this.properties[keyValuePair.Key] = keyValuePair.Value;
					}
				}
				object obj;
				if (this.properties.TryGetValue(254, out obj))
				{
					this.PublishSubscribers = (bool)obj;
				}
				if (this.properties.TryGetValue(255, out obj))
				{
					this.MaxSubscribers = (int)obj;
				}
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B78 File Offset: 0x00000D78
		internal bool AddSubscribers(string[] users)
		{
			if (users == null)
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < users.Length; i++)
			{
				if (!this.Subscribers.Add(users[i]))
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002BAD File Offset: 0x00000DAD
		internal bool AddSubscriber(string userId)
		{
			return this.Subscribers.Add(userId);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002BBB File Offset: 0x00000DBB
		internal bool RemoveSubscriber(string userId)
		{
			if (this.usersProperties != null)
			{
				this.usersProperties.Remove(userId);
			}
			return this.Subscribers.Remove(userId);
		}

		// Token: 0x0400001D RID: 29
		public readonly string Name;

		// Token: 0x0400001E RID: 30
		public readonly List<string> Senders = new List<string>();

		// Token: 0x0400001F RID: 31
		public readonly List<object> Messages = new List<object>();

		// Token: 0x04000020 RID: 32
		public int MessageLimit;

		// Token: 0x04000021 RID: 33
		public int ChannelID;

		// Token: 0x04000024 RID: 36
		private Dictionary<object, object> properties;

		// Token: 0x04000027 RID: 39
		public readonly HashSet<string> Subscribers = new HashSet<string>();

		// Token: 0x04000028 RID: 40
		private Dictionary<string, Dictionary<object, object>> usersProperties;
	}
}
