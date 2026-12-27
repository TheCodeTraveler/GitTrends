namespace GitTrends.UnitTests;

public class MockEmail : IEmail
{
	public bool IsComposeSupported { get; } = false;

	public Task ComposeAsync(EmailMessage? message) => Task.CompletedTask;
}