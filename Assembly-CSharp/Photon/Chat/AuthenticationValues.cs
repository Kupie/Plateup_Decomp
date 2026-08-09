using System;
using System.Collections.Generic;

namespace Photon.Chat
{
	// Token: 0x02000013 RID: 19
	public class AuthenticationValues
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004804 File Offset: 0x00002A04
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000480C File Offset: 0x00002A0C
		public CustomAuthenticationType AuthType
		{
			get
			{
				return this.authType;
			}
			set
			{
				this.authType = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004815 File Offset: 0x00002A15
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000481D File Offset: 0x00002A1D
		public string AuthGetParameters { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004826 File Offset: 0x00002A26
		// (set) Token: 0x0600008D RID: 141 RVA: 0x0000482E File Offset: 0x00002A2E
		public object AuthPostData { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004837 File Offset: 0x00002A37
		// (set) Token: 0x0600008F RID: 143 RVA: 0x0000483F File Offset: 0x00002A3F
		public object Token { get; protected internal set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004848 File Offset: 0x00002A48
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004850 File Offset: 0x00002A50
		public string UserId { get; set; }

		// Token: 0x06000092 RID: 146 RVA: 0x00004859 File Offset: 0x00002A59
		public AuthenticationValues()
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000486C File Offset: 0x00002A6C
		public AuthenticationValues(string userId)
		{
			this.UserId = userId;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004886 File Offset: 0x00002A86
		public virtual void SetAuthPostData(string stringData)
		{
			this.AuthPostData = (string.IsNullOrEmpty(stringData) ? null : stringData);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000489A File Offset: 0x00002A9A
		public virtual void SetAuthPostData(byte[] byteData)
		{
			this.AuthPostData = byteData;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000048A3 File Offset: 0x00002AA3
		public virtual void SetAuthPostData(Dictionary<string, object> dictData)
		{
			this.AuthPostData = dictData;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000048AC File Offset: 0x00002AAC
		public virtual void AddAuthParameter(string key, string value)
		{
			string text = (string.IsNullOrEmpty(this.AuthGetParameters) ? "" : "&");
			this.AuthGetParameters = string.Format("{0}{1}{2}={3}", new object[]
			{
				this.AuthGetParameters,
				text,
				Uri.EscapeDataString(key),
				Uri.EscapeDataString(value)
			});
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004908 File Offset: 0x00002B08
		public override string ToString()
		{
			return string.Format("AuthenticationValues Type: {3} UserId: {0}, GetParameters: {1} Token available: {2}", new object[]
			{
				this.UserId,
				this.AuthGetParameters,
				this.Token != null,
				this.AuthType
			});
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004956 File Offset: 0x00002B56
		public AuthenticationValues CopyTo(AuthenticationValues copy)
		{
			copy.AuthType = this.AuthType;
			copy.AuthGetParameters = this.AuthGetParameters;
			copy.AuthPostData = this.AuthPostData;
			copy.UserId = this.UserId;
			return copy;
		}

		// Token: 0x04000093 RID: 147
		private CustomAuthenticationType authType = CustomAuthenticationType.None;
	}
}
