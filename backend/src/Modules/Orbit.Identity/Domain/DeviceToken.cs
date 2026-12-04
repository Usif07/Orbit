using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class DeviceToken : Entity
{
	private DeviceToken() { }

	public Guid UserId { get; private set; }
	public string PushToken { get; private set; } = default!;
	public string Platform { get; private set; } = default!;
	public DateTime CreatedAt { get; private set; }
	public DateTime LastSeenAt { get; private set; }

	public static DeviceToken Create(Guid userId, string pushToken, string platform)
	{
		var now = DateTime.UtcNow;
		return new DeviceToken { UserId = userId, PushToken = pushToken, Platform = platform, CreatedAt = now, LastSeenAt = now };
	}

	public void Touch() => LastSeenAt = DateTime.UtcNow;
}