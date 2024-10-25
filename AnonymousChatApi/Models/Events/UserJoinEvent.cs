using System.Text.Json.Serialization;
using AnonymousChatApi.Abstractions;
using AnonymousChatApi.Models.Dtos;

namespace AnonymousChatApi.Models.Events;

public sealed class UserJoinEvent(UserJoinDto dto): EventBase, IEvent<UserJoinDto>
{
    public UserJoinDto Body { get; } = dto;
    [JsonIgnore]
    public override string EventName  => "user-join";
}