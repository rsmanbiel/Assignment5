namespace ForumMini.Client.Models;

public record UserDto(int Id, string Username);
public record PostDto(int Id, string Title, string Body, int UserId, string? Username);
public record CommentDto(int Id, string Body, int UserId, int PostId, string? Username);

public record CreateUserDto(string Username, string Password);
public record CreatePostDto(string Title, string Body, int UserId);
public record CreateCommentDto(string Body, int UserId, int PostId);
