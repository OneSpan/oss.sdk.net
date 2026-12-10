namespace OneSpanSign.Sdk
{
    /// <summary>
    /// One reason the server refused a request, as listed by <see cref="ServerError.Errors"/>.
    /// </summary>
    /// <remarks>
    /// <para>Match on <c>Code</c> rather than on <see cref="ServerError.Message"/>: the code is stable across releases,
    /// while the message is meant for people and may change. Current codes are <c>required</c>, <c>size</c>,
    /// <c>invalid</c>, <c>blocked</c>, <c>unsafe</c>, <c>empty</c> and <c>malformed</c>.</para>
    /// <para><c>Field</c> is the refused property as a path into the JSON request body, for example <c>url</c>,
    /// <c>oauth.clientSecret</c> or <c>customHeaders[0].value</c>, and <c>null</c> when no single property is at
    /// fault.</para>
    /// </remarks>
    public class ValidationError
    {
        public string Field { get; set; }

        public string Code { get; set; }
    }
}
