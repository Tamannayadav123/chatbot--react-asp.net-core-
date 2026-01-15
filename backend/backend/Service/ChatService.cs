using backend.Models;
using Microsoft.AspNetCore.Identity;
using Npgsql;
using Npgsql.Replication.PgOutput.Messages;
using OpenAI;
using OpenAI.Models;
using OpenAI.Assistants;
using OpenAI.Chat;
using System;
using System.Threading.Tasks;
using Google.GenAI;          // (namespace from the SDK)
using Google.GenAI.Types;
using System.Net.Http;
using System.Text;
using System.Text.Json;


namespace backend.Service
{
    public class ChatService
    {
        private readonly string _connectionString;

        //private readonly ChatClient _chatClient;

        //private readonly string _geminiModel;
        //private readonly string _apiKey;

        private readonly string openAiApiKey;
        public ChatService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            //_apiKey = configuration["Gemini:ApiKey"];
            //_geminiModel = configuration["Gemini:Model"];

            //openAiApiKey = configuration["OpenAI:ApiKey"];

            openAiApiKey = configuration["OpenRouter:ApiKey"];


            //_chatClient = new ChatClient(model:"gpt-3.5-turbo",apiKey:openAiApiKey);

        }

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        //get all sessions
        public async Task<IEnumerable<ChatSessions>> GetAllSessionsAsync()
        {
            var sessions = new List<ChatSessions>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            var sql = "SELECT * from chat_sessions order by id Desc;";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                sessions.Add(new ChatSessions
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1)
                });
            }
            return sessions;
        }

        //create a new chat session
        public async Task<ChatSessions> CreateSessionAsync(string title)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();

            string query = "insert into chat_sessions (title) values (@title) returning id,title";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@title", title);

            using var reader = await cmd.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            {
                return new ChatSessions
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1)
                };
            }

            return null;
        }


        //get messages of a session
        public async Task<List<Message>> GetMessageAsync(int sessionId)
        {
            var messages = new List<Message>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            string query = "select id ,chat_id,sender,text,created_at from messages where chat_id=@sessionId order by created_at asc";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                messages.Add(new Message
                {
                    Id = reader.GetInt32(0),
                    ChatSessionId = reader.GetInt32(1),
                    Sender = reader.GetString(2),
                    Text = reader.GetString(3),
                    Timestamp = reader.GetDateTime(4)
                });
            }
            return messages;
        }

        // add message (user + bot)
        public async Task AddMessageAsync(int sessionId,string text)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            using var tx = await conn.BeginTransactionAsync();


            //save user message
            var query = "insert into messages (chat_id , sender, text , created_at) values (@sessionId,'user',@text,now())";
            using var cmd = new NpgsqlCommand(query, conn,(NpgsqlTransaction)tx);

            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@text", text);

            await cmd.ExecuteNonQueryAsync();


            //get AI reply from OpenAI
            string botReply = await GetBotReplyAsync(text);
            //save bot message

            var insertBot = new NpgsqlCommand("insert into messages (chat_id ,sender,text,created_at) values (@sessionId,'bot',@reply,now());", conn, (NpgsqlTransaction)tx);
            insertBot.Parameters.AddWithValue("@sessionId", sessionId);
            insertBot.Parameters.AddWithValue("@reply", botReply);

            await insertBot.ExecuteNonQueryAsync();
            await tx.CommitAsync();
            
        }


        //public async Task<string> GetBotReplyAsync(string userMessage)
        //{
        //    try
        //    {
        //        ChatCompletion completion = await _chatClient.CompleteChatAsync(userMessage);
        //        if (completion.Content?.Count > 0)
        //        {
        //            return completion.Content[0].Text;
        //        }
        //        //var response = await geminiClient.Models.GenerateContentAsync(
        //        //    model: "gemini‑2.5‑flash",
        //        //    contents: userMessage
        //        //);
        //        //string botReply = response.Content[0].Text;

        //        return "Sorry, I couldn't generatea reply .";

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"AI Error:{ex.Message}");
        //        return "Sorry, I'm having trouble generating a reply right now.";
        //    }
        //}



        public async Task<string> GetBotReplyAsync(string userMessage)
        {
            try
            {
                using var httpClient = new HttpClient();

                // Read your OpenRouter API key from configuration
                var apiKey = openAiApiKey;  // make sure this is your OpenRouter key

                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                // Optional but recommended by docs:
                httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost:5173");
                httpClient.DefaultRequestHeaders.Add("X-Title", "MyChatBotApp");

                var requestBody = new
                {
                    model = "openrouter/auto",  // example generic “auto” model, per docs :contentReference[oaicite:7]{index=7}
                    messages = new[]
                    {
                new { role = "user", content = userMessage }
            }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("https://openrouter.ai/api/v1/chat/completions", content);

                if (!response.IsSuccessStatusCode)
                {
                    var err = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"OpenRouter API Error {response.StatusCode}: {err}");
                    return $"Error: {response.StatusCode}";
                }

                var responseString = await response.Content.ReadAsStringAsync();
                using var doc = System.Text.Json.JsonDocument.Parse(responseString);

                // parse the correct property path
                var message = doc.RootElement
                                 .GetProperty("choices")[0]
                                 .GetProperty("message")
                                 .GetProperty("content")
                                 .GetString();

                return message ?? "Sorry, I couldn't generate a reply.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AI Error: {ex.Message}");
                return "Sorry, I'm having trouble generating a reply right now.";
            }
        }

        //delete session
        public async Task DeleteSessionAsync(int id)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();

            string delMsgs = "delete from messages where chat_id = @id";
            string delSess = "delete from chat_sessions where id = @id";

            using var cmd1 = new NpgsqlCommand(delMsgs,conn);
            using var cmd2 = new NpgsqlCommand(delSess, conn);

            cmd1.Parameters.AddWithValue("@id", id);
            cmd2.Parameters.AddWithValue("@id", id);

            await cmd1.ExecuteNonQueryAsync();
            await cmd2.ExecuteNonQueryAsync();
        }
        //rename session
        public async Task RenameSessionAsync(int sessionId,string newTitle)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();

            var query = "update chat_sessions set title=@title where id=@id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@title", newTitle);
            cmd.Parameters.AddWithValue("@id", sessionId);
            var rows = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rows);
        }
    }
}
