
using System.Text;
using System.Text.Json;

namespace chatbot
{
    public partial class Form1 : Form

    {

        // HttpClient는 재사용하는 것이 좋습니다.
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnAsk_ClickAsync(object sender, EventArgs e)
        {
            string question = txtQuestion.Text.Trim();

            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("질문을 입력하세요.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;


            }


            // 버튼 중복 클릭 방지
            btnAsk.Enabled = false;
            rtbAnswer.AppendText($"[질문]\r\n{question}\r\n\r\n[답변 대기 중...]\r\n\r\n");

            try
            {
                string answer = await AskOllamaAsync(question);

                // 기존 “답변 대기 중...” 문구 대신 실제 답변을 넣고 싶다면
                rtbAnswer.AppendText("[답변]\r\n" + answer + "\r\n\r\n");
            }
            catch (Exception ex)
            {
                rtbAnswer.AppendText("[오류 발생]\r\n" + ex.Message + "\r\n\r\n");
            }
            finally
            {
                btnAsk.Enabled = true;
            }
        }

        private async Task<string> AskOllamaAsync(string question)
        {
            // Ollama Chat API (stream:false 방식)
            var requestObj = new
            {
                model = "gemma3:4b",   // 사용 중인 모델 이름으로 변경
                messages = new[]
                {
                    new {
                        role = "user",
                        content = question
                    }
                },
                stream = false
            };

            string url = "http://localhost:11434/api/chat";

            string json = JsonSerializer.Serialize(requestObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            string responseJson = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("message", out JsonElement messageElement) &&
                messageElement.TryGetProperty("content", out JsonElement contentElement))
            {
                return contentElement.GetString();
            }
            else
            {
                // 혹시 형식이 다를 경우 전체 JSON을 반환해서 디버깅
                return "응답 형식이 예상과 다릅니다.\r\n" + responseJson;
            }
        }

        private void rtbAnswer_TextChanged(object sender, EventArgs e)
        {
            // 필요하면 내용 추가
        }





    }
}
