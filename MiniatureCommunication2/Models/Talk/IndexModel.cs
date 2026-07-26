namespace MiniatureCommunication2.Models.Talk {
	public class IndexModel {
	}

	public class GetMessageHistoryDTO {
		/// <summary>
		/// 会话唯一标识
		/// </summary>
		public required long Cid { get; set; }
		/// <summary>
		/// 最后一条消息的id
		/// </summary>
		public long? LMId { get; set; }
	}
}
