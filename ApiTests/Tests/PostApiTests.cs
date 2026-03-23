using System.Net;
using ApiTests.Clients;
using ApiTests.Models;
using NUnit.Framework;

namespace ApiTests.Tests
{
	[TestFixture]
	public class PostApiTests
	{
		private JsonPlaceholderClient _client;

		[SetUp]
		public void Setup()
		{
			_client = new JsonPlaceholderClient();
		}

		[Test]
		public void GetPost_ShouldReturn200_AndExpectedContent()
		{
			var response = _client.GetPost(1);

			Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
			Assert.That(response.Content, Is.Not.Null.And.Not.Empty);
			Assert.That(response.Content, Does.Contain("\"id\": 1"));
		}

		[Test]
		public void CreatePost_ShouldReturn201_AndCreatedData()
		{
			var post = new PostModel
			{
				userId = 1,
				title = "Test Title",
				body = "Test Body"
			};

			var response = _client.CreatePost(post);

			Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
			Assert.That(response.Content, Is.Not.Null.And.Not.Empty);
			Assert.That(response.Content, Does.Contain("Test Title"));
			Assert.That(response.Content, Does.Contain("Test Body"));
		}

		[Test]
		public void UpdatePost_ShouldReturn200_AndUpdatedData()
		{
			var post = new PostModel
			{
				id = 1,
				userId = 1,
				title = "Updated Title",
				body = "Updated Body"
			};

			var response = _client.UpdatePost(1, post);

			Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
			Assert.That(response.Content, Is.Not.Null.And.Not.Empty);
			Assert.That(response.Content, Does.Contain("Updated Title"));
			Assert.That(response.Content, Does.Contain("Updated Body"));
		}

		[Test]
		public void DeletePost_ShouldReturn200()
		{
			var response = _client.DeletePost(1);

			Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
		}
	}
}