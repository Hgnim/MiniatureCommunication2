using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniatureCommunication2.Database;
using MiniatureCommunication2.Models.Talk;
using Serilog;

namespace MiniatureCommunication2.Controllers {
	[Authorize(Roles = "Owner,User")]
	public class TalkController : Controller {
		private readonly ServerDbContext _db;
		private readonly UserManager<Database.IdentityUser> _userManager;

		public TalkController(
			ServerDbContext db,
			UserManager<Database.IdentityUser> userManager
			) {
			_db = db;
			_userManager = userManager;
		}

		public IActionResult Index() {
			return View();
		}

		public async Task<IActionResult> GetConversationList() {
			var user = await _userManager.GetUserAsync(User);//获取当前登录的用户数据
			if (user != null) {
				List<long> allCid = [];
				{
					//该用户作为成员的记录
					var member = await _db.ConversationMember
						.Where(p => p.UserId == user.Id).ToListAsync();
					foreach (var m in member)
						allCid.Add(m.ConversationId);
				}

				List<ConversationDTO_CrMember> ccm = [];
				{
					var conversations = await _db.Conversation
						.Where(p => allCid.Contains(p.Id))//通过数组内容是否包含目标id来查询
						.ToListAsync();
					foreach (var c in conversations)
						ccm.Add(new ConversationDTO_CrMember {
							Id = c.Id,
							Type = c.Type,
							Group_Title = c.Group_Title,
							//LastMessageId = c.LastMessageId,
						});
				}

				return Json(ccm);
			}
			else return Unauthorized();
		}

		[HttpPost]
		public async Task<IActionResult> GetMessageHistory([FromBody] GetMessageHistoryDTO gmh) {
			List<ConversationMessageDTO_CrMember> cmcm = [];
			{
				var messages = await _db.ConversationMessage
					.Where(p => p.ConversationId == gmh.Cid && (gmh.LMId==null || p.Id <= gmh.LMId))//如果gmh.LMId值为null，则从最后新一条消息开始获取
					.OrderByDescending(k => k.Id)//按id值从大到小排序
					.Take(10)//取前10条记录
					.ToListAsync();
				foreach (var m in messages) {
					cmcm.Add(new ConversationMessageDTO_CrMember {
						Id = m.Id,
						SenderName = (await _userManager.FindByIdAsync(m.SenderId))?.UserName!,
						Content = m.Content,
						SentAt = m.SentAt,
						Type = m.Type,
						ReplyToMsgId = m.ReplyToMsgId,
					});
				}
			}

			return Json(cmcm);
		}

		[HttpPost]
		public async Task<IActionResult> SendMessage(string content,long cid) {
			//批注，目前content写入数据库时没有做任何处理，后续需要增加“SQL注入攻击”防护
			var user = await _userManager.GetUserAsync(User);
			if (user != null) {
				_db.ConversationMessage.Add(new ConversationMessage{
					Content = content,
					ConversationId = cid,
					SenderId=user.Id,
				});
				await _db.SaveChangesAsync();
				return Ok();
			}
			return BadRequest();
		}
	}
}
