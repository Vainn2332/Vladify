namespace Vladify.BusinessLogic.Models.UserModels;

public class UserUpdateDto
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string EmailAddress { get; set; }

    public required int Age { get; set; }
}
