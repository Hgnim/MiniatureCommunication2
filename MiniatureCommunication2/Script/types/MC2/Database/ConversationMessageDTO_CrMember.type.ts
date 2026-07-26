import ConversationType from './ConversationType.type';

type ConversationMessageDTO_CrMember = {
    id: bigint,
    senderName: string,
    type: ConversationType,
    content: string,
    sentAt: string,
    replyToMsgId: bigint,
};

export default ConversationMessageDTO_CrMember;