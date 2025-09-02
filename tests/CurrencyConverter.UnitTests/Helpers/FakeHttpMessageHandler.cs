using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.UnitTests.Helpers
{
    public sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            => _responder = responder;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_responder(request));

        public static HttpClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> responder, string baseUrl)
        {
            var handler = new FakeHttpMessageHandler(responder);
            var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
            return client;
        }

        public static HttpResponseMessage Json(HttpStatusCode code, string json)
            => new HttpResponseMessage(code) { Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json") };
    }
}
