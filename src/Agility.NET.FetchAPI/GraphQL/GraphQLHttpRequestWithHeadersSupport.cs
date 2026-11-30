using System.Net.Http;
using GraphQL.Client.Abstractions;
using GraphQL.Client.Http;

public class GraphQLHttpRequestWithHeadersSupport : GraphQLHttpRequest
{

	private string apiKey;
	private string source;

	public GraphQLHttpRequestWithHeadersSupport(string query, string apiKey) : this(query, apiKey, null)
	{
	}

	/// <param name="source">Sent as the Agility-Source header when not null or empty. The caller validates it.</param>
	public GraphQLHttpRequestWithHeadersSupport(string query, string apiKey, string source) : base(query)
	{
		this.apiKey = apiKey;
		this.source = source;
	}

	public override HttpRequestMessage ToHttpRequestMessage(GraphQLHttpClientOptions options, IGraphQLJsonSerializer serializer)
	{
		var r = base.ToHttpRequestMessage(options, serializer);
		if (!r.Headers.TryAddWithoutValidation("APIKey", apiKey))
		{
			r.Headers.Remove("APIKey");
			r.Headers.Add("APIKey", apiKey);
		}
		if (!string.IsNullOrEmpty(source))
		{
			r.Headers.Remove("Agility-Source");
			r.Headers.TryAddWithoutValidation("Agility-Source", source);
		}
		return r;
	}
}