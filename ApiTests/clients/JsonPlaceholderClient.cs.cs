using ApiTests.Models;
using RestSharp;

namespace ApiTests.Clients
{
	public class JsonPlaceholderClient
	{
		private readonly RestClient _client;

		public JsonPlaceholderClient()
		{
			_client = new RestClient("https://jsonplaceholder.typicode.com");
		}

		public RestResponse GetPost(int id)
		{
			var request = new RestRequest($"posts/{id}", Method.Get);
			return _client.Execute(request);
		}

		public RestResponse CreatePost(PostModel post)
		{
			var request = new RestRequest("posts", Method.Post);
			request.AddJsonBody(post);
			return _client.Execute(request);
		}

		public RestResponse UpdatePost(int id, PostModel post)
		{
			var request = new RestRequest($"posts/{id}", Method.Put);
			request.AddJsonBody(post);
			return _client.Execute(request);
		}

		public RestResponse DeletePost(int id)
		{
			var request = new RestRequest($"posts/{id}", Method.Delete);
			return _client.Execute(request);
		}
	}
}