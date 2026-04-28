using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200018D RID: 397
	public class UserManager : Manager
	{
		// Token: 0x06000BB5 RID: 2997 RVA: 0x00033A24 File Offset: 0x00031C24
		public override void Initialize(Config config)
		{
		}

		// Token: 0x17000170 RID: 368
		public User this[Id id]
		{
			get
			{
				User user;
				this._users.TryGetValue(id, out user);
				return user;
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00033A48 File Offset: 0x00031C48
		public User GetUser(Hashtable data)
		{
			Id id = new Id(Dot.Find("uid", data));
			if (id.Valid)
			{
				User user;
				if (!this._users.TryGetValue(id, out user))
				{
					Debug.Log("Created user : " + id + " {0}", new object[] { data });
					user = new User(id);
					this._users[user.Id] = user;
				}
				user.Update(data);
				return user;
			}
			return null;
		}

		// Token: 0x040006AE RID: 1710
		private Dictionary<Id, User> _users = new Dictionary<Id, User>();
	}
}
