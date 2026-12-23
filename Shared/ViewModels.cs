using System.Collections.ObjectModel;

namespace Repro;

class CompanyViewModel
{
	public string Name { get; set; } = "Contoso";
}

class PersonViewModel
{
	public string Name { get; set; } = "Ada";

	public ObservableCollection<StoryViewModel> Stories { get; } = [new()];
}

class StoryViewModel
{
	public string Title { get; set; } = "Hello";
}

class CommentViewModel
{
	public string Text { get; set; } = "Nice";
}
