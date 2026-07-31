import '../../../Style/scss/Talk/index.scss';
import $ from 'jquery';

import ConversationDTO_CrMember from '../../types/MC2/Database/ConversationDTO_CrMember.type';
import ConversationMessageDTO_CrMember from '../../types/MC2/Database/ConversationMessageDTO_CrMember.type';
export function init() {
    (window as any).conversationList_getList = conversationList_getList;
    (window as any).sendMessage = sendMessage;
}

let nowCid:BigInt;
function conversationList_getList() {
    $.ajax({
        url: urlPathBase + '/Talk/GetConversationList',
        type: "GET",
        contentType: "application/json",
        success: function (res:ConversationDTO_CrMember[]) {
            //console.log(res);
            const cl = document.getElementById('conversationList');
            cl.replaceChildren();//清除所有子元素
            res.forEach(c => {
                const elem = document.createElement('input');
                elem.type = 'button';
                elem.value = c.group_Title;
                elem.onclick =
                    () => {
                        messagePanel_getHistory(c.id, c.lastMessageId);
                    };

                cl.appendChild(elem);
            })
        },
    });
}

function messagePanel_getHistory(cid: BigInt, lmid: BigInt | null) {
    nowCid = cid;
    $.ajax({
        url: urlPathBase + '/Talk/GetMessageHistory',
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({
            cid: cid,
            lmid:lmid,
        }),
        success: function (res: ConversationMessageDTO_CrMember[]) {
            const mp = document.getElementById('messagePanel');
            mp.replaceChildren();
            res.forEach(cm => {
                const elem = document.createElement('span');
                elem.textContent = `[${cm.senderName}] ${cm.content}`;

                if (mp.firstChild != null) {
                    const fc = mp.firstChild;
                    mp.insertBefore(elem, fc);//添加到首位（第一个子元素前）
                    mp.insertBefore(document.createElement('br'), fc);
                }
                else
                    mp.appendChild(elem);
            });
        },
    })
}

function sendMessage() {
    $.ajax({
        url: urlPathBase + '/Talk/SendMessage',
        type: "POST",
        contentType: "application/x-www-form-urlencoded",
        data: {
            content: (document.getElementById('sendContent') as HTMLInputElement).value,
            cid: nowCid,
        },
    })
}