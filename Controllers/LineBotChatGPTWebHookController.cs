using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace isRock.Template
{
    public class LineBotChatGPTWebHookController : isRock.LineBot.LineWebHookControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IChatHistoryStore _store;

        public LineBotChatGPTWebHookController(IConfiguration configuration, IChatHistoryStore store)
        {
            _configuration = configuration;
            _store = store;
        }

        [Route("api/LineBotChatGPTWebHook")]
        [HttpPost]
        public IActionResult POST()
        {
            var adminUserId = "👉U75223191d50__________________"; // 替換成你的 Line User ID，以便在發生錯誤時接收通知
            try
            {
                //設定ChannelAccessToken (從配置讀取)
                this.ChannelAccessToken = "👉____________________________"; //替換成你的 Channel Access Token
                //配合Line Verify
                if (
                    ReceivedMessage.events == null
                    || ReceivedMessage.events.Count() <= 0
                    || ReceivedMessage.events.FirstOrDefault().replyToken
                        == "00000000000000000000000000000000"
                )
                    return Ok();
                //取得Line Event
                var LineEvent = this.ReceivedMessage.events.FirstOrDefault();

                // 1) 取出/建立該使用者的 ChatHistory
                var history = _store.GetOrCreate(LineEvent.source.userId);

                var responseMsg = "";
                //準備回覆訊息
                if (LineEvent.type.ToLower() == "message" && LineEvent.message.type == "text")
                {
                    var chatGPT = new ChatGPT();
                    // 1) 呼叫 ChatGPT，並且傳入歷史
                    responseMsg = chatGPT.getResponseFromGPT(LineEvent, history); // 傳入 history
                    // 2) 把使用者的訊息加入歷史
                    _store.AppendUser(LineEvent.source.userId, LineEvent.message.text);
                    // 3) 把 GPT 的回覆加入歷史
                    _store.AppendAssistant(LineEvent.source.userId, responseMsg);
                }
                else if (LineEvent.type.ToLower() == "message")
                    responseMsg = $"收到 event : {LineEvent.type} type: {LineEvent.message.type} ";
                else
                    responseMsg = $"收到 event : {LineEvent.type} ";

                //回覆訊息
                this.ReplyMessage(LineEvent.replyToken, responseMsg);
                //response OK
                return Ok();
            }
            catch (Exception ex)
            {
                //回覆訊息
                this.PushMessage(adminUserId, "發生錯誤:\n" + ex.Message);
                //response OK
                return Ok();
            }
        }
    }
}
