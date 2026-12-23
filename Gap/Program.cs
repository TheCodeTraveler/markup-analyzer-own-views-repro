using System.Reflection;
using Microsoft.Maui.Controls;
using Repro;

var mauiVersion = typeof(Label).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0];
Console.WriteLine($"Microsoft.Maui.Controls {mauiVersion}, .NET {Environment.Version}");

bool[] results =
[
	ThrowsForTheWrongType("new CompanyCard() on a page whose BindingContext is a PersonViewModel", static () => new PersonPage(new PersonViewModel())),
	ThrowsForTheWrongType("new DataTemplate(() => new CommentCard()) as the row for a StoryViewModel", static () => new LambdaRowsPage(new PersonViewModel())),
	ThrowsForTheWrongType("new DataTemplate(typeof(CommentCard)) as the row for a StoryViewModel", static () => new TypeofRowsPage(new PersonViewModel())),
];

var thrownCount = results.Count(static didThrow => didThrow);
Console.WriteLine();
Console.WriteLine($"RESULT: {thrownCount} of {results.Length} pages compiled with no MCTM001 or MCTM002, then threw at run time");

return thrownCount == results.Length ? 0 : 1;

static bool ThrowsForTheWrongType(string builtCode, Func<Page> createPage)
{
	Console.WriteLine();
	Console.WriteLine($"  Built:    {builtCode}");
	Console.WriteLine("  Expected: a build error, MCTM001 or MCTM002");

	try
	{
		createPage();
		Console.WriteLine("  Happened: the build passed and the page was created");
		return false;
	}
	catch (InvalidOperationException exception) when (exception.Message.Contains("has a typed binding for a BindingContext of type", StringComparison.Ordinal))
	{
		// The rest of the message is advice on how to fix it
		var firstSentence = exception.Message.Split(". ")[0];
		Console.WriteLine("  Happened: the build passed, then creating the page threw InvalidOperationException:");
		Console.WriteLine($"            {firstSentence}");
		return true;
	}
}
