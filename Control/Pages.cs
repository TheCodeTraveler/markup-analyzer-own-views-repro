using CommunityToolkit.Maui.Markup;
using Microsoft.Maui.Controls;

namespace Repro;

// The same two getters as the cards in Gap, without the cards. Each one has to fail the build.

class PersonPage : ContentPage
{
	public PersonPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name);
	}
}

class RowsPage : ContentPage
{
	public RowsPage(PersonViewModel person)
	{
		Content = new VerticalStackLayout()
			.ItemsSource(person.Stories)
			.ItemTemplate(new DataTemplate(() => new Label().Bind(Label.TextProperty, static (CommentViewModel comment) => comment.Text)));
	}
}
