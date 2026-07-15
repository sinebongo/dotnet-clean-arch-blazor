using CleanArch.Application.Notes.Commands.CreateNote;
using FluentAssertions;
using Xunit;

namespace CleanArch.Application.UnitTests.Notes;

public class CreateNoteCommandValidatorTests
{
    private readonly CreateNoteCommandValidator _validator = new();

    [Fact]
    public void Should_have_error_when_title_is_empty()
    {
        var command = new CreateNoteCommand(string.Empty, "some content");
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_not_have_error_when_command_is_valid()
    {
        var command = new CreateNoteCommand("Title", "Content");
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }
}
