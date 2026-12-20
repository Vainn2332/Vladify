namespace Vladify.BusinessLogic.Models.UserModels;

public class UserUpdateRequestModel
{
    public required string Name { get; set; }

    public required string EmailAddress { get; set; }

    public required int Age { get; set; }
}
