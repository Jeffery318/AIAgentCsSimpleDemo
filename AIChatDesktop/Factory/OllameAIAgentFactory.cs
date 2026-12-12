using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Collections.Generic;

namespace AIChatDesktop.Factory
{
    public class OllameAIAgentFactory
    {
        private readonly string _url;
        private readonly string _model;

        public OllameAIAgentFactory(string url, string model)
        {
            _url = url;
            _model = model;
        }

        public AIAgent Create(string systemPrompt, List<AITool> tools)
        {
            var ollama = new OllamaApiClient(_url, _model);
            var client = new ChatClientBuilder(ollama)
                .UseFunctionInvocation()
                .Build();
            return client.AsAIAgent(
                instructions: systemPrompt, 
                tools: tools);
        }
    }
}
