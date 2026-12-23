# markup-analyzer-own-views-repro

CommunityToolkit.Maui.Markup has two analyzer rules, `MCTM001` and `MCTM002`. They turn a typed binding that takes the wrong `BindingContext` type into a build error. They don't check a binding in the constructor of a view your app wrote against the places that use the view. The app builds with no warnings, then throws `InvalidOperationException` when the view gets its `BindingContext`.

Bug report: [CommunityToolkit/Maui.Markup#596](https://github.com/CommunityToolkit/Maui.Markup/issues/596)

## Run it

```shell
git clone --recurse-submodules https://github.com/TheCodeTraveler/markup-analyzer-own-views-repro && cd markup-analyzer-own-views-repro && ./verify.sh
```

You need a .NET 11 SDK (11.0.1xx) and bash. On Windows, use Git Bash (not tested yet). You don't need a .NET MAUI workload, a device or an emulator.

## The mistake

The card's getter takes a `CompanyViewModel`. The page gives the card a `PersonViewModel`.

```csharp
class CompanyCard : ContentView
{
	public CompanyCard()
	{
		Content = new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name);
	}
}

class PersonPage : ContentPage
{
	public PersonPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new CompanyCard();
	}
}
```

The `Gap` project does this in three ways:

- `new CompanyCard()` on a page
- `new DataTemplate(() => new CommentCard())` as an item row
- `new DataTemplate(typeof(CommentCard))` as an item row

## Expected and actual

| Project | Where the getter is | Expected | Actual |
|---|---|---|---|
| `Gap` | inside the app's own view | build error `MCTM001` or `MCTM002` | builds with 0 warnings, then throws `InvalidOperationException` |
| `Control` | directly on the page and the item template | build error | 2 `MCTM001` errors |

`Control` shows that the analyzer is on. `verify.sh` exits with 0 only when both actual results happen. [CI](../../actions/workflows/repro.yml) runs the same script.

## The analyzer stays silent on purpose

When it can't prove the type, it reports nothing, because a false report would break the build of correct code. So this is a missing check, not a wrong report.

Here it reads the card's constructor and [finds no `BindingContext` there](https://github.com/CommunityToolkit/Maui.Markup/blob/211986b4d731f798389515c433184f1968e584e6/src/CommunityToolkit.Maui.Markup.Analyzers/BindingContextResolver.cs#L313-L332). It doesn't look at the places that create the card.

## Versions

- [CommunityToolkit/Maui.Markup](https://github.com/CommunityToolkit/Maui.Markup) at [`211986b`](https://github.com/CommunityToolkit/Maui.Markup/commit/211986b4d731f798389515c433184f1968e584e6) on `main`, as a submodule. The analyzer isn't in a NuGet release yet.
- `Microsoft.Maui.Controls` 11.0.20 on `net11.0` (set by Maui.Markup)
- .NET SDK 11.0.100 or a later 11.0.1xx patch (`global.json`)

To try the newest `main`: run `git submodule update --remote`, then `./verify.sh`. When the analyzer reports this mistake, `Gap` no longer builds and the script exits with 1.
